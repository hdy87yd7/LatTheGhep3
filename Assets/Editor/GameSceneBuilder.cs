using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LatTheGhep3.Editor
{
    public static class GameSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/MainGame.unity";

        [MenuItem("Tools/LatTheGhep3/Build Scene")]
        public static void BuildScene()
        {
            ConfigureProjectSettings();
            ConfigureAllSprites();
            ConfigureAllAudio();

            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Load sprites
            Sprite bgLandscape = LoadSprite("Assets/Sprites/Backgrounds/bg_landscape.png");
            Sprite boardFrame = LoadSprite("Assets/Sprites/Backgrounds/board_frame.png");
            Sprite traySprite = LoadSprite("Assets/Sprites/UI/tray_7slot.png");
            Sprite popupSprite = LoadSprite("Assets/Sprites/UI/popup_panel.png");

            Sprite btnRedGlow = LoadSprite("Assets/Sprites/UI/btn_red_glow.png");
            Sprite btnTeal = LoadSprite("Assets/Sprites/UI/btn_teal.png");
            Sprite btnBamboo = LoadSprite("Assets/Sprites/UI/btn_bamboo.png");

            Sprite iconPause = LoadSprite("Assets/Sprites/UI/icon_pause.png");
            Sprite iconRestart = LoadSprite("Assets/Sprites/UI/icon_restart.png");
            Sprite iconHome = LoadSprite("Assets/Sprites/UI/icon_home.png");
            Sprite iconSound = LoadSprite("Assets/Sprites/UI/icon_sound.png");
            Sprite iconPlay = LoadSprite("Assets/Sprites/UI/icon_play.png");
            Sprite lotusDotSprite = LoadSprite("Assets/Sprites/UI/hud_lotus_on_1.png");

            Sprite hudBadgeLotus = LoadSprite("Assets/Sprites/UI/hud_badge_lotus.png");
            Sprite hudBarFrame = LoadSprite("Assets/Sprites/UI/hud_bar_frame.png");
            Sprite hudBarFill = LoadSprite("Assets/Sprites/UI/hud_bar_fill.png");

            Sprite cardBack = LoadSprite("Assets/Sprites/Tiles/card_back.png");
            string[] tilePaths = new string[]
            {
                "Assets/Sprites/Tiles/tile_01_pho_bo.png",
                "Assets/Sprites/Tiles/tile_02_banh_mi.png",
                "Assets/Sprites/Tiles/tile_03_ca_phe.png",
                "Assets/Sprites/Tiles/tile_04_hoa_sen.png",
                "Assets/Sprites/Tiles/tile_05_non_la.png",
                "Assets/Sprites/Tiles/tile_06_ao_dai.png",
                "Assets/Sprites/Tiles/tile_07_banh_chung.png",
                "Assets/Sprites/Tiles/tile_08_goi_cuon.png",
                "Assets/Sprites/Tiles/tile_09_bun_cha.png",
                "Assets/Sprites/Tiles/tile_10_trong_dong.png",
                "Assets/Sprites/Tiles/tile_11_den_long.png",
                "Assets/Sprites/Tiles/tile_12_chua_mot_cot.png"
            };
            Sprite[] tileSprites = new Sprite[tilePaths.Length];
            for (int i = 0; i < tilePaths.Length; i++)
                tileSprites[i] = LoadSprite(tilePaths[i]);

            Font defaultFont = Font.CreateDynamicFontFromOSFont(
                new string[] { "Segoe UI Semibold", "Segoe UI", "Tahoma", "Arial" }, 32);
            if (defaultFont == null)
                defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // Camera
            GameObject camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0, 0, -10);
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            cam.backgroundColor = new Color(0.06f, 0.22f, 0.22f);
            cam.clearFlags = CameraClearFlags.SolidColor;

            // EventSystem
            GameObject esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            // Canvas
            GameObject canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            // GameManager
            GameObject gmGo = new GameObject("GameManager", typeof(GameManager));
            var gm = gmGo.GetComponent<GameManager>();
            gm.cardBackSprite = cardBack;
            gm.tileFaceSprites = tileSprites;

            // AudioManager
            GameObject amGo = new GameObject("AudioManager", typeof(AudioManager));
            var am = amGo.GetComponent<AudioManager>();
            am.bgmClip = LoadClip("Assets/Audio/bgm_loop.wav");
            am.clickClip = LoadClip("Assets/Audio/sfx_click.wav");
            am.flipUpClip = LoadClip("Assets/Audio/sfx_flip_up.wav");
            am.flipDownClip = LoadClip("Assets/Audio/sfx_flip_down.wav");
            am.holdChargeClip = LoadClip("Assets/Audio/sfx_hold_charge.wav");
            am.takeCardClip = LoadClip("Assets/Audio/sfx_take_card.wav");
            am.trayLandClip = LoadClip("Assets/Audio/sfx_tray_land.wav");
            am.match3Clip = LoadClip("Assets/Audio/sfx_match3.wav");
            am.trayWarningClip = LoadClip("Assets/Audio/sfx_tray_warning.wav");
            am.timeTickClip = LoadClip("Assets/Audio/sfx_time_tick.wav");
            am.wiggleClip = LoadClip("Assets/Audio/sfx_wiggle.wav");
            am.winClip = LoadClip("Assets/Audio/sfx_win.wav");
            am.loseClip = LoadClip("Assets/Audio/sfx_lose.wav");

            // Global Landscape Background
            var bgImg = CreateFullImage("Background", canvasGo.transform, bgLandscape, Color.white);
            bgImg.preserveAspect = false;
            CreateFullImage("BgTint", canvasGo.transform, null, new Color(0.02f, 0.06f, 0.07f, 0.28f));

            // ==================== MAIN MENU PANEL ====================
            GameObject mainMenuPanel = CreateStretchPanel("MainMenuPanel", canvasGo.transform, new Color(0, 0, 0, 0.22f));
            RectTransform menuPopup = CreatePopupBox("MenuPopup", mainMenuPanel.transform, popupSprite, new Vector2(960, 714));
            CreateRibbonTitle(menuPopup, defaultFont, "LẬT THẺ GHÉP BA", 44);

            CreateText("MenuSubtitle", menuPopup, defaultFont,
                "Nhấn nhanh để lật thẻ xem trước (tốn 1 lượt)\n" +
                "Giữ 0.5 giây để lấy ngay vào khay (không cần lật)\n" +
                "Ghép đủ 3 thẻ giống nhau để xóa khỏi khay\n" +
                "Đầy 7 ô khay hoặc hết thời gian sẽ thua",
                25, new Color(0.28f, 0.14f, 0.06f), TextAnchor.MiddleCenter,
                new Vector2(0.11f, 0.44f), new Vector2(0.89f, 0.70f), FontStyle.Normal, 1.3f);

            Button playBtn = CreateOrnateButton("BtnPlay", menuPopup, btnRedGlow, defaultFont, "CHƠI NGAY", 34,
                Color.white, new Vector2(0, -68), new Vector2(340, 102));
            Button selectBtn = CreateOrnateButton("BtnLevelSelect", menuPopup, btnTeal, defaultFont, "CHỌN MÀN", 28,
                new Color(1f, 0.96f, 0.85f), new Vector2(-170, -178), new Vector2(270, 86));
            Button quitBtn = CreateOrnateButton("BtnQuit", menuPopup, btnBamboo, defaultFont, "THOÁT", 28,
                new Color(0.26f, 0.14f, 0.05f), new Vector2(170, -178), new Vector2(270, 86));

            UnityEventTools.AddPersistentListener(playBtn.onClick, gm.StartFirstLevel);
            UnityEventTools.AddPersistentListener(selectBtn.onClick, gm.ShowLevelSelect);
            UnityEventTools.AddPersistentListener(quitBtn.onClick, gm.QuitGame);

            // Sound toggle button on Main Menu top-right corner
            Image menuSoundImg;
            GameObject menuSoundSlash;
            Button menuSoundBtn = CreateSoundToggleButton("BtnSoundMenu", mainMenuPanel.transform, iconSound,
                new Vector2(-56f, -52f), 74f, true, out menuSoundImg, out menuSoundSlash);
            UnityEventTools.AddPersistentListener(menuSoundBtn.onClick, am.ToggleMute);

            // ==================== LEVEL SELECT PANEL (CAROUSEL: 5 LEVELS + LEFT/RIGHT ARROWS) ====================
            GameObject levelSelectPanel = CreateStretchPanel("LevelSelectPanel", canvasGo.transform, new Color(0, 0, 0, 0.35f));
            var carousel = levelSelectPanel.AddComponent<LevelSelectCarousel>();
            carousel.gameManager = gm;

            RectTransform lvlPopup = CreatePopupBox("LevelPopup", levelSelectPanel.transform, popupSprite, new Vector2(1120, 833));
            CreateRibbonTitle(lvlPopup, defaultFont, "CHỌN MÀN CHƠI", 42);

            // Spotlight level card (center)
            RectTransform spotCard = CreateInfoBox("LevelSpotlightCard", lvlPopup, new Vector2(0f, -10f), new Vector2(570f, 360f),
                new Color(0.10f, 0.34f, 0.33f, 0.95f));
            var spotGroup = spotCard.gameObject.AddComponent<CanvasGroup>();

            Text spotTitle = CreateText("SpotTitle", spotCard, defaultFont, "MÀN 1", 34,
                new Color(1f, 0.87f, 0.45f), TextAnchor.MiddleCenter,
                new Vector2(0.16f, 0.80f), new Vector2(0.84f, 0.96f), FontStyle.Bold);
            Text spotPage = CreateText("SpotPage", spotCard, defaultFont, "1 / 5", 21,
                new Color(0.95f, 0.88f, 0.66f, 0.90f), TextAnchor.MiddleRight,
                new Vector2(0.75f, 0.81f), new Vector2(0.95f, 0.95f), FontStyle.Bold);

            Text spotDesc = CreateText("SpotDesc", spotCard, defaultFont,
                "Bàn chơi: 4 hàng × 6 cột (24 thẻ)\nSố loại thẻ: 4 loại × 6 mỗi loại\nThời gian: 02:00  •  Lượt lật: 48 lượt",
                21, new Color(0.97f, 0.95f, 0.86f), TextAnchor.MiddleCenter,
                new Vector2(0.05f, 0.50f), new Vector2(0.95f, 0.80f), FontStyle.Normal, 1.25f);

            // Mini tile preview strip inside card
            GameObject previewGo = new GameObject("TilePreviewContainer", typeof(RectTransform));
            previewGo.transform.SetParent(spotCard, false);
            var previewRt = previewGo.GetComponent<RectTransform>();
            previewRt.anchorMin = new Vector2(0.06f, 0.24f);
            previewRt.anchorMax = new Vector2(0.94f, 0.50f);
            previewRt.offsetMin = Vector2.zero;
            previewRt.offsetMax = Vector2.zero;

            Button spotPlayBtn = CreateOrnateButton("BtnPlaySelectedLevel", spotCard, btnRedGlow,
                defaultFont, "CHƠI NGAY", 26, Color.white, new Vector2(0f, -134f), new Vector2(226f, 64f));
            UnityEventTools.AddPersistentListener(spotPlayBtn.onClick, carousel.PlayCurrentLevel);

            // Left / Right navigation arrows (reuse ornate red-gold play medallion, mirror X for Left!)
            Button prevLvlBtn = CreateIconButton("BtnPrevLevel", lvlPopup, iconPlay, new Vector2(-356f, -10f), 92f);
            prevLvlBtn.GetComponent<RectTransform>().localScale = new Vector3(-1f, 1f, 1f);
            Button nextLvlBtn = CreateIconButton("BtnNextLevel", lvlPopup, iconPlay, new Vector2(356f, -10f), 92f);

            UnityEventTools.AddPersistentListener(prevLvlBtn.onClick, carousel.OnPrev);
            UnityEventTools.AddPersistentListener(nextLvlBtn.onClick, carousel.OnNext);

            // 5 clickable indicator dots (lotus medallions)
            var defaultLevels = LevelConfig.CreateDefaultLevels();
            Image[] dots = new Image[defaultLevels.Length];
            float dotSpacing = 48f;
            float startDotX = -(defaultLevels.Length - 1) * dotSpacing * 0.5f;
            for (int i = 0; i < defaultLevels.Length; i++)
            {
                Button dotBtn = CreateIconButton($"LevelDot_{i + 1}", lvlPopup, lotusDotSprite,
                    new Vector2(startDotX + i * dotSpacing, -214f), 32f);
                dots[i] = dotBtn.GetComponent<Image>();
                UnityEventTools.AddIntPersistentListener(dotBtn.onClick, carousel.GoToLevel, i);
            }

            carousel.cardRect = spotCard;
            carousel.cardCanvasGroup = spotGroup;
            carousel.titleText = spotTitle;
            carousel.pageText = spotPage;
            carousel.descText = spotDesc;
            carousel.tilePreviewContainer = previewRt;
            carousel.prevButton = prevLvlBtn;
            carousel.nextButton = nextLvlBtn;
            carousel.playButton = spotPlayBtn;
            carousel.indicatorDots = dots;
            EditorUtility.SetDirty(carousel);

            Button backBtn = CreateOrnateButton("BtnBack", lvlPopup, btnTeal, defaultFont, "QUAY LẠI", 24,
                new Color(1f, 0.96f, 0.85f), new Vector2(0, -270f), new Vector2(226f, 62f));
            UnityEventTools.AddPersistentListener(backBtn.onClick, gm.ShowMainMenu);

            // ==================== GAMEPLAY PANEL ====================
            GameObject gameplayPanel = CreateStretchPanel("GameplayPanel", canvasGo.transform, Color.clear);

            // Top HUD Bar
            GameObject hudBar = new GameObject("TopHudBar", typeof(RectTransform));
            hudBar.transform.SetParent(gameplayPanel.transform, false);
            var hudRt = hudBar.GetComponent<RectTransform>();
            hudRt.anchorMin = new Vector2(0.5f, 1f);
            hudRt.anchorMax = new Vector2(0.5f, 1f);
            hudRt.pivot = new Vector2(0.5f, 1f);
            hudRt.anchoredPosition = new Vector2(0f, -8f);
            hudRt.sizeDelta = new Vector2(1800f, 92f);

            // Level badge (left)
            var lvlBadge = CreateImageObj("LevelBadge", hudBar.transform, hudBadgeLotus,
                new Vector2(-710f, 0f), new Vector2(300f, 88f));
            Text levelText = CreateText("LevelLabel", lvlBadge.transform, defaultFont, "Màn 1", 30,
                new Color(1f, 0.94f, 0.76f), TextAnchor.MiddleCenter,
                new Vector2(0.28f, 0.22f), new Vector2(0.92f, 0.78f), FontStyle.Bold);

            // Timer bar (center) — dark backing + golden fill INSIDE transparent opening of hud_bar_frame
            GameObject timerRoot = new GameObject("TimerBarRoot", typeof(RectTransform));
            timerRoot.transform.SetParent(hudBar.transform, false);
            var timerRootRt = timerRoot.GetComponent<RectTransform>();
            timerRootRt.anchorMin = new Vector2(0.5f, 0.5f);
            timerRootRt.anchorMax = new Vector2(0.5f, 0.5f);
            timerRootRt.anchoredPosition = new Vector2(-65f, 0f);
            timerRootRt.sizeDelta = new Vector2(710f, 86f);

            var timerBackGo = new GameObject("TimerBack", typeof(RectTransform), typeof(Image));
            timerBackGo.transform.SetParent(timerRoot.transform, false);
            var tbRt = timerBackGo.GetComponent<RectTransform>();
            tbRt.anchorMin = new Vector2(0.112f, 0.31f);
            tbRt.anchorMax = new Vector2(0.888f, 0.69f);
            tbRt.offsetMin = Vector2.zero;
            tbRt.offsetMax = Vector2.zero;
            var tbImg = timerBackGo.GetComponent<Image>();
            tbImg.color = new Color(0.12f, 0.08f, 0.06f, 0.90f);

            var timerFillGo = new GameObject("TimerFill", typeof(RectTransform), typeof(Image));
            timerFillGo.transform.SetParent(timerRoot.transform, false);
            var tfRt = timerFillGo.GetComponent<RectTransform>();
            tfRt.anchorMin = new Vector2(0.116f, 0.32f);
            tfRt.anchorMax = new Vector2(0.884f, 0.68f);
            tfRt.offsetMin = Vector2.zero;
            tfRt.offsetMax = Vector2.zero;
            var timerFillImg = timerFillGo.GetComponent<Image>();
            timerFillImg.sprite = hudBarFill;
            timerFillImg.type = Image.Type.Filled;
            timerFillImg.fillMethod = Image.FillMethod.Horizontal;
            timerFillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
            timerFillImg.fillAmount = 1f;

            var timerFrameGo = new GameObject("TimerFrame", typeof(RectTransform), typeof(Image));
            timerFrameGo.transform.SetParent(timerRoot.transform, false);
            var tfrRt = timerFrameGo.GetComponent<RectTransform>();
            tfrRt.anchorMin = Vector2.zero;
            tfrRt.anchorMax = Vector2.one;
            tfrRt.offsetMin = Vector2.zero;
            tfrRt.offsetMax = Vector2.zero;
            var tfrImg = timerFrameGo.GetComponent<Image>();
            tfrImg.sprite = hudBarFrame;
            tfrImg.preserveAspect = false;
            tfrImg.raycastTarget = false;

            Text timerText = CreateText("TimerText", timerRoot.transform, defaultFont, "02:00", 28,
                new Color(1f, 0.98f, 0.88f), TextAnchor.MiddleCenter,
                new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f), FontStyle.Bold);
            AddOutline(timerText, new Color(0.18f, 0.08f, 0.02f, 0.95f), new Vector2(2f, -2f));

            // Flips badge (right-mid)
            var flipsBadge = CreateImageObj("FlipsBadge", hudBar.transform, hudBadgeLotus,
                new Vector2(445f, 0f), new Vector2(285f, 84f));
            Text flipsText = CreateText("FlipsText", flipsBadge.transform, defaultFont, "Lượt: 48", 28,
                new Color(1f, 0.93f, 0.72f), TextAnchor.MiddleCenter,
                new Vector2(0.28f, 0.22f), new Vector2(0.92f, 0.78f), FontStyle.Bold);

            // Round Icon Buttons (far right: Sound, Pause, Restart, Home)
            Image hudSoundImg;
            GameObject hudSoundSlash;
            Button btnSoundHud = CreateSoundToggleButton("BtnSoundHud", hudBar.transform, iconSound,
                new Vector2(648f, 0f), 66f, false, out hudSoundImg, out hudSoundSlash);
            Button btnPause = CreateIconButton("BtnPause", hudBar.transform, iconPause, new Vector2(723f, 0f), 66f);
            Button btnRestart = CreateIconButton("BtnRestart", hudBar.transform, iconRestart, new Vector2(798f, 0f), 66f);
            Button btnHome = CreateIconButton("BtnHome", hudBar.transform, iconHome, new Vector2(873f, 0f), 66f);

            UnityEventTools.AddPersistentListener(btnSoundHud.onClick, am.ToggleMute);
            UnityEventTools.AddPersistentListener(btnPause.onClick, gm.PauseGame);
            UnityEventTools.AddPersistentListener(btnRestart.onClick, gm.RestartLevel);
            UnityEventTools.AddPersistentListener(btnHome.onClick, gm.ShowMainMenu);

            // Board Frame (between Top HUD and bottom Tray: spans y = 248..964)
            var boardObj = CreateImageObj("BoardFrame", gameplayPanel.transform, boardFrame,
                new Vector2(0f, 66f), new Vector2(1560f, 716f));
            var boardRt = boardObj.GetComponent<RectTransform>();
            boardRt.anchorMin = new Vector2(0.5f, 0.5f);
            boardRt.anchorMax = new Vector2(0.5f, 0.5f);
            boardRt.anchoredPosition = new Vector2(0f, 66f);
            boardObj.GetComponent<Image>().raycastTarget = false;

            // Exact inner teal area measured from board_frame.png
            GameObject boardInnerGo = new GameObject("BoardInner", typeof(RectTransform));
            boardInnerGo.transform.SetParent(boardObj.transform, false);
            var boardInnerRt = boardInnerGo.GetComponent<RectTransform>();
            boardInnerRt.anchorMin = new Vector2(0.0625f, 0.1120f);
            boardInnerRt.anchorMax = new Vector2(0.9370f, 0.8898f);
            boardInnerRt.offsetMin = Vector2.zero;
            boardInnerRt.offsetMax = Vector2.zero;

            // Subtle Vietnamese control hint pill between Board and Tray (spans y = 208..240)
            GameObject hintGo = new GameObject("HintStrip", typeof(RectTransform), typeof(Image));
            hintGo.transform.SetParent(gameplayPanel.transform, false);
            var hintRt = hintGo.GetComponent<RectTransform>();
            hintRt.anchorMin = new Vector2(0.5f, 0f);
            hintRt.anchorMax = new Vector2(0.5f, 0f);
            hintRt.pivot = new Vector2(0.5f, 0.5f);
            hintRt.anchoredPosition = new Vector2(0f, 224f);
            hintRt.sizeDelta = new Vector2(880f, 32f);
            var hintBg = hintGo.GetComponent<Image>();
            hintBg.color = new Color(0.07f, 0.04f, 0.03f, 0.72f);
            hintBg.raycastTarget = false;
            CreateText("HintText", hintGo.transform, defaultFont,
                "Nhấn để lật xem trước  •  Giữ 0.5 giây để lấy ngay (không cần lật)  •  Đủ 3 tự xóa",
                19, new Color(1f, 0.92f, 0.72f), TextAnchor.MiddleCenter,
                Vector2.zero, Vector2.one, FontStyle.Normal);

            // 7-Slot Tray (exact aspect 2020:486 -> 820 x 197, spans y = 6..203)
            GameObject trayRoot = new GameObject("TrayRoot", typeof(RectTransform), typeof(TrayManager));
            trayRoot.transform.SetParent(gameplayPanel.transform, false);
            var trayRt = trayRoot.GetComponent<RectTransform>();
            trayRt.anchorMin = new Vector2(0.5f, 0f);
            trayRt.anchorMax = new Vector2(0.5f, 0f);
            trayRt.pivot = new Vector2(0.5f, 0f);
            trayRt.anchoredPosition = new Vector2(0f, 6f);
            trayRt.sizeDelta = new Vector2(820f, 197f);

            // Warning glow behind tray (pulses red at 6/7 slots)
            GameObject trayWarnGo = new GameObject("TrayWarningGlow", typeof(RectTransform), typeof(Image));
            trayWarnGo.transform.SetParent(trayRoot.transform, false);
            var twRt = trayWarnGo.GetComponent<RectTransform>();
            twRt.anchorMin = Vector2.zero;
            twRt.anchorMax = Vector2.one;
            twRt.offsetMin = new Vector2(-14f, -10f);
            twRt.offsetMax = new Vector2(14f, 10f);
            var trayWarnImg = trayWarnGo.GetComponent<Image>();
            trayWarnImg.color = new Color(1f, 0.2f, 0.12f, 0f);
            trayWarnImg.raycastTarget = false;

            var trayImgGo = new GameObject("TrayImage", typeof(RectTransform), typeof(Image));
            trayImgGo.transform.SetParent(trayRoot.transform, false);
            var tiRt = trayImgGo.GetComponent<RectTransform>();
            tiRt.anchorMin = Vector2.zero;
            tiRt.anchorMax = Vector2.one;
            tiRt.offsetMin = Vector2.zero;
            tiRt.offsetMax = Vector2.zero;
            var trayImg = trayImgGo.GetComponent<Image>();
            trayImg.sprite = traySprite;
            trayImg.preserveAspect = false;
            trayImg.raycastTarget = false;

            GameObject trayItemsGo = new GameObject("TrayItems", typeof(RectTransform));
            trayItemsGo.transform.SetParent(trayRoot.transform, false);
            var trayItemsRt = trayItemsGo.GetComponent<RectTransform>();
            trayItemsRt.anchorMin = Vector2.zero;
            trayItemsRt.anchorMax = Vector2.one;
            trayItemsRt.offsetMin = Vector2.zero;
            trayItemsRt.offsetMax = Vector2.zero;

            var trayMgr = trayRoot.GetComponent<TrayManager>();
            trayMgr.Configure(trayRt, trayItemsRt, trayWarnImg);

            // ==================== PAUSE PANEL ====================
            GameObject pausePanel = CreateStretchPanel("PausePanel", canvasGo.transform, new Color(0, 0, 0, 0.58f));
            RectTransform pauseBox = CreatePopupBox("PausePopup", pausePanel.transform, popupSprite, new Vector2(780, 580));
            CreateRibbonTitle(pauseBox, defaultFont, "TẠM DỪNG", 40);

            Button pResume = CreateOrnateButton("BtnResume", pauseBox, btnRedGlow, defaultFont, "TIẾP TỤC", 29,
                Color.white, new Vector2(0, 56), new Vector2(300, 82));
            Button pSound = CreateOrnateButton("BtnSoundPause", pauseBox, btnTeal, defaultFont, "ÂM THANH: BẬT", 24,
                new Color(1f, 0.96f, 0.85f), new Vector2(0, -24), new Vector2(280, 72));
            Button pRestart = CreateOrnateButton("BtnRestartPause", pauseBox, btnTeal, defaultFont, "CHƠI LẠI", 25,
                new Color(1f, 0.96f, 0.85f), new Vector2(0, -100), new Vector2(280, 72));
            Button pMenu = CreateOrnateButton("BtnMenuPause", pauseBox, btnBamboo, defaultFont, "MÀN HÌNH CHÍNH", 23,
                new Color(0.26f, 0.14f, 0.05f), new Vector2(0, -174), new Vector2(280, 68));

            UnityEventTools.AddPersistentListener(pResume.onClick, gm.ResumeGame);
            UnityEventTools.AddPersistentListener(pSound.onClick, am.ToggleMute);
            UnityEventTools.AddPersistentListener(pRestart.onClick, gm.RestartLevel);
            UnityEventTools.AddPersistentListener(pMenu.onClick, gm.ShowMainMenu);

            am.soundIconImages = new Image[] { menuSoundImg, hudSoundImg };
            am.soundMuteSlashes = new GameObject[] { menuSoundSlash, hudSoundSlash };
            am.pauseSoundLabel = pSound.GetComponentInChildren<Text>();
            EditorUtility.SetDirty(am);

            // ==================== WIN PANEL ====================
            GameObject winPanel = CreateStretchPanel("WinPanel", canvasGo.transform, new Color(0, 0, 0, 0.62f));
            RectTransform winBox = CreatePopupBox("WinPopup", winPanel.transform, popupSprite, new Vector2(840, 625));
            CreateRibbonTitle(winBox, defaultFont, "CHIẾN THẮNG!", 42);

            Text winSummary = CreateText("WinSummary", winBox, defaultFont,
                "Hoàn thành Màn 1!\nThời gian còn lại: 01:12\nLượt lật còn lại: 18",
                27, new Color(0.28f, 0.14f, 0.06f), TextAnchor.MiddleCenter,
                new Vector2(0.10f, 0.44f), new Vector2(0.90f, 0.70f), FontStyle.Bold, 1.32f);

            Button wNext = CreateOrnateButton("BtnNextLevel", winBox, btnRedGlow, defaultFont, "MÀN TIẾP THEO", 29,
                Color.white, new Vector2(0, -60), new Vector2(315, 90));
            Button wReplay = CreateOrnateButton("BtnReplayWin", winBox, btnTeal, defaultFont, "CHƠI LẠI", 26,
                new Color(1f, 0.96f, 0.85f), new Vector2(-150, -162), new Vector2(248, 78));
            Button wMenu = CreateOrnateButton("BtnMenuWin", winBox, btnBamboo, defaultFont, "MÀN HÌNH CHÍNH", 23,
                new Color(0.26f, 0.14f, 0.05f), new Vector2(150, -162), new Vector2(248, 78));

            UnityEventTools.AddPersistentListener(wNext.onClick, gm.NextLevel);
            UnityEventTools.AddPersistentListener(wReplay.onClick, gm.RestartLevel);
            UnityEventTools.AddPersistentListener(wMenu.onClick, gm.ShowMainMenu);

            // ==================== LOSE PANEL ====================
            GameObject losePanel = CreateStretchPanel("LosePanel", canvasGo.transform, new Color(0, 0, 0, 0.62f));
            RectTransform loseBox = CreatePopupBox("LosePopup", losePanel.transform, popupSprite, new Vector2(800, 595));
            CreateRibbonTitle(loseBox, defaultFont, "THUA CUỘC", 42);

            Text loseReason = CreateText("LoseReason", loseBox, defaultFont,
                "Khay đã đầy (7/7)!",
                32, new Color(0.62f, 0.12f, 0.08f), TextAnchor.MiddleCenter,
                new Vector2(0.10f, 0.46f), new Vector2(0.90f, 0.70f), FontStyle.Bold, 1.25f);

            Button lReplay = CreateOrnateButton("BtnReplayLose", loseBox, btnRedGlow, defaultFont, "CHƠI LẠI", 30,
                Color.white, new Vector2(0, -60), new Vector2(300, 90));
            Button lMenu = CreateOrnateButton("BtnMenuLose", loseBox, btnBamboo, defaultFont, "MÀN HÌNH CHÍNH", 24,
                new Color(0.26f, 0.14f, 0.05f), new Vector2(0, -158), new Vector2(280, 78));

            UnityEventTools.AddPersistentListener(lReplay.onClick, gm.RestartLevel);
            UnityEventTools.AddPersistentListener(lMenu.onClick, gm.ShowMainMenu);

            // Wire GameManager references
            gm.mainMenuPanel = mainMenuPanel;
            gm.levelSelectPanel = levelSelectPanel;
            gm.gameplayPanel = gameplayPanel;
            gm.pausePanel = pausePanel;
            gm.winPanel = winPanel;
            gm.losePanel = losePanel;
            gm.boardInnerRect = boardInnerRt;
            gm.trayManager = trayMgr;
            gm.levelLabelText = levelText;
            gm.timerText = timerText;
            gm.timerFillBar = timerFillImg;
            gm.flipsText = flipsText;
            gm.winSummaryText = winSummary;
            gm.loseReasonText = loseReason;
            gm.nextLevelButton = wNext;

            // Initial panel visibility
            mainMenuPanel.SetActive(true);
            levelSelectPanel.SetActive(false);
            gameplayPanel.SetActive(false);
            pausePanel.SetActive(false);
            winPanel.SetActive(false);
            losePanel.SetActive(false);

            EditorUtility.SetDirty(gm);
            EditorUtility.SetDirty(trayMgr);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            AssetDatabase.SaveAssets();
            Debug.Log("[GameSceneBuilder] Scene built and saved successfully at " + ScenePath);
        }

        public static void BuildWindows()
        {
            BuildScene();
            string outDir = "C:/unity/LatTheGhep3/Build";
            Directory.CreateDirectory(outDir);
            string exePath = Path.Combine(outDir, "LatTheGhep3.exe");
            var options = new BuildPlayerOptions
            {
                scenes = new string[] { ScenePath },
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log("[GameSceneBuilder] Build result: " + report.summary.result + " | Errors: " + report.summary.totalErrors + " | Path: " + exePath);
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }

        private static void ConfigureProjectSettings()
        {
            PlayerSettings.companyName = "LatTheGhep3";
            PlayerSettings.productName = "Lat The Ghep Ba";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
        }

        private static void ConfigureAllSprites()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new string[] { "Assets/Sprites" });
            int count = 0;
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp == null) continue;
                bool changed = false;
                if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; changed = true; }
                if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; changed = true; }
                if (imp.mipmapEnabled) { imp.mipmapEnabled = false; changed = true; }
                if (!imp.alphaIsTransparency) { imp.alphaIsTransparency = true; changed = true; }
                if (imp.maxTextureSize < 2048) { imp.maxTextureSize = 2048; changed = true; }
                if (imp.filterMode != FilterMode.Bilinear) { imp.filterMode = FilterMode.Bilinear; changed = true; }
                if (changed)
                {
                    imp.SaveAndReimport();
                    count++;
                }
            }
            Debug.Log("[GameSceneBuilder] Configured sprites: " + guids.Length + " (reimported: " + count + ")");
        }

        private static void ConfigureAllAudio()
        {
            string[] guids = AssetDatabase.FindAssets("t:AudioClip", new string[] { "Assets/Audio" });
            int count = 0;
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                AudioImporter imp = AssetImporter.GetAtPath(path) as AudioImporter;
                if (imp == null) continue;
                bool isBgm = path.Contains("bgm_");
                var settings = imp.defaultSampleSettings;
                settings.loadType = isBgm ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = isBgm ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM;
                if (isBgm) settings.quality = 0.72f;
                imp.defaultSampleSettings = settings;
                imp.forceToMono = false;
                imp.SaveAndReimport();
                count++;
            }
            Debug.Log("[GameSceneBuilder] Configured audio clips: " + count);
        }

        private static AudioClip LoadClip(string path)
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null)
                Debug.LogWarning("[GameSceneBuilder] Missing audio clip at: " + path);
            return clip;
        }

        private static Button CreateSoundToggleButton(string name, Transform parent, Sprite sprite,
            Vector2 pos, float size, bool anchorTopRight, out Image iconImg, out GameObject slashObj)
        {
            Button btn = CreateIconButton(name, parent, sprite, pos, size);
            var rt = btn.GetComponent<RectTransform>();
            if (anchorTopRight)
            {
                rt.anchorMin = new Vector2(1f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = pos;
            }
            iconImg = btn.GetComponent<Image>();

            // Crisp diagonal red mute slash (shown only when muted)
            slashObj = new GameObject("MuteSlash", typeof(RectTransform), typeof(Image));
            slashObj.transform.SetParent(btn.transform, false);
            var srt = slashObj.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.5f, 0.5f);
            srt.anchorMax = new Vector2(0.5f, 0.5f);
            srt.sizeDelta = new Vector2(size * 0.76f, 7f);
            srt.localRotation = Quaternion.Euler(0f, 0f, -45f);
            var simg = slashObj.GetComponent<Image>();
            simg.color = new Color(1f, 0.22f, 0.16f, 0.96f);
            simg.raycastTarget = false;
            var ol = slashObj.AddComponent<Outline>();
            ol.effectColor = new Color(0.25f, 0.04f, 0.02f, 0.95f);
            ol.effectDistance = new Vector2(1.5f, -1.5f);
            slashObj.SetActive(false);

            return btn;
        }

        private static Sprite LoadSprite(string path)
        {
            Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp == null)
                Debug.LogWarning("[GameSceneBuilder] Missing sprite at: " + path);
            return sp;
        }

        private static Image CreateFullImage(string name, Transform parent, Sprite sprite, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private static GameObject CreateStretchPanel(string name, Transform parent, Color overlayColor)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.color = overlayColor;
            img.raycastTarget = overlayColor.a > 0.01f;
            return go;
        }

        private static RectTransform CreatePopupBox(string name, Transform parent, Sprite popupSprite, Vector2 size)
        {
            var img = CreateImageObj(name, parent, popupSprite, Vector2.zero, size);
            img.GetComponent<Image>().preserveAspect = true;
            return img.GetComponent<RectTransform>();
        }

        private static RectTransform CreateInfoBox(string name, Transform parent, Vector2 pos, Vector2 size, Color bgColor)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.color = bgColor;
            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.84f, 0.65f, 0.28f, 0.95f);
            outline.effectDistance = new Vector2(3, -3);
            return rt;
        }

        private static GameObject CreateImageObj(string name, Transform parent, Sprite sprite, Vector2 pos, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = false;
            return go;
        }

        private static Text CreateRibbonTitle(RectTransform popup, Font font, string text, int fontSize)
        {
            var t = CreateText("RibbonTitle", popup, font, text, fontSize,
                new Color(1f, 0.93f, 0.65f), TextAnchor.MiddleCenter,
                new Vector2(0.24f, 0.80f), new Vector2(0.76f, 0.95f), FontStyle.Bold);
            AddOutline(t, new Color(0.32f, 0.06f, 0.02f, 0.95f), new Vector2(2f, -2f));
            return t;
        }

        private static Text CreateText(string name, Transform parent, Font font, string content, int fontSize,
            Color color, TextAnchor align, Vector2 anchorMin, Vector2 anchorMax, FontStyle style, float lineSpacing = 1.0f)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var txt = go.GetComponent<Text>();
            txt.font = font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = align;
            txt.fontStyle = style;
            txt.lineSpacing = lineSpacing;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.raycastTarget = false;
            return txt;
        }

        private static Button CreateOrnateButton(string name, Transform parent, Sprite sprite, Font font,
            string label, int fontSize, Color textColor, Vector2 pos, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.highlightedColor = new Color(1.08f, 1.05f, 0.98f, 1f);
            colors.pressedColor = new Color(0.84f, 0.80f, 0.76f, 1f);
            btn.colors = colors;

            var txt = CreateText("Label", go.transform, font, label, fontSize, textColor,
                TextAnchor.MiddleCenter, new Vector2(0.08f, 0.14f), new Vector2(0.92f, 0.86f), FontStyle.Bold);
            if (textColor.r > 0.7f && textColor.g > 0.7f)
                AddOutline(txt, new Color(0.22f, 0.06f, 0.02f, 0.85f), new Vector2(1.5f, -1.5f));
            return btn;
        }

        private static Button CreateIconButton(string name, Transform parent, Sprite sprite, Vector2 pos, float size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(size, size);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.highlightedColor = new Color(1.12f, 1.08f, 0.98f, 1f);
            colors.pressedColor = new Color(0.80f, 0.76f, 0.72f, 1f);
            btn.colors = colors;
            return btn;
        }

        private static void AddOutline(Text t, Color color, Vector2 dist)
        {
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = color;
            o.effectDistance = dist;
        }
    }
}

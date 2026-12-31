using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LatTheGhep3
{
    public class GameManager : MonoBehaviour
    {
        public enum GameState
        {
            MainMenu,
            LevelSelect,
            Playing,
            Paused,
            Won,
            Lost
        }

        [Header("Sprites")]
        public Sprite cardBackSprite;
        public Sprite[] tileFaceSprites;

        [Header("Panels")]
        public GameObject mainMenuPanel;
        public GameObject levelSelectPanel;
        public GameObject gameplayPanel;
        public GameObject pausePanel;
        public GameObject winPanel;
        public GameObject losePanel;

        [Header("Gameplay References")]
        public RectTransform boardInnerRect;
        public TrayManager trayManager;
        public Text levelLabelText;
        public Text timerText;
        public Image timerFillBar;
        public Text flipsText;
        public Text winSummaryText;
        public Text loseReasonText;
        public Button nextLevelButton;

        [Header("State")]
        private LevelConfig[] _levels;
        private int _currentLevelIndex = 0;
        private GameState _state = GameState.MainMenu;

        private readonly List<TileCard> _boardCards = new List<TileCard>();
        private TileCard _currentFaceUpCard;
        private float _timeRemaining;
        private float _timeLimit;
        private int _flipsRemaining;
        private int _remainingBoardTiles;
        private int _lastTickSecond = -1;
        private Font _vietnameseFont;

        public bool CanInteract => _state == GameState.Playing && trayManager != null && !trayManager.IsFull;

        private void Awake()
        {
            _levels = LevelConfig.CreateDefaultLevels();
            ApplyVietnameseFontToAllText();
            HookButtonClickSounds();
            ShowMainMenu();
        }

        private void HookButtonClickSounds()
        {
            var allButtons = FindObjectsByType<Button>(FindObjectsInactive.Include);
            foreach (var btn in allButtons)
            {
                if (btn.name.Contains("Sound")) continue; // Sound toggle handles its own feedback
                btn.onClick.AddListener(() =>
                {
                    if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
                });
            }
        }

        private void ApplyVietnameseFontToAllText()
        {
            _vietnameseFont = Font.CreateDynamicFontFromOSFont(
                new string[] { "Segoe UI Semibold", "Segoe UI", "Tahoma", "Arial" }, 32);

            if (_vietnameseFont == null) return;

            var allTexts = FindObjectsByType<Text>(FindObjectsInactive.Include);
            foreach (var txt in allTexts)
            {
                txt.font = _vietnameseFont;
            }
        }

        private void Update()
        {
            if (_state == GameState.Playing)
            {
                _timeRemaining -= Time.deltaTime;
                if (_timeRemaining <= 0f)
                {
                    _timeRemaining = 0f;
                    UpdateHud();
                    TriggerLose("Đã hết thời gian!");
                    return;
                }

                int secLeft = Mathf.CeilToInt(_timeRemaining);
                if (secLeft <= 10 && secLeft != _lastTickSecond)
                {
                    _lastTickSecond = secLeft;
                    if (AudioManager.Instance != null) AudioManager.Instance.PlayTimeTick();
                }

                UpdateHud();

                if (Input.GetKeyDown(KeyCode.Escape))
                    PauseGame();
                else if (Input.GetKeyDown(KeyCode.R))
                    RestartLevel();
            }
            else if (_state == GameState.Paused)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                    ResumeGame();
            }
        }

        public void ShowMainMenu()
        {
            _state = GameState.MainMenu;
            ClearBoardAndTray();
            if (AudioManager.Instance != null) AudioManager.Instance.SetBgmDuck(1f);
            SetPanels(mainMenu: true);
        }

        public void ShowLevelSelect()
        {
            _state = GameState.LevelSelect;
            SetPanels(levelSelect: true);
        }

        public void StartFirstLevel()
        {
            StartLevel(0);
        }

        public void StartLevel(int levelIndex)
        {
            if (_levels == null || _levels.Length == 0)
                _levels = LevelConfig.CreateDefaultLevels();

            _currentLevelIndex = Mathf.Clamp(levelIndex, 0, _levels.Length - 1);
            var cfg = _levels[_currentLevelIndex];

            ClearBoardAndTray();
            _timeLimit = cfg.timeLimitSeconds;
            _timeRemaining = cfg.timeLimitSeconds;
            _lastTickSecond = -1;
            _flipsRemaining = cfg.flipLimit;
            _remainingBoardTiles = cfg.TotalTiles;
            _currentFaceUpCard = null;

            _state = GameState.Playing;
            if (AudioManager.Instance != null) AudioManager.Instance.SetBgmDuck(1f);
            SetPanels(gameplay: true);

            BuildBoard(cfg);
            UpdateHud();
        }

        public void RestartLevel()
        {
            StartLevel(_currentLevelIndex);
        }

        public void NextLevel()
        {
            if (_currentLevelIndex + 1 < _levels.Length)
                StartLevel(_currentLevelIndex + 1);
            else
                StartLevel(0);
        }

        public void PauseGame()
        {
            if (_state != GameState.Playing) return;
            _state = GameState.Paused;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopHoldCharge();
                AudioManager.Instance.SetBgmDuck(0.28f);
            }
            if (pausePanel != null) pausePanel.SetActive(true);
        }

        public void ResumeGame()
        {
            if (_state != GameState.Paused) return;
            _state = GameState.Playing;
            if (AudioManager.Instance != null) AudioManager.Instance.SetBgmDuck(1f);
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void TryFlipCard(TileCard card)
        {
            if (!CanInteract || card == null || card.IsTaken || card.IsFaceUp) return;
            if (trayManager.IsFull) return;

            if (_flipsRemaining <= 0)
            {
                // Out of flips: cannot peek anymore, but player can still hold 0.5s to take face-down cards blindly
                card.PlayOutOfFlipsShake();
                return;
            }

            // Auto-flip previous face-up card back down when clicking a different card
            if (_currentFaceUpCard != null && _currentFaceUpCard != card)
            {
                _currentFaceUpCard.FlipDown();
                if (AudioManager.Instance != null) AudioManager.Instance.PlayFlipDown();
            }

            _flipsRemaining--;
            card.FlipUp();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayFlipUp();
            _currentFaceUpCard = card;
            UpdateHud();
        }

        public void TryTakeCard(TileCard card)
        {
            if (!CanInteract || card == null || card.IsTaken) return;
            if (trayManager.Count >= TrayManager.MaxSlots)
            {
                TriggerLose("Khay đã đầy (7/7)!");
                return;
            }

            Vector3 startWorldPos = card.RectTransform.position;
            Vector2 startSize = card.RectTransform.sizeDelta;
            int typeId = card.TileTypeId;
            Sprite face = card.FrontSprite;

            // If another card was left face-up, flip it back down when taking this card
            if (_currentFaceUpCard == card)
            {
                _currentFaceUpCard = null;
            }
            else if (_currentFaceUpCard != null)
            {
                _currentFaceUpCard.FlipDown();
                if (AudioManager.Instance != null) AudioManager.Instance.PlayFlipDown();
                _currentFaceUpCard = null;
            }

            card.MarkTaken();
            _remainingBoardTiles--;

            trayManager.AddTile(typeId, face, startWorldPos, startSize, OnTrayResolved);
        }

        private void OnTrayResolved(bool isTrayFull, bool matchedThree)
        {
            if (_state != GameState.Playing) return;

            if (isTrayFull)
            {
                TriggerLose("Khay đã đầy (7/7)!");
                return;
            }

            if (_remainingBoardTiles <= 0 && trayManager.Count == 0)
            {
                TriggerWin();
            }
        }

        private void TriggerWin()
        {
            _state = GameState.Won;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopHoldCharge();
                AudioManager.Instance.SetBgmDuck(0.20f);
                AudioManager.Instance.PlayWin();
            }
            if (winPanel != null) winPanel.SetActive(true);
            if (winSummaryText != null)
            {
                int secLeft = Mathf.CeilToInt(_timeRemaining);
                winSummaryText.text = string.Format(
                    "Hoàn thành {0}!\nThời gian còn lại: {1}\nLượt lật còn lại: {2}",
                    _levels[_currentLevelIndex].levelName,
                    FormatTime(secLeft),
                    _flipsRemaining);
            }
            if (nextLevelButton != null)
            {
                nextLevelButton.gameObject.SetActive(_currentLevelIndex + 1 < _levels.Length);
            }
        }

        private void TriggerLose(string reason)
        {
            _state = GameState.Lost;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopHoldCharge();
                AudioManager.Instance.SetBgmDuck(0.20f);
                AudioManager.Instance.PlayLose();
            }
            if (losePanel != null) losePanel.SetActive(true);
            if (loseReasonText != null)
            {
                loseReasonText.text = reason;
            }
        }

        private void UpdateHud()
        {
            if (levelLabelText != null)
                levelLabelText.text = _levels[_currentLevelIndex].levelName;

            if (timerText != null)
            {
                timerText.text = FormatTime(Mathf.CeilToInt(_timeRemaining));
                timerText.color = _timeRemaining <= 20f ? new Color(1f, 0.38f, 0.28f) : new Color(1f, 0.96f, 0.84f);
            }

            if (timerFillBar != null)
            {
                float ratio = _timeLimit > 0f ? Mathf.Clamp01(_timeRemaining / _timeLimit) : 0f;
                timerFillBar.fillAmount = ratio;
                timerFillBar.color = ratio <= 0.2f ? new Color(1f, 0.35f, 0.22f) : Color.white;
            }

            if (flipsText != null)
            {
                flipsText.text = string.Format("Lượt: {0}", _flipsRemaining);
                flipsText.color = _flipsRemaining <= 5 ? new Color(1f, 0.42f, 0.3f) : new Color(1f, 0.93f, 0.72f);
            }
        }

        private void BuildBoard(LevelConfig cfg)
        {
            Canvas.ForceUpdateCanvases();
            Vector2 innerSize = boardInnerRect.rect.size;
            if (innerSize.x <= 10f || innerSize.y <= 10f)
                innerSize = new Vector2(1420f, 590f);

            // Build deck of exact tileTypeCount * tilesPerType
            List<int> deck = new List<int>(cfg.TotalTiles);
            for (int t = 0; t < cfg.tileTypeCount; t++)
            {
                int spriteIdx = cfg.tileSpriteIndices[t % cfg.tileSpriteIndices.Length];
                for (int k = 0; k < cfg.tilesPerType; k++)
                    deck.Add(spriteIdx);
            }

            // Fisher-Yates shuffle
            for (int i = deck.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                int tmp = deck[i];
                deck[i] = deck[j];
                deck[j] = tmp;
            }

            int rows = cfg.rows;
            int cols = cfg.cols;
            float padX = cols >= 11 ? 16f : 24f;
            float padY = rows >= 5 ? 8f : 12f;
            float gapX = cols >= 11 ? 10f : (cols >= 8 ? 16f : 26f);
            float gapY = rows >= 6 ? 7f : (rows >= 5 ? 9f : 12f);

            float availW = innerSize.x - padX * 2f - gapX * (cols - 1);
            float availH = innerSize.y - padY * 2f - gapY * (rows - 1);

            float maxCardW = availW / cols;
            float maxCardH = availH / rows;

            // Keep crisp 2:3 card aspect ratio
            float cardAspect = 2f / 3f;
            float cardW, cardH;
            if (maxCardW / maxCardH > cardAspect)
            {
                cardH = maxCardH;
                cardW = cardH * cardAspect;
            }
            else
            {
                cardW = maxCardW;
                cardH = cardW / cardAspect;
            }

            float gridW = cols * cardW + (cols - 1) * gapX;
            float gridH = rows * cardH + (rows - 1) * gapY;
            float startX = -gridW * 0.5f + cardW * 0.5f;
            float startY = gridH * 0.5f - cardH * 0.5f;

            int idx = 0;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (idx >= deck.Count) break;
                    int typeId = deck[idx];
                    Sprite face = tileFaceSprites[typeId % tileFaceSprites.Length];

                    GameObject go = new GameObject($"Card_{r}_{c}", typeof(RectTransform));
                    go.transform.SetParent(boardInnerRect, false);
                    var rt = go.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0.5f, 0.5f);
                    rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.anchoredPosition = new Vector2(startX + c * (cardW + gapX), startY - r * (cardH + gapY));

                    var card = go.AddComponent<TileCard>();
                    card.Initialize(this, idx, typeId, face, cardBackSprite, new Vector2(cardW, cardH));
                    _boardCards.Add(card);
                    idx++;
                }
            }
        }

        private void ClearBoardAndTray()
        {
            for (int i = 0; i < _boardCards.Count; i++)
            {
                if (_boardCards[i] != null) Destroy(_boardCards[i].gameObject);
            }
            _boardCards.Clear();

            if (boardInnerRect != null)
            {
                for (int i = boardInnerRect.childCount - 1; i >= 0; i--)
                    Destroy(boardInnerRect.GetChild(i).gameObject);
            }

            _currentFaceUpCard = null;
            if (AudioManager.Instance != null) AudioManager.Instance.StopHoldCharge();
            if (trayManager != null) trayManager.ClearAll();
        }

        private void SetPanels(bool mainMenu = false, bool levelSelect = false, bool gameplay = false)
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(mainMenu);
            if (levelSelectPanel != null) levelSelectPanel.SetActive(levelSelect);
            if (gameplayPanel != null) gameplayPanel.SetActive(gameplay);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (winPanel != null) winPanel.SetActive(false);
            if (losePanel != null) losePanel.SetActive(false);
        }

        private static string FormatTime(int totalSeconds)
        {
            int m = totalSeconds / 60;
            int s = totalSeconds % 60;
            return string.Format("{0:00}:{1:00}", m, s);
        }
    }
}

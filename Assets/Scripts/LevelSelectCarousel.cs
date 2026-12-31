using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace LatTheGhep3
{
    public class LevelSelectCarousel : MonoBehaviour
    {
        [Header("References")]
        public GameManager gameManager;
        public RectTransform cardRect;
        public CanvasGroup cardCanvasGroup;
        public Text titleText;
        public Text pageText;
        public Text descText;
        public RectTransform tilePreviewContainer;
        public Button prevButton;
        public Button nextButton;
        public Button playButton;
        public Image[] indicatorDots;

        [Header("Dot Colors")]
        public Color activeDotColor = new Color(1f, 0.84f, 0.25f, 1f);
        public Color inactiveDotColor = new Color(0.45f, 0.36f, 0.26f, 0.65f);

        private LevelConfig[] _levels;
        private int _currentIndex = 0;
        private Coroutine _slideRoutine;
        private Vector2 _cardBasePos;
        private bool _initialized;

        private void Awake()
        {
            InitIfNeeded();
        }

        private void OnEnable()
        {
            InitIfNeeded();
            if (cardRect != null) cardRect.anchoredPosition = _cardBasePos;
            if (cardCanvasGroup != null) cardCanvasGroup.alpha = 1f;
            RefreshDisplay();
        }

        private void InitIfNeeded()
        {
            if (_initialized) return;
            _initialized = true;
            _levels = LevelConfig.CreateDefaultLevels();
            if (cardRect != null) _cardBasePos = cardRect.anchoredPosition;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
                OnPrev();
            else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
                OnNext();
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                PlayCurrentLevel();
        }

        public void OnPrev()
        {
            InitIfNeeded();
            if (_currentIndex <= 0) return;
            SelectLevel(_currentIndex - 1, -1);
        }

        public void OnNext()
        {
            InitIfNeeded();
            if (_currentIndex >= _levels.Length - 1) return;
            SelectLevel(_currentIndex + 1, 1);
        }

        public void GoToLevel(int index)
        {
            InitIfNeeded();
            int clamped = Mathf.Clamp(index, 0, _levels.Length - 1);
            if (clamped == _currentIndex) return;
            int dir = clamped > _currentIndex ? 1 : -1;
            SelectLevel(clamped, dir);
        }

        public void PlayCurrentLevel()
        {
            if (gameManager != null)
                gameManager.StartLevel(_currentIndex);
        }

        private void SelectLevel(int newIndex, int slideDir)
        {
            _currentIndex = newIndex;
            if (_slideRoutine != null) StopCoroutine(_slideRoutine);
            _slideRoutine = StartCoroutine(SlideTransition(slideDir));
        }

        private IEnumerator SlideTransition(int dir)
        {
            float halfDur = 0.09f;
            float offset = 46f;

            // Slide & fade out
            float t = 0f;
            while (t < halfDur)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / halfDur);
                if (cardRect != null)
                    cardRect.anchoredPosition = _cardBasePos + new Vector2(-dir * offset * k, 0f);
                if (cardCanvasGroup != null)
                    cardCanvasGroup.alpha = 1f - k * 0.85f;
                yield return null;
            }

            RefreshDisplay();

            // Slide & fade in from opposite side
            t = 0f;
            while (t < halfDur)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / halfDur);
                float ease = 1f - Mathf.Pow(1f - k, 3f);
                if (cardRect != null)
                    cardRect.anchoredPosition = _cardBasePos + new Vector2(dir * offset * (1f - ease), 0f);
                if (cardCanvasGroup != null)
                    cardCanvasGroup.alpha = Mathf.Lerp(0.15f, 1f, ease);
                yield return null;
            }

            if (cardRect != null) cardRect.anchoredPosition = _cardBasePos;
            if (cardCanvasGroup != null) cardCanvasGroup.alpha = 1f;
            _slideRoutine = null;
        }

        private void RefreshDisplay()
        {
            if (_levels == null || _levels.Length == 0) return;
            _currentIndex = Mathf.Clamp(_currentIndex, 0, _levels.Length - 1);
            var cfg = _levels[_currentIndex];

            if (titleText != null)
                titleText.text = cfg.levelName.ToUpper();

            if (pageText != null)
                pageText.text = string.Format("{0} / {1}", _currentIndex + 1, _levels.Length);

            if (descText != null)
            {
                int mins = Mathf.FloorToInt(cfg.timeLimitSeconds / 60f);
                int secs = Mathf.FloorToInt(cfg.timeLimitSeconds % 60f);
                descText.text = string.Format(
                    "Bàn chơi: {0} hàng × {1} cột ({2} thẻ)\n" +
                    "Số loại thẻ: {3} loại × {4} mỗi loại\n" +
                    "Thời gian: {5:00}:{6:00}  •  Lượt lật: {7} lượt",
                    cfg.rows, cfg.cols, cfg.TotalTiles,
                    cfg.tileTypeCount, cfg.tilesPerType,
                    mins, secs, cfg.flipLimit);
            }

            // Update mini tile preview icons inside card
            if (tilePreviewContainer != null && gameManager != null && gameManager.tileFaceSprites != null)
            {
                for (int i = tilePreviewContainer.childCount - 1; i >= 0; i--)
                    Destroy(tilePreviewContainer.GetChild(i).gameObject);

                int count = cfg.tileSpriteIndices.Length;
                int maxPerRow = count <= 6 ? count : 6;
                int numRows = Mathf.CeilToInt(count / (float)maxPerRow);
                float iconH = numRows == 1 ? 58f : 42f;
                float iconW = iconH * (2f / 3f);
                float gapX = 8f;
                float gapY = 5f;
                float totalH = numRows * iconH + (numRows - 1) * gapY;

                for (int i = 0; i < count; i++)
                {
                    int r = i / maxPerRow;
                    int c = i % maxPerRow;
                    int itemsInRow = (r == numRows - 1) ? (count - r * maxPerRow) : maxPerRow;
                    float rowW = itemsInRow * iconW + (itemsInRow - 1) * gapX;
                    float x = -rowW * 0.5f + iconW * 0.5f + c * (iconW + gapX);
                    float y = totalH * 0.5f - iconH * 0.5f - r * (iconH + gapY);

                    int spIdx = cfg.tileSpriteIndices[i];
                    if (spIdx < 0 || spIdx >= gameManager.tileFaceSprites.Length) continue;

                    GameObject go = new GameObject($"Preview_{i}", typeof(RectTransform), typeof(Image));
                    go.transform.SetParent(tilePreviewContainer, false);
                    var rt = go.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0.5f, 0.5f);
                    rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.anchoredPosition = new Vector2(x, y);
                    rt.sizeDelta = new Vector2(iconW, iconH);
                    var img = go.GetComponent<Image>();
                    img.sprite = gameManager.tileFaceSprites[spIdx];
                    img.preserveAspect = true;
                    img.raycastTarget = false;
                }
            }

            // Update left/right arrow interactability
            if (prevButton != null)
            {
                bool canPrev = _currentIndex > 0;
                prevButton.interactable = canPrev;
                var img = prevButton.GetComponent<Image>();
                if (img != null) img.color = canPrev ? Color.white : new Color(0.75f, 0.72f, 0.70f, 0.42f);
            }
            if (nextButton != null)
            {
                bool canNext = _currentIndex < _levels.Length - 1;
                nextButton.interactable = canNext;
                var img = nextButton.GetComponent<Image>();
                if (img != null) img.color = canNext ? Color.white : new Color(0.75f, 0.72f, 0.70f, 0.42f);
            }

            // Update indicator dots (highlight active level)
            if (indicatorDots != null)
            {
                for (int i = 0; i < indicatorDots.Length; i++)
                {
                    if (indicatorDots[i] == null) continue;
                    bool active = i == _currentIndex;
                    indicatorDots[i].color = active ? activeDotColor : inactiveDotColor;
                    float sc = active ? 1.28f : 0.92f;
                    indicatorDots[i].rectTransform.localScale = new Vector3(sc, sc, 1f);
                }
            }
        }
    }
}

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LatTheGhep3
{
    public class TileCard : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public const float HoldToTakeDuration = 0.5f;
        private const float HoldFeedbackDelay = 0.08f;

        public int TileTypeId { get; private set; }
        public int GridIndex { get; private set; }
        public bool IsFaceUp { get; private set; }
        public bool IsTaken { get; private set; }
        public bool IsFlipping { get; private set; }

        public RectTransform RectTransform { get; private set; }
        public Sprite FrontSprite => _frontSprite;

        private Image _cardImage;
        private Image _borderGlow;
        private Image _holdRingBg;
        private Image _holdRingFill;
        private Sprite _frontSprite;
        private Sprite _backSprite;

        private GameManager _gameManager;
        private bool _isPointerDown;
        private bool _pointerInside;
        private bool _startedFaceDown;
        private bool _chargeStarted;
        private float _holdTimer;
        private bool _isHovered;
        private Coroutine _flipRoutine;
        private Coroutine _wiggleRoutine;
        private Vector3 _baseScale = Vector3.one;

        public void Initialize(GameManager manager, int gridIndex, int tileTypeId, Sprite frontSprite, Sprite backSprite, Vector2 cardSize)
        {
            _gameManager = manager;
            GridIndex = gridIndex;
            TileTypeId = tileTypeId;
            _frontSprite = frontSprite;
            _backSprite = backSprite;
            IsFaceUp = false;
            IsTaken = false;
            IsFlipping = false;

            RectTransform = GetComponent<RectTransform>();
            if (RectTransform == null) RectTransform = gameObject.AddComponent<RectTransform>();
            RectTransform.sizeDelta = cardSize;

            // Golden highlight border behind the card
            GameObject glowGo = new GameObject("GlowBorder", typeof(RectTransform), typeof(Image));
            glowGo.transform.SetParent(transform, false);
            var glowRt = glowGo.GetComponent<RectTransform>();
            glowRt.anchorMin = Vector2.zero;
            glowRt.anchorMax = Vector2.one;
            glowRt.offsetMin = new Vector2(-6f, -6f);
            glowRt.offsetMax = new Vector2(6f, 6f);
            _borderGlow = glowGo.GetComponent<Image>();
            _borderGlow.sprite = ProceduralSprites.RoundedRect;
            _borderGlow.type = Image.Type.Sliced;
            _borderGlow.color = new Color(1f, 0.84f, 0.28f, 0f);
            _borderGlow.raycastTarget = false;

            // Subtle drop shadow
            GameObject shadowGo = new GameObject("Shadow", typeof(RectTransform), typeof(Image));
            shadowGo.transform.SetParent(transform, false);
            var shadowRt = shadowGo.GetComponent<RectTransform>();
            shadowRt.anchorMin = Vector2.zero;
            shadowRt.anchorMax = Vector2.one;
            shadowRt.offsetMin = new Vector2(3f, -5f);
            shadowRt.offsetMax = new Vector2(5f, -3f);
            var shadowImg = shadowGo.GetComponent<Image>();
            shadowImg.sprite = ProceduralSprites.RoundedRect;
            shadowImg.type = Image.Type.Sliced;
            shadowImg.color = new Color(0f, 0f, 0f, 0.38f);
            shadowImg.raycastTarget = false;

            // Main card face image
            GameObject faceGo = new GameObject("CardFace", typeof(RectTransform), typeof(Image));
            faceGo.transform.SetParent(transform, false);
            var faceRt = faceGo.GetComponent<RectTransform>();
            faceRt.anchorMin = Vector2.zero;
            faceRt.anchorMax = Vector2.one;
            faceRt.offsetMin = Vector2.zero;
            faceRt.offsetMax = Vector2.zero;
            _cardImage = faceGo.GetComponent<Image>();
            _cardImage.sprite = _backSprite;
            _cardImage.preserveAspect = false;
            _cardImage.raycastTarget = true;

            // Hold progress ring overlay (shown only while holding 0.5s on a face-up card)
            float ringSize = Mathf.Min(cardSize.x, cardSize.y) * 0.68f;

            GameObject ringBgGo = new GameObject("HoldRingBg", typeof(RectTransform), typeof(Image));
            ringBgGo.transform.SetParent(transform, false);
            var ringBgRt = ringBgGo.GetComponent<RectTransform>();
            ringBgRt.anchorMin = new Vector2(0.5f, 0.5f);
            ringBgRt.anchorMax = new Vector2(0.5f, 0.5f);
            ringBgRt.sizeDelta = new Vector2(ringSize, ringSize);
            _holdRingBg = ringBgGo.GetComponent<Image>();
            _holdRingBg.sprite = ProceduralSprites.Ring;
            _holdRingBg.color = new Color(0f, 0f, 0f, 0.55f);
            _holdRingBg.raycastTarget = false;
            _holdRingBg.gameObject.SetActive(false);

            GameObject ringFillGo = new GameObject("HoldRingFill", typeof(RectTransform), typeof(Image));
            ringFillGo.transform.SetParent(ringBgGo.transform, false);
            var ringFillRt = ringFillGo.GetComponent<RectTransform>();
            ringFillRt.anchorMin = Vector2.zero;
            ringFillRt.anchorMax = Vector2.one;
            ringFillRt.offsetMin = Vector2.zero;
            ringFillRt.offsetMax = Vector2.zero;
            _holdRingFill = ringFillGo.GetComponent<Image>();
            _holdRingFill.sprite = ProceduralSprites.Ring;
            _holdRingFill.type = Image.Type.Filled;
            _holdRingFill.fillMethod = Image.FillMethod.Radial360;
            _holdRingFill.fillOrigin = (int)Image.Origin360.Top;
            _holdRingFill.fillClockwise = true;
            _holdRingFill.fillAmount = 0f;
            _holdRingFill.color = new Color(1f, 0.86f, 0.25f, 1f);
            _holdRingFill.raycastTarget = false;
        }

        private void Update()
        {
            if (IsTaken || _gameManager == null || !_gameManager.CanInteract)
            {
                CancelHold();
                return;
            }

            // Smooth hover/active scale
            float targetScale = 1f;
            if (_isPointerDown && _pointerInside && _holdTimer >= HoldFeedbackDelay)
            {
                targetScale = 1.08f;
            }
            else if (_isHovered || IsFaceUp)
            {
                targetScale = IsFaceUp ? 1.04f : 1.03f;
            }

            if (!IsFlipping)
            {
                float s = Mathf.Lerp(RectTransform.localScale.y, targetScale, Time.unscaledDeltaTime * 14f);
                RectTransform.localScale = new Vector3(s, s, 1f);
            }

            // Golden highlight glow on face-up card
            if (_borderGlow != null)
            {
                float targetAlpha = IsFaceUp ? 0.9f : (_isHovered ? 0.45f : 0f);
                var c = _borderGlow.color;
                c.a = Mathf.Lerp(c.a, targetAlpha, Time.unscaledDeltaTime * 12f);
                _borderGlow.color = c;
            }

            // Hold-to-take logic (works on BOTH face-down and face-up cards!)
            if (_isPointerDown && _pointerInside && !IsFlipping)
            {
                _holdTimer += Time.unscaledDeltaTime;

                if (_holdTimer >= HoldFeedbackDelay)
                {
                    if (!_chargeStarted)
                    {
                        _chargeStarted = true;
                        if (AudioManager.Instance != null) AudioManager.Instance.StartHoldCharge();
                    }

                    float p = Mathf.Clamp01((_holdTimer - HoldFeedbackDelay) / (HoldToTakeDuration - HoldFeedbackDelay));
                    if (AudioManager.Instance != null) AudioManager.Instance.UpdateHoldCharge(p);

                    if (_holdRingBg != null && !_holdRingBg.gameObject.activeSelf)
                        _holdRingBg.gameObject.SetActive(true);
                    if (_holdRingFill != null)
                        _holdRingFill.fillAmount = p;
                }

                if (_holdTimer >= HoldToTakeDuration)
                {
                    _isPointerDown = false;
                    _holdTimer = 0f;
                    _chargeStarted = false;
                    if (AudioManager.Instance != null) AudioManager.Instance.StopHoldCharge();
                    HideHoldRing();
                    _gameManager.TryTakeCard(this);
                }
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (IsTaken || IsFlipping || _gameManager == null || !_gameManager.CanInteract) return;

            _isPointerDown = true;
            _pointerInside = true;
            _holdTimer = 0f;
            _chargeStarted = false;
            _startedFaceDown = !IsFaceUp;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            bool wasDown = _isPointerDown;
            bool wasFaceDown = _startedFaceDown;
            float elapsed = _holdTimer;
            CancelHold();

            if (!wasDown || !_pointerInside || IsTaken || _gameManager == null || !_gameManager.CanInteract)
                return;

            // Released before 0.5s: short click on face-down card flips it up (costs 1 flip)
            if (elapsed < HoldToTakeDuration)
            {
                if (wasFaceDown)
                {
                    _gameManager.TryFlipCard(this);
                }
                else if (IsFaceUp)
                {
                    PlayReminderWiggle();
                }
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isHovered = true;
            _pointerInside = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;
            _pointerInside = false;
            CancelHold();
        }

        private void CancelHold()
        {
            if (_chargeStarted && AudioManager.Instance != null)
                AudioManager.Instance.StopHoldCharge();
            _isPointerDown = false;
            _chargeStarted = false;
            _holdTimer = 0f;
            HideHoldRing();
        }

        public void PlayOutOfFlipsShake()
        {
            PlayReminderWiggle();
        }

        private void HideHoldRing()
        {
            if (_holdRingBg != null) _holdRingBg.gameObject.SetActive(false);
            if (_holdRingFill != null) _holdRingFill.fillAmount = 0f;
        }

        public void FlipUp()
        {
            if (IsTaken || IsFaceUp) return;
            IsFaceUp = true;
            transform.SetAsLastSibling();
            StartFlipAnimation(_frontSprite);
        }

        public void FlipDown()
        {
            if (IsTaken || !IsFaceUp) return;
            IsFaceUp = false;
            CancelHold();
            StartFlipAnimation(_backSprite);
        }

        public void MarkTaken()
        {
            IsTaken = true;
            CancelHold();
            if (_flipRoutine != null) StopCoroutine(_flipRoutine);
            if (_wiggleRoutine != null) StopCoroutine(_wiggleRoutine);
            _cardImage.raycastTarget = false;
            gameObject.SetActive(false);
        }

        private void StartFlipAnimation(Sprite targetSprite)
        {
            if (_flipRoutine != null) StopCoroutine(_flipRoutine);
            _flipRoutine = StartCoroutine(FlipCoroutine(targetSprite));
        }

        private IEnumerator FlipCoroutine(Sprite targetSprite)
        {
            IsFlipping = true;
            float halfDur = 0.09f;
            float t = 0f;
            float startY = RectTransform.localScale.y;
            float startX = Mathf.Abs(RectTransform.localScale.x);

            while (t < halfDur)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / halfDur);
                RectTransform.localScale = new Vector3(Mathf.Lerp(startX, 0.02f, k), startY, 1f);
                yield return null;
            }

            _cardImage.sprite = targetSprite;

            t = 0f;
            float endScale = IsFaceUp ? 1.04f : 1f;
            while (t < halfDur)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / halfDur);
                RectTransform.localScale = new Vector3(Mathf.Lerp(0.02f, endScale, k), Mathf.Lerp(startY, endScale, k), 1f);
                yield return null;
            }

            RectTransform.localScale = new Vector3(endScale, endScale, 1f);
            IsFlipping = false;
            _flipRoutine = null;
        }

        private void PlayReminderWiggle()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayWiggle();
            if (_wiggleRoutine != null) StopCoroutine(_wiggleRoutine);
            _wiggleRoutine = StartCoroutine(WiggleCoroutine());
        }

        private IEnumerator WiggleCoroutine()
        {
            float dur = 0.22f;
            float t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = t / dur;
                float angle = Mathf.Sin(k * Mathf.PI * 3f) * 6f * (1f - k);
                RectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
                yield return null;
            }
            RectTransform.localRotation = Quaternion.identity;
            _wiggleRoutine = null;
        }
    }
}

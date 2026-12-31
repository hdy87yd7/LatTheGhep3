using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LatTheGhep3
{
    public class TrayManager : MonoBehaviour
    {
        public const int MaxSlots = 7;

        // Exact normalized slot center X values measured from tray_7slot.png (2020x486)
        private static readonly float[] SlotCenterXNorm = new float[]
        {
            0.1436f, 0.2621f, 0.3809f, 0.4998f, 0.6186f, 0.7371f, 0.8559f
        };
        private const float SlotCenterYNorm = 0.4959f;
        private const float SlotHeightFraction = 0.47f;
        private const float CardAspect = 2f / 3f;

        private class TrayItem
        {
            public int TileTypeId;
            public RectTransform Rect;
            public Image Image;
            public bool IsClearing;
            public bool IsFlying;
        }

        [SerializeField] private RectTransform _trayRect;
        [SerializeField] private RectTransform _itemsContainer;
        [SerializeField] private Image _trayWarningGlow;

        private readonly List<TrayItem> _items = new List<TrayItem>();
        private int _activeAnimations = 0;
        private bool _warnedSixSlots = false;

        public int Count => _items.Count;
        public bool IsFull => _items.Count >= MaxSlots;
        public bool IsBusy => _activeAnimations > 0;

        public void Configure(RectTransform trayRect, RectTransform itemsContainer, Image warningGlow)
        {
            _trayRect = trayRect;
            _itemsContainer = itemsContainer;
            _trayWarningGlow = warningGlow;
        }

        public void ClearAll()
        {
            StopAllCoroutines();
            _activeAnimations = 0;
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Rect != null) Destroy(_items[i].Rect.gameObject);
            }
            _items.Clear();
            _warnedSixSlots = false;

            if (_itemsContainer != null)
            {
                for (int i = _itemsContainer.childCount - 1; i >= 0; i--)
                    Destroy(_itemsContainer.GetChild(i).gameObject);
            }
            UpdateWarningGlow();
        }

        public void AddTile(int tileTypeId, Sprite sprite, Vector3 startWorldPos, Vector2 startSize, Action<bool, bool> onResolved)
        {
            // Auto-group: insert right next to the last matching tile of the same type
            int insertIndex = _items.Count;
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                if (!_items[i].IsClearing && _items[i].TileTypeId == tileTypeId)
                {
                    insertIndex = i + 1;
                    break;
                }
            }

            if (insertIndex > MaxSlots) insertIndex = MaxSlots;

            // Create tile UI object inside itemsContainer
            GameObject go = new GameObject($"TrayTile_{tileTypeId}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(_itemsContainer, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.position = startWorldPos;
            rt.sizeDelta = startSize;

            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;

            var item = new TrayItem
            {
                TileTypeId = tileTypeId,
                Rect = rt,
                Image = img,
                IsClearing = false,
                IsFlying = true
            };

            _items.Insert(insertIndex, item);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayTakeCard();
            UpdateWarningGlow();
            StartCoroutine(FlyAndResolveRoutine(item, tileTypeId, onResolved));
        }

        private void Update()
        {
            if (_trayRect == null) return;
            Vector2 slotSize = GetTrayTileSize();

            // Smoothly slide non-flying, non-clearing items to their packed slot positions
            for (int i = 0; i < _items.Count; i++)
            {
                var item = _items[i];
                if (item.IsFlying || item.IsClearing || item.Rect == null) continue;
                Vector2 targetLocal = GetSlotLocalPos(Mathf.Min(i, MaxSlots - 1));
                item.Rect.anchoredPosition = Vector2.Lerp(item.Rect.anchoredPosition, targetLocal, Time.unscaledDeltaTime * 16f);
                item.Rect.sizeDelta = Vector2.Lerp(item.Rect.sizeDelta, slotSize, Time.unscaledDeltaTime * 16f);
            }

            if (_trayWarningGlow != null && _items.Count == MaxSlots - 1)
            {
                float pulse = 0.25f + 0.30f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 5f));
                _trayWarningGlow.color = new Color(1f, 0.25f, 0.15f, pulse);
            }
        }

        private IEnumerator FlyAndResolveRoutine(TrayItem item, int tileTypeId, Action<bool, bool> onResolved)
        {
            _activeAnimations++;
            Vector2 startPos = item.Rect.anchoredPosition;
            Vector2 startSize = item.Rect.sizeDelta;
            Vector2 targetSize = GetTrayTileSize();

            float dur = 0.24f;
            float t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / dur);
                // Ease out cubic with subtle upward arc
                float ease = 1f - Mathf.Pow(1f - k, 3f);
                int curIdx = _items.IndexOf(item);
                if (curIdx < 0) { _activeAnimations--; yield break; }
                Vector2 targetPos = GetSlotLocalPos(Mathf.Min(curIdx, MaxSlots - 1));
                Vector2 pos = Vector2.Lerp(startPos, targetPos, ease);
                pos.y += Mathf.Sin(k * Mathf.PI) * 55f;
                item.Rect.anchoredPosition = pos;
                item.Rect.sizeDelta = Vector2.Lerp(startSize, targetSize, ease);
                yield return null;
            }

            item.IsFlying = false;
            int finalIdx = _items.IndexOf(item);
            if (finalIdx >= 0)
            {
                item.Rect.anchoredPosition = GetSlotLocalPos(Mathf.Min(finalIdx, MaxSlots - 1));
                item.Rect.sizeDelta = targetSize;
            }
            if (AudioManager.Instance != null) AudioManager.Instance.PlayTrayLand();

            // Check if there are 3 matching non-clearing, non-flying tiles of this type
            bool matched = false;
            List<TrayItem> matchGroup = new List<TrayItem>();
            for (int i = 0; i < _items.Count; i++)
            {
                if (!_items[i].IsClearing && !_items[i].IsFlying && _items[i].TileTypeId == tileTypeId)
                    matchGroup.Add(_items[i]);
            }

            if (matchGroup.Count >= 3)
            {
                matched = true;
                if (AudioManager.Instance != null) AudioManager.Instance.PlayMatch3();
                var toClear = matchGroup.GetRange(0, 3);
                for (int i = 0; i < toClear.Count; i++)
                    toClear[i].IsClearing = true;

                // Spawn golden burst glow on each cleared tile
                for (int i = 0; i < toClear.Count; i++)
                    SpawnBurst(toClear[i].Rect.anchoredPosition);

                // Pop & fade animation
                float popDur = 0.24f;
                float pt = 0f;
                while (pt < popDur)
                {
                    pt += Time.unscaledDeltaTime;
                    float k = Mathf.Clamp01(pt / popDur);
                    float sc = k < 0.35f ? Mathf.Lerp(1f, 1.25f, k / 0.35f) : Mathf.Lerp(1.25f, 0f, (k - 0.35f) / 0.65f);
                    float alpha = 1f - k;
                    for (int i = 0; i < toClear.Count; i++)
                    {
                        if (toClear[i].Rect == null) continue;
                        toClear[i].Rect.localScale = new Vector3(sc, sc, 1f);
                        var c = toClear[i].Image.color;
                        c.a = alpha;
                        toClear[i].Image.color = c;
                    }
                    yield return null;
                }

                // Remove cleared tiles; Update() automatically compacts remaining items from slot 1 (index 0)
                for (int i = 0; i < toClear.Count; i++)
                {
                    _items.Remove(toClear[i]);
                    if (toClear[i].Rect != null) Destroy(toClear[i].Rect.gameObject);
                }
            }

            UpdateWarningGlow();
            _activeAnimations--;

            // Only evaluate full/win state cleanly once active match animations complete
            if (_activeAnimations == 0)
            {
                onResolved?.Invoke(_items.Count >= MaxSlots, matched);
            }
            else if (matched)
            {
                onResolved?.Invoke(false, true);
            }
        }

        private void SpawnBurst(Vector2 anchoredPos)
        {
            StartCoroutine(BurstRoutine(anchoredPos));
        }

        private IEnumerator BurstRoutine(Vector2 anchoredPos)
        {
            GameObject go = new GameObject("MatchBurst", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(_itemsContainer, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(110f, 110f);
            var img = go.GetComponent<Image>();
            img.sprite = ProceduralSprites.SoftGlow;
            img.color = new Color(1f, 0.88f, 0.3f, 0.95f);
            img.raycastTarget = false;

            float dur = 0.32f;
            float t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / dur);
                float sc = Mathf.Lerp(0.6f, 2.0f, k);
                rt.localScale = new Vector3(sc, sc, 1f);
                img.color = new Color(1f, 0.88f, 0.3f, 1f - k);
                yield return null;
            }
            Destroy(go);
        }

        private void UpdateWarningGlow()
        {
            if (_trayWarningGlow == null) return;
            if (_items.Count < MaxSlots - 1)
            {
                _warnedSixSlots = false;
                _trayWarningGlow.color = new Color(1f, 0.25f, 0.15f, 0f);
            }
            else if (_items.Count == MaxSlots - 1)
            {
                if (!_warnedSixSlots && AudioManager.Instance != null)
                {
                    _warnedSixSlots = true;
                    AudioManager.Instance.PlayTrayWarning();
                }
            }
            else if (_items.Count >= MaxSlots)
            {
                _trayWarningGlow.color = new Color(1f, 0.15f, 0.1f, 0.65f);
            }
        }

        private Vector2 GetSlotLocalPos(int slotIndex)
        {
            Vector2 traySize = _trayRect.rect.size;
            float x = (SlotCenterXNorm[slotIndex] - 0.5f) * traySize.x;
            float y = (SlotCenterYNorm - 0.5f) * traySize.y;
            return new Vector2(x, y);
        }

        private Vector2 GetTrayTileSize()
        {
            Vector2 traySize = _trayRect.rect.size;
            float h = traySize.y * SlotHeightFraction;
            float w = h * CardAspect;
            return new Vector2(w, h);
        }
    }
}

using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BongoCatMod.UI
{
    public sealed class DualRangeSlider : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public static bool IsAnyDragging { get; private set; }

        private const float TextOversample = 1.5f;

        private RectTransform _trackRect;
        private Image _fillImage;
        private RectTransform _fillRect;
        private RectTransform _minThumbRect;
        private RectTransform _maxThumbRect;
        private Text _labelText;
        private Text _fixedBadge;
        private Text _minText;
        private Text _maxText;

        private float _absMin;
        private float _absMax;
        private float _minVal;
        private float _maxVal;
        private float _power = 1f;
        private bool _isInt;
        private Action<float, float> _onChanged;

        private CanvasGroup _canvasGroup;
        private bool _interactable = true;
        private int _activeThumb = -1; // 0 = min, 1 = max

        public void SetInteractable(bool interactable)
        {
            _interactable = interactable;
            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
                if (_canvasGroup == null)
                {
                    _canvasGroup = gameObject.AddComponent<CanvasGroup>();
                }
            }
            _canvasGroup.interactable = interactable;
            _canvasGroup.alpha = interactable ? 1f : 0.38f;
            if (!interactable && _activeThumb >= 0)
            {
                _activeThumb = -1;
                IsAnyDragging = false;
            }
        }

        public static DualRangeSlider Create(
            Transform parent,
            Rect rect,
            Font font,
            Sprite roundedSprite,
            Sprite circleSprite,
            Color fieldBg,
            Color fieldBorder,
            Color trackBg,
            Color textColor,
            Color fixedColor)
        {
            GameObject root = new GameObject("DualRangeSlider", typeof(RectTransform));
            root.transform.SetParent(parent, false);
            RectTransform rt = (RectTransform)root.transform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(rect.x, -rect.y);
            rt.sizeDelta = new Vector2(rect.width, rect.height);

            DualRangeSlider slider = root.AddComponent<DualRangeSlider>();
            slider.BuildVisuals(rt, font, roundedSprite, circleSprite, fieldBg, fieldBorder, trackBg, textColor, fixedColor);
            return slider;
        }

        private void BuildVisuals(
            RectTransform root,
            Font font,
            Sprite roundedSprite,
            Sprite circleSprite,
            Color fieldBg,
            Color fieldBorder,
            Color trackBg,
            Color textColor,
            Color fixedColor)
        {
            float w = root.sizeDelta.x;

            // Label (top-left, 1.5x oversampled)
            _labelText = CreateText(root, "Label", font, 11, FontStyle.Normal, textColor, TextAnchor.MiddleLeft);
            SetTextTopLeft(_labelText.rectTransform, 0f, 0f, w - 186f, 20f);

            // Fixed badge (right before Min pill)
            _fixedBadge = CreateText(root, "FixedBadge", font, 10, FontStyle.Bold, fixedColor, TextAnchor.MiddleRight);
            SetTextTopLeft(_fixedBadge.rectTransform, w - 186f, 0f, 48f, 20f);
            _fixedBadge.gameObject.SetActive(false);

            // Read-only Min pill (crisp 1.5x oversampled text, no caret/editing)
            _minText = CreateValuePill(root, "MinPill", font, roundedSprite, fieldBg, fieldBorder, textColor, w - 132f, 0f, 58f, 20f);

            // Dash
            Text dash = CreateText(root, "Dash", font, 11, FontStyle.Normal, textColor, TextAnchor.MiddleCenter);
            dash.text = "–";
            SetTextTopLeft(dash.rectTransform, w - 74f, 0f, 16f, 20f);

            // Read-only Max pill (crisp 1.5x oversampled text, no caret/editing)
            _maxText = CreateValuePill(root, "MaxPill", font, roundedSprite, fieldBg, fieldBorder, textColor, w - 58f, 0f, 58f, 20f);

            // Track hit area (bottom row)
            GameObject trackArea = new GameObject("TrackArea", typeof(RectTransform), typeof(Image));
            trackArea.transform.SetParent(root, false);
            Image hitImg = trackArea.GetComponent<Image>();
            hitImg.color = new Color(0f, 0f, 0f, 0.004f);
            hitImg.raycastTarget = true;
            _trackRect = (RectTransform)trackArea.transform;
            SetTopLeft(_trackRect, 7f, 24f, w - 14f, 18f);

            // Track background bar
            GameObject bgBar = new GameObject("TrackBg", typeof(RectTransform), typeof(Image));
            bgBar.transform.SetParent(_trackRect, false);
            Image bgImg = bgBar.GetComponent<Image>();
            bgImg.sprite = roundedSprite;
            bgImg.type = Image.Type.Sliced;
            bgImg.color = trackBg;
            bgImg.raycastTarget = false;
            RectTransform bgRt = (RectTransform)bgBar.transform;
            bgRt.anchorMin = new Vector2(0f, 0.5f);
            bgRt.anchorMax = new Vector2(1f, 0.5f);
            bgRt.pivot = new Vector2(0.5f, 0.5f);
            bgRt.anchoredPosition = Vector2.zero;
            bgRt.sizeDelta = new Vector2(0f, 6f);

            // Active fill bar
            GameObject fillBar = new GameObject("FillBar", typeof(RectTransform), typeof(Image));
            fillBar.transform.SetParent(_trackRect, false);
            _fillImage = fillBar.GetComponent<Image>();
            _fillImage.sprite = roundedSprite;
            _fillImage.type = Image.Type.Sliced;
            _fillImage.raycastTarget = false;
            _fillRect = (RectTransform)fillBar.transform;
            _fillRect.anchorMin = new Vector2(0f, 0.5f);
            _fillRect.anchorMax = new Vector2(0f, 0.5f);
            _fillRect.pivot = new Vector2(0f, 0.5f);
            _fillRect.sizeDelta = new Vector2(10f, 6f);

            // Thumbs
            _minThumbRect = CreateThumb(_trackRect, "MinThumb", circleSprite, Color.white);
            _maxThumbRect = CreateThumb(_trackRect, "MaxThumb", circleSprite, Color.white);

            TrackForwarder fwd = trackArea.AddComponent<TrackForwarder>();
            fwd.Owner = this;
        }

        public void Configure(
            string label,
            float minVal,
            float maxVal,
            float absMin,
            float absMax,
            float power,
            bool isInt,
            Color fillColor,
            Action<float, float> onChanged)
        {
            _labelText.text = label;
            _fixedBadge.text = Localization.FixedBadge;
            _absMin = absMin;
            _absMax = absMax;
            _power = power;
            _isInt = isInt;
            _fillImage.color = fillColor;
            _onChanged = onChanged;

            _minVal = Mathf.Clamp(minVal, absMin, absMax);
            _maxVal = Mathf.Clamp(maxVal, absMin, absMax);
            if (_minVal > _maxVal) _minVal = _maxVal;

            UpdateVisuals();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_interactable || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }
            float t = ScreenPosToNorm(eventData);
            float tMin = ValueToNorm(_minVal);
            float tMax = ValueToNorm(_maxVal);

            if (Mathf.Abs(tMax - tMin) < 0.001f)
            {
                _activeThumb = t < tMin ? 0 : 1;
            }
            else
            {
                _activeThumb = Mathf.Abs(t - tMin) <= Mathf.Abs(t - tMax) ? 0 : 1;
            }

            IsAnyDragging = true;
            ApplyThumbValue(t);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_interactable || _activeThumb < 0)
            {
                return;
            }
            ApplyThumbValue(ScreenPosToNorm(eventData));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _activeThumb = -1;
            IsAnyDragging = false;
        }

        private void OnDisable()
        {
            if (_activeThumb >= 0)
            {
                _activeThumb = -1;
                IsAnyDragging = false;
            }
        }

        private float ScreenPosToNorm(PointerEventData eventData)
        {
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_trackRect, eventData.position, eventData.pressEventCamera, out local);
            float w = Mathf.Max(1f, _trackRect.rect.width);
            return Mathf.Clamp01(local.x / w);
        }

        private void ApplyThumbValue(float t)
        {
            float v = NormToValue(t);
            if (_activeThumb == 0)
            {
                _minVal = Mathf.Min(v, _maxVal);
            }
            else if (_activeThumb == 1)
            {
                _maxVal = Mathf.Max(v, _minVal);
            }

            UpdateVisuals();
            _onChanged?.Invoke(_minVal, _maxVal);
        }

        private void UpdateVisuals()
        {
            float w = Mathf.Max(1f, _trackRect.rect.width);
            float tMin = ValueToNorm(_minVal);
            float tMax = ValueToNorm(_maxVal);
            float xMin = tMin * w;
            float xMax = tMax * w;

            _fillRect.anchoredPosition = new Vector2(xMin, 0f);
            _fillRect.sizeDelta = new Vector2(Mathf.Max(2f, xMax - xMin), 6f);

            _minThumbRect.anchoredPosition = new Vector2(xMin, 0f);
            _maxThumbRect.anchoredPosition = new Vector2(xMax, 0f);

            bool isFixed = _isInt
                ? Mathf.RoundToInt(_minVal) >= Mathf.RoundToInt(_maxVal)
                : Mathf.Abs(_maxVal - _minVal) < 0.05f;
            _fixedBadge.gameObject.SetActive(isFixed);

            _minText.text = FormatVal(_minVal);
            _maxText.text = FormatVal(_maxVal);
        }

        private string FormatVal(float v)
        {
            return _isInt
                ? Mathf.RoundToInt(v).ToString(CultureInfo.InvariantCulture)
                : v.ToString("0.0", CultureInfo.InvariantCulture);
        }

        private float ValueToNorm(float val)
        {
            if (_absMax <= _absMin) return 0f;
            float linear = Mathf.Clamp01((val - _absMin) / (_absMax - _absMin));
            return _power > 1.01f ? Mathf.Pow(linear, 1f / _power) : linear;
        }

        private float NormToValue(float t)
        {
            t = Mathf.Clamp01(t);
            float curved = _power > 1.01f ? Mathf.Pow(t, _power) : t;
            float val = _absMin + curved * (_absMax - _absMin);
            if (_isInt)
            {
                float span = _absMax - _absMin;
                float step = span > 20000f ? 100f : (span > 1000f ? 10f : 1f);
                return Mathf.Clamp(Mathf.Round(val / step) * step, _absMin, _absMax);
            }
            return Mathf.Clamp(Mathf.Round(val * 10f) * 0.1f, _absMin, _absMax);
        }

        private static RectTransform CreateThumb(RectTransform track, string name, Sprite circleSprite, Color fillColor)
        {
            GameObject ring = new GameObject(name, typeof(RectTransform), typeof(Image));
            ring.transform.SetParent(track, false);
            Image ringImg = ring.GetComponent<Image>();
            ringImg.sprite = circleSprite;
            ringImg.color = new Color(0.071f, 0.051f, 0.133f, 0.95f);
            ringImg.raycastTarget = false;
            RectTransform ringRt = (RectTransform)ring.transform;
            ringRt.anchorMin = new Vector2(0f, 0.5f);
            ringRt.anchorMax = new Vector2(0f, 0.5f);
            ringRt.pivot = new Vector2(0.5f, 0.5f);
            ringRt.sizeDelta = new Vector2(15f, 15f);

            GameObject core = new GameObject("Core", typeof(RectTransform), typeof(Image));
            core.transform.SetParent(ringRt, false);
            Image coreImg = core.GetComponent<Image>();
            coreImg.sprite = circleSprite;
            coreImg.color = fillColor;
            coreImg.raycastTarget = false;
            RectTransform coreRt = (RectTransform)core.transform;
            coreRt.anchorMin = new Vector2(0.5f, 0.5f);
            coreRt.anchorMax = new Vector2(0.5f, 0.5f);
            coreRt.pivot = new Vector2(0.5f, 0.5f);
            coreRt.anchoredPosition = Vector2.zero;
            coreRt.sizeDelta = new Vector2(11f, 11f);

            return ringRt;
        }

        private static Text CreateValuePill(RectTransform parent, string name, Font font, Sprite bgSprite, Color bgColor, Color borderColor, Color textColor, float x, float y, float w, float h)
        {
            GameObject borderGo = new GameObject(name, typeof(RectTransform), typeof(Image));
            borderGo.transform.SetParent(parent, false);
            RectTransform brt = (RectTransform)borderGo.transform;
            SetTopLeft(brt, x, y, w, h);
            Image borderImg = borderGo.GetComponent<Image>();
            borderImg.sprite = bgSprite;
            borderImg.type = Image.Type.Sliced;
            borderImg.color = borderColor;
            borderImg.raycastTarget = false;

            GameObject innerGo = new GameObject("InnerBg", typeof(RectTransform), typeof(Image));
            innerGo.transform.SetParent(brt, false);
            Image innerImg = innerGo.GetComponent<Image>();
            innerImg.sprite = bgSprite;
            innerImg.type = Image.Type.Sliced;
            innerImg.color = bgColor;
            innerImg.raycastTarget = false;
            RectTransform innerRt = (RectTransform)innerGo.transform;
            innerRt.anchorMin = Vector2.zero;
            innerRt.anchorMax = Vector2.one;
            innerRt.anchoredPosition = Vector2.zero;
            innerRt.sizeDelta = new Vector2(-2f, -2f);

            Text text = CreateText(brt, "Value", font, 11, FontStyle.Bold, textColor, TextAnchor.MiddleCenter);
            RectTransform trt = text.rectTransform;
            trt.anchorMin = new Vector2(0.5f, 0.5f);
            trt.anchorMax = new Vector2(0.5f, 0.5f);
            trt.pivot = new Vector2(0.5f, 0.5f);
            trt.anchoredPosition = new Vector2(0f, 1.5f);
            trt.sizeDelta = Vector2.zero;
            return text;
        }

        private static Text CreateText(RectTransform parent, string name, Font font, int size, FontStyle style, Color color, TextAnchor align)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Text t = go.GetComponent<Text>();
            t.font = font;
            t.fontSize = Mathf.RoundToInt(size * TextOversample);
            t.fontStyle = style;
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.rectTransform.localScale = new Vector3(1f / TextOversample, 1f / TextOversample, 1f);
            return t;
        }

        private static void SetTextTopLeft(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w * TextOversample, h * TextOversample);
        }

        private static void SetTopLeft(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private sealed class TrackForwarder : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
        {
            public DualRangeSlider Owner;
            public void OnPointerDown(PointerEventData eventData) => Owner?.OnPointerDown(eventData);
            public void OnDrag(PointerEventData eventData) => Owner?.OnDrag(eventData);
            public void OnPointerUp(PointerEventData eventData) => Owner?.OnPointerUp(eventData);
        }
    }
}

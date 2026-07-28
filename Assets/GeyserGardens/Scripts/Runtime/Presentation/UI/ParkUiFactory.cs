using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GeyserGardens.Presentation.UI
{
    internal sealed class ParkUiFactory
    {
        private const int RoundedTextureSize = 32;
        private const int RoundedCornerRadius = 10;
        private static Sprite _roundedSprite;
        private readonly Font _font;

        public ParkUiFactory(Font font)
        {
            _font = font;
        }

        public RectTransform Panel(
            Transform parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 size,
            Vector2 anchoredPosition,
            Color color,
            bool addShadow = false,
            bool rounded = true,
            bool addBorder = true)
        {
            GameObject gameObject = new GameObject(
                name,
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image));
            gameObject.transform.SetParent(parent, false);
            RectTransform rect = gameObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;

            Image image = gameObject.GetComponent<Image>();
            image.color = color;
            DecorateSurface(image, rounded, addBorder);
            if (addShadow)
            {
                Shadow shadow = gameObject.AddComponent<Shadow>();
                shadow.effectColor = ParkUiTheme.Shadow;
                shadow.effectDistance = new Vector2(0f, -3f);
                shadow.useGraphicAlpha = true;
            }

            return rect;
        }

        public Text Text(
            RectTransform parent,
            string name,
            string value,
            int fontSize,
            TextAnchor alignment,
            Vector2 anchoredPosition,
            Vector2 size,
            Color color,
            FontStyle style = FontStyle.Normal)
        {
            GameObject gameObject = new GameObject(
                name,
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Text));
            gameObject.transform.SetParent(parent, false);
            RectTransform rect = gameObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            Text text = gameObject.GetComponent<Text>();
            text.font = _font;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.alignment = alignment;
            text.color = color;
            text.text = value;
            text.supportRichText = true;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.lineSpacing = fontSize <= ParkUiTheme.CaptionSize
                ? 0.98f
                : 1.03f;
            text.raycastTarget = false;
            return text;
        }

        public Button Button(
            Transform parent,
            string name,
            string label,
            Vector2 size,
            Vector2 anchoredPosition,
            Vector2 anchor,
            Vector2 pivot,
            UnityAction onClick,
            ParkUiButtonTone tone = ParkUiButtonTone.Neutral,
            int fontSize = ParkUiTheme.BodySize)
        {
            GameObject gameObject = new GameObject(
                name,
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image),
                typeof(Button));
            gameObject.transform.SetParent(parent, false);
            RectTransform rect = gameObject.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;

            Image image = gameObject.GetComponent<Image>();
            image.color = ParkUiTheme.ButtonColor(tone);
            DecorateSurface(image, rounded: true, addBorder: true);
            Shadow shadow = gameObject.AddComponent<Shadow>();
            shadow.effectColor = ParkUiTheme.WithAlpha(ParkUiTheme.Shadow, 0.1f);
            shadow.effectDistance = new Vector2(0f, -2f);

            Button button = gameObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = tone == ParkUiButtonTone.Neutral
                ? ParkUiTheme.ControlHover
                : new Color(1f, 1f, 1f, 0.88f);
            colors.pressedColor = tone == ParkUiButtonTone.Neutral
                ? ParkUiTheme.LeafSoft
                : new Color(0.82f, 0.88f, 0.8f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(0.86f, 0.84f, 0.76f, 0.96f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            Text text = Text(
                rect,
                "Label",
                label,
                fontSize,
                TextAnchor.MiddleCenter,
                Vector2.zero,
                size,
                ParkUiTheme.ButtonTextColor(tone),
                FontStyle.Bold);
            RectTransform textRect = text.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.pivot = new Vector2(0.5f, 0.5f);
            textRect.offsetMin = new Vector2(7f, 3f);
            textRect.offsetMax = new Vector2(-7f, -3f);
            textRect.anchoredPosition = Vector2.zero;
            return button;
        }

        public RectTransform AccentStripe(
            Transform parent,
            string name,
            Color color,
            float width = 5f)
        {
            return Panel(
                parent,
                name,
                new Vector2(0f, 0f),
                new Vector2(0f, 1f),
                new Vector2(0f, 0.5f),
                new Vector2(width, -12f),
                new Vector2(0f, 0f),
                color,
                addShadow: false,
                rounded: true,
                addBorder: false);
        }

        public static void SetButtonSelected(Button button, bool selected)
        {
            if (button == null)
            {
                return;
            }

            Image image = button.GetComponent<Image>();
            if (image != null)
            {
                image.color = selected
                    ? ParkUiTheme.LeafSoft
                    : ParkUiTheme.PanelRaised;
            }

            Text label = FindPrimaryLabel(button);
            if (label != null)
            {
                label.color = selected
                    ? ParkUiTheme.Leaf
                    : ParkUiTheme.Ink;
            }
        }

        public static void SetButtonTone(
            Button button,
            ParkUiButtonTone tone)
        {
            if (button == null)
            {
                return;
            }

            Image image = button.GetComponent<Image>();
            if (image != null)
            {
                image.color = ParkUiTheme.ButtonColor(tone);
            }

            Text label = FindPrimaryLabel(button);
            if (label != null)
            {
                label.color = ParkUiTheme.ButtonTextColor(tone);
            }
        }

        private static Text FindPrimaryLabel(Button button)
        {
            Transform labelTransform = button.transform.Find("Label");
            return labelTransform == null
                ? button.GetComponentInChildren<Text>()
                : labelTransform.GetComponent<Text>();
        }

        private static void DecorateSurface(
            Image image,
            bool rounded,
            bool addBorder)
        {
            if (rounded)
            {
                image.sprite = RoundedSprite;
                image.type = Image.Type.Sliced;
            }

            if (!addBorder)
            {
                return;
            }

            Outline outline = image.gameObject.AddComponent<Outline>();
            outline.effectColor = ParkUiTheme.Border;
            outline.effectDistance = new Vector2(1f, -1f);
            outline.useGraphicAlpha = true;
        }

        private static Sprite RoundedSprite
        {
            get
            {
                if (_roundedSprite != null)
                {
                    return _roundedSprite;
                }

                Texture2D texture = new Texture2D(
                    RoundedTextureSize,
                    RoundedTextureSize,
                    TextureFormat.RGBA32,
                    mipChain: false);
                texture.name = "Park UI Rounded Surface";
                texture.filterMode = FilterMode.Bilinear;
                texture.wrapMode = TextureWrapMode.Clamp;
                texture.hideFlags = HideFlags.HideAndDontSave;

                Color32[] pixels =
                    new Color32[RoundedTextureSize * RoundedTextureSize];
                float radius = RoundedCornerRadius;
                for (int y = 0; y < RoundedTextureSize; y++)
                {
                    for (int x = 0; x < RoundedTextureSize; x++)
                    {
                        float pixelX = x + 0.5f;
                        float pixelY = y + 0.5f;
                        float closestX = Mathf.Clamp(
                            pixelX,
                            radius,
                            RoundedTextureSize - radius);
                        float closestY = Mathf.Clamp(
                            pixelY,
                            radius,
                            RoundedTextureSize - radius);
                        float distance = Vector2.Distance(
                            new Vector2(pixelX, pixelY),
                            new Vector2(closestX, closestY));
                        byte alpha = (byte)Mathf.RoundToInt(
                            Mathf.Clamp01(radius + 0.5f - distance) * 255f);
                        pixels[y * RoundedTextureSize + x] =
                            new Color32(255, 255, 255, alpha);
                    }
                }

                texture.SetPixels32(pixels);
                texture.Apply(updateMipmaps: false, makeNoLongerReadable: true);
                _roundedSprite = Sprite.Create(
                    texture,
                    new Rect(
                        0f,
                        0f,
                        RoundedTextureSize,
                        RoundedTextureSize),
                    new Vector2(0.5f, 0.5f),
                    100f,
                    0u,
                    SpriteMeshType.FullRect,
                    new Vector4(
                        RoundedCornerRadius,
                        RoundedCornerRadius,
                        RoundedCornerRadius,
                        RoundedCornerRadius));
                _roundedSprite.name = "Park UI Rounded Surface";
                _roundedSprite.hideFlags = HideFlags.HideAndDontSave;
                return _roundedSprite;
            }
        }
    }
}

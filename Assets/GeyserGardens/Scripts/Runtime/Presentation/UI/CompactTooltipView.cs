using UnityEngine;
using UnityEngine.UI;

namespace GeyserGardens.Presentation.UI
{
    internal sealed class CompactTooltipView
    {
        private const float Width = 336f;
        private const float MinHeight = 64f;
        private const float MaxHeight = 228f;
        private const float HorizontalPadding = 16f;
        private const float VerticalPadding = 12f;
        private const float CanvasMargin = 12f;
        private const float CursorGap = 16f;

        private readonly Image _accent;
        private string _content = string.Empty;

        public CompactTooltipView(ParkUiFactory ui, Transform parent)
        {
            Root = ui.Panel(
                parent,
                "UI Tooltip",
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 1f),
                new Vector2(Width, MinHeight),
                Vector2.zero,
                ParkUiTheme.Panel,
                addShadow: true);
            Root.GetComponent<Image>().raycastTarget = false;

            RectTransform accent = ui.AccentStripe(
                Root,
                "Tooltip Accent",
                ParkUiTheme.Leaf,
                4f);
            accent.offsetMin = new Vector2(0f, 8f);
            accent.offsetMax = new Vector2(4f, -8f);
            _accent = accent.GetComponent<Image>();
            _accent.raycastTarget = false;

            ContentText = ui.Text(
                Root,
                "Tooltip Content",
                string.Empty,
                14,
                TextAnchor.UpperLeft,
                new Vector2(HorizontalPadding, -VerticalPadding),
                new Vector2(
                    Width - HorizontalPadding * 2f,
                    MinHeight - VerticalPadding * 2f),
                ParkUiTheme.Ink);
            ContentText.lineSpacing = 0.98f;
            ContentText.raycastTarget = false;
            Root.gameObject.SetActive(false);
        }

        public RectTransform Root { get; }
        public Text ContentText { get; }
        public bool IsVisible => Root.gameObject.activeSelf;

        public void Show(
            string content,
            RectTransform canvasRect,
            Vector2 screenPosition)
        {
            Root.gameObject.SetActive(true);
            if (_content != content)
            {
                _content = content;
                ContentText.fontSize = 14;
                ContentText.text = content;
                Canvas.ForceUpdateCanvases();
                ResizeToContent();
                _accent.color = AccentFor(content);
            }

            Position(canvasRect, screenPosition);
            Root.SetAsLastSibling();
        }

        public void Hide()
        {
            Root.gameObject.SetActive(false);
        }

        public void Position(
            RectTransform canvasRect,
            Vector2 screenPosition)
        {
            if (canvasRect == null)
            {
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                screenPosition,
                null,
                out Vector2 cursor);

            float height = Root.rect.height;
            float x = cursor.x + CursorGap;
            float y = cursor.y - CursorGap;
            Rect canvas = canvasRect.rect;

            if (x + Width > canvas.xMax - CanvasMargin)
            {
                x = cursor.x - Width - CursorGap;
            }

            if (y - height < canvas.yMin + CanvasMargin)
            {
                y = cursor.y + height + CursorGap;
            }

            x = Mathf.Clamp(
                x,
                canvas.xMin + CanvasMargin,
                canvas.xMax - Width - CanvasMargin);
            y = Mathf.Clamp(
                y,
                canvas.yMin + height + CanvasMargin,
                canvas.yMax - CanvasMargin);
            Root.anchoredPosition = new Vector2(x, y);
        }

        private void ResizeToContent()
        {
            float preferredHeight = Mathf.Ceil(ContentText.preferredHeight);
            float height = Mathf.Clamp(
                preferredHeight + VerticalPadding * 2f,
                MinHeight,
                MaxHeight);
            Root.sizeDelta = new Vector2(Width, height);
            ContentText.rectTransform.sizeDelta = new Vector2(
                Width - HorizontalPadding * 2f,
                height - VerticalPadding * 2f);
        }

        private static Color AccentFor(string content)
        {
            string upper = content.ToUpperInvariant();
            if (upper.Contains("LOCKED") ||
                upper.Contains("BLACKOUT") ||
                upper.Contains("UNAVAILABLE") ||
                upper.Contains("DANGER"))
            {
                return ParkUiTheme.Critical;
            }

            if (upper.Contains("NEED ") ||
                upper.Contains("WAIT") ||
                upper.Contains("WARNING"))
            {
                return ParkUiTheme.WatchInk;
            }

            if (upper.Contains("PRESSURE") ||
                upper.Contains("STEAM") ||
                upper.Contains("GEYSER"))
            {
                return ParkUiTheme.Pool;
            }

            return ParkUiTheme.Leaf;
        }
    }
}

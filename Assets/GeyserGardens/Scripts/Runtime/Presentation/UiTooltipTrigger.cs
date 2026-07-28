using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GeyserGardens.Presentation
{
    public sealed class UiTooltipTrigger :
        MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerMoveHandler
    {
        private ParkHud _hud;
        private Func<string> _content;
        private bool _hovered;
        private string _visibleContent = string.Empty;

        public void Initialize(ParkHud hud, Func<string> content)
        {
            _hud = hud;
            _content = content;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hovered = true;
            _visibleContent = Content();
            _hud?.ShowTooltip(this, _visibleContent, eventData.position);
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            if (_hovered)
            {
                _hud?.ShowTooltip(this, _visibleContent, eventData.position);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
            _visibleContent = string.Empty;
            _hud?.HideTooltip(this);
        }

        private void OnDisable()
        {
            _hovered = false;
            _visibleContent = string.Empty;
            _hud?.HideTooltip(this);
        }

        private string Content()
        {
            return _content == null ? string.Empty : _content();
        }
    }
}

using UnityEngine;

namespace GeyserGardens.Presentation.UI
{
    internal enum ParkUiButtonTone
    {
        Neutral,
        Primary,
        Attention,
        Danger
    }

    internal static class ParkUiTheme
    {
        public static readonly Color Canvas =
            new Color32(244, 239, 227, 255);
        public static readonly Color Panel =
            new Color32(255, 253, 246, 250);
        public static readonly Color PanelRaised =
            new Color32(249, 246, 234, 255);
        public static readonly Color PanelMuted =
            new Color32(234, 231, 216, 245);
        public static readonly Color Control =
            new Color32(240, 235, 219, 255);
        public static readonly Color ControlHover =
            new Color32(229, 239, 222, 255);
        public static readonly Color Ink =
            new Color32(42, 51, 38, 255);
        public static readonly Color SecondaryInk =
            new Color32(90, 106, 82, 255);
        public static readonly Color HintInk =
            new Color32(138, 149, 127, 255);
        public static readonly Color MutedInk =
            SecondaryInk;
        public static readonly Color Leaf =
            new Color32(62, 155, 79, 255);
        public static readonly Color LeafSoft =
            new Color32(218, 239, 214, 255);
        public static readonly Color Geyser =
            new Color32(232, 111, 45, 255);
        public static readonly Color GeyserSoft =
            new Color32(249, 224, 204, 255);
        public static readonly Color Pool =
            new Color32(33, 168, 207, 255);
        public static readonly Color PoolText =
            new Color32(20, 126, 157, 255);
        public static readonly Color PoolSoft =
            new Color32(211, 239, 245, 255);
        public static readonly Color Watch =
            new Color32(224, 153, 45, 255);
        public static readonly Color WatchSoft =
            new Color32(251, 239, 210, 255);
        public static readonly Color WatchInk =
            new Color32(166, 111, 15, 255);
        public static readonly Color Critical =
            new Color32(196, 70, 57, 255);
        public static readonly Color CriticalSoft =
            new Color32(247, 219, 211, 255);
        public static readonly Color Divider =
            new Color32(208, 207, 190, 255);
        public static readonly Color Border =
            new Color32(232, 223, 201, 255);
        public static readonly Color BorderStrong =
            new Color32(197, 190, 169, 255);
        public static readonly Color Shadow =
            new Color(0.12f, 0.16f, 0.1f, 0.13f);
        public static readonly Color ModalScrim =
            new Color(0.08f, 0.11f, 0.07f, 0.58f);
        public static readonly Color White =
            new Color32(255, 255, 255, 255);

        public const int DisplaySize = 30;
        public const int TitleSize = 21;
        public const int BodySize = 15;
        public const int DataSize = 17;
        public const int CaptionSize = 12;
        public const float CardRadius = 14f;
        public const float ControlRadius = 10f;

        public static Color ButtonColor(ParkUiButtonTone tone)
        {
            switch (tone)
            {
                case ParkUiButtonTone.Primary:
                    return Leaf;
                case ParkUiButtonTone.Attention:
                    return WatchSoft;
                case ParkUiButtonTone.Danger:
                    return CriticalSoft;
                default:
                    return Control;
            }
        }

        public static Color ButtonTextColor(ParkUiButtonTone tone)
        {
            switch (tone)
            {
                case ParkUiButtonTone.Primary:
                    return White;
                case ParkUiButtonTone.Attention:
                    return WatchInk;
                case ParkUiButtonTone.Danger:
                    return Critical;
                default:
                    return Ink;
            }
        }

        public static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }
    }
}

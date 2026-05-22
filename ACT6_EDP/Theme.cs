using System.Drawing;

namespace FujiPootInformationSystem
{
    internal static class Theme
    {
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);
        public static readonly Color Background = Color.FromArgb(244, 247, 251);
        public static readonly Color Surface = Color.White;
        public static readonly Color SurfaceAlt = Color.FromArgb(248, 250, 252);
        public static readonly Color Text = Color.FromArgb(30, 41, 59);
        public static readonly Color Muted = Color.FromArgb(100, 116, 139);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);

        public static Font HeaderFont(float size = 20f) => new("Segoe UI", size, FontStyle.Bold);
        public static Font TitleFont(float size = 14f) => new("Segoe UI", size, FontStyle.Bold);
        public static Font BodyFont(float size = 10f) => new("Segoe UI", size, FontStyle.Regular);
        public static Font SmallFont(float size = 9f) => new("Segoe UI", size, FontStyle.Regular);
        public static Font ButtonFont(float size = 10f) => new("Segoe UI", size, FontStyle.Bold);
    }
}

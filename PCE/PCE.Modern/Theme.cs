using System.Drawing;

namespace DXS.PCE.Modern
{
    /// <summary>Centralized native WinForms palette with runtime light/dark switching.</summary>
    internal static class Theme
    {
        public static bool IsDark { get; private set; } = true;

        public static Color Window => IsDark ? Color.FromArgb(18, 25, 38) : Color.FromArgb(245, 247, 250);
        public static Color Surface => IsDark ? Color.FromArgb(25, 35, 51) : Color.FromArgb(255, 255, 255);
        public static Color SurfaceRaised => IsDark ? Color.FromArgb(32, 45, 64) : Color.FromArgb(235, 240, 247);
        public static Color Border => IsDark ? Color.FromArgb(48, 64, 86) : Color.FromArgb(210, 218, 229);
        public static Color Text => IsDark ? Color.FromArgb(230, 237, 247) : Color.FromArgb(35, 45, 60);
        public static Color Muted => IsDark ? Color.FromArgb(145, 160, 181) : Color.FromArgb(100, 113, 132);
        public static Color Accent => IsDark ? Color.FromArgb(42, 142, 238) : Color.FromArgb(20, 105, 190);
        public static Color AccentSoft => IsDark ? Color.FromArgb(24, 67, 111) : Color.FromArgb(220, 237, 255);
        public static Color Editor => IsDark ? Color.FromArgb(15, 21, 32) : Color.FromArgb(255, 255, 255);
        public static Color Selection => IsDark ? Color.FromArgb(45, 82, 124) : Color.FromArgb(190, 220, 250);

        public static readonly Font UiFont = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font UiFontBold = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        public static readonly Font CodeFont = new Font("Cascadia Code", 10F, FontStyle.Regular);

        public static void SetDark(bool isDark)
        {
            IsDark = isDark;
        }
    }
}

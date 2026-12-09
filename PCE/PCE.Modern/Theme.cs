using System.Drawing;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace DXS.PCE.Modern
{
    internal static class Theme
    {
        public static readonly Color Window = Color.FromArgb(18, 25, 38);
        public static readonly Color Surface = Color.FromArgb(25, 35, 51);
        public static readonly Color SurfaceRaised = Color.FromArgb(32, 45, 64);
        public static readonly Color Border = Color.FromArgb(48, 64, 86);
        public static readonly Color Text = Color.FromArgb(230, 237, 247);
        public static readonly Color Muted = Color.FromArgb(145, 160, 181);
        public static readonly Color Accent = Color.FromArgb(42, 142, 238);
        public static readonly Color AccentSoft = Color.FromArgb(24, 67, 111);
        public static readonly Color Editor = Color.FromArgb(15, 21, 32);
        public static readonly Font UiFont = new("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font UiFontBold = new("Segoe UI Semibold", 9F, FontStyle.Bold);
        public static readonly Font CodeFont = new("Cascadia Code", 10F, FontStyle.Regular);
    }
}

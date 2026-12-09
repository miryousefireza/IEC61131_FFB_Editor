using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace DXS.PCE.Modern.Controls
{
    internal sealed class ModernButton : Button
    {
        public ModernButton(string caption, bool primary = false)
        {
            Text = caption;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = primary ? 0 : 1;
            FlatAppearance.BorderColor = Theme.Border;
            BackColor = primary ? Theme.Accent : Theme.SurfaceRaised;
            ForeColor = Theme.Text;
            Font = Theme.UiFontBold;
            Cursor = Cursors.Hand;
            Height = 34;
            Width = 104;
            Margin = new Padding(4, 3, 4, 3);
            UseVisualStyleBackColor = false;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            BackColor = Theme.AccentSoft;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            BackColor = Theme.SurfaceRaised;
        }
    }
}

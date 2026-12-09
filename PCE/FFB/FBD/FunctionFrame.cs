#region Using directives

using System;
using System.Drawing;
using System.Drawing.Drawing2D;

#endregion

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    internal class FunctionFrame : FrameBase
    {
        private SizeF roundness = new SizeF(5 /*10*/, 5 /*10*/);

        public FunctionFrame() : base()
        {
            rightArrowWidth = 0;
            leftArrowWidth = 0;
            Selectable = false;
        }

        public SizeF Roundness
        {
            get { return roundness; }

            set { roundness = value; }
        }

        public override GraphicsPath MakePath()
        {
            GraphicsPath path = new GraphicsPath(FillMode.Winding);
            RectangleF r = Bounds;
            /*
               -1-------------------8-
             /                         \
            |                           |
            2                           7
            |                           |
            3                           6
            |                           |
             \                         /
               -4-------------------5-
            */

            float y1 = r.Y;
            float y2 = y1 + roundness.Height;
            float y4 = r.Bottom;
            float y3 = y4 - roundness.Height;

            float x2 = r.X;
            float x1 = x2 + roundness.Width;
            float x6 = r.Right;
            float x5 = x6 - roundness.Width;

            path.AddLine(x1, y1, x5, y1);
            path.AddArc(x5 - roundness.Width, y1, roundness.Width*2, roundness.Height*2, -90, 90);
            path.AddLine(x6, y2, x6, y3);
            path.AddArc(x5 - roundness.Width, y3 - roundness.Height, roundness.Width*2, roundness.Height*2, 0, 90);
            path.AddLine(x5, y4, x1, y4);
            path.AddArc(x2, y3 - roundness.Height, roundness.Width*2, roundness.Height*2, 90, 90);
            path.AddLine(x2, y3, x2, y2);
            path.AddArc(x2, y1, roundness.Width*2, roundness.Height*2, 180, 90);
            path.CloseAllFigures();
            return path;
        }
    }
}
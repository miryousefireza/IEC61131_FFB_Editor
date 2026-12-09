#region Using directives

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Northwoods.Go;

#endregion

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public class FrameBase : GoShape
    {
        [NonSerialized] private Brush brush = null;

        private Color color1 = Color.White;
        private Color color2 = Color.White;
        protected int leftArrowWidth = 0;

        protected int rightArrowWidth = 0;

        public FrameBase()
        {
            Shadowed = true;
            Selectable = false;
        }

        public int RightArrowWidth
        {
            get { return rightArrowWidth; }

            set { rightArrowWidth = value; }
        }

        public int LeftArrowWidth
        {
            get { return leftArrowWidth; }

            set { leftArrowWidth = value; }
        }

        public Color Color1
        {
            get { return color1; }

            set
            {
                color1 = value;
                ResetBrush();
            }
        }

        public Color Color2
        {
            get { return color2; }

            set
            {
                color2 = value;
                ResetBrush();
            }
        }

        public override Brush Brush
        {
            get
            {
                if (brush == null)
                    brush =
                        new LinearGradientBrush(new PointF(Bounds.Left, Bounds.Top),
                                                new PointF(Bounds.Right, Bounds.Top), Color1, Color2);
                return brush;
            }

            set { }
        }

        public override RectangleF Bounds
        {
            set
            {
                base.Bounds = value;
                ResetBrush();
            }
        }

        protected void ResetBrush()
        {
            brush = null;
        }

        public override void ChangeValue(GoChangedEventArgs e, bool undo)
        {
            switch (e.SubHint)
            {
                case ChangedBounds:
                    base.ChangeValue(e, undo);
                    ResetBrush();
                    break;
                default:
                    base.ChangeValue(e, undo);
                    break;
            }
        }

        public override void Paint(Graphics g, GoView view)
        {
            GraphicsPath path = GetPath();
            try
            {
                if (Shadowed)
                {
                    SizeF shadowsize = GetShadowOffset(view);
                    g.TranslateTransform(shadowsize.Width/2, shadowsize.Height/2);
                    if (Brush != null)
                    {
                        g.FillPath(GetShadowBrush(view), path);
                    }
                    if (Pen != null)
                    {
                        g.DrawPath(GetShadowPen(view, Pen.Width), path);
                    }
                    g.TranslateTransform(-shadowsize.Width/2, -shadowsize.Height/2);
                }
                if (Brush != null)
                {
                    g.FillPath(Brush, path);
                }
                if (Pen != null)
                {
                    g.DrawPath(Pen, path);
                }
            }                               
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }

        public override GraphicsPath MakePath()
        {
            GraphicsPath path = new GraphicsPath(FillMode.Winding);
            RectangleF r = Bounds;
            /*
               1-------------------6
              /                     \
             /                       \
            2                         5
             \                       /
              \                     /
               3-------------------4
            */

            float y1 = r.Y;
            float y3 = r.Y + r.Height;
            float y2 = (y1 + y3)/2;
            float x2 = r.X;
            float x1 = x2;
            if (leftArrowWidth > 0)
                x1 += leftArrowWidth;
            float x5 = r.X + r.Width;
            float x4 = x5;
            if (rightArrowWidth > 0)
                x4 -= rightArrowWidth;

            path.AddLine(x1, y1, x2, y2);
            path.AddLine(x2, y2, x1, y3);
            path.AddLine(x1, y3, x4, y3);
            path.AddLine(x4, y3, x5, y2);
            path.AddLine(x5, y2, x4, y1);
            path.AddLine(x4, y1, x1, y1);
            path.CloseAllFigures();
            return path;
        }

        public override bool ContainsPoint(PointF p)
        {
            if (!base.ContainsPoint(p))
                return false;
            return GetPath().IsVisible(p); // does not account for Pen Width
        }
    }
}
#region Using directives

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using DXS.PCE.FFB.FBD;

#endregion

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    internal class ExpressionFrame : FrameBase
    {
        private SizeF roundnessLeft = new SizeF(5 /*10*/, 5 /*10*/);
        private SizeF roundnessRight = new SizeF(5 /*10*/, 5 /*10*/);

        public ExpressionFrame()
        {
            Selectable = false;
        }

        public SizeF RoundnessOutgoing
        {
            get { return roundnessRight; }
            set { roundnessRight = value; }
        }

        public SizeF RoundnessIncomming
        {
            get { return roundnessLeft; }

            set { roundnessLeft = value; }
        }

        public float RightArcDepth
        {
            get { return roundnessRight.Width; }

            set { roundnessRight.Width = value; }
        }

        public float LeftArcDepth
        {
            get { return roundnessLeft.Width; }

            set { roundnessLeft.Width = value; }
        }

        public override GraphicsPath MakePath()
        {
            GraphicsPath path = new GraphicsPath(FillMode.Winding);
            //this.roundnessLeft.Width = LeftArcDepth;
            //this.roundnessRight.Width = RightArcDepth;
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
            /*
               -1-------------------7 
             /                       \  
            |                         \  
            2                          \ 
            |                           6
            3                          / 
            |                         /  
             \                       /  
               -4-------------------5 
            */

            float y1 = r.Y;
            float y2 = y1 + roundnessLeft.Height;
            float y4 = r.Bottom;
            float y3 = y4 - roundnessLeft.Height;

            float x2 = r.X;
            float x1 = x2 + roundnessRight.Width;
            float x6 = r.Right;
            float x5 = x6 - roundnessRight.Width;

            path.AddLine(x1, y1, x5, y1);
            //       if (roundnessRight.Width > 0)//TopRight
            //path.AddArc(x5 - roundnessRight.Width, y1, roundnessRight.Width*2, roundnessRight.Height*2, -90, 90);
            //TopRight Arc
            //else
            //{
            //    path.AddLine(x5, r.Top, x5 + roundnessLeft.Width, r.Top                       );
            //    path.AddLine(x5, r.Top, x5                      , r.Top + roundnessLeft.Height);
            //}
            path.AddLine(x5, y1, x6, (y1+y4)/2 );
            //path.AddLine(x6, (y1 + y4) / 2,x6, y4 );
            //      if (roundnessRight.Width > 0)//BottomRight
            //path.AddArc(x5 - roundnessRight.Width, y3 - roundnessRight.Height, roundnessRight.Width*2,
            //            roundnessRight.Height*2, 0, 90); //BottomRight
            //else
            //{
            //    path.AddLine(x5, r.Bottom, x5 + roundnessLeft.Width, r.Bottom);
            //    path.AddLine(x5, r.Bottom, x5, r.Top + roundnessLeft.Height);
            //}
            path.AddLine(x5, y4, x1, y4);
            //   if (roundnessLeft.Width > 0)//TopLeft
            path.AddArc(x2, y3 - roundnessLeft.Height, roundnessLeft.Width*2, roundnessLeft.Height*2, 90, 90);
            //BottomLeft
            path.AddLine(x2, y3, x2, y2);
            //     if (roundnessLeft.Width > 0)//BottonLeft
            path.AddArc(x2, y1, roundnessLeft.Width*2, roundnessLeft.Height*2, 180, 90); //TopLeft
            path.CloseAllFigures();
            return path;
        }
    }
}
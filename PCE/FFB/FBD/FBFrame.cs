#region Using directives

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using DXS.PCE.FFB.FBD;

#endregion

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    internal class FBFrame : FunctionFrame
    {
        private float headHeight = 20;
        private SizeF internalRoundness1 = new SizeF(5, 5);

        private SizeF internalRoundness2 = new SizeF(3, 3);

        private SizeF neckSize = new SizeF(50, 20);

        public FBFrame() : base()
        {
            rightArrowWidth = 0;
            leftArrowWidth = 0;
            Selectable = false;
        }

        public SizeF InternalRoundness1
        {
            get { return internalRoundness1; }

            set { internalRoundness1 = value; }
        }

        public SizeF InternalRoundness2
        {
            get { return internalRoundness2; }

            set { internalRoundness2 = value; }
        }

        public SizeF NeckSize
        {
            get { return neckSize; }

            set { neckSize = value; }
        }

        public float HeadHeight
        {
            get { return headHeight; }

            set { headHeight = value; }
        }

        public override GraphicsPath MakePath()
        {
            GraphicsPath path = new GraphicsPath(FillMode.Winding);
            RectangleF r = Bounds;
            /*
               --A-----------------Z--
             /                         \
            |                           |
            B                           W
            |                           |
            C                           V
            |                           |
             \                         /
               -D--E-           -T--U-
                      \       /
                       |     |
                       F     S
                       |     |
                       G     R
                       |     |
                      /       \
               -I--H-           -Q--P-
             /                         \
            |                           |
            J                           O
            |                           |
            K                           N
            |                           |
             \                         /
               --L-----------------M--
            */
            float yA = r.Y;
            float yB = yA + Roundness.Height;
            float yD = r.Y + headHeight;
            float yC = yD - internalRoundness1.Height;
            float yF = yD + internalRoundness2.Height;
            float yH = r.Y + headHeight + neckSize.Height;
            float yG = yH - internalRoundness2.Height;
            float yJ = yH + internalRoundness1.Height;
            float yL = r.Bottom;
            float yK = yL - Roundness.Height;

            float xB = r.X;
            float xA = xB + Roundness.Width;
            float xW = r.Right;
            float xZ = xW - Roundness.Width;
            float xD = xB + internalRoundness1.Width;
            float xU = xW - InternalRoundness1.Width;
            float xF = xB + (r.Width - neckSize.Width)/2;
            float xE = xF - internalRoundness2.Width;
            float xS = xF + neckSize.Width;
            float xT = xS + internalRoundness2.Width;

            path.AddLine(xA, yA, xZ, yA);
            path.AddArc(xZ - Roundness.Width, yA, Roundness.Width*2, Roundness.Height*2, -90, 90);
            path.AddLine(xW, yB, xW, yC);
            path.AddArc(xU - internalRoundness1.Width, yC - internalRoundness1.Height, internalRoundness1.Width*2,
                        internalRoundness1.Height*2, 0, 90);
            path.AddLine(xU, yD, xT, yD);
            path.AddArc(xS, yD, internalRoundness2.Width*2, internalRoundness2.Height*2, 180, 90);
            path.AddLine(xS, yF, xS, yG);
            path.AddArc(xS, yG - internalRoundness2.Height, internalRoundness2.Width*2, internalRoundness2.Height*2, 90,
                        90);
            path.AddLine(xT, yH, xU, yH);
            path.AddArc(xU - internalRoundness1.Width, yH, internalRoundness1.Width*2, internalRoundness1.Height*2, -90,
                        90);
            path.AddLine(xW, yJ, xW, yK);
            path.AddArc(xZ - Roundness.Width, yK - Roundness.Height, Roundness.Width*2, Roundness.Height*2, 0, 90);
            path.AddLine(xZ, yL, xA, yL);
            path.AddArc(xB, yK - Roundness.Height, Roundness.Width*2, Roundness.Height*2, 90, 90);
            path.AddLine(xB, yK, xB, yJ);
            path.AddArc(xB, yH, internalRoundness1.Width*2, internalRoundness1.Height*2, 180, 90);
            path.AddLine(xA, yH, xE, yH);
            path.AddArc(xE - internalRoundness2.Width, yG - internalRoundness2.Height, internalRoundness2.Width*2,
                        internalRoundness2.Height*2, 0, 90);
            path.AddLine(xF, yG, xF, yF);
            path.AddArc(xE - internalRoundness2.Width, yD, internalRoundness2.Width*2, internalRoundness2.Height*2, -90,
                        90);
            path.AddLine(xE, yD, xD, yD);
            path.AddArc(xB, yC - internalRoundness1.Height, internalRoundness1.Width*2, internalRoundness1.Height*2, 90,
                        90);
            path.AddLine(xB, yC, xB, yB);
            path.AddArc(xB, yA, Roundness.Width*2, Roundness.Height*2, 180, 90);
            path.CloseAllFigures();
            return path;
        }
    }
}
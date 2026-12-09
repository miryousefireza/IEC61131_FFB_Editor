using System.Drawing;

namespace DXS.PCE.Printing
{
    public interface IPrintable
    {
        EditorPrintManager PrintManager { get; set; }
        void BeforePrint(bool isRefresh);
        void DrawPartialOn(Graphics Graphics, Rectangle rectangle, bool drawBgrRect, Point DrawingPositionTopLeft, float DrawScale);
        Size getWholePrintSize(float scale);
    }
}

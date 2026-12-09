using System.Drawing;

namespace DXS.PCE.Printing.HeaderDesigner
{
    class GraphicsHelper
    {
        public static Image ResizeImage(Image image, int width, int height)
        {
            if (width < 1 || height < 1) return new Bitmap(10, 10);
            Bitmap result = new Bitmap(width, height);
            Graphics graphics = Graphics.FromImage(result);
            graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            graphics.DrawImage(image, 0, 0, result.Width, result.Height);
            return result;
        }
        public static Size getFitSize(Image image, Size size)
        {
            Size result = new Size();
            if (size.Height - image.Height < 0 && size.Height - image.Height <= size.Width - image.Width)
            {
                result.Height = size.Height;
                result.Width = result.Height * image.Width / image.Height;
            }
            else if (size.Width - image.Width < 0 && size.Width - image.Width < size.Height - image.Height)
            {
                result.Width = size.Width;
                result.Height = result.Width * image.Height / image.Width;
            }
            else result = image.Size;

            return result;
        }
    }
}

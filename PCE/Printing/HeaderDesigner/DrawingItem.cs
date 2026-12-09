using System;
using System.Drawing;
using System.Runtime.Serialization;
using System.Windows.Forms;

namespace DXS.PCE.Printing.HeaderDesigner
{
    [Serializable]
    public class DrawingItem : PictureBox, ISerializable
    {
        public Image OriginalImage;
        public bool isBeingDragged;
        public bool isBeingResized;
        public Point mouseClickPosition;
        public delegate void OnSizeChanged();
        public event OnSizeChanged SizeChanged;
        public DrawingItem(Bitmap img, Point location)
        {
            OriginalImage = new Bitmap((Bitmap)img.Clone());
            Image = img;
            Size = Image.Size;
            BackColor = Color.Transparent;
            Location = new Point(location.X, location.Y);
            MouseEnter += DrawingItem_GotFocus;
            MouseLeave += DrawingItem_LostFocus;
            MouseDown += DrawingItem_MouseDown;
            MouseUp += DrawingItem_MouseUp;
            MouseMove += DrawingItem_MouseMove;
        }

        void DrawingItem_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isBeingResized) return;
            Size boxSize = new Size(Width + e.Location.X - mouseClickPosition.X, Height + e.Location.Y - mouseClickPosition.Y);
            Size imageSize = GraphicsHelper.getFitSize(OriginalImage, boxSize);
            Image.Dispose();
            Image = GraphicsHelper.ResizeImage(OriginalImage, imageSize.Width, imageSize.Height);
            Width = boxSize.Width;
            Height = boxSize.Height;
            drawFocusRectangle();
            mouseClickPosition = e.Location;
            SizeChanged();
        }
        public void Resize(Size size)
        {
            Image.Dispose();
            Image = GraphicsHelper.ResizeImage(OriginalImage, size.Width, size.Height);
            Width = size.Width;
            Height = size.Height;
            SizeChanged();
        }
        void DrawingItem_MouseUp(object sender, MouseEventArgs e)
        {
            isBeingDragged = false;
            isBeingResized = false;
            Width = Image.Width;
            Height = Image.Height;
        }

        void DrawingItem_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                BringToFront();
                mouseClickPosition = e.Location;
                if (e.Location.X >= Width - 5 && e.Location.Y >= Height - 5)
                    isBeingResized = true;
                else
                    isBeingDragged = true;
            }
        }

        void DrawingItem_LostFocus(object sender, EventArgs e)
        {
            restoreOriginalImage();
        }

        void DrawingItem_GotFocus(object sender, EventArgs e)
        {
            drawFocusRectangle();
        }
        private void drawFocusRectangle()
        {
            Graphics.FromImage(Image).DrawRectangle(new Pen(Brushes.Black), 0, 0, Image.Width - 1, Image.Height - 1);
            Graphics.FromImage(Image).FillRectangle(Brushes.Black, Image.Width - 5, Image.Height - 5, Image.Width - 1, Image.Height - 1);
            Refresh();
        }
        private void restoreOriginalImage()
        {
            Image.Dispose();
            Image = GraphicsHelper.ResizeImage(OriginalImage, Width, Height);
            Refresh();
        }

        #region ISerializable Members

        public DrawingItem(SerializationInfo info, StreamingContext ctxt)
        {
            OriginalImage = (Image)info.GetValue("OriginalImage", typeof (Image));
            Size = (Size) info.GetValue("Size", typeof (Size));
            Location = (Point) info.GetValue("Location", typeof (Point));
        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("OriginalImage", OriginalImage);
            info.AddValue("Size", Size);
            info.AddValue("Location", Location);
        }

        #endregion
    }
}
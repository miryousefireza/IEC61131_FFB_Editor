using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using DXS.PCE.Main.Dialog;

namespace DXS.PCE.Printing.HeaderDesigner
{
    public class HeaderDesigner
    {
        private HeaderDesignerData data;
        private HeaderDesignerView view;
        public int HeaderHeight{get{return data.HeaderHeight;}}
        public int HeaderWidth
        {
            get { return data.HeaderWidth; }
            set { data.HeaderWidth = value;}
        }
        public bool Landscape
        {
            get { return data.landscape; }
            set{ data.landscape = value; }
        }
        public HeaderDesigner(int headerWidth, bool landscape)
        {
            data = new HeaderDesignerData(headerWidth, landscape);
            view = new HeaderDesignerView(ref data, this);
            view.hiddenRichTextBox.TextChanged += HiddenBox_TextChanged2;
            view.pictureBox1.MouseDown += HeaderDesigner_MouseDown;
            view.pictureBox1.DragEnter += pictureBox1_DragEnter;
            view.pictureBox1.DragDrop += pictureBox1_DragDrop;
            view.FontButton.Click += FontButton_Click;
            data.WidthChanged += view.data_WidthChanged;
            view.RefreshView();
        }
        public void DrawPageNumber(Graphics gr, int margin)
        {
            view.DrawPageNumber(gr, margin);
        }
        
        public void setPagingInfo(int curRow, int curColumn, int totalRow, int totalColumn)
        {
            view.setPagingInfo(curRow, curColumn, totalRow, totalColumn);
        }

        public void Draw(Graphics g, int leftMargin, int topMargin)
        {
            view.draw(g, leftMargin, topMargin);
        }
        public void ShowDialog()
        {
            view.RefreshView();
            view.ShowDialog();
        }
        private void HiddenBox_TextChanged2(object sender, EventArgs e)
        {
            if (data.typeItem == null) return;
            SizeF temp = Graphics.FromImage(data.typeItem.Image).MeasureString(view.hiddenRichTextBox.Text, data.currentFont);
            data.typeItem.OriginalImage.Dispose();
            data.typeItem.Image.Dispose();
            Size size = new Size((int)temp.Width, (int)temp.Height);
            if (size.Width == 0) size.Width = 5;
            if (size.Height == 0) size.Height = data.currentFont.Height;
            data.typeItem.OriginalImage = new Bitmap(size.Width, size.Height);
            var gr = Graphics.FromImage(data.typeItem.OriginalImage);
            gr.DrawString(view.hiddenRichTextBox.Text, data.currentFont, Brushes.Black, 0, 0);
            data.typeItem.Image = (Bitmap)data.typeItem.OriginalImage.Clone();
            data.typeItem.Size = data.typeItem.Image.Size;
            view.RefreshView();
        }
        private void HeaderDesigner_MouseDown(object sender, MouseEventArgs e)
        {
            if (data.typeItem != null && data.typeItem.OriginalImage.Width <= 5)
            {
                data.DrawItems.Remove(data.typeItem);
                view.pictureBox1.Controls.Remove(data.typeItem);
                data.typeItem.Dispose();
            }
            view.newTypeItem();
            var item = new DrawingItem(new Bitmap(5, view.currentFontDialog.Font.Height), view.cursorPos);
            data.typeItem = item;
            view.hiddenRichTextBox.Text = "";
            data.DrawItems.Add(item);
            view.pictureBox1.Controls.Add(item);
            item.MouseMove += item_MouseMove;
            item.MouseUp += item_MouseUp;
            item.SizeChanged += item_SizeChanged;
            view.RefreshView();
        }

        void item_SizeChanged()
        {
            view.RefreshView();
        }
        private void pictureBox1_DragEnter(object sender, DragEventArgs e)
        {
            var d = e.Data.GetData(DataFormats.FileDrop);
            if (d != null) e.Effect = DragDropEffects.All;
        }
        private void pictureBox1_DragDrop(object sender, DragEventArgs e)
        {
            var d = e.Data.GetData(DataFormats.FileDrop);
            string path = ((string[])d)[0];
            try
            {
                Point point = view.PointToClient(new Point(e.X, e.Y));
                point.X -= view.previewPanel.Left;
                point.Y -= view.previewPanel.Top;
                var item = new DrawingItem(new Bitmap(path), point);
                AddDrawingItem(item);
                view.RefreshView();
            }
            catch
            {
                DialogManager.ShowError("Format Not Supported");
            }
        }
        void AddDrawingItem(DrawingItem item)
        {
            data.DrawItems.Add(item);
            view.pictureBox1.Controls.Add(item);
            item.MouseMove += item_MouseMove;
            item.MouseUp += item_MouseUp;
        }
        void RemoveDrawingItem(DrawingItem item)
        {
            if (item == null) return;
            view.pictureBox1.Controls.Remove(item);
            data.DrawItems.Remove(item);
            if (data.typeItem == item)
            {
                view.InstructionsLabel.Focus();
                data.typeItem = null;
            }
            item.Dispose();
        }
        void item_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;
            RemoveDrawingItem((DrawingItem)sender);
            view.RefreshView();
        }

        void item_MouseMove(object sender, MouseEventArgs e)
        {
            if (!((DrawingItem)sender).isBeingDragged) return;
            Point p = view.pictureBox1.PointToClient(Cursor.Position);
            p.X -= ((DrawingItem)sender).mouseClickPosition.X;
            p.Y -= ((DrawingItem)sender).mouseClickPosition.Y;
            ((DrawingItem)sender).Location = p;
            view.RefreshView();
        }
        private void FontButton_Click(object sender, EventArgs e)
        {
            DialogResult result = view.currentFontDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                data.currentFont = view.currentFontDialog.Font;
                view.RefreshView();
            }
        }
        public void load(string path)
        {
            try
            {
                using (Stream stream = File.Open(path, FileMode.Open))
                {
                    BinaryFormatter bformatter = new BinaryFormatter();
                    foreach (var item in data.DrawItems)
                        if (view.pictureBox1.Controls.Contains(item)) view.pictureBox1.Controls.Remove(item);
                    data.DrawItems.Clear();
                    var list = (List<DrawingItem>)bformatter.Deserialize(stream);
                    foreach (var item in list)
                    {
                        DrawingItem drawItem = new DrawingItem((Bitmap)item.OriginalImage, item.Location);
                        drawItem.Resize(item.Size);
                        AddDrawingItem(drawItem);
                    }
                }
                view.RefreshView();
            }
            catch (Exception e)
            {
                DialogManager.ShowError(e.Message);
            }
        }
        public void save(string path)
        {
            if (data.typeItem != null && data.typeItem.OriginalImage.Width <= 5) RemoveDrawingItem(data.typeItem);
            try
            {
                using (Stream stream = File.Open(path, FileMode.Create))
                {
                    BinaryFormatter bformatter = new BinaryFormatter();
                    bformatter.Serialize(stream, data.DrawItems);
                }
            }
            catch (Exception e)
            {
                DialogManager.ShowError(e.Message);
            }
            finally
            {
                view.RefreshView();
            }
        }

        public void DrawBackground(Graphics graphic, Brush brush, Rectangle rectangle)
        {
            view.DrawBackground(graphic, brush, rectangle);
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace DXS.PCE.Printing.HeaderDesigner
{
    public partial class HeaderDesignerView : Form
    {
        private int verticalLine1x;
        private int verticalLine2x;
        private int verticalLine3x;
        private int verticalLine4x;
        private int verticalLine5x;
        public Point cursorPos;
        private int _curRow;
        private int _curColumn;
        private int _totalRow;
        private int _totalColumn;
        private string _pagingString;
        private HeaderDesignerData data;
        private HeaderDesigner manager;
        public HeaderDesignerView(ref HeaderDesignerData Data, HeaderDesigner mgr)
        {
            data = Data;
            manager = mgr;
            InitializeComponent();
            pictureBox1.Image = data.preview;
            hiddenRichTextBox.Top = -100;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            AllowDrop = true;
            data.currentFont = hiddenRichTextBox.Font;
            pictureBox1.AllowDrop = true;
            draw(Graphics.FromImage(data.preview),0, 0);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.Image = data.preview;
            okButton.Click += okButton_Click;
            cursorPos = new Point(data.HeaderWidth / 2, data.HeaderHeight / 3);
        }

        public void data_WidthChanged()
        {
            pictureBox1.Image = data.preview;
        }
        public void RefreshView()
        {
            draw(Graphics.FromImage(data.preview), 0,0);
            setCursorPosition();
            if (data.typeItem != null)
                Graphics.FromImage(data.preview).DrawLine(new Pen(Brushes.Green), cursorPos.X + 5, cursorPos.Y, cursorPos.X + 5, cursorPos.Y + data.currentFont.Height);
            Refresh();
        }
        private void setCursorPosition()
        {
            if (data.typeItem == null) return;
            cursorPos = data.typeItem.Location;
            cursorPos.X += data.typeItem.Width - 8;
        }
        public void newTypeItem()
        {

            cursorPos = PointToClient(Cursor.Position);
            cursorPos.X += previewPanel.HorizontalScroll.Value - previewPanel.Left;
            cursorPos.Y += previewPanel.VerticalScroll.Value - previewPanel.Top;
            hiddenRichTextBox.Focus();
        }
        void okButton_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void initializeHeader_Landscape(Graphics gr, int leftMargin, int topMargin)
        {
            Pen black = new Pen(Brushes.Black);

            verticalLine1x = data.HeaderHeight + leftMargin;
            verticalLine2x = data.HeaderHeight * 5 + leftMargin;
            verticalLine3x = data.HeaderHeight * 6 + leftMargin;
            verticalLine4x = data.HeaderHeight * 9 + leftMargin;
            verticalLine5x = data.HeaderWidth - data.HeaderHeight + leftMargin;

            updatePagingAreaSize(gr);

            gr.FillRectangle(Brushes.White, leftMargin, topMargin, data.HeaderWidth, data.HeaderHeight);
            gr.DrawRectangle(black, leftMargin, topMargin, data.HeaderWidth - 1, data.HeaderHeight - 1);
            gr.DrawLine(black, verticalLine1x, topMargin, verticalLine1x, data.HeaderHeight - 1 + topMargin);
            gr.DrawLine(black, verticalLine2x, topMargin, verticalLine2x, data.HeaderHeight - 1 + topMargin);
            gr.DrawLine(black, verticalLine3x, topMargin, verticalLine3x, data.HeaderHeight - 1 + topMargin);
            gr.DrawLine(black, verticalLine4x, topMargin, verticalLine4x, data.HeaderHeight - 1 + topMargin);
            gr.DrawLine(black, verticalLine4x, data.HeaderHeight / 3 + topMargin, data.HeaderWidth - 1 + leftMargin, data.HeaderHeight / 3 + topMargin);
            gr.DrawLine(black, verticalLine4x, data.HeaderHeight * 2 / 3 + topMargin, data.HeaderWidth - 1 + leftMargin, data.HeaderHeight * 2 / 3 + topMargin);
            gr.DrawLine(black, verticalLine5x, data.HeaderHeight / 3 + topMargin, verticalLine5x, data.HeaderHeight * 2 / 3 + topMargin);

        }

        private void initializeHeader_Portrait(Graphics gr, int leftMargin, int topMargin)
        {
            Pen black = new Pen(Brushes.Black);

            verticalLine1x = verticalLine2x = data.HeaderHeight + leftMargin;
            verticalLine3x = (int)(data.HeaderHeight * 4.5 + leftMargin);
            verticalLine4x = (int)(data.HeaderHeight * 5.5 + leftMargin);
            verticalLine5x = data.HeaderWidth - data.HeaderHeight + leftMargin;

            updatePagingAreaSize(gr);

            gr.FillRectangle(Brushes.White, leftMargin, topMargin, data.HeaderWidth, data.HeaderHeight);
            gr.DrawRectangle(black, leftMargin, topMargin, data.HeaderWidth - 1, data.HeaderHeight - 1);
            gr.DrawLine(black, verticalLine1x, topMargin, verticalLine1x, data.HeaderHeight - 1 + topMargin);
            gr.DrawLine(black, verticalLine3x, topMargin, verticalLine3x, data.HeaderHeight - 1 + topMargin);
            gr.DrawLine(black, data.HeaderHeight + leftMargin, data.HeaderHeight / 2 + topMargin, verticalLine3x, data.HeaderHeight / 2 + topMargin);
            gr.DrawLine(black, verticalLine4x, topMargin, verticalLine4x, data.HeaderHeight + topMargin);
            gr.DrawLine(black, verticalLine4x, data.HeaderHeight / 3 + topMargin, data.HeaderWidth - 1 + leftMargin, data.HeaderHeight / 3 + topMargin);
            gr.DrawLine(black, verticalLine4x, data.HeaderHeight * 2 / 3 + topMargin, data.HeaderWidth - 1 + leftMargin, data.HeaderHeight * 2 / 3 + topMargin);
            gr.DrawLine(black, verticalLine5x, data.HeaderHeight / 3 + topMargin, verticalLine5x, data.HeaderHeight * 2 / 3 + topMargin);
        }

        private void updatePagingAreaSize(Graphics gr)
        {
            SizeF pagingAreaSizeF = getPagingAreaWidth(gr);
            if ((verticalLine5x - verticalLine4x) < pagingAreaSizeF.Width)
            {
                int extra = (int)pagingAreaSizeF.Width - (verticalLine5x - verticalLine4x);
                verticalLine4x -= extra;
                verticalLine3x -= extra;
            }
        }

        public void draw(Graphics gr, int leftMargin, int topMargin)
        {

            if (data.landscape) initializeHeader_Landscape(gr, leftMargin, topMargin);
            else initializeHeader_Portrait(gr, leftMargin, topMargin);
            if (data.landscape)
                gr.DrawString("Title:", new Font("Times New Roman", 16), Brushes.Black, verticalLine3x, topMargin);
            else
                gr.DrawString("Title:", new Font("Times New Roman", 16), Brushes.Black, verticalLine1x, data.HeaderHeight / 2 + topMargin);
            gr.DrawString("Project:", new Font("Times New Roman", 16), Brushes.Black, verticalLine1x, topMargin);
            int size;
            for (size = 8; gr.MeasureString("Page: ", new Font("Times New Roman", size)).Height <= data.HeaderHeight * 2 / 9; size++) ;
            size--;
            data.pageNumberFontSize = size;
            int height = (int)gr.MeasureString("Page: ", new Font("Times New Roman", size)).Height;
            Font fnt = new Font("Times New Roman", size);
            gr.DrawString("Page ", fnt, Brushes.Black, verticalLine4x + 1, data.HeaderHeight / 2 - height / 2 + topMargin);
            for (int i = 0; i < data.DrawItems.Count; i++)
                gr.DrawImage(data.DrawItems[i].Image, new Point(data.DrawItems[i].Location.X + leftMargin, data.DrawItems[i].Location.Y + topMargin));//data.DrawItems[i].Show();
            pictureBox1.Image = data.preview;
            previewPanel.Refresh();
        }

        public void DrawBackground(Graphics graphic,Brush brush , Rectangle rectangle)
        {
            graphic.FillRectangle(brush, rectangle);
        }

        public void DrawPageNumber(Graphics g, int margin)
        {
            var size = g.MeasureString(_pagingString, new Font("Times New Roman", data.pageNumberFontSize));
            int height = (int)size.Height;
            int width = (int)size.Width;
            g.DrawString(_pagingString, new Font("Times New Roman", data.pageNumberFontSize), Brushes.Black, verticalLine5x - width, data.HeaderHeight / 2 - height / 2 + margin);
        }

        public void setPagingInfo(int curRow, int curColumn, int totalRow, int totalColumn)
        {
            this._curRow = curRow;
            this._curColumn = curColumn;
            this._totalRow = totalRow;
            this._totalColumn = totalColumn;
            _pagingString = _curRow + "-" + _curColumn + " of " + _totalRow + "-" + _totalColumn + " ";
        }
        private SizeF getPagingAreaWidth(Graphics gr)
        {
            if (String.IsNullOrEmpty(_pagingString) || data.pageNumberFontSize <= 0 || gr == null) return new SizeF(data.HeaderHeight,data.HeaderHeight / 3);

            SizeF numberingSizeF = gr.MeasureString(_pagingString, new Font("Times New Roman", data.pageNumberFontSize));
            SizeF titleSizeF = gr.MeasureString("Page ", new Font("Times New Roman", data.pageNumberFontSize));
            return new SizeF(numberingSizeF.Width + titleSizeF.Width,numberingSizeF.Height + titleSizeF.Height);
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var dialog = new SaveFileDialog();
            dialog.DefaultExt = "ph";
            dialog.ValidateNames = true;
            dialog.Filter = "Print Header File (*.ph)|*.ph";
            var dialogres = dialog.ShowDialog();
            if (dialogres == DialogResult.OK)
            {
                manager.save(dialog.FileName);
                data.FullFileName = dialog.FileName;
            }
        }

        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.DefaultExt = "ph";
            dialog.ValidateNames = true;
            dialog.Filter = "Print Header File (*.ph)|*.ph";
            var dialogres = dialog.ShowDialog();
            if (dialogres == DialogResult.OK)
            {
                manager.load(dialog.FileName);
                data.FullFileName = dialog.FileName;
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (data.FullFileName == null)
                saveAsToolStripMenuItem_Click(sender, e);
            else
                manager.save(data.FullFileName);
        }
    }
}

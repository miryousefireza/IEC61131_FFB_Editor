using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using DXS.PCE.Printing.UI;

namespace DXS.PCE.Printing
{
    public class EditorPrintManager
    {
        public Graphics GraphicsObj { get; set; }
        public HeaderDesigner.HeaderDesigner HeaderDesignerObj { get; set; }
        public HeaderDesigner.HeaderDesigner FooterDesignerObj { get; set; }

        public EditorPrintManager(IPrintable printingEditor)
        {
            PrintingEditor = printingEditor;
            scale = 100;
            margin = 50;
            headerDocMargin = 20;
            PrintPreview = new CustomPrintPreview(this);
        }
        public int scale { get; set; }
        public int margin { get; set; }
        public int headerDocMargin { get; private set; }
        private int _pageVisibleWidth;
        public int PageVisibleWidth { 
            get
            {
                if (PageSetupDialog == null) 
                    return 1000;
                _pageVisibleWidth = ComputeWidth();

                if (PageSetupDialog.PageSettings.Landscape)
                    return ComputeHeight();

                return _pageVisibleWidth;
            }
            private set
            {
                _pageVisibleWidth = value;
            }
        }

        private int ComputeWidth()
        {
            int width = (-2*margin + PageSetupDialog.PageSettings.PaperSize.Width /* / 1.04068117313* 96 / 100*/);
            if (HasHeader && PageSetupDialog.PageSettings.Landscape) width -= (PrintPreview.headerDesigner.HeaderHeight + headerDocMargin);
            if (HasFooter && PageSetupDialog.PageSettings.Landscape) width -= (PrintPreview.footerDesigner.HeaderHeight + headerDocMargin);
            return width;
        }

        private int ComputeHeight()
        {
            int height = (-2 * margin + PageSetupDialog.PageSettings.PaperSize.Height/* / 1.04068117313* 96 / 100*/);
            if (HasHeader && !PageSetupDialog.PageSettings.Landscape) height -= (PrintPreview.headerDesigner.HeaderHeight + headerDocMargin);
            if (HasFooter && !PageSetupDialog.PageSettings.Landscape) height -= (PrintPreview.footerDesigner.HeaderHeight + headerDocMargin);
            return height;
        }

        private int _pageVisibleHeight;
        public int PageVisibleHeight { 
            get
            {
                if (PageSetupDialog == null) 
                    return 750;
                _pageVisibleHeight = ComputeHeight();

                if (PageSetupDialog.PageSettings.Landscape)
                    return ComputeWidth();

                return _pageVisibleHeight;
            }
            private set { _pageVisibleHeight = value; }
        }

        public int getPageWidthInScale()
        {
            return (int) (PageVisibleWidth*(100.0/scale));
        }

        public int getPageHeightInScale()
        {
            return (int)(PageVisibleHeight * (100.0 / scale));
        }

        public CustomPrintPreview PrintPreview
        {
            get;
            internal set;
        }
        public IPrintable PrintingEditor { get; set; }

        internal Image HeaderImage;

        internal bool HasHeader;
        internal bool HasFooter;
        public System.Windows.Forms.PageSetupDialog PageSetupDialog { get; internal set; }

        public void setDocumentName(string name)
        {
            PrintPreview.Document.DocumentName = name;
        }

        public void ShowPrintPreview()
        {
            if (PrintingEditor == null)
                return;
            if (PrintPreview == null)
                PrintPreview = new CustomPrintPreview(this);
            PrintPreview.ShowDialog();

        }
/*
        internal List<Rectangle> SplitForPrinting(Size size)
        {
            var list = new List<Rectangle>();
            if (PageSetupDialog.PageSettings.Landscape)
            {
                var temp = PageVisibleWidth;
                PageVisibleWidth = PageVisibleHeight;
                PageVisibleHeight = temp;
            }
            Rectangle rect = new Rectangle(0, 0, PageVisibleWidth, PageVisibleHeight);
            while (true)
            {
                if (rect.X + PageVisibleWidth > size.Width) rect.Width = size.Width - rect.X;
                if (rect.Y + PageVisibleHeight > size.Height) rect.Height = size.Height - rect.Y;
                list.Add(new Rectangle(rect.Location, rect.Size));

                rect.X += PageVisibleWidth;
                if (rect.X >= size.Width)
                {
                    rect.X = 0;
                    rect.Y += PageVisibleHeight;

                    if (rect.Y >= size.Height)
                        break;
                }
                rect.Width = PageVisibleWidth;
                rect.Height = PageVisibleHeight;
            }
            return list;
        }
*/
        // -1.3 -> -2
        // -1.0 -> -1
        // +2.3 -> +3
        private int getIntegerAwayFromZero(double num)
        {
            if (num >= 0)
                return (int)Math.Ceiling(num);

            return (int)-Math.Ceiling(Math.Abs(num));
        }

        internal List<Rectangle> SplitForPrinting(Size size)
        {
            var list = new List<Rectangle>();

            Rectangle rec = new Rectangle(new Point(0, 0), new Size(getPageWidthInScale(), getPageHeightInScale()));

            while (true)
            {
                list.Add(new Rectangle(rec.Location, rec.Size));

                rec.X += getPageWidthInScale();
                if (rec.X >= size.Width)
                {
                    rec.X = 0;
                    rec.Y += getPageHeightInScale();

                    if (rec.Y >= size.Height)
                        break;
                }
            }

            return list;
        }

        public void DrawMarginBackground()
        {
            DrawLeftRightMarginBackground();
            DrawHeaderBackground();
            DrawFooterBackground();
        }

        private void DrawHeaderBackground()
        {
            if (HeaderDesignerObj == null || !HasHeader)
                GraphicsObj.FillRectangle(Brushes.White, new Rectangle(0, 0, PageSetupDialog.PageSettings.PaperSize.Width, margin));
            else
                GraphicsObj.FillRectangle(Brushes.White, new Rectangle(0, 0, PageSetupDialog.PageSettings.PaperSize.Width, HeaderDesignerObj.HeaderHeight + margin + headerDocMargin));
        }

        private void DrawFooterBackground()
        {
            int topMargin = (margin + headerDocMargin) + PageVisibleHeight;
            if (HasHeader)
                topMargin += (HeaderDesignerObj.HeaderHeight + headerDocMargin);

            if (FooterDesignerObj == null || !HasFooter)
                GraphicsObj.FillRectangle(Brushes.White, new Rectangle(0, topMargin - headerDocMargin, PageSetupDialog.PageSettings.PaperSize.Width, PageSetupDialog.PageSettings.PaperSize.Height));
            else
                GraphicsObj.FillRectangle(Brushes.White, new Rectangle(0, topMargin - headerDocMargin, PageSetupDialog.PageSettings.PaperSize.Width, PageSetupDialog.PageSettings.PaperSize.Height));
        }

        private void DrawLeftRightMarginBackground()
        {
            GraphicsObj.FillRectangle(Brushes.White, new Rectangle(0, 0, margin, PageSetupDialog.PageSettings.PaperSize.Height));
            GraphicsObj.FillRectangle(Brushes.White, new Rectangle(margin + PageVisibleWidth, 0, PageSetupDialog.PageSettings.PaperSize.Width, PageSetupDialog.PageSettings.PaperSize.Height));
        }

        public void PreDispose()
        {
            if (PrintPreview != null)
                PrintPreview.PreDispose();
            PrintPreview = null;
            PrintingEditor = null;
        }

    }
}

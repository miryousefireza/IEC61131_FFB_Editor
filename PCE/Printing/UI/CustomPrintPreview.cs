using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Printing.UI
{
    public partial class CustomPrintPreview : PrintPreviewDialog
    {
        public List<Rectangle> printPages;
        private PrintPreviewControl prntControl = new PrintPreviewControl();
        private static int currentPage;
        private int PageCount;
        private IPrintable owner;
        private bool isRefresh = false;
        public HeaderDesigner.HeaderDesigner headerDesigner;
        public HeaderDesigner.HeaderDesigner footerDesigner;
        public EditorPrintManager PrintManager { get; set; }
        

        private ToolStripSplitButton headerSpliter;
        private ToolStripSplitButton footerSpliter;
        private const string ICON_PATH = @"Icons\";

        private const string FOOTER_DESIGNER_DISABLE = "FooterDesigner_Disable.ico";
        private const string FOOTER_DESIGNER = "FooterDesigner.ico";
        private const string FOOTER_REMOVER = "FooterRemover.ico";

        private const string HEADER_DESIGNER_DISABLE = "headerdesigner_Disable.ico";
        private const string HEADER_DESIGNER = "headerdesigner.ico";
        private const string HEADER_REMOVER = "HeaderRemover.ico";

        public CustomPrintPreview(EditorPrintManager printManager)
        {
            InitializeComponent();
            PrintManager = printManager;
            this.owner = owner;
            Document = new PrintDocument();
            prntControl.Zoom = 0.5;
            prntControl.UseAntiAlias = true;
            prntControl.Width = 800;
            prntControl.Height = 800;
            Document.PrintPage += Document_PrintPage;
            Document.BeginPrint += Document_BeginPrint;
            initializeButtons();
            pageSetupDialog1.Document = Document;
            printDialog1.Document = Document;
            prntControl.Document = Document;
            printManager.PageSetupDialog = pageSetupDialog1; 
            //printManager.PrintDialog = printDialog1;

            pageSetupDialog1.EnableMetric = false; //*important: set EnableMetric to false to use Hundredth-of-inches unit
        }


        private void scaleTextBox_KeyDown(object sender, KeyEventArgs keyEventArgs)
        {
            if ( keyEventArgs.KeyCode == Keys.Enter)
            {
                int val;
                if (!int.TryParse(((ToolStripComboBox)sender).Text, out val))
                {
                    DialogManager.ShowInfo("Please enter a scale in the right format!", "Scale");
                    return;
                }
                if (val < 5 || val > 1000)
                {
                    DialogManager.ShowInfo("Please enter a number between 5 and 1000!", "Scale");
                    return;
                }
                PrintManager.scale = val;
                refreshWholePages();
            }
        }

        private void scaleComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToolStripComboBox senderCombo = (ToolStripComboBox) sender;
            string strItem = (string)senderCombo.SelectedItem;
            int intValue;
            if (!int.TryParse(strItem, out intValue))
                return;
            PrintManager.scale = intValue;
            refreshWholePages();
        }

        private void initializeButtons()
        {
            var printerSetupBtn = new ToolStripButton();
            var pageSetupButton = new ToolStripButton();
            var headerDesignButton = new ToolStripButton();
            var footerDesignButton = new ToolStripButton();
            var headerRemoverButton = new ToolStripButton();
            var footerRemoverButton = new ToolStripButton();
            var scaleComboBox = new ToolStripComboBox();
            var ScaleLabel = new ToolStripLabel();
            var RegenPrev = new ToolStripButton();
            Type T = typeof(PrintPreviewDialog);
            FieldInfo fi = T.GetField("toolStrip1", BindingFlags.Instance | BindingFlags.NonPublic);
            ToolStrip toolStrip1 = (ToolStrip)fi.GetValue(this);

            Image image;
            /**************** Printer Setup ****************/
            printerSetupBtn.ToolTipText = "Printer Setup...";
            printerSetupBtn.Click += prntSetupBtn_Click;
            
            image = IconManager.GetImage(ICON_PATH + "printer.ico",false);
            if (image != null) printerSetupBtn.Image = image;
            else printerSetupBtn.ImageIndex = 0;


            /***************** Page Setup *****************/
            pageSetupButton.ToolTipText = "Page Setup...";
            pageSetupButton.Click += pageSetupButton_Click;

            image = IconManager.GetImage(ICON_PATH + "ST.ico",false);
            if (image != null) pageSetupButton.Image = image;
            else pageSetupButton.ImageIndex = 0;


            /*********** Initialize scale combobox ***********/
            ScaleLabel.Text = "Scale(%):";
            ScaleLabel.Tag = scaleComboBox;


            scaleComboBox.Items.Add("10");
            scaleComboBox.Items.Add("50");
            scaleComboBox.Items.Add("100");
            scaleComboBox.Items.Add("120");
            scaleComboBox.Items.Add("150");
            scaleComboBox.Items.Add("200");
            scaleComboBox.Items.Add("1000");
            
            scaleComboBox.FlatStyle = FlatStyle.System;

            scaleComboBox.Width = 50;
            scaleComboBox.Font = new Font("Microsoft Sans Serif", 7.5F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(178)));
            scaleComboBox.AutoSize = false;


            if (PrintManager != null)
                scaleComboBox.Text = PrintManager.scale.ToString();
            else
                scaleComboBox.SelectedIndex = 2;            
            

            scaleComboBox.KeyDown += new KeyEventHandler(scaleTextBox_KeyDown);
            scaleComboBox.SelectedIndexChanged += new EventHandler(scaleComboBox_SelectedIndexChanged);
            

            /***************** Header Designer *****************/
            Image headerImage = IconManager.GetImage(ICON_PATH + HEADER_DESIGNER,false);
            if (headerImage != null) headerDesignButton.Image = headerImage;
            else headerDesignButton.ImageIndex = 0;

            headerDesignButton.ToolTipText = "Design Header";
            headerDesignButton.Text = "Design Header";
            headerDesignButton.Click += headerDesignButton_Click;


            /***************** Header Remover *****************/
            Image headerRemoverImage = IconManager.GetImage(ICON_PATH + HEADER_REMOVER, false);
            if (headerRemoverImage != null) headerRemoverButton.Image = headerRemoverImage;
            else headerRemoverButton.ImageIndex = 0;

            headerRemoverButton.ToolTipText = "Remove Header";
            headerRemoverButton.Text = "Remove Header";
            headerRemoverButton.Click += removeHeader_Click;

            /***************** Header Spliter *****************/
            headerSpliter = new ToolStripSplitButton("Header");

            string headerSpliterIcon = (PrintManager.HasHeader) ? HEADER_DESIGNER : HEADER_DESIGNER_DISABLE;
            Image headerSpliterImage = IconManager.GetImage(ICON_PATH + headerSpliterIcon,false);
            if (headerSpliterImage != null) headerSpliter.Image = headerSpliterImage;
            else headerSpliter.ImageIndex = 0;

            headerSpliter.ButtonClick += headerDesignButton_Click;
            headerSpliter.TextAlign = ContentAlignment.MiddleLeft;
            headerSpliter.DropDown.AutoSize = true;

            headerSpliter.DropDown.Items.Add(headerDesignButton.Text, headerDesignButton.Image, new EventHandler(headerDesignButton_Click));
            headerSpliter.DropDown.Items.Add(headerRemoverButton.Text, headerRemoverButton.Image, new EventHandler(removeHeader_Click));
            


            /***************** Footer Designer *****************/
            Image footerImage = IconManager.GetImage(ICON_PATH + FOOTER_DESIGNER,false);
            if (footerImage != null) footerDesignButton.Image = footerImage;
            else footerDesignButton.ImageIndex = 0;

            footerDesignButton.ToolTipText = "Design Footer";
            footerDesignButton.Text = "Design Footer";
            footerDesignButton.Click += footerDesignButton_Click;


            /***************** Footer Remover *****************/
            Image footerRemoverImage = IconManager.GetImage(ICON_PATH + FOOTER_REMOVER, false);
            if (footerRemoverImage != null) footerRemoverButton.Image = footerRemoverImage;
            else footerRemoverButton.ImageIndex = 0;

            footerRemoverButton.ToolTipText = "Remove Footer";
            footerRemoverButton.Text = "Remove Footer";
            footerRemoverButton.Click += removeFooter_Click;

            /***************** Footer Spliter *****************/
            footerSpliter = new ToolStripSplitButton("Footer");

            string footerSpliterIcon = (PrintManager.HasFooter) ? FOOTER_DESIGNER : FOOTER_DESIGNER_DISABLE;
            Image footerSpliterImage = IconManager.GetImage(ICON_PATH + footerSpliterIcon,false);
            if (footerSpliterImage != null) footerSpliter.Image = footerSpliterImage;
            else footerSpliter.ImageIndex = 0;

            footerSpliter.ButtonClick += footerDesignButton_Click;
            footerSpliter.DropDown.AutoSize = true;

            footerSpliter.DropDown.Items.Add(footerDesignButton.Text, footerDesignButton.Image, new EventHandler(footerDesignButton_Click));
            footerSpliter.DropDown.Items.Add(footerRemoverButton.Text, footerRemoverButton.Image, new EventHandler(removeFooter_Click));

            /*********** Refresh ***********/
            RegenPrev.ToolTipText = "Refresh";
            RegenPrev.Click += RegenPrev_Click;
            Image refreshImage = IconManager.GetImage(ICON_PATH + "refresh.ico",false);
            if (refreshImage != null) RegenPrev.Image = refreshImage;
            else RegenPrev.ImageIndex = 0;

            /*********** Adding Items to ToolStrip ***********/
            toolStrip1.Items.Add(pageSetupButton);
            toolStrip1.Items.Add(printerSetupBtn);

            toolStrip1.Items.Add(new ToolStripSeparator());
            toolStrip1.Items.Add(headerSpliter);
            toolStrip1.Items.Add(footerSpliter);

            toolStrip1.Items.Add(new ToolStripSeparator());
            toolStrip1.Items.Add(ScaleLabel);
            toolStrip1.Items.Add(scaleComboBox);

            toolStrip1.Items.Add(new ToolStripSeparator());
            toolStrip1.Items.Add(RegenPrev);
        }

        void RegenPrev_Click(object sender, EventArgs e)
        {
            refreshWholePages();
        }

        private void refreshWholePages()
        {
            isRefresh = true;
            PrintPreviewControl.InvalidatePreview();

        }

        void removeHeader_Click(object sender, EventArgs e)
        {
            isRefresh = true;
            if (!PrintManager.HasHeader) return;

            PrintManager.HasHeader = false;
            Image image = IconManager.GetImage(ICON_PATH + HEADER_DESIGNER_DISABLE,false);
            if (image != null) headerSpliter.Image = image;
            else headerSpliter.ImageIndex = 0;

            PrintPreviewControl.InvalidatePreview();
        }

        private void removeFooter_Click(object sender, EventArgs e)
        {
            isRefresh = true;
            if (!PrintManager.HasFooter) return;

            PrintManager.HasFooter = false;
            Image image = IconManager.GetImage(ICON_PATH + FOOTER_DESIGNER_DISABLE,false);
            if (image != null) footerSpliter.Image = image;
            else footerSpliter.ImageIndex = 0;

            PrintPreviewControl.InvalidatePreview();
        }

        void headerDesignButton_Click(object sender, EventArgs e)
        {
            isRefresh = true;
            var width = PrintManager.PageVisibleWidth;
            if (headerDesigner == null)
                headerDesigner = new HeaderDesigner.HeaderDesigner(width, pageSetupDialog1.PageSettings.Landscape);
            headerDesigner.ShowDialog();

            PrintManager.HasHeader = true;
            Image image = IconManager.GetImage(ICON_PATH + HEADER_DESIGNER,false);
            if (image != null) headerSpliter.Image = image;
            else headerSpliter.ImageIndex = 0;

            PrintPreviewControl.InvalidatePreview();
        }

        private void footerDesignButton_Click(object sender, EventArgs e)
        {
            isRefresh = true;
            var width = PrintManager.PageVisibleWidth;
            if (footerDesigner == null)
                footerDesigner = new HeaderDesigner.HeaderDesigner(width, pageSetupDialog1.PageSettings.Landscape);
            footerDesigner.ShowDialog();

            PrintManager.HasFooter = true;
            Image image = IconManager.GetImage(ICON_PATH + FOOTER_DESIGNER,false);
            if (image != null) footerSpliter.Image = image;
            else footerSpliter.ImageIndex = 0;

            PrintPreviewControl.InvalidatePreview();
        }

        void pageSetupButton_Click(object sender, EventArgs e)
        {
            isRefresh = true;
            pageSetupDialog1.Document = Document;
            pageSetupDialog1.ShowDialog();
            PrintPreviewControl.InvalidatePreview();
            MainManager.Instance.UpdatePageBreakVisibility();
            
        }
        void Document_BeginPrint(object sender, PrintEventArgs e)
        {
            refreshHeaderAndFooter();
            PrintManager.HeaderDesignerObj = headerDesigner;
            PrintManager.FooterDesignerObj = footerDesigner;


            PrintManager.PrintingEditor.BeforePrint(isRefresh);
            isRefresh = false;
            currentPage = 0;
            printPages = PrintManager.SplitForPrinting(PrintManager.PrintingEditor.getWholePrintSize(PrintManager.scale));
            _numberOfRows = getNumberOfRows(printPages);
            _numberOfColumns = printPages.Count / _numberOfRows;
        }

        private int _numberOfRows;
        private int _numberOfColumns;
        private int _currentColumn;
        private int _currentRow;

        private void UpdatePagingInfo()
        {
            PageCount = printPages.Count;
            _currentRow = (int)Math.Ceiling((float)(currentPage + 1) / _numberOfColumns);
            int remain = (currentPage + 1) % _numberOfColumns;
            _currentColumn = remain != 0 ? remain : _numberOfColumns;   
        }

        void Document_PrintPage(object sender, PrintPageEventArgs e)
        {
            UpdatePagingInfo();

            /* e.Graphics will change in DrawPartialOn() method,
             * therfor we should use Save() and Restore() method to restor to last state of graphic */
            GraphicsState state = e.Graphics.Save();

            PrintManager.GraphicsObj = e.Graphics;
            if (!PrintManager.HasHeader)
                PrintManager.PrintingEditor.DrawPartialOn(e.Graphics, printPages[currentPage], true, new Point(PrintManager.margin, PrintManager.margin), PrintManager.scale / (float)100);
            else
                PrintManager.PrintingEditor.DrawPartialOn(e.Graphics, printPages[currentPage], true, new Point(PrintManager.margin, headerDesigner.HeaderHeight + PrintManager.headerDocMargin + PrintManager.margin), PrintManager.scale / (float)100);

            
            e.Graphics.Restore(state);  // important



            if (PrintManager.HasHeader)
            {
                headerDesigner.setPagingInfo(_currentRow, _currentColumn, _numberOfRows, _numberOfColumns);
                headerDesigner.Draw(e.Graphics, PrintManager.margin, PrintManager.margin);
                headerDesigner.DrawPageNumber(e.Graphics, PrintManager.margin);
            }

            if (PrintManager.HasFooter)
            {
                int topMargin = (PrintManager.margin + PrintManager.headerDocMargin) + PrintManager.PageVisibleHeight;
                if(PrintManager.HasHeader)
                    topMargin += (headerDesigner.HeaderHeight + PrintManager.headerDocMargin);

                footerDesigner.Draw(e.Graphics, PrintManager.margin,topMargin);
            }

            ++currentPage;
            e.HasMorePages = (currentPage < PageCount);
        }



        private int getNumberOfRows(List<Rectangle> printPages)
        {
            int numberOfRows = 0;
            foreach (Rectangle page in printPages)
                if (page.X == 0) numberOfRows++;

            return numberOfRows;
        }

        private void refreshHeaderAndFooter()
        {
            if (headerDesigner != null)
            {
                headerDesigner.Landscape = pageSetupDialog1.PageSettings.Landscape;
                headerDesigner.HeaderWidth = PrintManager.PageVisibleWidth;// pageSetupDialog1.PageSettings.Landscape ? pageSetupDialog1.PageSettings.PaperSize.Height - 2 * PrintManager.margin : pageSetupDialog1.PageSettings.PaperSize.Width - 2 * PrintManager.margin;
            }
            if (footerDesigner != null)
            {
                footerDesigner.Landscape = pageSetupDialog1.PageSettings.Landscape;
                footerDesigner.HeaderWidth = PrintManager.PageVisibleWidth;// pageSetupDialog1.PageSettings.Landscape ? pageSetupDialog1.PageSettings.PaperSize.Height - 2 * PrintManager.margin : pageSetupDialog1.PageSettings.PaperSize.Width - 2 * PrintManager.margin;
            }
        }
        private void prntSetupBtn_Click(object sender, EventArgs e)
        {
            isRefresh = true;
            printDialog1.Document = Document;
            printDialog1.ShowDialog();
            PrintPreviewControl.InvalidatePreview();
        }

        public Image HeaderImage
        {
            get
            {
                if (PrintManager != null)
                    return PrintManager.HeaderImage;
                return null;
            }
            set
            {
                if (PrintManager == null)
                    return;

                PrintManager.HeaderImage = value;
            }
        }

        public void PreDispose()
        {
            Document.PrintPage -= Document_PrintPage;
            Document.BeginPrint -= Document_BeginPrint;
        }

    }
}

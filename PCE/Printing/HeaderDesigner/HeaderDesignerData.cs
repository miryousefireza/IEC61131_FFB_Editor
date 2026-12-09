using System.Collections.Generic;
using System.Drawing;

namespace DXS.PCE.Printing.HeaderDesigner
{
    public class HeaderDesignerData
    {
        public bool landscape;
        public List<DrawingItem> DrawItems = new List<DrawingItem>();
        public DrawingItem typeItem;
        public Image preview;
        public int pageNumberFontSize { get; set; }
        public Font currentFont;
        private int headerWidth;
        public string FullFileName;
        public int HeaderWidth
        {
            get { return headerWidth; }
            set
            {
                headerWidth = value;
                HeaderHeight = landscape ? (int)(value / 11.5) : (int)(value / 7.5);
                preview = new Bitmap(HeaderWidth, HeaderHeight);
                if (WidthChanged != null) WidthChanged();
            }
        }
        public int HeaderHeight { get; private set; }

        public delegate void HeaderWidthChangedHandler();

        public event HeaderWidthChangedHandler WidthChanged;

        public HeaderDesignerData(int headerWidth, bool landscape)
        {
            HeaderWidth = headerWidth;
            this.landscape = landscape;
            preview = new Bitmap(HeaderWidth, HeaderHeight);
        }
    }
}

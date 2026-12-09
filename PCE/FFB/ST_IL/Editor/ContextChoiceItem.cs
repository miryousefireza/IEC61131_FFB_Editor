using System.Drawing;

namespace DXS.PCE.FFB.ST_IL.Editor
{
    public class ContextChoiceItem
    {
        private string _itemdesc;
        private string _itemtext;
        private Color backColor;
        private Color foreColor;
        private string imageKey;
        private string text;
        private string toolTip;
        private bool visible;

        public ContextChoiceItem(string pText, string pToolTip)
        {
            text = pText;
            toolTip = pToolTip;
        }

        public string Text
        {
            get { return text; }
        }

        public Color ForeColor
        {
            get { return foreColor; }
            set { foreColor = value; }
        }

        public Color BackColor
        {
            get { return backColor; }
            set { backColor = value; }
        }

        public string ToolTip
        {
            get { return toolTip; }
        }

        /// <summary>
        /// Stable semantic icon key. The UI adapter resolves this key to a vendor- or
        /// platform-specific image when presenting the completion item.
        /// </summary>
        public string ImageKey
        {
            get { return imageKey; }
            set { imageKey = value; }
        }

        public bool Visible
        {
            get { return visible; }
            set { visible = value; }
        }

        public string Itemtext
        {
            get { return _itemtext; }
            set { _itemtext = value; }
        }

        public string Itemdesc
        {
            get { return _itemdesc; }
            set { _itemdesc = value; }
        }
        public override bool Equals(object obj)
        {
            return this.Itemtext.Equals(((ContextChoiceItem) obj).Itemtext);
        }
    }
}
using System.ComponentModel;

namespace DXS.PCE.Main.Error
{
    public enum ErrorListType
    {
        Error,//do not remove the order of this types,this order is used for showing image of each type
        Info,
        Warn
       
    }

    public class ErrorListItem
    {
        private string description;
        private int errorCode;
        private string item;
        private string device;
        private object owner;
        private string source;
        private ErrorListType type;

        public ErrorListItem()
        {
        }

        public string Item
        {
            get { return item; }
            set { item = value; }
        }


        public ErrorListType Type
        {
            get { return type; }
            set { type = value; }
        }

        public int ErrorCode
        {
            get { return errorCode; }
            set { errorCode = value; }
        }

        public string Source
        {
            get { return source; }
            set { source = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }
        
        public string Device
        {
            get { return device; }
            set { device = value; }
        }

        public object Owner
        {
            get { return owner; }
            set { owner = value; }
        }

        public virtual void ShowError()
        {
        }
    }

    public class ErrorListViewItem
    {
        [Browsable(false)]
        public object Tag { get; set; }

        [Browsable(false)]
        public int ImageIndex { get; set; }

        public string Icon
        {
            get
            {
                if (ImageIndex == 0)
                    return "Error";
                if (ImageIndex == 1)
                    return "Info";
                if (ImageIndex == 2)
                    return "Warning";
                return "Error";
            }
        }

        public string Type { get; set; }
        
        public string Source { get; set; }

        public string Device { get; set; }

        public string Description { get; set; }



        public ErrorListViewItem(string[] items)
        {
            if (items.Length > 0)
                Type = items[0];
            if (items.Length > 1)
                Source = items[1];
            if (items.Length > 2)
                Description = items[2];
            if (items.Length > 3)
                Device = items[3];
        }

        public ErrorListViewItem()
        {
            
        }
    }
}
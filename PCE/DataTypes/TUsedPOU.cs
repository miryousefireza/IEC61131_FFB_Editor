using DXS.PCE.DataTypes;

namespace DXS.PCE.DataTypes
{
    public class TUsedPOU : object
    {
        public string FFileName = null;
        public string FName = null;
        public PouType FPOUType = PouType.None;

        public string Name
        {
            get { return FName; }
            set { FName = value; }
        }

        public PouType POUType
        {
            get { return FPOUType; }
            set { FPOUType = value; }
        }

        public string FileName
        {
            get { return FFileName; }
            set { FFileName = value; }
        }
    }
}
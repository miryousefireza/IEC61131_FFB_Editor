using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DXS.PCE.Main.Error;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
namespace DXS.PCE.DataTypes.ErrorElements
{
    [Serializable]
    public class DeviceErrorElement : ErrorElementBase
    {
      

        public DeviceErrorElement(string pErrorDescription, DeviceFarinehType deviceFarinehType)
            : base(pErrorDescription)
        {
            DeviceFarinehType = deviceFarinehType;          
        }

       

        public DeviceFarinehType DeviceFarinehType
        {
            get;
            set;
        }

        public override string Device
        {
            get
            {
                if (DeviceFarinehType != null)
                    return DeviceFarinehType.DeviceTag;
                return "";
            }
        }


        public override string ErrorTypeString
        {
            get { return "Device Error"; }
        }

        public override string ToString()
        {
            var col2Str = "";
           
            
            return col2Str;
        }
    }
}

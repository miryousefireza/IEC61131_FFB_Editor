using System;
using DXS.PCE.FFB.FBD;
using DXS.PCE.Main.Error;

namespace DXS.PCE.DataTypes.ErrorElements
{
    /// <summary>
    /// Summary description for Errors.
    /// </summary>
    [Serializable]
    public abstract class EditorErrorElementBase:ErrorElementBase
    {
        protected EditorErrorElementBase(string pErrorDescription,Body pBody):base(pErrorDescription)
        {
            ErrorWarningType = ErrorWarningTypeEnum.Error;
            Description = pErrorDescription;
            Body = pBody;
        }

        public abstract ProgrammingToolsElement Element { get; set; }

        public override string Device
        {
            get
            {
                var deviceBlock = Element as FbdDeviceBlock;
                if(deviceBlock != null && deviceBlock.DeployedOnDevice != null)
                    return deviceBlock.DeployedOnDevice.DeviceTag;
                return base.Device;
            }
        }

        public static ErrorListItem getErrorListItem(EditorErrorElementBase errorElementBase)
        {
            var e = new ErrorListItem();
            if (errorElementBase == null)
                return null;
            e.Description = errorElementBase.Description;
            e.Item = "Error in \"" + errorElementBase.Element.ToString() + "\"";
            e.Source = errorElementBase.Element != null ? errorElementBase.Element.ParentBody.BodyName : "";
            e.Type = ErrorListType.Error;
            e.Owner = errorElementBase;
            e.Device = errorElementBase.Device;
            return e;
        }

    }
}
using System;
using DXS.PCE.Main.Error;

namespace DXS.PCE.DataTypes.ErrorElements
{
    public enum ErrorWarningTypeEnum
    {
        Error   = 0 ,
        Warning = 1
    }
    /// <summary>
    /// Summary description for Errors.
    /// </summary>
    [Serializable]
    public abstract class ErrorElementBase
    {
        protected ErrorElementBase(string pErrorDescription)
        {
            ErrorWarningType = ErrorWarningTypeEnum.Error;
            Description = pErrorDescription;
        }

        public ErrorWarningTypeEnum ErrorWarningType { get; set; }

        public string Description { get; set; }
        public virtual string Device { get { return ""; } }
        public Body Body { get; set; }
        public abstract string ErrorTypeString { get; }

    }
}
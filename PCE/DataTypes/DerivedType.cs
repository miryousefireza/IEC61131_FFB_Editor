using System;
using System.Xml;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Represents the base type for "ARRAY,Derived,Enum,Struct,SubRangeSigned, SubRangeUnsiged" similar to PLCOpen definition
    /// </summary>
    [Serializable]
    public abstract class DerivedType : BaseType
    {
    }
}
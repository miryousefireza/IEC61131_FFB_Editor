using System;
using System.Xml;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Summary description for Types.
    /// </summary>
    [Serializable]
    public class Types
    {
        //public Types(BlockDepository BlockDepository)
        //{
        //    this._BlockDepository = BlockDepository;
        //}

        internal static string pouFileExtension = ".pou";
        private static string projectFileExtension = ".prj";

        public DataTypeCollection DataTypes
        {
            get { return TypeManager.Instance.DataTypes; }
        }

        //private DataTypeCollection dataTypes = new DataTypeCollection();
        //private POUCollection pous = new POUCollection();

        //public POUCollection Pous
        //{
        //    get { return pous; }
        //    set { pous = value; }
        //}

        //public DataTypeCollection DataTypes
        //{
        //    get { return dataTypes; }
        //    set { dataTypes = value; }
        //}

        //public Types(DataTypeCollection dataTypes, POUCollection pouCollection)
        //{
        //    this.dataTypes = dataTypes;
        //    this.pous = pouCollection;

        //}

        //public DataType GetType(string typeName)
        //{
        //    if ( DataTypes != null && DataTypes.Count > 0)
        //        foreach (DataType type in DataTypes)
        //            if ( type.Name == typeName)
        //                return type;

        //    return null;
        //}

        //public POU GetPou(string pouName , PouType pouType)
        //{
        //    if ( Pous != null && Pous.Count > 0)
        //        foreach (POU pou in pous)
        //            if( pou.Name == pouName && pou.PouType == pouType )			
        //                return pou;

        //    return null;
        //}

        //public POU GetPou(string pouName , string  pouType)
        //{
        //    if ( Pous != null && Pous.Count > 0)
        //        foreach (POU pou in pous)
        //            if( pou.Name == pouName && pou.PouType.ToString().ToUpper() == pouType.ToUpper() )			
        //                return pou;

        //    return null;
        //}

        public static string ProjectFileExtension
        {
            get { return projectFileExtension; }
            set { projectFileExtension = value; }
        }

        public static string PouFileExtension
        {
            get { return pouFileExtension; }
            set { pouFileExtension = value; }
        }
    }
}
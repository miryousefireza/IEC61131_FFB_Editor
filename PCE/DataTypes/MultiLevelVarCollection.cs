using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;
using DXS.PCE.DataTypes.ParamDisplayTypes;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// VariableBase collection, VariableCollection,AccessVarCollection and FBInstanceCollection are inheritors of this class
    /// </summary>
    [Serializable]
    public class MultilevedVarCollection : VarCollection
    {
        public MultilevedVarCollection(VariableManagerBase pParent, VariableClass pVarClass) : base(pParent, pVarClass)
        {
        }

        public MultilevedVarCollection(VariableManagerBase pParent, XmlNode parentNode, VariableClass pVarClass) : base(pParent, parentNode, pVarClass)
        {
        }

        public MultilevedVarCollection(object pParent, VariableClass pVariableClass) : base(pParent, pVariableClass)
        {
        }

        public MultilevedVarCollection(Struct pParent) : base(pParent)
        {
        }

        public virtual void Add(VarCollection variables)
        {
            foreach (VariableBase v in variables)
               //if (FindVariableByFullName(v.Name) == null) // ke840828
                Add(v);
        }
    }
}

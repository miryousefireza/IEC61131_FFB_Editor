using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.ProjectExplorer.Searcher
{
    class SearchedPinItem : SearchedProjectItem
    {
        private readonly VariableBase variable;
        private readonly FbdFunctionFunctionBlockBase fbBase;

        public SearchedPinItem(VariableBase variable, FbdFunctionFunctionBlockBase fbBase, XmlTreeNode relatedNode) 
            : base(relatedNode, new [] { "Name",  "Path", "Type", "Class"})
        {
            this.variable = variable;
            this.fbBase = fbBase;
            values = new [] 
                {variable.Name, relatedNode.FullPath + ":" + fbBase.Name, variable.TypeName, BaseTypes.VariableClassToString(variable.VarClass)
                };
        }

        public FBDPin getRelatedFBDPin()
        {
            GoFunctionFunctionBlockBase goFunctionBlock = fbBase.RelatedGoFunctionFunctionBlock;
            if (goFunctionBlock != null && goFunctionBlock.getPinViewByName(variable.Name) != null)
                return goFunctionBlock.getPinViewByName(variable.Name).FbdPin;
            return null;
        }

        public override void showSelf()
        {
            MainManager.Instance.OpenNodeInEditor(relatedNode);
            fbBase.ShowPin(variable.Name);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj)) return true;
            if (!(obj is SearchedPinItem)) return false;
            var newpin = obj as SearchedPinItem;
            return variable.Equals(newpin.variable) && fbBase.Equals(newpin.fbBase);
        }
    }
}

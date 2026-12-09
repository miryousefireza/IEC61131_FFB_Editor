using System;
using System.Collections.Generic;
using System.ComponentModel;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.DataTypes
{
    [Serializable]
    public abstract class GraphicalEditorElement : ProgrammingToolsElement
    {
        public abstract int LocalId { get; set; }
        [Browsable(false)]
        public abstract string Name { get; set; }

        public virtual List<SearchedProjectItem> Find(string txt, string type, string devClass, SearchArg arg,
                                                      XmlTreeNode relatedNode)
        {
            return null;
        }
        public abstract void ApplyRenameVariable(string oldVarName, string NewVarName, CompositeUndoRedoAction compAction);
        public abstract void ApplyRemoveVariable(string varName, CompositeUndoRedoAction compAction);
        public abstract void ApplyAddVariable(string varName, CompositeUndoRedoAction compAction);
        public abstract void AddImplicitVariables(VariableManager variableManager);
        public abstract void AddImplicitVariables();
        public abstract void RemoveImplicitVariables();

        public abstract void DoBeforeDelete();
        public abstract void AttachTo(IContainerElement fbd, AttachType attachType);        
        public abstract void Detach();
    }

    public enum AttachType
    {
        None,
        LoadElement,
        OpenCloaseEditor,
        AddRenameInteractive,
        UndoRedo,
        Copy,
        Paste

    }
}

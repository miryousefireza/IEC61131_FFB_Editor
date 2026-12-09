using System;
using DXS.PCE.DataTypes;
using DXS.PCE.UndoRedo;
using DXS.PCE.Versioning;

namespace DXS.PCE.VariableManagement
{
    [Serializable]
    public class InstanceVariableManager : VariableManager
    {
        [NonSerialized]
        private UndoRedoStack undoManager;

        public UndoRedoStack UndoManager
        {
            get { return undoManager; }
            set { undoManager = value; }
        }

        public InstanceVariableManager(IVariableManagerContainer variableManagerContainer, VariableManagerType vmType) : base(variableManagerContainer, vmType)
        {
            Initialize();
        }

        public InstanceVariableManager(IVariableManagerContainer variableManagerContainer) : base(variableManagerContainer)
        {
            Initialize();
        }

        private void Initialize()
        {
            try
            {
                if (undoManager == null && VariableManagerContainer!=null)
                {
                    undoManager = new InstanceVarMgrUndoManager(((FBInstance)VariableManagerContainer).Name);
                    version = new PartialVersion();
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }
    }
}

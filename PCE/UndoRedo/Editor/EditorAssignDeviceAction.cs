using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFD;
using DXS.PCE.Interfaces;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
using DXS.PCE.UndoRedo.VariableTree;

namespace DXS.PCE.UndoRedo.Editor
{
    public class EditorAssignDeviceAction : SingleUndoRedoAction, ILogicalAction, IVariableAction, IForceRefreshScheduleAction
    {
        private FbdFunctionBlock fbdFunctionBlock;

        public FbdFunctionBlock FbdFunctionBlock
        {
            get { return fbdFunctionBlock; }
        }

        private DeviceFarinehType prevDevice;
        private DeviceFarinehType newDevice;

        public EditorAssignDeviceAction(IUndoRedoStack stack, IUndoable owner, FbdFunctionBlock fbdFunctionBlock,
                                        DeviceFarinehType prevDevice)
            : base(stack, owner)
        {
            this.fbdFunctionBlock = fbdFunctionBlock;
            this.prevDevice = prevDevice;
            newDevice = fbdFunctionBlock.DeployedOnDevice;
            ((GoFBDEditorFF) owner).Body.AddToChangedBlocks(fbdFunctionBlock);
        }

        public override string Description
        {
            get { return "Assign Device"; }
        }

        public override void Undo()
        {
           
        }

        public override void Redo()
        {
            
        }

        public override void finalize()
        {
        }

    }
}
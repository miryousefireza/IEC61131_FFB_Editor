using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Interfaces;

namespace DXS.PCE.UndoRedo.Editor
{
    class EditorRelinkAction : SingleUndoRedoAction, ILogicalAction

    {
        private GoFbdLink goLink;
        private FbdOutputPin oldSource, curSource;
        private FbdInputPin oldDest, curDest;
        public EditorRelinkAction(IUndoRedoStack stack, IUndoable owner, GoFbdLink link, FbdOutputPin oldSource, FbdInputPin oldDes)
            : base(stack, owner)
        {
            goLink = link;
            curSource = link.FbdLink.SourceConnection;
            curDest = link.FbdLink.DestinationConnection;
            this.oldSource = oldSource;
            this.oldDest = oldDes;
        }

        public override string Description
        {
            get { return "Relink"; }
        }

        public override void Undo()
        {
            goLink.FbdLink.Remove();
            goLink.FbdLink.DestinationConnection = oldDest;
            goLink.FbdLink.SourceConnection = oldSource;
            goLink.FbdLink.UpdateGoLink();
        }

        public override void Redo()
        {
            goLink.FbdLink.Remove();
            goLink.FbdLink.DestinationConnection = curDest;
            goLink.FbdLink.SourceConnection = curSource;
            goLink.FbdLink.UpdateGoLink();
        }

        public override void finalize()
        {
            
        }
    }
}

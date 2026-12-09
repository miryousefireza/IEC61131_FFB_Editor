using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.Interfaces;

namespace DXS.PCE.UndoRedo.Editor
{
    class TextualEditorAction:SingleUndoRedoAction, ILogicalAction
    {
        protected BodyTextual body;

        public TextualEditorAction(BodyTextual body, IUndoRedoStack stack, ITextualEditor owner)
            : base(stack, owner)
        {
            this.body = body;
        }

        public TextualEditorAction(BodyTextual body,ITextualEditor owner) : base(owner)
        {
            this.body = body;
        }

        public override void Undo()
        {
            if (body.Editor!=null)
                (body.Editor).Undo();
        }

        public override void Redo()
        {
            if (body.Editor != null)
                (body.Editor).Redo();
        }

        public override void finalize()
        {
        }

        public override string Description
        {
            get { return "Textual Editor Edit"; }
        }
    }
}

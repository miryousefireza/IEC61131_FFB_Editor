using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.SFC;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.Interfaces;

namespace DXS.PCE.Main
{
    public delegate void InsertError( /*IEditor sender , */ EditorErrorElementBase e);

    public delegate void RemoveError( /*IEditor sender , */ EditorErrorElementBase e);


    public class Page : Form //, IStorable , IEditable, IRedoUndo
    {
        private IEditor _editor;
        private TreeNode relatedTreeNode; //not yet generaly set (only 4 search)

        public override string Text
        {
            get
            {
                return base.Text;
            }
            set
            {
                Main.Migrate.MainManager.WriteInfo("Old page Text=" + Text + ", New Text = " + value);
                base.Text = value;

            }
        }
        public IEditor Editor
        {
            get { return _editor; }
            set
            {
                _editor = value;
                ((Control) _editor).Location = new Point(0, 0);
                ((Control) _editor).Dock = DockStyle.Fill;
                if (_editor is GoFbdEditorBase) //It is for hiding evaluation message of GODiagram
                {
                    ((Control) _editor).Dock = DockStyle.None;
                    ((Control) _editor).Location = new Point(0, 0);
                    ((Control) _editor).Height = ClientSize.Height;
                    ((Control) _editor).Width = ClientSize.Width;
                    ((Control) _editor).Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                }
                Controls.Add((Control) _editor);
                Icon = _editor.Icon;
            }
        }

        public TreeNode RelatedTreeNode
        {
            get
            {
                if (relatedTreeNode == null && Editor != null && 
                    Editor.BodyBase != null && Editor.BodyBase.PouBase != null &&
                    Editor.BodyBase.PouBase.PouFarinehType != null)
                            relatedTreeNode = Editor.BodyBase.PouBase.PouFarinehType.Node;
                return relatedTreeNode;
            }
            set {relatedTreeNode = value;}
        }

        public event TNotifyEvent OnChange;

        public void SetEditorToNull()
        {
            _editor = null;
        }
         
        public Page(){}

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (_editor != null)
                _editor.Dispose();
            _editor = null;
        }
    }
}

using System.Windows.Forms;
using DXS.PCE.Main.Error;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    class AdrConflictErrorItem: ErrorListItem
    {
        private TreeNode src1,src2;

        public TreeNode Src1
        {
            get { return src1; }
            set { src1 = value; }
        }

        public TreeNode Src2
        {
            get { return src2; }
            set { src2 = value; }
        }

        public override void ShowError()
        {
            base.ShowError();
            src1.Checked = true;
            src2.Checked = true;
        }
    }
}

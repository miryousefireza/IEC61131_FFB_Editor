using System;
using System.IO;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Save
{
    public class DeleteFolderSaveAction : DeleteSaveAction
    {
        public DeleteFolderSaveAction(string path) : base(path)
        {
        }

        public override bool DoAction()
        {
            if (!Directory.Exists(path))
            {
                MainManager.WriteError(
                    string.Format(
                        "Trying to delete folder '{0}' failed since the directory does not exist in the destination address.",
                        path));
                return false;
            }
            try
            {
                Directory.Delete(path);
                return true;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }
    }
}

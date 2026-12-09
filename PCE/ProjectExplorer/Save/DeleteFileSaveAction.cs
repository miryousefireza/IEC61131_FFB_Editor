using System;
using System.IO;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Save
{
    public class DeleteFileSaveAction : DeleteSaveAction
    {
        public DeleteFileSaveAction(string path) : base(path)
        {
        }

        public override bool DoAction()
        {
            if (!File.Exists(path))
            {
                MainManager.WriteError(
                    string.Format("Trying to delete '{0}' failed since the Pou does not exist in the specified path.",
                                  path));
                return false;
            }
            try
            {
                File.Delete(path);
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

using System;
using System.IO;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Save
{
    public class AddFolderSaveAction : AddSaveAction
    {
        public AddFolderSaveAction(string path) : base(path)
        {
        }

        public override bool DoAction()
        {
            if (Directory.Exists(path))
            {
                MainManager.WriteError(
                    string.Format(
                        "Trying to create '{0}' failed since there is a folder with the same name in this directory.",
                        path));
                return false;
            }
            try
            {
                Directory.CreateDirectory(path);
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

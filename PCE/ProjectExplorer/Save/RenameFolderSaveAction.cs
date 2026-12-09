using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Save
{
    public class RenameFolderSaveAction : RenameSaveAction
    {
        public RenameFolderSaveAction(string path, string prevLabel) : base(path, prevLabel)
        {
        }

        public override bool DoAction()
        {
            string pathBeforeRename = path.Substring(0, path.LastIndexOf('\\')) + "\\" + prevLabel;
            if (!Directory.Exists(pathBeforeRename))
            {
                MainManager.WriteError(
                    string.Format(
                        "Trying to rename folder '{0}' failed since the folder does not exist in the source address.",
                        path));
                return false;
            }
            if (Directory.Exists(path))
            {
                MainManager.WriteError(
                    string.Format("Trying to rename folder '{0}' to '{1}' failed since a folder with the same name exist in the destination address.", pathBeforeRename, path));
                return false;
            }
            try
            {
                Directory.Move(pathBeforeRename, path);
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

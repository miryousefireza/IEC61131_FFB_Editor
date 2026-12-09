using System;
using System.IO;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Save
{
    public class MoveFolderSaveAction : MoveSaveAction
    {
        public MoveFolderSaveAction(string from, string to) : base(from, to)
        {
        }

        public override bool DoAction()
        {
            if (!Directory.Exists(from))
            {
                MainManager.WriteError(
                    string.Format(
                        "Trying to move '{0}' to '{1}' since the folder does not exist in the source address.", from, to));
                return false;
            }
            if (Directory.Exists(to))
            {
                MainManager.WriteError(
                    string.Format(
                        "Trying to move '{0}' to '{1}' failed since a folder with the same name exists in the destination address.",
                        from, to));
                return false;
            }
            try
            {
                Directory.Move(from, to);
                return true;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e.Message);
                return false;
            }
        }
    }
}

using System;
using System.IO;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Save
{
    public class MoveFileSaveAction : MoveSaveAction
    {
        public MoveFileSaveAction(string from, string to) : base(from, to)
        {
        }

        public override bool DoAction()
        {
            if (!File.Exists(from))
            {
                MainManager.WriteError(
                    string.Format(
                        "Trying to move '{0}' to '{1}' failed since the Pou does not exist in the source address.", from,
                        to));
                return false;
            }
            if (File.Exists(to))
            {
                MainManager.WriteError(
                    string.Format(
                        "Trying to move '{0}' to '{1}' failed since a Pou with the same name already exists in destination address.",
                        from, to));
                return false;
            }
            try
            {
                File.Move(from, to);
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

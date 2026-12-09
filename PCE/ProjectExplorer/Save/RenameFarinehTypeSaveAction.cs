using System;
using System.IO;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;

namespace DXS.PCE.ProjectExplorer.Save
{
    public class RenameFarinehTypeSaveAction : RenameSaveAction
    {
        public bool IsScheduleFile { get; set; }
        public RenameFarinehTypeSaveAction(FarinehType farinehType, string path, string prevLabel) : base(path, prevLabel)
        {
            RenameSubject = farinehType;
        }
        private FarinehType RenameSubject { get; set; }
        public override bool DoAction()
        {
            if (IsScheduleFile)
                return ScheduleRenameDoAction();
            string pathBeforeRename = path.Substring(0, path.LastIndexOf('\\')) + "\\" + prevLabel + ".pou";
                        
            if (!File.Exists(pathBeforeRename) )
            {
                //the file won't necessarily exist, take for instance the case of renaming a pou right after creating it, without saving the project
                MainManager.WriteError(
                    string.Format(
                        "Trying to rename Pou '{0}' failed since the Pou does not exist in the source address.", pathBeforeRename));
                return false;
            }
            if (File.Exists(path) && path.ToUpper() != pathBeforeRename.ToUpper())
            {
                MainManager.WriteError(
                    string.Format(
                        "Trying to rename Pou '{0}' to '{1}' failed since a Pou with the same name already exists in the destination address.",
                        pathBeforeRename, path));
                return false;
            }           
            try
            {
                File.Move(pathBeforeRename, path);
                if (RenameSubject!=null)
                {
                    if (RenameSubject is PouFarinehType)
                    {
                        var pouFarinehType = (PouFarinehType) RenameSubject;
                        if (pouFarinehType.Pou!=null)
                            pouFarinehType.Pou.PouFileName = Path.GetFileName(path);
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        private bool ScheduleRenameDoAction()
        {
            string pathBeforeRename = Path.GetDirectoryName(path);
            pathBeforeRename = Path.Combine(pathBeforeRename, prevLabel + Path.GetExtension(path));
            if (!File.Exists(pathBeforeRename))
            {
                MainManager.WriteError(string.Format("Trying to rename Device Schedule '{0}' failed since the Device Schedule does not exist in the source address.", pathBeforeRename));
                return false;
            }
            if (File.Exists(path) && path.ToUpper() != pathBeforeRename.ToUpper())
            {
                //if editor was open, it save be as new name, so old file deleted
                if (File.Exists(pathBeforeRename))
                {
                    File.Delete(pathBeforeRename);
                    return true;
                }
                else
                    File.Delete(path);
            }
            try
            {
                File.Move(pathBeforeRename, path);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
          
            return true;
        }
    }
}

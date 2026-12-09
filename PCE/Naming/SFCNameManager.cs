using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.SFC;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming.Tools;

namespace DXS.PCE.Naming
{
    public class SFCNameManager : FFBNameManager
    {
        private readonly ManagedNameList actions;
        private readonly ManagedNameList transitions;
        private readonly ManagedNameList sfcElements;

        public SFCNameManager()
        {
            actions = new ManagedNameList(StructureType.TreeNode);
            transitions = new ManagedNameList(StructureType.TreeNode);
            sfcElements = new ManagedNameList(StructureType.Element);
        }

        public override string GetNewName(NamingElementType type, string baseName, List<string> externalList)
        {
            var name = base.GetNewName(type, baseName, externalList);
            if (name == null)
            {
                switch (type)
                {
                    case NamingElementType.Action:
                        name = actions.GetNextAvailableNewName(baseName, externalList);
                        break;
                    case NamingElementType.Transition:
                        name = transitions.GetNextAvailableNewName(baseName, externalList);
                        break;
                    case NamingElementType.SFCElement:
                        name = sfcElements.GetNextAvailableNewName(baseName, externalList);
                        break;
                }
            }
            return name;
        }

        public override bool AddElement(object element)
        {
            bool res = base.AddElement(element);
            try
            {
                if (element is SFCElement)
                {
                    if (element is SFCActionBlock)
                        return sfcElements.Add(((SFCActionBlock) element).ActionBlock, element);
                    if (element is SFCTransitionBlock)
                        return sfcElements.Add(((SFCTransitionBlock) element).Name, element);
                    if (element is SFCStep)
                        return sfcElements.Add(((SFCStep) element).Name, element);
                }

                if (element is SFCAction)
                    return actions.Add(((SFCAction) element).Name, element);

                if (element is Transition)
                    return transitions.Add(((Transition) element).Name, element);
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return res;
        }

        public override bool RemoveElement(object element)
        {
            bool res = base.RemoveElement(element);
            try
            {
                if (element is SFCElement)
                {
                    if (element is SFCActionBlock)
                        return sfcElements.Remove(((SFCActionBlock) element).ActionBlock);
                    if (element is SFCTransitionBlock)
                        return sfcElements.Remove(((SFCTransitionBlock) element).Name);
                    if (element is SFCStep)
                        return sfcElements.Remove(((SFCStep) element).Name);
                }

                if (element is SFCAction)
                    return actions.Remove(((SFCAction) element).Name);

                if (element is Transition)
                    return transitions.Remove(((Transition) element).Name);
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return res;
        }

        public override bool RenameElement(NamingElementType type, string oldName, string newName, object value)
        {
            bool res = base.RenameElement(type, oldName, newName, value);
            try
            {
                if (type == NamingElementType.SFCElement)
                    return sfcElements.Rename(oldName, newName, value);

                if (type == NamingElementType.Action)
                    return actions.Rename(oldName, newName, value);

                if (type == NamingElementType.Transition)
                    return transitions.Rename(oldName, newName, value);
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return res;
        }

        public override bool ElementNameExists(NamingElementType type, string name, object bypassElement)
        {
            if (base.ElementNameExists(type, name, bypassElement))
                return true;
            bool available;
            switch (type)
            {
                case NamingElementType.SFCElement:
                    available = sfcElements.IsAvailable(name);
                    return bypassElement == null ? !available : !available && !bypassElement.Equals(sfcElements[name]);
                case NamingElementType.Action:
                    available = actions.IsAvailable(name);
                    return bypassElement == null
                               ? !available
                               : !available && !bypassElement.Equals(actions[name]);
                case NamingElementType.Transition:
                    available = transitions.IsAvailable(name);
                    return bypassElement == null ? !available : !available && !bypassElement.Equals(transitions[name]);
            }
            return false;
        }

        public override object GetElement(string elemName)
        {
            return base.GetElement(elemName) ?? sfcElements[elemName] ?? actions[elemName] ?? transitions[elemName];
        }

        public override object GetElement(NamingElementType type, string elemName)
        {
            var result = base.GetElement(type, elemName);
            switch (type)
            {
                case NamingElementType.SFCElement:
                    result = sfcElements[elemName];
                    break;
                case NamingElementType.Action:
                    result = actions[elemName];
                    break;
                case NamingElementType.Transition:
                    result = transitions[elemName];
                    break;
            }
            return result;
        }

        public override void ClearAll()
        {

            if (MainManager.LogOnClose)
            {
                MainManager.WriteInfo("Starting FFBNameManager.ClearAll. ");
                MainManager.WriteInfo("\tsfcElements.Names.Count, before: " + sfcElements.Names.Count);
                MainManager.WriteInfo("\tactions.Names.Count, before: " + actions.Names.Count);
                MainManager.WriteInfo("\ttransitions.Names.Count, before: " + transitions.Names.Count);
            }
            base.ClearAll();
            sfcElements.Clear();
            actions.Clear();
            transitions.Clear();
            if (MainManager.LogOnClose)
            {
                MainManager.WriteInfo("\tsfcElements.Names.Count, after: " + sfcElements.Names.Count);
                MainManager.WriteInfo("\tactions.Names.Count, after: " + actions.Names.Count);
                MainManager.WriteInfo("\ttransitions.Names.Count, after: " + transitions.Names.Count);
                MainManager.WriteInfo("FFBNameManager.ClearAll Done. ");
                if (sfcElements.Names.Count != 0 || actions.Names.Count != 0 || transitions.Names.Count != 0)
                    DialogManager.ShowError(
                        string.Format(
                            "ERROR: sfcElements.Names.Count={0}, actions.Names.Count={1}, transitions.Names.Count={2}",
                            sfcElements.Names.Count, actions.Names.Count, transitions.Names.Count),
                        "Error on Clear project");
            }

            
        }
    }
}
using System;
using System.ComponentModel;
using System.Xml;
using DXS.PCE.Interfaces;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Summary description for Action.
    /// </summary>
    [Serializable]
    public class SFCAction : BodyContainer
    {
        private Body body;
        public string FAssignVariable;
        private string name;

        public SFCAction(XmlNode node, PouBase pParentBase)
        {
            ParentPou = pParentBase;
            LoadFrom(node);
        }

        public SFCAction(string name, Body body, PouBase pParentBase)
        {
            this.body = body;
            ParentPou = pParentBase;
            ActionId = pParentBase.Actions.GetNewAvailableActionId();
            Name = name;
        }

        public SFCAction(PouBase pParentBase)
        {
            ParentPou = pParentBase;
            ActionId = pParentBase.Actions.GetNewAvailableActionId();
        }

        [Browsable(false)]
        public override VariableManager VariableManager
        {
            get { return ParentPou.VariableManager; }
            set {  }
        }

        public string AssignVariable
        {
            get { return FAssignVariable; }
            set { FAssignVariable = value; }
        }

        public string Guard
        {
            get;
            set;
        }

        public Documentation Documentation
        {
            get;
            set;
        }

        public PouBase ParentPou
        {
            get;
            set;
        }

        public int ActionId
        {
            get;
            set;
        }

        public override string VersionVarName
        {
            get { return "_Version_A_" + ActionId /*UIdString*/; }
        }

        public override string Name
        {
            get { return name; }
            set { SetName(value); }
        }

        public override Body Body
        {
            get { return body; }
            set { body = value; }
        }

        public void SetName(string value)
        {
            SetName(value, true);
        }

        public void SetName(string value, bool addVariable)
        {
            VariableBase v = null;
            if (string.IsNullOrEmpty(value))
            {
                if (Name != "" && name != null)
                {
                    RemoveVariableLocalVars();
                    RemoveVersionVariableLocalVars(VersionVarName);
                }
            }
            else
            {
                if (string.IsNullOrEmpty(name) || (VariableManager.FindVariable(name) == null))
                {
                    name = value;
                    if (addVariable)
                    {
                        AddVariableToLocalVars();
                        AddVersionVariableToLocalVars(VersionVarName);
                    }
                }
                if (!string.IsNullOrEmpty(name) && VariableManager != null)
                {
                    v = VariableManager.FindVariable(name);
//                        version = VariableManager.FindVariable(versionName);
                }
                if (v != null)
                    v.Name = value;
//                    if (version != null)
//                        version.CheckAndSetName("_Action_" + value + "_Version", false);                   
            }
            name = value;
        }

        public void LoadFrom(XmlNode parent)
        {
            if (parent.Attributes["uid"] != null)
                UId = parent.Attributes["uid"].Value;
            else
            {
                if (body != null)
                    body.UpdateVersion();
            }

            Name = parent.Attributes["name"].Value;
            ActionId = parent.Attributes.GetNamedItem("actionId") != null
                           ? int.Parse(parent.Attributes.GetNamedItem("actionId").Value)
                           : ParentPou.Actions.GetNewAvailableActionId();

            foreach (XmlNode node in parent.ChildNodes)
            {
                if (node.Name!=null && (node.Name.ToLower() == "body" || node.Name.ToLower() == "parentbody"))
                {
                    Body = Body.CreateBody(this, node, VariableManager, ParentPou);
                    FullVersion fv = Body.LoadVersion(node);
                    Body.SetLoadedVersion(fv);
                }
                else if (node.Name == "documentation")
                    Documentation = new Documentation(node.InnerText);
            }
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "Action";
        }

        public void StoreTo(XmlDocument doc, XmlElement node)
        {
            try
            {
                XmlElement actionNode = doc.CreateElement("action");

                XmlHandler.AddAttribute(doc, actionNode, "name", Name);
                XmlHandler.AddAttribute(doc, actionNode, "uid", UId);
                XmlHandler.AddAttribute(doc, actionNode, "actionId", ActionId.ToString());

                if (Body != null)
                    Body.StoreTo(doc, actionNode);

                if (Documentation != null)
                    Documentation.StoreTo(doc, actionNode);

                node.AppendChild(actionNode);
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }
        private void AddVariableToLocalVars()
        {
            AddVariableToLocalVars(VariableManager);
        }

        private void AddVariableToLocalVars(VariableManager vm)
        {
            var v = vm.ImplicitLocalVars.FindVariable(Name);
            if ( v!= null)
            {
                v.RetentivityType = VariableRetentivityType.Dynamic;
                v.ToBeStored = false;
                v.Browsable = true;// false;
                return;
            }
            v = vm.ImplicitLocalVars.AddVariable(Name, ElementaryTypesEnum.BOOL.ToString());
            Depository.BlockDepository.PropagateAddVariableToBlocks(vm.POUName, Name, null);
            v.RetentivityType = VariableRetentivityType.Dynamic;
            v.ToBeStored = false;
            v.Browsable = false;
        }

        internal void RemoveVariableLocalVars()
        {
            if (VariableManager.ImplicitLocalVars.FindVariable(Name) == null)
                return;
            VariableManager.RemoveVariable(Name);
            Depository.BlockDepository.PropagateRemoveVariableToBlocks(VariableManager.POUName, Name, null);
        }
    }
}

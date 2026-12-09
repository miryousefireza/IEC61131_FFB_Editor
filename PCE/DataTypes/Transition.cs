using System;
using System.Xml;
using DXS.PCE.Interfaces;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using System.ComponentModel;
namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Summary description for Transition.
    /// </summary>
    [Serializable]
    public class Transition : BodyContainer
    {
        #region Constructor

        public Transition(XmlNode node, VariableManager manager)
        {
            VariableManager = manager;
            LoadFrom(node);
        }

        public Transition(string name, Body body, VariableManager varManager)
        {
            VariableManager = varManager;
            Name = name;
            Body = body;
        }

        #endregion

        #region Fields

        private Body body;
        private string name;
        private VariableManager variableManager;

        #endregion


        #region IBodyContainer Members

        [DisplayName("Name")]
        public string NameForPropertyGrid
        {
            get
            {
                return Name;
            }
            set
            {
                Name = value;
            }

        }

        [Browsable(false)]
        public override string Name
        {
            get { return name; }
            set
            {
                SetName(value,false);
            }
        }

        private void SetName(string value,bool Propagate = true)
        {
            VariableBase v = null;
            //                VariableBase version = null;
            //                string versionName = "_Transition_" + name + "_Version";
            if (string.IsNullOrEmpty(value))
            {
                if (Name != "" && name != null)
                {
                    RemoveVariableLocalVars(Propagate);
                    RemoveVersionVariableLocalVars(VersionVarName);
                }
            }
            else
            {
                if (string.IsNullOrEmpty(name) || (VariableManager.FindVariable(name) == null))
                {
                    name = value;
                    AddVariableToLocalVars(Propagate);
                    AddVersionVariableToLocalVars(VersionVarName);
                }
                if (name != null && variableManager != null)
                {
                    v = variableManager.FindVariable(name);
                    //                        version = variableManager.FindVariable(versionName);
                }
                if (v != null)
                    v.Name = value;
                else
                {
                    name = value;
                    AddVariableToLocalVars();
                }
                //                    if (version != null)
                //                        version.CheckAndSetName("_Transition_" + value + "_Version", false);                   

            }
            name = value;
        }

        public override Body Body
        {
            get { return body; }
            set
            {
                body = value;                
                if (body != null )
                    TransitionId = ParentPou.Transitions.GetNewAvailableTransitionId();
                else
                {
                    TransitionId = -1;
                }
            }
        }

        public override string VersionVarName
        {
            get { return "_Version_T_" + TransitionId /*UIdString*/; }
        }

        #endregion

        #region Properties

        public override VariableManager VariableManager
        {
            get { return variableManager; }
            set { variableManager = value; }
        }

        public PouBase ParentPou
        {
            get { return (body != null && body.PouBase != null) ? body.PouBase : null; }
        }

        public Documentation Documentation { get; set; }

        public int TransitionId { get; set; }

        #endregion

        #region Methods
        
        private void AddVariableToLocalVars(bool Propagate = true)
        {
            var v = variableManager.ImplicitLocalVars.FindVariable(Name);
            if (v != null)
            {
                v.RetentivityType = VariableRetentivityType.Dynamic;
                v.ToBeStored = false;
                v.Editable = false;
                return;
            }
            if (variableManager.LocalVars.FindVariable(Name) != null) //Temporory
                variableManager.RemoveVariable(Name);
            v = variableManager.ImplicitLocalVars.AddVariable(Name, ElementaryTypesEnum.BOOL.ToString());
            if (Propagate)
                Depository.BlockDepository.PropagateAddVariableToBlocks(variableManager.POUName, Name, null);
            v.RetentivityType = VariableRetentivityType.Dynamic;
            v.ToBeStored = false;
            v.Editable = false;
            v.Browsable = true;
        }

        internal void RemoveVariableLocalVars(bool Propagate = true)
        {
            if (variableManager.ImplicitLocalVars.FindVariable(Name) == null)
                return;
            variableManager.RemoveVariable(Name);
            if (Propagate)
                Depository.BlockDepository.PropagateRemoveVariableToBlocks(variableManager.POUName, Name, null);
        }

        public void LoadFrom(XmlNode parent)
        {
            try
            {
                if (parent.Attributes["uid"] != null)
                    UId = parent.Attributes["uid"].Value;
                else
                {
                    if (body != null)
                        body.UpdateVersion();
                }
                if (parent.Attributes.GetNamedItem("transitionId") != null) TransitionId = int.Parse(parent.Attributes.GetNamedItem("transitionId").Value);
                else if (body != null)
                {
                    TransitionId = ParentPou.Transitions.GetNewAvailableTransitionId();
                }
                else
                {
                    TransitionId = -1;//Unassigned and will be assigned when ParentBody was set
                }
                Name = parent.Attributes["name"].Value;


                foreach (XmlNode node in parent.ChildNodes)
                {
                    try
                    {
                        if (node.Name.ToLower() == "body"||
                        node.Name.ToLower() == "parentbody")
                        {
                            Body = Body.CreateBody(this, node, VariableManager, null);
                            FullVersion fv = Body.LoadVersion(node);
                            Body.SetLoadedVersion(fv);
                        }
                        else if (node.Name == "documentation")
                            Documentation = new Documentation(node.InnerText);
                    }
                    catch (Exception e)
                    {
                        Main.Migrate.MainManager.WriteError(e);
                    }

                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }

        public void StoreTo(XmlDocument doc, XmlElement node)
        {
            try
            {
                XmlElement transitionNode = doc.CreateElement("transition");

                XmlHandler.AddAttribute(doc, transitionNode, "name", Name);
                XmlHandler.AddAttribute(doc, transitionNode, "uid", UId);
                XmlHandler.AddAttribute(doc, transitionNode, "transitionId", TransitionId.ToString());
                Body.StoreTo(doc, transitionNode);

                if (Documentation != null)
                    Documentation.StoreTo(doc, transitionNode);

                node.AppendChild(transitionNode);
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }

        #endregion
        
    }
}

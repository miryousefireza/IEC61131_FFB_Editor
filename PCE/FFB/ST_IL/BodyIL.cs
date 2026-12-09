using System;
using System.Collections.Generic;
using System.Xml;
using DXS.PCE.Builder.Parser;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.ST_IL.Editor;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.FFB.ST_IL
{
    /// <summary>
    /// Summary   description for BodyIL.
    /// </summary>
    [Serializable]
    public class BodyIL : BodyTextual
    {
        public BodyIL(BodyContainer bodyContainer, XmlNode node, VariableManager vm) : base(node, bodyContainer)
        {
            VariableManager = vm;
            LoadFrom(node.FirstChild, VariableManager);
            SetLoadedVersion(new FullVersion());
        }

        public BodyIL(BodyContainer bodyContainer, VariableManager manager) : base(bodyContainer)
        {
            VariableManager = manager;
            Editor = new NativeTextualEditorAdapter(this, VariableManager);
            SetLoadedVersion(new FullVersion());
        }

        public BodyIL(BodyContainer bodyContainer) : base(bodyContainer)
        {
            Editor = new NativeTextualEditorAdapter(this, VariableManager);
        }

        public override CompileLanguageTypeEnum CompileLanguageType
        {
            get { return CompileLanguageTypeEnum.IL; }
        }

        public String getPouName()
        {
            return PouBase.Name;
        }

        public static BodyIL CreateNewILBlock(string name)
        {
            var pou =
                new PouBase(name, PouType.FunctionBlock,BlockPouTypeEnum.FlexibeFunctionBlock );
            pou.Category = "User Defined";
            pou.Body = new BodyIL(pou, pou.VariableManager);
//            pou.Version = new FullVersion();
//            pou.SetUndoManagerVersion();
            //((BodyIL)pou.Body).Editor.SetUndoManager();
            BlockDepository.Instance.AddPou(pou/*,FunctionBlockDepository.DefaultManIdDevId*/);
            MainManager.Instance.InitializeToolbars(true);
            return pou.Body as BodyIL;
        }

        protected override void LoadFrom(XmlNode parent, VariableManager vm)
        {
            Text = parent.InnerText;
            VariableManager = vm;
        }

        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            base.StoreTo(doc, node);
            //create parent node
            XmlElement bodyNode = doc.CreateElement("ParentBody");

            XmlElement ilBodyNode = doc.CreateElement("IL");
            ilBodyNode.InnerText = Text;
            bodyNode.AppendChild(ilBodyNode);

            if (Documentation != null)
                Documentation.StoreTo(doc, bodyNode);

            node.AppendChild(bodyNode);
        }

        public override Body Clone()
        {
            BodyIL result = new BodyIL(Parent,VariableManager.Clone()) ;
            result.Text = this.Text;
            return result;
        }

        public override IContainerElement Container
        {
            get
            {
                return null;
            }
            set
            {
            }
        }

        public override List<PouBase> DependentUserDefinedPous
        {
            get { 
                return new List<PouBase>();
                //TODO: Editor or other solution
            }
        }

        public override List<ProgrammingToolsElement> Elements
        {
            get { return new List<ProgrammingToolsElement>(); }
        }

        public override bool IdentifierExists(string identifier)
        {
            return false;
        }

        public override List<IBlockInstance> BlockInstances
        {
            get { throw new System.NotImplementedException(); }
        }

        public override IContainerElement ContainerElement
        {
            get { return null ; }
        }


        public override void ApplyRenamePou(string oldPouName, string newPouName)
        {            
        }

        public override void PropagateAddBlockInstance(FBInstance fbi, string pouName)
        {
        //    throw new NotImplementedException();
        }


        public override void PropagateRemovePouInstance(string blockTag, string pouName)
        {
          //  throw new NotImplementedException();
        }

        public override void PropagateRemovePou(string Name)
        {
            //throw new NotImplementedException();
        }

        public static List<string> GetDependentPous(XmlNode xmlNode)
        {
            return new List<string>();
        }
    }
}

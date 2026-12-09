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
using DXS.PCE.VariableBrowser;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.FFB.ST_IL
{
    /// <summary>
    /// Represents pou ParentBody which type is ST  
    /// </summary>
    [Serializable]
    public class BodyST : BodyTextual
    {
        public BodyST(XmlNode node, VariableManager vm, BodyContainer bodyContainer)
            : base(node, bodyContainer)
        {
            VariableManager = vm;
//            variableManager = vm.Clone(vm.BlockDepository, vm.Pou);
            XmlAttribute xmlAttribute = node.ParentNode.Attributes["pouType"];
            if (xmlAttribute!=null)
                HeaderText = xmlAttribute.Value;
            switch(HeaderText)
            {
                case "FunctionBlock":
                    HeaderText = "FUNCTION_BLOCK";
                    break;
                
            }
            LoadFrom(node.FirstChild, VariableManager);
           // Editor = new CodeEditor(this, VariableManager);
        }

        public string tmpName
        {
            get { return "temp"; }
        }

        public BodyST(BodyContainer bodyContainer, VariableManager manager)
            : base(bodyContainer)
        {
            //Editor = new CodeEditor();
            VariableManager = manager;
            SetLoadedVersion(new FullVersion());
         //   Text = "function_block " + PouBase.Name + "\r\n\t\r\n\r\nend_function_block";
        }

        public String getPouName()
        {
            return PouBase.Name;
        }
       

        public BodyST(BodyContainer bodyContainer) : base(bodyContainer)
        {
            Editor = new NativeTextualEditorAdapter(this, VariableManager);
        }

        public override CompileLanguageTypeEnum CompileLanguageType
        {
            get { return CompileLanguageTypeEnum.ST; }
        }

        public static BodyST CreateNewSTBlock(string name)
        {
            var pou =
                new PouBase(name, PouType.FunctionBlock,BlockPouTypeEnum.FlexibeFunctionBlock )
                    {Category = "User Defined"};
            pou.Body = new BodyST(pou, pou.VariableManager);
            BlockDepository.Instance.AddPou(pou/*,FunctionBlockDepository.DefaultManIdDevId*/);
            MainManager.Instance.InitializeToolbars(true);
            return pou.Body as BodyST;
        }

        protected override void LoadFrom(XmlNode parent, VariableManager vm)
        {
            BodyText = parent.InnerText;
            
           //Text = parent.InnerText;
        }

        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            base.StoreTo(doc, node);
            //create parent node
            XmlElement bodyNode = doc.CreateElement("ParentBody");

            XmlElement stBodyNode = doc.CreateElement("ST");
            stBodyNode.InnerText = BodyText;
            bodyNode.AppendChild(stBodyNode);

            if (Documentation != null)
                Documentation.StoreTo(doc, bodyNode);


            node.AppendChild(bodyNode);
        }

        public override Body Clone()
        {
            BodyST result = new BodyST(Parent, VariableManager.Clone());
            result.Text = Text;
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
            get
            {
                return new List<PouBase>();
                //TODO: Editor or other solution
            }
        }

        public override List<ProgrammingToolsElement> Elements
        {
            get { return new List<ProgrammingToolsElement>(); }
        }

        public void updateBody( object sender, VariableTreeEventArgs args)
        {
            if( this.Editor != null )
                this.Editor.updateBody();
        }


        public override void ApplyRenamePou(string oldPouName, string newPouName)
        {            
        }

        public override void PropagateAddBlockInstance(FBInstance fbi, string pouName)
        {
            //throw new NotImplementedException();
        }

        public override void PropagateRemovePouInstance(string blockTag, string pouName)
        {
            //throw new NotImplementedException();
        }

        public override List<IBlockInstance> BlockInstances
        {
            get { return new List<IBlockInstance>(); }
        }

        public override IContainerElement ContainerElement
        {
            get { return null; }
        }

        public override void PropagateRemovePou(string Name)
        {
            //throw new NotImplementedException();
        }

        public static List<string> GetDependentPous(XmlNode node)
        {
            return new List<string>();
        }
    }
}

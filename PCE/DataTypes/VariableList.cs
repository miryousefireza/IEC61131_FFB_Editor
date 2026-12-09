//using System;
//using System.Xml;
//using DXS.PCE.VariableManagement;

//namespace DXS.PCE.DataTypes
//{
//    /// <summary>
//    /// Collection of Variable
//    /// </summary>
//    [Serializable]
//    public class VariableList : VarList
//    {
//        /// <summary>
//        /// Constructor
//        /// </summary>
//        public VariableList(VariableManagerBase parent, VariableClass vc)
//            : base(parent, vc)
//        {
//        }

//        /// <summary>
//        /// Constructor
//        /// </summary>
//        public VariableList(VariableManagerBase parent, XmlNode node, VariableClass vc) : base(parent, node, vc)
//        {
//        }

//        /// <summary>
//        /// Indexer
//        /// </summary>
//        public new Variable this[int index]
//        {
//            get { return (Variable) base[index]; }
//            set { base[index] = value; }
//        }

//        //		/// <summary>
////		/// Constructor
////		/// </summary>
////		public VariableList(VariableListCollection parent,TVariableClass varClass) : base(parent)
////		{
////		}
//        /// <summary>
//        /// Add element
//        /// </summary>
//        /// <param name="var"></param>
//        public void Add(Variable var)
//        {
//            base.Add(var);
//        }

//        /// <summary>
//        /// FindDialog element
//        /// </summary>
//        /// <param name="VarName"></param>
//        /// <returns></returns>
//        public new Variable FindVariable(string VarName)
//        {
//            return (Variable) base.FindVariable(VarName);
//        }

////		public override void StoreTo(XmlDocument Doc, XmlElement Node)
////		{
////			int Index = 0;
////			XmlElement NewNode = null;
////			for (Index = 0; Index <= Count - 1; Index ++ )
////			{
////				NewNode = Doc.CreateElement("Variable");
////				(this[Index]).StoreTo(Doc, NewNode);
////				Node.AppendChild(NewNode);
////				if ((this[Index]).Type.ToString().ToUpper() == "__SFCStep".ToUpper())
////				{
////					NewNode = Doc.CreateElement("Variable");
////					NewNode =  MsXml.AddAttribute(Doc, NewNode, "Name", (this[Index]).Name + "__X");
////					NewNode =  MsXml.AddAttribute(Doc, NewNode, "Type", "BOOL");
////					Node.AppendChild(NewNode);
////				}
////				// NewNode := Doc.AddElement(Node, 'Variable', '');
////				// Doc.AddAttribute(NewNode, 'Name', Variable[Index].Name + '__T');
////				// Doc.AddAttribute(NewNode, 'Type', 'TIME');
////			}
////			base.StoreTo (Doc, Node);
////		}
//        public override VarList Clone(VariableManagerBase varManager)
//        {
//            VariableList result = new VariableList(varManager, VarClass);
//            result.Import(this);
//            return result;
//        }

//        public override string getCode()
//        {
////            string varDecStart = "";
////            switch (this.VarClass)
////            {
////                case TVariableClass.AccessVar:
////                    varDecStart = "VAR_ACCESS";
////                    varDecStart = "VAR_INPUT";
////                    varDecStart = "VAR_OUTPUT";
////'VAR_IN_OUT'
////                    'VAR_EXTERNAL'
////                    break;

////            }
//            return "";
//        }
//    }
//}
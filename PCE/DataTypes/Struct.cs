using System;
using System.Xml;
using DXS.PCE.HSENetwork;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Represent Struct datatype
    /// </summary>
    [Serializable]
    public class Struct : DerivedType
    {
        private Documentation documentation;
        private VarCollection fields;
        private StructValue fInitialValue;
        private StructValue structInitialization;

        /// <summary>
        /// Constructor
        /// </summary>
        public Struct()
        {
            fields = new VarCollection(this);
        }

        public Struct(XmlNode node)
        {
            fields = new VarCollection(this);
            LoadFrom(node);
        }

        /// <summary>
        /// The collection for fields
        /// </summary>
        public VarCollection Fields
        {
            get { return fields; }
            set { fields = value; }
        }

        /// <summary>
        /// Documentation
        /// </summary>
        public Documentation Documentation
        {
            get { return documentation; }
            set { documentation = value; }
        }

        /// <summary>
        /// Type Initialization
        /// </summary>
        public StructValue StructInitialization
        {
            get { return structInitialization; }
            set { structInitialization = value; }
        }

        public override Type DotNetType
        {
            get { return typeof(object) ; }
        }

        public override int Length
        {
            get { return getLength(); }
        }

        public VariableBase this[string Name]
        {
            get { return fields[Name]; }
        }

        public override Value InitialValue
        {
            get
            {
                if (fInitialValue != null)
                    return fInitialValue;
                return getInitialValue();
            }
            set
            {
                if (value is StructValue)
                    fInitialValue = (StructValue) value;
            }
        }

        public override void LoadFrom(XmlNode parent)
        {
            foreach (XmlNode node in parent.ChildNodes)
            {
                if (node.Name == "variable")
                {

                    Variable variable = (Variable)fields.FindVariable(node.Attributes["name"].Value);
                    if (variable == null)
                    {
                        
                    }
                    try
                    {
                        variable = new VariableFF(fields);
                    }
                    catch
                    {
                        variable = new Variable(fields);
                    }

                    variable.LoadFrom(node);

                    Fields.Add(variable);
                }
                else if (node.Name == "documentation")
                {
                    Documentation = new Documentation(node.InnerText);
                }
            }
        }

        public override string ToString()
        {
            return "Struct";
        }

        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            XmlElement structNode = doc.CreateElement("struct");

            foreach (Variable var in Fields)
                var.StoreTo(doc, structNode);

            if (Documentation != null)
                Documentation.StoreTo(doc, structNode);


            node.AppendChild(structNode);
        }

        /// <summary>
        /// Checking for similarity with given BaseType
        /// </summary>
        /// <param name="baseType2"></param>
        /// <param name="checkName"></param>
        /// <returns></returns>
        public override bool IsSimilarWith(BaseType baseType2, bool checkName)
        {
            if (!(baseType2 is Struct))
                return false;
            Struct var2 = (Struct) baseType2;
            for (int i = 0; i <= Fields.Count; i++)
                if (!(Fields[i].IsSimilarWith(var2.Fields[i], true)))
                    return false;
            return true;
        }

        private int getLength()
        {
            int result = 0;
            foreach (VariableBase field in Fields)
            {
                if (field.Type.SourceDT != null)
                    result += field.Type.SourceDT.Length;
            }
            return result;
        }

        public override bool IsDataTypeOf(Value value)
        {
            if (! (value is StructValue))
                return false;
            StructValue sValue = (StructValue) value;
            if (sValue.StructValues.Count != Fields.Count)
                return false;
            foreach (StructValueItem structValueItem in sValue.StructValues)
            {
                Variable relatedField = (Variable) Fields[structValueItem.FieldName];
                if (relatedField == null)
                    return false;
                if (!(relatedField.Type.IsDataTypeOf(structValueItem.Value)))
                    return false;
            }
            return true;
        }

        protected override Value getInitialValue()
        {
            StructValue structInitialValue = new StructValue(this);
            return structInitialValue;
        }

        public override string GetRefrenceCode()
        {
            string result = /*"pblic struct"+*/ " {\r\n";
            foreach (VariableBase v in Fields)
            {
                if (StaticNums.isCSharp)
                    result += "public ";
                result += v.getDeclarationCode() + "\r\n";
            }
            result += "}";
            //           result += "=" + this.InitialValue;
            return result;
        }

        public override int[] GetIndexAndSize()
        {
            throw new NotImplementedException();
        }

        public override void StoreTo(XmlElement node)
        {
            throw new NotImplementedException();
        }

        public override bool Equals(BaseType baseType)
        {
            if (!(baseType is Struct))
            {
                return false;
            }
            Struct structure = (Struct)baseType;
            if(structure.fields.Count != fields.Count)
                return false;
            for (int i = 0; i < fields.Count; i++)
            {
                try
                {
                    if (!((Variable)fields[i]).Equals((Variable)structure.Fields[i]))
                    {
                        return false;
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                    throw;
                }
            }
            return true;
        }
    }
}

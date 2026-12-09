using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class StructureVarRefrence : VariableRefrence
    {
        public override string Name
        {
            get { return recordVariableRefrence.Name; }
        }

        public VariableRefrence recordVariableRefrence;
        private string fieldName;
        public string FieldName
        {
            get { return fieldName; }
            set { fieldName = value; }
        }

        public StructureVarRefrence(Verifier pverifier)
            : base(pverifier)
        {
        }

        
        public override bool Verify()
        {
            try
            {
                var v = base.Verify();
                
                if (!v ||recordVariableRefrence == null)
                    return false;
                if (!recordVariableRefrence.Verify())
                {
                    verifier.ShowVerificationError(StartPosition, EndPosition,
                                                   recordVariableRefrence.Name+ ": Expression is not valid");
                    return false;
                }
                var var = Variable;
                if (var == null)
                {
                    verifier.ShowVerificationError(StartPosition, EndPosition,
                                                   "Undeclared varaiable \"" + Name + "\"");
                    return false;
                }
                // Checking that Variable/Identifier is defined as "Structure"
                var resType = recordVariableRefrence.getVariableManagerType();
                if (resType!=null && resType.BaseType is GenericType && recordVariableRefrence.Variable != null && recordVariableRefrence.Variable is FBInstance)
                {
                    var fbi = recordVariableRefrence.Variable as FBInstance;
                    if (fbi.POU == null) // It seems that the related Pou has not been loaded in this case
                        return true; // So check supposed to be ok
                }
                if (recordVariableRefrence.Variable is FBInstance)
                {
                  //  return true;
                }
                if (resType!=null&& !(resType.BaseType is Struct)&&(recordVariableRefrence.Variable == null || !(recordVariableRefrence.Variable is FBInstance)))
                {
                    verifier.ShowVerificationError(StartPosition, EndPosition,
                                                   "Used Variable/Identifier is not a \"Structure\"");
                    return false;
                }

                if (resType==null)
                    return false;
                // checking Field Existence
                //DataType type = TypeManager.Instance.GetDataType(recordVariableRefrence.getVariableManagerType().Name);
                VariableBase field = resType.getFieldByName(FieldName);
                if (field == null && !((resType.IsFbStructure) && FieldName.ToLower() == "Multiplicity".ToLower()))
                {
                    verifier.ShowVerificationError(this.StartPosition, this.EndPosition,
                                                   "Undeclared Field \"" + FieldName + "\"");
                    return false;
                }
                if (field!=null && string.Equals(FieldName,field.Name,StringComparison.CurrentCultureIgnoreCase)&& !string.Equals(FieldName,field.Name,StringComparison.CurrentCulture))
                {// FieldName case is not correct
                    FieldName = field.Name;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return true;
        }

        public override DataType NonCastResultType
        {
            get
            {
                var type = recordVariableRefrence.getVariableManagerType();
                if (type != null)
                {
                    var field = type.getFieldByName(FieldName);
                    if (field != null)
                        return TypeManager.Instance.GetDataType(field.Type.ToString());
                }
                return TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
            }
        }

        public override string DefaultCast
        {
            get { return ""; }
        }

        
        public override TComposition getVariableManagerComposition()
        {
            VariableBase var = VariableManager.FindVariable(this.Name);
            if (var == null)
                return TComposition.None;
            return TypeManager.Instance.GetDataType(var.TypeName).getComposition();
        }

        
        /*		public override TComposition getVariableManagerComposition(BlockDepository BlockDepository)
        {
            com.VariableBase var = BlockDepository.ContainerVariableManager.getVariableByName(this.Name);
            verifier.TypeStr2Type(var.VarType);
            for (int i=0; i<=var.VariableType.FieldCount-1;i++)
                if (var.VariableType.getFields(i).Name.ToUpper()==this.FieldName.ToUpper())
                {
                    return TypeManager.Instance.getTypeActualComposition(var.VariableType.getFields(i).TypeName) ;
                    }
            return TComposition.None;
        }	*/
        public override DataType getVariableManagerType()
        {
            //VariableBase var = BlockDepository.VariableManager.getVariableByName(recordVariable.Name);
            DataType elemType = recordVariableRefrence.getVariableManagerType();
            DataType Recordtype = TypeManager.Instance.GetDataType(elemType.Name).GetLeafType();
            VariableBase field = Recordtype.getFieldByName(FieldName);
            if (field == null)
            {
                verifier.ShowVerificationError(this.StartPosition, this.EndPosition,
                                               "Undeclared Field \"" + FieldName + "\"");
                return null;
            }
            try
            {
                return TypeManager.Instance.GetDataType(field.Type.Name);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
            //TODO: Is this true?
            //			return verifier.TypeStr2Type(field.TypeName);
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();
            var caststr = "";
            if (!string.IsNullOrEmpty(Cast))
            {
                var castDT = TypeManager.Instance.GetDataType(Cast).GetLeafType();
                caststr = "("+castDT.getRefrenceCode()+")";
                }

           // var recVarCode = recordVariableRefrence.GetCode(identation) + "->" + FieldName;
            var recVarCode = recordVariableRefrence.GetCode(identation) + "." + FieldName;

            if (recordVariableRefrence.ResultVarType.Name=="DS66_Flexible")
                        {
                            //recVarCode= "("+recVarCode+"!=0)";
                            recVarCode =  recVarCode ;
                        }

            return caststr+ recVarCode;
        }

        public DataType OriginalStorage
        {
            get
            {
                return recordVariableRefrence.Variable.Type.SourceDT;
            }
        }
        public override string ToST()
        {
            if (recordVariableRefrence==null)
                return "";
            return recordVariableRefrence.ToST() + "." + FieldName;
        }

        
    }
}
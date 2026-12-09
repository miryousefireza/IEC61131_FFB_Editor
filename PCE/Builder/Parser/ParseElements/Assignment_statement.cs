using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Assignment_statement : Statement
    {
        
        public VariableRefrence variableRefrence; //L.H.S

        
        public Expression expression; //R.H.S

        
        public Assignment_statement(Verifier pverifier)
            : base(pverifier)
        {
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            string localIdent = ConfigFile.getTabs(identation);
            generatedCode = new Dictionary<string, string>();
            //   

            Position tempStart = generatedCodePosition.Clone();

            string result = "";
            try
            {
                string Strs;
                var mappingElem = new Mapping(this);
                //                AddDebuggingCheck(ref result);

                if (expression is Expression_FunctionCall)
                {
                    string breakPointStr = "";

                    var sl = new StringList {Text = result};
                    generatedCodePosition.LineNo += sl.Count;

                    result += localIdent + variableRefrence.GetCode(identation) + "=";
                    //generatedCodePosition = getNewPosition(tempStart, result);
                    string typeCast = "";
                    if (variableRefrence.Variable.ActualType.GetLeafType().Name.ToLower() != "bool")
                    {
                     //  DataType eType = expression.getResultType();
                        if (!variableRefrence.Variable.ActualType.IsVoidStar)
                            typeCast = "(" + variableRefrence.Variable.ActualType.getRefrenceCode() + ")";
                        else //if (!variableRefrence.Variable.Type.SourceDT.IsVoidStar)
                            typeCast = "*(" + variableRefrence.Variable.ActualType.getRefrenceCode() + "*)";
                    }

                    
                    string expressionCode;
                    expressionCode = expression.GetCode(out Strs, identation);    
                    
                    

                    //if (false)
                    //{
                    //    result += expressionCode + " ? true : false;\r\n";
                    //}
                    //else
                    {
                        if (expressionCode.Equals(""))
                        {
                            result = "";
                        }
                        else
                        {
                            bool isSelection = false;

                            if (this.expression is Expression_FunctionCall)
                            {
                                var exp = expression as Expression_FunctionCall;
                                isSelection = exp.RelatedPou.Name.ToLower().Contains("_sel");
                                
                            }

                            if (isSelection)
                            {
                                result += expressionCode + ";\r\n";
                                Strs = "";
                            }
                            else
                            {
                                result += typeCast + expressionCode + ";\r\n";
                                Strs = breakPointStr + Strs;
                            }
                        }
                    }
                }
                else
                {
                    //if (!StaticNums.isCSharp && StaticNums.haveBreakpoint)
                    //    result += localIdent + "L" + mapping.Count + ": " +
                    //              getCheckingBreakpointCode(mapping.Co``unt, identation);

                    result += localIdent + variableRefrence.GetCode(identation) + " = ";
                    
                    generatedCodePosition = getNewPosition(tempStart, result);
                    DataType varDt = variableRefrence.getResultType();
                    string typeCast = "";
                    if (varDt != null)
                    {
                        if (!(expression is StructureVarRefrence))
                        {
                            if (varDt != TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY])
                                typeCast = "(" + varDt.getRefrenceCode() + ")";
                        }
                        else
                        {
                            var expressionFunc = expression as StructureVarRefrence;
                            if (expressionFunc != null)
                                if (expressionFunc.OriginalStorage.IsVoidStar)
                                    //ke860903                                typeCast = "*(" + varDt.getRefrenceCode() + "*)";
                                    typeCast = "(" + varDt.getRefrenceCode() + ")";
                        }
                    }
                    var exrCode = expression.GetCode(out Strs, identation);
                    //if (expression is StructureVarRefrence)
                    //{
                    //    var strctExpr = (StructureVarRefrence)expression;
                        
                    //    if (strctExpr.recordVariableRefrence.ResultVarType.Name=="DS66_Flexible")
                    //    {
                    //        exrCode += "!=0";
                    //    }
                    //}
                    result += typeCast + "(" +exrCode + ") ;\r\n";
                    var sl = new StringList();
                    sl.Text = result;
                    generatedCodePosition.LineNo += sl.Count;
                    // mappingElem.GeneratedCodeLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);
                    //    this.statements
                }
                mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);
                //            AddDebuggingUnCheck(ref result);

                result = Strs + result;
                result = CreateDebugStatement(ref generatedCodePosition, result);
                //generatedCodePosition = getNewPosition(tempStart, result);
                //mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());

                mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);
                mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition);
                mapping.Add(mappingElem);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return result;
        }

        //////public override string GetInstantiatedCode()
        //////{
        //////    string result;
        //////    result += expression.GetInstantiatedCode(); 
        //////    return result;
        //////}

        
        public override bool Verify()
        {
            bool result = true;
            if (!variableRefrence.Verify())
                result = false;
            if (expression is Expression_FunctionCall)
            {
                var expression_FunctionCall = expression as Expression_FunctionCall;
                if (expression_FunctionCall.CalledBlockName.ToUpper().EndsWith("MOVE"))
                {
                    var expression_FCall =
                        new Expression_FunctionCall(expression_FunctionCall.verifier);
                    if (expression_FunctionCall.ActualType.Name.Equals(variableRefrence.Variable.ActualType.GetLeafType().Name))
                        return true;
                    expression_FCall.CalledBlockName = DataType.BRAND_NAME + expression_FunctionCall.ActualType.Name + "_TO_" +
                                                       variableRefrence.Variable.ActualType.GetLeafType().Name;
                    expression_FCall.paramAssignments = expression_FunctionCall.paramAssignments;
                    expression = expression_FCall;
                }
                 
            }
            if (!expression.Verify())
                result = false;

            
            var rhsType = expression.getResultType();
            var lhsType = variableRefrence.getResultType();
            if (!TypeManager.Instance.IsSubType(rhsType, lhsType))
            {
                string typeName = lhsType.Name;
                if (typeName.Substring(0, 1) == "_")
                    typeName = "Structure_Variable";
                var exprStr = expression.GetCode(0);
                verifier.ShowVerificationError(StartPosition, EndPosition,
                                                   exprStr+": Type Mismatch: \"" + ((rhsType.BaseType is LiteralVirtualType) ? "Not " + typeName + " Literal" : rhsType.Name) + "\" cannot be assigned to \"" +
                                                   typeName + "\"");
                result = false;
            }

            return result;
        }
    }

}

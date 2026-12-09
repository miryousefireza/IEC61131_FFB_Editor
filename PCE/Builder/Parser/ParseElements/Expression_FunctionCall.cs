using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.HSENetwork;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Expression_FunctionCall : Expression
    {
        
        public string CalledBlockName;

        
        //private FBInstance fbinstance;

        public ParamAssignments paramAssignments;

        
        public Expression_FunctionCall(Verifier pverifier)
            : base(pverifier)
        {
            paramAssignments = new ParamAssignments(verifier);
        }

        public DataType ActualType
        {
            get { return getActualOutputType(); }
        }

        /// <returns></returns>
        public override bool Verify()
        {
            FindRelatedVariable();
            if (Fbinstance == null)
                return true;
            PouBase pou = RelatedPou;//Fbinstance.POU;
            if (!pou.VariableInput)
                if (!(paramAssignments.Count == pou.ParamCount) &&
                    !((paramAssignments.Count == 0) && (pou.ParamCount == 1)))
                {
                    //verifier.ShowVerificationError(StartPosition, EndPosition, "Wrong parameter count (Function \"" + FunctionName + "\" has \"" + pou.ParamCount.ToString() + "\" parameter(s), while \"" + paramAssignments.Count + "\" parameters was passed)");
                    //return false;
                }
            return verifier.VerifyPouCall(this, pou, paramAssignments);
        }

        private DataType getTemplateType()
        {
            try
            {
                var instance = verifier.VariableManager.FindVariable(CalledBlockName) as FBInstance;
                PouBase func;
                func = instance == null ? BlockDepository.Instance[CalledBlockName] : instance.POU;
                if (func == null)
                    return new DataType();

                ParamAssignments inParams = paramAssignments.getInparamAssignmentList();

                int start = 0;
                ParamAssignment_InParam firstParam = null;
                if (paramAssignments.Count>0)
                    firstParam =(ParamAssignment_InParam)paramAssignments[0];
                if (firstParam!=null && firstParam.ParameterName != null && (firstParam.ParameterName.Equals("ENI") || firstParam.ParameterName.Equals("")))
                {
                    start = 1;
                }
                if (paramAssignments.Count <= start)
                    return new DataType();

                DataType GeneralDT = ((ParamAssignment_InParam)inParams[start]).getActualReturnType();
                for (int i = start + 1; i <= paramAssignments.Count - 1; i++)
                    if (paramAssignments[i] is ParamAssignment_InParam)
                    {

                        DataType pinDt = ((ParamAssignment_InParam)inParams[i]).getActualReturnType();
                        GeneralDT = TypeManager.Instance.getCommonParent(pinDt, GeneralDT); //common parent for BOOL and literal when literal is 0 or 1 is BOOL!
                    }
                return GeneralDT;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }
        private DataType getActualOutputType()
        {
            var instance = verifier.VariableManager.FindVariable(CalledBlockName) as FBInstance;
            PouBase func = null;
            DataType typicaloutputtype = null;
            ParamAssignments inParams = null;
            try
            {
                func = instance == null ? BlockDepository.Instance[CalledBlockName] : instance.POU;

                var f = BlockDepository.Instance.FunctionDepository[CalledBlockName];
                if (func == null)
                {
                    MainManager.WriteError("FunctionCall \""+CalledBlockName +"\" Related Instance/Function was not found");
                    return new DataType();
                }
                typicaloutputtype = func.OutputDataType;
                inParams = paramAssignments.getInparamAssignmentList();
                if (paramAssignments.Count == 0 ||
                    !(TypeManager.Instance.GetDataType(func.OutputType).GetLeafType().BaseType is GenericType))
                    return typicaloutputtype;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            int start = 0;
            var firstParam = (ParamAssignment_InParam) paramAssignments[0];
            if (firstParam.ParameterName != null && (firstParam.ParameterName.Equals("ENI") || firstParam.ParameterName.Equals("")))
            {
                start = 1;
                while (start < func.VariableManager.InputVars.Count - 1 && !func.VariableManager.InputVars[start].IsGenericParameter)
                    start++;
            }
            if (paramAssignments.Count <= start)
                return typicaloutputtype;
            var GeneralDT = ((ParamAssignment_InParam)inParams[start]).getActualReturnType();

            for (int i = start + 1; i <= paramAssignments.Count - 1; i++)
                if (paramAssignments[i] is ParamAssignment_InParam)
                {
                    try
                    {
                        var inParam = (paramAssignments[i] as ParamAssignment_InParam);
                        DataType pinDt;
                        VariableBase parameterVariable;
                        if (inParam != null && inParam.verifier.VariableManager !=null )
                            parameterVariable = func.VariableManager.FindVariable(inParam.ParameterName);
                        else continue;
                        if (parameterVariable == null && func.VariableManager.MultipleVar != null && func.VariableManager.MultipleVar.IsMultipleOf(inParam.ParameterName))
                            parameterVariable = func.VariableManager.MultipleVar;

                        if (parameterVariable == null)
                            continue;
                        if (parameterVariable.Name =="ENI"||parameterVariable.Name =="ENO" ||!parameterVariable.IsGenericParameter)
                            continue;
                    
                        pinDt = ((ParamAssignment_InParam)inParams[i]).getActualReturnType();
                        GeneralDT = TypeManager.Instance.getCommonParent(pinDt, GeneralDT); //common parent for BOOL and literal when literal is 0 or 1 is BOOL!
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            return GeneralDT;
        }

        public override string DefaultCast
        {
            get { return ""; }
        }

        public override DataType NonCastResultType
        {
            get
            {
                if (Fbinstance == null)
                    FindRelatedVariable();
                var actualResultType = getActualOutputType();
                var resType = actualResultType;
                if (resType.BaseType is GenericType)
                {
                }
                return resType;
            }
        }

        public FBInstance Fbinstance
        {
            get { return (RelatedVariable as FBInstance) ; }
            set { RelatedVariable = value; }
        }

        public VariableBase RelatedVariable { get; set; }

        //RAZAVI
        //   public static int numOfFunctions = 0;
        //   public string functionAssignedInstanceName ="";
        private void FindRelatedVariable()
        {
            if (RelatedVariable != null)
                return;
            VariableBase v = verifier.VariableManager.FindVariable(CalledBlockName);
            RelatedVariable = v;
            UpdateRelatedPouCache();
//            if (BlockDepository.Instance[CalledBlockName] != null)
//            {
                
//                //CalledBlockName + numOfFunctions;
//                string instanceName = CalledBlockName;
//                pou = BlockDepository.Instance[CalledBlockName];
////                instanceName = verifier.VariableManager.getNewFBInstanceName(CalledBlockName);    
//                if (pou.PouType == PouType.FunctionBlock)
//                {

//                    verifier.ShowVerificationError(StartPosition, EndPosition,
//                                                   CalledBlockName + " is Function Block therefor you must get Instance before call");
//                 /*   if (verifier.VariableManager.FBInstances[instanceName] == null)
//                        verifier.VariableManager.FBInstances.AddFbToVariableManager(instanceName, pou.Name);
//                    else
//                    {
//                        int index = verifier.VariableManager.FBInstances.IndexOf(instanceName);
//                        verifier.VariableManager.FBInstances.RemoveAt(index);
//                        verifier.VariableManager.FBInstances.AddFbToVariableManager(instanceName, pou.Name);
//                    }
//                   */ 
//                    return;
//                }
//                //else if (pou.PouType == PouType.Function)
//                //if (verifier.VariableManager.FunctionInstances[instanceName] == null)
//                //{
//                //    verifier.VariableManager.FunctionInstances.AddFbToVariableManager(instanceName, pou.Name);
//                //}                       
//                //else
//                //{
//                //    int index = verifier.VariableManager.FunctionInstances.IndexOf(instanceName);
//                //    verifier.VariableManager.FunctionInstances.RemoveAt(index);
//                //    verifier.VariableManager.FunctionInstances.AddFbToVariableManager(instanceName, pou.Name);
//                //}

//                Fbinstance = (FBInstance)verifier.VariableManager.FindVariable(instanceName);
//                if (pou.IsFunction)
//                {
//                    //int index = verifier.VariableManager.FunctionInstances.IndexOf(instanceName);
//                    //verifier.VariableManager.FunctionInstances.RemoveAt(index);
//                }
//            }
//            else
//            {
//                verifier.ShowVerificationError(StartPosition, EndPosition,
//                                                   "POU " + CalledBlockName + " was not found!");
//                //instanceName = CalledBlockName;
//                /*
//                instanceName = verifier.VariableManager.getNewFBInstanceName(CalledBlockName);
//                pou = BlockDepository.Instance[CalledBlockName];
//                if (pou == null)
//                {
//                    verifier.ShowVerificationError(StartPosition, EndPosition,
//                                                   "POU " + CalledBlockName + " was not found");
//                    return;
//                }
//                fbinstance = verifier.VariableManager.FindVariable(instanceName) as FBInstance;
//                if (fbinstance == null)
//                {
//                    if (pou.PouType == PouType.FunctionBlock)
//                        verifier.VariableManager.FBInstances.AddFbToVariableManager(instanceName, pou.Name);
//                    else
//                        verifier.VariableManager.FunctionInstances.AddFbToVariableManager(instanceName, pou.Name);

//                    fbinstance = verifier.VariableManager.FindVariable(instanceName) as FBInstance;
//                }
                
//                if (fbinstance == null)
//                {
//                    MainManager.WriteError("fninstance null");
//                }
//                else
//                {
//                }
//                 */ 
//            }
                  
        }

        private PouBase relatedPouCache = null;
        public PouBase RelatedPou
        {
            get
            {
                if (relatedPouCache == null)
                    UpdateRelatedPouCache();
                return relatedPouCache;
            }
        }
        private void UpdateRelatedPouCache()
        {
            if (Fbinstance != null)
                relatedPouCache = Fbinstance.PouBase;
            else 
                relatedPouCache = BlockDepository.Instance.GetBlock(FunctionBlockDepository.DefaultManIdDevId,
                                                                    CalledBlockName);
        }

        public static uint arrayTempVarNo = 0;
        public static uint getNewArrayTempVarNo()
        {
            var res = arrayTempVarNo;
            arrayTempVarNo++;
            return res;
        }

        private string tempVarName = null;
        public string TempVarName
        {
            get
            {
                if (RelatedPou != null && !RelatedPou.IsFunction && Fbinstance != null)
                    return Fbinstance.Name;
                if (tempVarName == null)
                    tempVarName = "_tempVar_" + CalledBlockName + getNewArrayTempVarNo().ToString();
                return tempVarName;
            }
        }
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            generatedCode = new Dictionary<string, string>();

            //RAZAVI
            PouBase pou;
            string inputListType = "";
            string resCode = "";
            initializationCode = "";
            try
            {
                FindRelatedVariable();
                if(!RelatedPou.IsFunction &&RelatedVariable == null)
                {
                    initializationCode = "";
                    return "";
                }
                string tempVarName1 = "";
                //if (!RelatedPou.IsFunction )
                //    tempVarName1 = RelatedVariable.Name;//Fbinstance.Name;
                //else
                //{
                    tempVarName1 = TempVarName;
                //}
                pou =RelatedPou;//Fbinstance.POU;

                if (pou != null && pou.IsTemplateStructure)
                {
                    var templateTypeCast = getTemplateType();
                    string tempType = templateTypeCast.getRefrenceCode();
                    if (Fbinstance!=null)
                        Fbinstance.ResultType = tempType;
                }
                if (pou != null)
                {
                    string POUName = pou.SingleName;
                    if (pou.UserDefined && !StaticNums.isCSharp && pou.PouType == PouType.Function &&
                        pou.Body != null /*&& pou.Body is BodyST*/)
                        POUName += "Function";
                    var mappingElem = new Mapping(this);
                    var generatedCodeStartPos = new Position(generatedCodePosition.LineNo, generatedCodePosition.ColNo);
                    if (StaticNums.isCSharp)
                    {
                        switch (pou.Name.ToUpper())
                        {
                                //Generic standard functions whose input is a list
                            case "MAX":
                            case "MIN":
                            case "LIMIT":
                            case "GT":
                            case "GE":
                            case "EQ":
                            case "LE":
                            case "LT":
                            case "NE":
                                DataType paramType = null;
                                foreach (ParamAssignment pa in paramAssignments)
                                    if (pa is ParamAssignment_InParam)
                                    {
                                        paramType = (pa as ParamAssignment_InParam).expression.getResultType();
                                        break;
                                    }
                                if (paramType != null) inputListType = paramType.getRefrenceCode();
                                string templateType = "<" + inputListType + ">";
                                verifier.Initialization_Instansiation += POUName + templateType + " " + tempVarName1 + "= new " +
                                                                         POUName + templateType + "(); \r\n";
                                //inputIsList = true;
                                break;
                            case "ADD":
                            case "MUL":
                                verifier.Initialization_Instansiation += POUName + " " + tempVarName1 + "= new " + POUName +
                                                                         "(); \r\n";
                                inputListType = "Int64";
                                break;

                            case "AND":
                            case "OR":
                            case "XOR":
                                verifier.Initialization_Instansiation += POUName + " " + tempVarName1 + "= new " + POUName +
                                                                         "(); \r\n";
                                inputListType = "UInt64";
                                break;

                            default:
                                if (pou.PouType == PouType.Function)
                                    if (pou.UserDefined)
                                        verifier.Initialization_Instansiation += POUName + "Class " + tempVarName1 + "= new " +
                                                                                 POUName + "Class(); \r\n";
                                    else
                                        verifier.Initialization_Instansiation += POUName + " " + tempVarName1 + "= new " +
                                                                                 POUName + "(); \r\n";
                                break;
                        }
                    }
                    else
                    {
                        if (pou.PouType == PouType.Function)
                        {
                            verifier.Initialization_Instansiation += POUName + " " + tempVarName1 +
                                                                     /* " = new " + pou.Name +"()*/ ";\r\n";
                        }
                    }

                    initializationCode = "";


                    string paramCode;
                    int extendableVarNum;
                    bool hasTimeParam;
                    initializationCode += GetParameterAssignmentCode(inputListType, identation, out paramCode, out extendableVarNum,out hasTimeParam);
                    var funcActualType = getActualOutputType();
                    if (funcActualType==null)
                    {
                        MainManager.WriteError("Function "+this.CalledBlockName+" ActualOutPutType is null");                        
                    }
                    switch (funcActualType.Name.ToUpper())  //Name of output type is null for SUB(testet)
                    {
                        case "SINT":
                        case "INT":
                        case "DINT":
                        case "ANY_INT":
                        case "LINT":
                        case "USINT":
                        case "UINT":
                        case "UDINT":
                        case "ULINT":
                        case "REAL":
                        case "ANY_NUM":
                            if (StaticNums.isCSharp && pou.PouType == PouType.Function && !pou.UserDefined)
                                resCode += "(" + ActualType.getRefrenceCode() + ")" + /*instanceName + "." +*/
                                           pou.DisplayName[0] + pou.DisplayName.Substring(1).ToLower();
                            else
                            {
                               
                                    resCode += "(" + ActualType.getRefrenceCode() + ")" + /*instanceName + "." + */pou.DisplayName;
                                    /*Name*/;
                            }
                            break;
                        default:
                            if (StaticNums.isCSharp && pou.PouType == PouType.Function && !pou.UserDefined)
                                resCode += /*instanceName + "." +*/ pou.Name[0] + pou.Name.Substring(1).ToLower();
                            else resCode += /*instanceName + "." + */pou.DisplayName /*Name*/;

                            break;
                    }

                    var sl = new StringList();
                    if (pou.IsInline)
                    {
                        if (hasTimeParam/*&&!string.IsNullOrEmpty(paramCode)*/)//Hack by ke 910923
                        {
                            resCode = initializationCode;
                            initializationCode = paramCode;
                        }
                        else 
                        {
                            if (!string.IsNullOrEmpty(initializationCode))
                                resCode = "(" + initializationCode + ")";

                            initializationCode = "";
                        }
                    }
                    else if (pou.ArrayInput)
                    {

                        resCode = /*BRAND_NAME + Fbinstance.POU.DisplayName*/RelatedPou.Name + "(" + (!paramCode.Equals("") ? paramCode + ", " : "") + /*RelatedVariable.Name*/TempVarName + "Array" + ", " + extendableVarNum + ")";
                    }
                    else if (pou.IsFunction)
                    {
                        resCode = /*BRAND_NAME + Fbinstance.POU.DisplayName*/RelatedPou.Name + "(" + initializationCode + ")";

                        initializationCode = "";
                    }
                  
                    sl.Text = resCode;
                    generatedCodePosition.LineNo += sl.Count;

                    mappingElem.editorLocation = new SourceCodeLocation(StartPosition, EndPosition);
                    mappingElem.GeneratedCodeLocation = new SourceCodeLocation(generatedCodeStartPos, generatedCodePosition);
                }
                // mapping.Add(mappingElem);
            } 
            catch (Exception EX_NAME) 
            {
                MainManager.WriteError(EX_NAME);
            }
            return resCode;
        }

        public string GetParameterAssignmentCode(string inputListType, int identation, out string paramCode, out int extendableVarsNum,out bool HasTimeParam)
        {
            string result = "";
            paramCode = "";
            HasTimeParam = false;
            extendableVarsNum = 0;
            try
            {
                string localIdent = ConfigFile.getTabs(identation);
                bool hasOutParam = false;
                //var instance = (FBInstance)VariableManager.FindVariable(funcName);
              //  string pouName = CalledBlockName;
                var pouBase = RelatedPou;//BlockDepository.Instance[pouName] ?? BlockDepository.Instance[instance.TypeName];
                int i = 0;
                int varNumber = 0;
                if (pouBase.PouType == PouType.FunctionBlock && paramAssignments.GetParamAssignmentByParamName("ENI") == null && pouBase.VariableManager.getVariableByName("ENI") != null)
                {
                    result += localIdent + Fbinstance.Name + "." + "ENI" + " = true; \r\n";
                }

                
               var format = new string[paramAssignments.InParamAssignments.Count - (paramAssignments.GetParamAssignmentByParamName("ENI") == null ? 0 : 1)];
                
               foreach (ParamAssignment pa in paramAssignments)
                {
                    try
                    {
                        if (pa is ParamAssignment_InParam)
                        {
                            if (pouBase.PouType == PouType.Function && pa.ParameterName == "ENI")
                            {
                                i++;
                                continue;
                            }                               
                            string Str;
                            var paIn = pa as ParamAssignment_InParam;
                            if (!string.IsNullOrEmpty(paIn.ParameterName))
                            {
                                string expressionCode = paIn.expression.GetCode(out Str, identation);
                                if (RelatedPou.IsFunction)
                                {
                                    DataType paramResType = null;
                                    if ( pa.expression!=null)
                                         paramResType = pa.expression.getResultType();
                                    //if (paramResType != null && paramResType.Name.ToUpper() == "TIME")
                                    //{

                                    //    var paramType = paramResType.getRefrenceCode();
                                    //    if (pouBase.Category == "Comparison")//Name == "_farineh_GT")
                                    //    {
                                    //        paramType = "float";
                                    //    }
                                    //    HasTimeParam = true;
                                    //    string varName = pa.ParameterName + "_" + paramResType.Name + varNumber.ToString();
                                    //    paramCode += paramType + " " + varName + " =" + expressionCode + " ;\r\n";
                                    //    format[varNumber] = varName;
                                    //}
                                    //else
                                    format[varNumber] = expressionCode;
                                }
                                else
                                {
                                   // result +=  localIdent + Fbinstance.Name + "->" + paramAssignments[i].ParameterName + " = " +
                                    //          expressionCode +  "; \r\n" ;
                                    result += localIdent + Fbinstance.Name + "." + paramAssignments[i].ParameterName + " = " +
                                             expressionCode + "; \r\n";
                                    result = Str + result;
                                }
                           }
                            else
                            {
                                if(RelatedPou.IsFunction)
                                {
                                        format[varNumber] += paramAssignments[i].expression.GetCode(out Str, identation);
                                }
                                else
                                {
                                    result += localIdent + TempVarName + "." + pouBase.VariableManager.getParamName(varNumber) + " = " +
                                              paramAssignments[i].expression.GetCode(out Str, identation) + "; \r\n";
                                    result = Str + result;
                                }
                            }
                            varNumber++;
                        }
                        else
                            hasOutParam = true;
                        i++;
                       
                    }

                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }

               extendableVarsNum = varNumber;
                if (pouBase.IsFunction)
                {
                    if(format.Length > 0)
                    {
                        result = "";
                        if (pouBase.Nary == 1)
                        {
                            result = pouBase.RelatedOperator + format[0];
                        }
                        else
                        {
                            int iterator = 0;
                            if (pouBase.Name.Equals(DataType.BRAND_NAME +"MUX"))
                            {
                                paramCode = format[0];
                                iterator = 1;
                                extendableVarsNum = varNumber - 1;
                            }
                            for (; iterator < format.Length - 1; ++iterator)
                            {
                                //if (pouBase.Name == "_farineh_GT")
                                //    result += "\r\n";
                                result += format[iterator] + pouBase.RelatedOperator;
                            }
                            result += format[format.Length - 1];
                        }
                    }
                    if (pouBase.IsInline)
                    {
                        if (!result.Equals(""))
                            result = "(" + result + ")";
                     }
                    else if (pouBase.ArrayInput)
                    {
                        result = getActualOutputType().getRefrenceCode() + " " + /*RelatedVariable.Name*/TempVarName + "Array[" + extendableVarsNum + "]  = {" + result + "}; \r\n";
                    }
                }//IsFunctionBlock
                else
                {
                    var functionBlockPou = pouBase;
                    if (functionBlockPou.VariableInput)
                        result += localIdent + Fbinstance.Name + ".Multiplicity = " + (functionBlockPou.InputCount - 1) + ";\r\n";
                    if (!functionBlockPou.UserDefined)
                    {
                        result += localIdent + Fbinstance.Name + ".Run(); \r\n";
                    }
                    else
                    {
                        result += localIdent + Fbinstance.Name + ".DoPOU(); \r\n";
                    }

                    if (hasOutParam)
                        for (i = 0; i < paramAssignments.Count; i++)
                            if (paramAssignments[i] is ParamAssignment_OutParam)
                            {
                                result += paramAssignments[i].GetCode(identation);
                            }

                    functionBlockPou.VariableManager.InputVars.Collapse();
                }

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            
            return result;
        }

        
        public override string ToString()
        {
            return CalledBlockName;
        }
    }
}

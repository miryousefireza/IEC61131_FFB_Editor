using System;
using System.Collections.Generic;
using System.IO;
using Antlr.StringTemplate;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.FFB.SFC;
using DXS.PCE.FFB.SFC.Compiler;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.FFD;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using Excel;

namespace DXS.PCE.Builder
{
    public static class PouCodeGenerator
    {
        internal static Dictionary<string, string> getPOUCPPCode(ref bool compiledProjectResult,
                                                                IDictionary<string, string> pouCode, PouBase pou,
                                                                ErrorElementCollection errors)
        {
            var result = new Dictionary<string, string>();
            const string Code = "";
            try
            {
                string POUName;
                if (pou.UserDefined && pou.PouType == PouType.Function)
                    POUName = pou.SingleName + "Function";
                else
                    POUName = pou.SingleName;


                var group = new StringTemplateGroup("myGroup", Configs.TemplatesPath);
                string templateName;
                
                    templateName = "POUCPPTemplate";
                

                StringTemplate POUCPPTemplate = group.GetInstanceOf(templateName);
                POUCPPTemplate.SetAttribute("POUFileName", pou.SingleName);
                POUCPPTemplate.SetAttribute("POUName", POUName);
                POUCPPTemplate.SetAttribute("hasExternalParameter", pou.HasExternalParameter);

                POUCPPTemplate.SetAttribute("isBodySFC", pou.Body is BodySFC);
                POUCPPTemplate.SetAttribute("isBodyFBD", pou.Body is BodyFbd);

                var preRun = "";
                var postRun = "";
                if (pou.Body is BodySFC)
                {
                    preRun = pouCode["preRunCode"];
                    postRun = pouCode["postRunCode"];
                }

                POUCPPTemplate.SetAttribute("PreRun", preRun);
                POUCPPTemplate.SetAttribute("PostRun", postRun);
                //if (pouCode.ContainsKey("FunctionInst"))
                //    POUCPPTemplate.SetAttribute("FunctionInst", pouCode["FunctionInst"]);
                //else
                //    POUCPPTemplate.SetAttribute("FunctionInst", "");
                POUCPPTemplate.SetAttribute("VariableDeclaration", pouCode["VariableDeclaration"]);
                if (pouCode.ContainsKey("VariableInit"))
                    POUCPPTemplate.SetAttribute("VariableInit", pouCode["VariableInit"]);


                //Constructors and Distructors
                const string ConstructorCode = "";

                /*
                foreach (FBInstance fbinstance in pou.VariableManager.FunctionInstances)
                {
                    if (fbinstance != null && fbinstance.POU != null && fbinstance.POU.InputPins.Count > 0 &&
                        fbinstance.POU.InputPins[0].Type.SourceDT.IsVoidStar)
                    {
                        DataType dt = TypeManager.Instance.GetDataType(fbinstance.ActualTypeName);
                        if (dt != null)
                        {
                            dt = dt.GetLeafType();
                            ConstructorCode += "strcpy(" + fbinstance.Name + ".ActualType , \"" + dt.Name + "\");\r\n";
                        }
                    }
                }
                */
                if (pou.Body is BodySFC)
                {
                    var ActionsRunCodeTemplate = group.GetInstanceOf("ActionsRunCodeTemplate");

                    string ActionsRunCode = "";
                    int index;
                    foreach (SFCAction action in pou.Actions)
                    {
                        var ActionRunCodeTmp = group.GetInstanceOf("ActionRunCodeTemplate");

                        Dictionary<string, string> generatedCode;
                        var Pos = new Position(0, 0, 0);
                        action.Body.CodeMapping.Clear();
                        compiledProjectResult &= action.Body.Compile(action, errors, out generatedCode, ref Pos);
                        if (compiledProjectResult)
                        {
                            ActionRunCodeTmp.SetAttribute("POUName", POUName);
                            index = pou /*(pou.Body as BodySFC).SfcCompiler.ActionList*/.Actions.IndexOf(action.Name);
                            ActionRunCodeTmp.SetAttribute("ActionName", action.Name);
                            ActionRunCodeTmp.SetAttribute("index", index);
                            ActionRunCodeTmp.SetAttribute("isBodyLD", action.Body is BodyLD);
                            ActionRunCodeTmp.SetAttribute("isBodyIL", action.Body is BodyIL);
                            ActionRunCodeTmp.SetAttribute("Run", generatedCode["Run"]);

                            var ActionStr = new StringList {Text = ActionRunCodeTmp.ToString()};
                            foreach (Mapping map in action.Body.CodeMapping)
                            {
                                ((SourceCodeLocation)map.GeneratedCodeLocation).StartLineNo += ActionStr.Count + 1;
                                ((SourceCodeLocation)map.GeneratedCodeLocation).EndLineNo += ActionStr.Count + 1;
                            }
                            ActionsRunCode += ActionRunCodeTmp.ToString();
                        }
                    }
                    ActionsRunCodeTemplate.SetAttribute("ActionsRunCode", ActionsRunCode);

                    index = 0;
                    string TransitionCheckCodeInsideSwitch = "";
                    string TransitionForceCheckTemp = "";
                    foreach (SFCElement t in pou.Body.Elements)
                    {
                        if (t is SFCTransitionBlock)
                        {
                            var tr = t as SFCTransitionBlock;
                            var transitionForceCheckTemplate =
                                group.GetInstanceOf("TransitionForceCheckCodeTemplate");
                            transitionForceCheckTemplate.SetAttribute("TransitionID", tr.LocalId);
                            transitionForceCheckTemplate.SetAttribute("TransitionResult", tr.ForceVariableName/*SFCTransitionBlock.SFC_TRANSITIONBLOCK_FOCEVARNAME + tr.LocalId*/);
                            TransitionForceCheckTemp += transitionForceCheckTemplate.ToString();
                        }
                    }
                    foreach (TransitionR t in ((BodySFC)pou.Body).SfcCompiler.TransitionList)
                    {
                        Dictionary<string, string> generatedCode;
                        var Pos = new Position(0, 0, 0);
                        var transitionCheckCodeTemplate = group.GetInstanceOf("TransitionCheckCodeTemplate");
                        transitionCheckCodeTemplate.SetAttribute("isBooleanTransition", t.IsBooleanTransition);
                        transitionCheckCodeTemplate.SetAttribute("TransitionID", t.TransitionID);
                        if (t.Condition.ToUpper() == "TRUE" || t.Condition.ToUpper() == "FALSE")
                        {
                            string transitionCondition = t.TransitionID.ToString();
                            transitionCheckCodeTemplate.SetAttribute("TransitionCondition", transitionCondition);
                            transitionCheckCodeTemplate.SetAttribute("isBodyIL", false);
                            transitionCheckCodeTemplate.SetAttribute("isBodyLD", false);
                            var condisionCode = t.Condition.ToLower();
                            transitionCheckCodeTemplate.SetAttribute("TransitionResult",
                                                                     t.NegateStr + condisionCode);
                            transitionCheckCodeTemplate.SetAttribute("Run", "");
                            TransitionCheckCodeInsideSwitch += transitionCheckCodeTemplate.ToString();
                            index++;
                            continue;
                        }

                        var transition = pou.Transitions[t.Condition];
                        if (transition != null)
                            transitionCheckCodeTemplate.SetAttribute("isBodyLD", transition.Body is BodyLD);
                        transitionCheckCodeTemplate.SetAttribute("NegateStr", t.NegateStr);
                        if (t.IsBooleanTransition || transition == null)
                        {
                            //                        VariableBase boolVar = pou.ContainerVariableManager.FindVariable(t.Condition);
                            //ke860821tempif (t.Expression.getResultType().getLeafType()!= "bool")
                            //ke860821temp    continue;

                            transitionCheckCodeTemplate.SetAttribute("TransitionCondition", t.TransitionID);
                            var conditionCode = t.Condition;
                            if (t.Expression != null && t.Expression.NonCastResultType != null)
                            {
                                var expRetType = t.Expression.NonCastResultType.GetLeafType();
                                //if (t.Expression is SimpleVarRefrence)
                                //var expVarRef= 
                                if (
                                    
                                    !TypeManager.Instance.IsSubType(expRetType,
                                                                    TypeManager.Instance.ElementaryBasicTypes[
                                                                        ElementaryTypesEnum.BOOL]))
                                {
                                    conditionCode = "(" + conditionCode + " !=0)";
                                }
                            }
                            transitionCheckCodeTemplate.SetAttribute("TransitionResult", conditionCode
                                /*t.Expression.GetCode(0)*/ /*boolVar.Name*/);

                            TransitionCheckCodeInsideSwitch += transitionCheckCodeTemplate.ToString();

                            index++;
                            continue;
                        }
                        transition.Body.CodeMapping.Clear();
                        compiledProjectResult &= transition.Body.Compile(transition, errors, out generatedCode, ref Pos);
                        if (compiledProjectResult)
                        {
                            transitionCheckCodeTemplate.SetAttribute("TransitionCondition", t.TransitionID);
                            transitionCheckCodeTemplate.SetAttribute("isBodyLD", transition.Body is BodyLD);
                            transitionCheckCodeTemplate.SetAttribute("isBodyIL", transition.Body is BodyIL);
                            transitionCheckCodeTemplate.SetAttribute("TransitionResult", transition.Name);

                            //instanceCode += generatedCode["FunctionInst"] + "\r\n";

                            var TransitionStr = new StringList();
                            TransitionStr.Text = transitionCheckCodeTemplate.ToString();
                            foreach (Mapping map in transition.Body.CodeMapping)
                            {
                                ((SourceCodeLocation)map.GeneratedCodeLocation).StartLineNo += TransitionStr.Count + 1;
                                ((SourceCodeLocation)map.GeneratedCodeLocation).EndLineNo += TransitionStr.Count + 1;
                            }
                            string runCode = generatedCode["Run"].Replace("return", "return " + transition.Name);
                            transitionCheckCodeTemplate.SetAttribute("Run", runCode);

                            TransitionCheckCodeInsideSwitch += transitionCheckCodeTemplate.ToString();
                        }
                        index++;
                    }
                    //                                    TransitionCheckCode += "default: return true;";


                    StringTemplate transitionsCheckCodeTemplate = group.GetInstanceOf("TransitionsCheckCodeTemplate");
                    transitionsCheckCodeTemplate.SetAttribute("TransitionsCheckCode", TransitionCheckCodeInsideSwitch);
                    StringTemplate transitionsForceCheckCodeTemplate =
                        group.GetInstanceOf("TransitionsForceCheckCodeTemplate");
                    transitionsForceCheckCodeTemplate.SetAttribute("TransitionCheckCode", TransitionForceCheckTemp);
                    //result.Add("FunctionInst", instanceCode);

                    var CodeStr = new StringList {Text = Code};
                    foreach (Transition transition in pou.Transitions)
                    {
                        foreach (Mapping map in transition.Body.CodeMapping)
                        {
                            ((SourceCodeLocation)map.GeneratedCodeLocation).StartLineNo += CodeStr.Count;
                            ((SourceCodeLocation)map.GeneratedCodeLocation).EndLineNo += CodeStr.Count;
                        }
                    }

                    CodeStr = new StringList {Text = Code};
                    foreach (SFCAction action in pou.Actions)
                    {
                        foreach (Mapping map in action.Body.CodeMapping)
                        {
                            ((SourceCodeLocation)map.GeneratedCodeLocation).StartLineNo += CodeStr.Count;
                            ((SourceCodeLocation)map.GeneratedCodeLocation).EndLineNo += CodeStr.Count;
                        }
                    }
                     
                    POUCPPTemplate.SetAttribute("ConstructorCode", ConstructorCode);
                    POUCPPTemplate.SetAttribute("StructureInit", pouCode["StructureInit"]);
                    POUCPPTemplate.SetAttribute("Finalization", pouCode["destructor"]);
                    POUCPPTemplate.SetAttribute("VariableInit", pouCode["VariableInit"]);
                    POUCPPTemplate.SetAttribute("Initialization", pouCode["Initialization"]);
                    POUCPPTemplate.SetAttribute("TransitionsCheckCode", transitionsCheckCodeTemplate.ToString());
                    POUCPPTemplate.SetAttribute("TransitionsForceCheckCode",
                                                transitionsForceCheckCodeTemplate.ToString());
                    POUCPPTemplate.SetAttribute("ActionsRunCode", ActionsRunCodeTemplate.ToString());
                }
                else // Body is not SFC
                {
                    POUCPPTemplate.SetAttribute("ConstructorCode", ConstructorCode);
                    POUCPPTemplate.SetAttribute("StructureInit", "");
                    POUCPPTemplate.SetAttribute("VariableInit", "");
                    POUCPPTemplate.SetAttribute("TransitionsCheckCode", "");
                    POUCPPTemplate.SetAttribute("ActionsRunCode", "");
                    //        POUCPPTemplate.SetAttribute("jump","");
                    //          Code = POUCPPTemplate.ToString();

                    var sl = new StringList {Text = Code};

                    foreach (Mapping map in pou.Body.CodeMapping)
                    {
                        try
                        {
                            var location = (SourceCodeLocation) map.GeneratedCodeLocation;
                            if(location != null)
                            {
                                location.StartLineNo += sl.Count;
                                location.EndLineNo += sl.Count;
                            }
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }
                    string jumpCode = "";
                    if ((!(pou.Body is BodyFbd)) && pouCode.ContainsKey("jump"))
                        jumpCode = pouCode["jump"] + "\r\n";
                    POUCPPTemplate.SetAttribute("jump", jumpCode);
                    POUCPPTemplate.SetAttribute("Initialization", pouCode["Initialization"]);
                    POUCPPTemplate.SetAttribute("Run", pouCode["Run"]);
                }
                if (pouCode.ContainsKey("SnapIn"))
                    POUCPPTemplate.SetAttribute("SnapIn", pouCode["SnapIn"]);
                if (pouCode.ContainsKey("SnapOut"))
                    POUCPPTemplate.SetAttribute("SnapOut", pouCode["SnapOut"]);

                //inorder to be used in optimization
                POUCPPTemplate.SetAttribute("versionNumber", pou.Body.FullVersion.PrintVersion());
                result.Add("Code", POUCPPTemplate.ToString());
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return result;
        }

        public static string getPouHeaderCode(IDictionary<string, string> pouCode, PouBase pou)
        {
            try
            {
                string POUName;
                if (pou.UserDefined && pou.PouType == PouType.Function)
                    POUName = pou.SingleName + "Function";
                else
                    POUName = pou.SingleName;

                var group = new StringTemplateGroup("myGroup", Configs.TemplatesPath);
                string headerTemplate ;
               
                    headerTemplate = "POUHeaderTemplate";


                StringTemplate template = group.GetInstanceOf(headerTemplate);
                template.SetAttribute("POUName", POUName);
                var headerCode = pouCode["Header"];
                template.SetAttribute("Header", headerCode);
                template.SetAttribute("isBodySFC", pou.Body is BodySFC);
                template.SetAttribute("isBodyFBD", pou.Body is BodyFFD);
                template.SetAttribute("hasExternalParameter", pou.HasExternalParameter);
                template.SetAttribute("isBodyLD", pou.Body is BodyLD);
                template.SetAttribute("isBodyST", pou.Body is BodyST);
                template.SetAttribute("isBodyIL", pou.Body is BodyIL);
                template.SetAttribute("Initialization", pouCode["Initialization"]);
                template.SetAttribute("Headerpoucod", pouCode["Header"]);

                template.SetAttribute("VariableDeclaration", pouCode["VariableDeclaration"]);

                //template.SetAttribute("FunctionInst", pouCode["FunctionInst"]);
                //  template.SetAttribute("Z_CTOR", pouCode["Z_CTOR"]);
                //template.SetAttribute("Run", pouCode["Run"]);
               // template.SetAttribute("Z_PARAM", pouCode["Z_PARAM"]);

                string result = template.ToString();


                Dictionary<string, string> typeDeclaration = TypeManager.Instance.getDefinitionCode();
                foreach (string key in typeDeclaration.Keys)
                {
                    StreamWriter sw = File.CreateText(CodeGenerator.CodeGenerator.OutputPathCPP + key);
                    if (key.EndsWith(".h"))
                        result += "#include \"" + key + "\"\r\n";
                    sw.Write(typeDeclaration[key]);
                    sw.Close();
                }
                return result;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return "";
        }

        public static string getCMake2Code(IDictionary<string, string> pouCode, PouBase pou)
        {
            try
            {


                string result = "";// File.ReadAllText("file.txt");



                return result;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return "";


        }


        public static string getPouInterfaceCode(IDictionary<string, string> pouCode, PouBase pou)
        {

            try
            {
                string POUName;
                if (pou.UserDefined && pou.PouType == PouType.Function)
                    POUName = pou.SingleName + "Function";
                else
                    POUName = pou.SingleName;

                var group = new StringTemplateGroup("myGroup", Configs.TemplatesPath);
                string headerTemplate;
                headerTemplate = "Zinterface";
                StringTemplate template = group.GetInstanceOf(headerTemplate);
                template.SetAttribute("POUName", POUName);
                string result = template.ToString();
                return result;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return "";

        }

        public static string getPouCmakeCode(IDictionary<string, string> pouCode, PouBase pou)
        {
            try
            {
                string POUName;
                if (pou.UserDefined && pou.PouType == PouType.Function)
                    POUName = pou.SingleName + "Function";
                else
                    POUName = pou.SingleName;

                var group = new StringTemplateGroup("myGroup", Configs.TemplatesPath);
                string headerTemplate;
                headerTemplate = "ZCMakeLists";
                StringTemplate template = group.GetInstanceOf(headerTemplate);
                template.SetAttribute("POUName", POUName);
                string result = template.ToString();
                return result;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return "";
        }
    }
}

//using DXS.UI.LiteralTextBox;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.Builder.Compiler;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Debugging;
using DXS.PCE.HSENetwork;
using DXS.PCE.Main.Dialog;
using DXS.PCE.VariableManagement;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.FFB.Ladder.Compiler
{
    /// <summary>
    /// Summary description for TLadderCompiler.
    /// </summary>
    public class LadderCompiler
    {
        ////private TLadderEditor ladderEditor;

        ////public TLadderEditor LadderEditor
        ////{
        ////    get { return ladderEditor; }
        ////    set { ladderEditor = value; }
        ////}
        public void AddDebuggingCheck(ref string code)
        {
            if (!StaticNums.isCSharp && StaticNums.haveBreakpoint)
                code += "Check();\r\n";
            //breakPointStr = localIdent + "L" + mapping.Count + ": " +
            //                getCheckingBreakpointCode(mapping.Count, identation);

        }

        public void AddDebuggingUnCheck(ref string code)
        {
            if (!StaticNums.isCSharp && StaticNums.haveBreakpoint)
                code += "UnCheck();\r\n";
            //breakPointStr = localIdent + "L" + mapping.Count + ": " +
            //                getCheckingBreakpointCode(mapping.Count, identation);

        }
        public void ErrorAndRaise(string Msg, LadderElement aElement)
        {
            ////bool refreshStatus = LadderEditor.CanRefresh;
            ////LadderEditor.RefreshOff();
            ////LadderEditor.DeselectAll();
            aElement.Error = true;
            aElement.AddError(Msg);
            ////if (refreshStatus)
            ////    LadderEditor.RefreshOn();
            ////LadderEditor.FocusCurrentElement();
            //			MessageBox.Show(Msg, "Validation Error", MessageBoxButtons.OK);
            //	throw new Exception(Msg);
        }

        #region Properties

        private Ladder ladder;

        public LadderCompiler(Ladder Ladder)
        {
            ////this.LadderEditor = pLadderEditor;
            ////this.Ladder = pLadderEditor.Ladder;
            this.Ladder = Ladder;
        }

        public string ErrorMessage
        {
            get { return FErrorMessage; }
            set { SetErrorMessage(value); }
        }

        public Ladder Ladder
        {
            get { return ladder; }
            set { ladder = value; }
        }

        public VariableManager VariableManager
        {
            get { return Ladder.VariableManager; }
        }

        public CompilerClass compiler
        {
            get { return VariableManager.Compiler; }
        }

        public FunctionBlockDepository FunctionBlockDepository
        {
            get { return BlockDepository.Instance.FunctionBlockDepository; }
        }

        public FunctionDepository FunctionDepository
        {
            get { return BlockDepository.Instance.FunctionDepository; }
        }

        public string OutputFileName
        {
            get { return FOutputFileName; }
            set { SetOutputFileName(value); }
        }

        public string TargetPath
        {
            get { return FTargetPath; }
            set { SetTargetPath(value); }
        }

        public string C51Path
        {
            get { return FC51Path; }
            set { FC51Path = value; }
        }

        public string LibPath
        {
            get { return FLibPath; }
            set { FLibPath = value; }
        }

        //		public TPOULibraryManager LibraryManager
        //		{
        //			get 
        //			{
        //				return null;
        //				//return  BlockDepository.POULibraryManager;
        //			}
        //		}

        #endregion

        #region Fields

//        private TLadderEditor FLadderEditor = null;
        private int CoilID = 0;
        private int ContactID = 0;
        private string FC51Path = null;
        private string FCompiledString = null;
        private string FErrorMessage = null;
        private int FIndentCount = 0;
        private string FLibPath = null;
        private string FOutputFileName = null;
        private string FTargetPath = null;
        private string Header = "";
        //		private TCompiler FCompiler;
        //		private TFunctionProperty F = null;

        //RAZAVI
//        public static int NumOfFunctions = 0;
        private ArrayList HeaderList = new ArrayList();
        private int JumpID;
        private int ORID;
        private int ORRungID;
        private int RungID;
        private string tempVars = "";
        #endregion

        #region Check methods

        public bool Check()
        {
            bool result;
            try
            {
                result = Ladder.Check();
                Ladder.BodyLD.DeselectAll();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                //Console.Out.WriteLine(e.Message);
                result = false;
                //MessageBox.Show("An error occured while checking SFC!");
            }
            return result;
        }

        public bool CheckLadder()
        {
            return Ladder.Check();
        }

        public bool LiteralIsValid(string text, string ExpectedType, TKind Kind)
        {
            if (compiler != null)
            {
                if (!compiler.Test(text, Kind))
                    return false;
                if (Kind == TKind._constant)
                {
                    DataType TokenStorageType =
                        TypeManager.Instance.GetDataType(compiler.Token.StorageType).GetLeafType();
                    DataType ExpectedDataType =
                        TypeManager.Instance.GetDataType(ExpectedType).GetLeafType();
                    return TypeManager.Instance.IsSubType(TokenStorageType, ExpectedDataType);
                    //	return compiler.TypeManager.IsSubType(compiler.TypeManager.getMainType(compiler.Token.StorageType), compiler.TypeManager.getMainType(ExpectedType));
                }
                else
                    return true;
            }
            return false;
        }

        public bool CheckValidity()
        {
            bool result;

            //			literalEdit = new LiteralEdit(this.Owner);
            try
            {
                //TODO: remove comment
                //				if ((LibraryManager == null))
                //				{
                //					MessageBox.Show("Library manager not defined.", "Error", MessageBoxButtons.OK);
                //					throw new Exception("");
                //				}
                result = CheckLadder();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e); //"Internal Error: Ladder Compiler=>CheckValidity:" + e.Message);
                result = false;
            }

            return result;
        }

        #endregion

        #region Create Code

        public void CreateID(LadderElement AnElement)
        {
            int I;
            if (AnElement == null)
            {
                return;
            }
            if ((AnElement is LDRung) && (!(AnElement is LDORRung)))
            {
                RungID++;
                AnElement.ID = "RUNG_" + (RungID);
                AnElement.LocalId = RungID;
            }
            if (AnElement is LDCoil)
            {
                CoilID++;
                AnElement.ID = "COIL_" + (CoilID);
                AnElement.LocalId = CoilID;
                return;
            }
            if (AnElement is LDContact)
            {
                ContactID++;
                AnElement.ID = "CONTACT_" + (ContactID);
                AnElement.LocalId = ContactID;
                return;
            }
            if (AnElement is LDJump)
            {
                JumpID++;
                AnElement.ID = "JUMP_" + (JumpID);
                AnElement.LocalId = JumpID;
                return;
            }
            if (AnElement is LDOR)
            {
                ORID++;
                AnElement.ID = "OR_" + (ORID);
                AnElement.LocalId = ORID;
            }
            if ((AnElement is LDORRung))
            {
                ORRungID++;
                AnElement.ID = "ORRung_" + (ORRungID);
                AnElement.LocalId = ORRungID;
            }
            for (I = 0; I <= AnElement.Count - 1; I++)
            {
                CreateID(AnElement.getLadderElement(I));
            }
        }

        public void CreateIDs()
        {
            CoilID = 0;
            ContactID = 0;
            RungID = 0;
            JumpID = 0;
            ORID = 0;
            ORRungID = 0;
            CreateID(Ladder);
        }

        public void CreateIncludes(LadderElement Element)
        {
            //			int I = 0;
            //			string S = null;
            //TODO: remove comment
            //			for (I = 0; I <= LibraryManager.Count - 1; I ++ )
            //			{
            //				S = LibraryManager.getUsedPOU(I).FileName;
            //				AddToLine("#include \"" + S.Substring(1 - 1 ,S.Length - 4) + ".h\"");
            //				GoToNextLine();
            //			}
        }

        public void CreateLibInclude()
        {
            CreateIncludes(Ladder);
        }

        public void CreateInitFBs(LadderElement Element)
        {
            int I;
            // (*    This is disasterous: the order of initializing FBs is important{}for I := 0 to Element.Count - 1 do{}with Element do{}begin{}if (getElement(I) is TLDORRung) then{}CreateInitFBs(getElement(I)){}
            // else if (getElement(I) is TLDOR) then{}CreateInitFBs(getElement(I)){}else if (getElement(I) is TLDRung) then{}CreateInitFBs(getElement(I)){}else if (getElement(I) is TFunctionBlock) then{}begin{}AddToLine(getElement(I).Variable+'.Init(++UnitId);');{}GoToNextLine;{}end;{}end;{}*)
            for (I = 0; I <= VariableManager.Count - 1; I++)
            {
                if ((VariableManager.GetVariable(I).getVariableKind() ==
                     TVariableKind.FunctionBlock))
                {
                    AddToLine(VariableManager.GetVariable(I).Name + ".Init(++UnitId);");
                    GoToNextLine();
                }
            }
        }

        public string CreateInitOtherVars(LadderElement Element)
        {
            string result = "";
            for (int I = 0; I <= Element.Count - 1; I++)
            {
                if ((Element.SubElements[I] is LDORRung))
                {
                    result += /*"bool "+ */ Element.getLadderElement(I).ID + " = false;\r\n";
                    result += CreateInitOtherVars(Element.getLadderElement(I));
                }
                else if ((Element.SubElements[I] is LDOR))
                    result += CreateInitOtherVars(Element.getLadderElement(I));
                else if ((Element.SubElements[I] is LDRung))
                    result += CreateInitOtherVars(Element.getLadderElement(I));
                else if ((Element.SubElements[I] is LDContact))
                {
                }
                else if ((Element.SubElements[I] is LDCoil))
                {
                    switch (((LDCoil) (Element.SubElements[I])).CoilType)
                    {
                        case CoilType.Positive:
                            result += /*"bool "+ */ Element.getLadderElement(I).ID + " = false;\r\n";
                            break;
                        case CoilType.Negative:
                            result += /*"bool "+ */ Element.getLadderElement(I).ID + " = false;\r\n";
                            break;
                    }
                }
            }
            return result;
        }

        public string CreateInit()
        {
            string result = "";
            result += "{\r\nPOUBase::Initialize();\r\n";
            //else
            //result += "void " + "Init(unsigned long &UnitId){\r\n";

            //result += "m_nId = UnitId;\r\n";
            //result += "m_nMonitSessionId = UnitId;\r\n";
            result += ConfigFile.InsertTabs(1, CreateInitOtherVars(ladder));


            //for (I = 0; I <= ContainerVariableManager.Count - 1; I++)
            //{
            //    if ((VariableManager.getVariable(I).VarClass != TVariableClass.Extern))
            //    {
            //        if ((VariableManager.getVariable(I).getVariableKind(TypeManager.Instance) == TVariableKind.Simple))
            //        {
            //            result += VariableManager.getVariable(I).Name + " = ";
            //            if ((VariableManager.getVariable(I).InitialValueObj != null))
            //            {
            //                if (VariableManager.getVariable(I).TypeName != "STRING")
            //                {
            //                    S = VariableManager.getVariable(I).InitialValueObj.ToString();
            //                    if ((VariableManager.getVariable(I).TypeName == "TIME"))
            //                    {
            //                        S = LadderBaseTypes.ConvertConstant(S);
            //                    }
            //                    result += S + ";\r\n";
            //                }
            //                else
            //                {
            //                    result += '\"' + VariableManager.getVariable(I).InitialValueObj.ToString() + '\"' + ";\r\n";
            //                }
            //            }
            //            else
            //            {
            //                if (VariableManager.getVariable(I).TypeName != "STRING")
            //                {
            //                    result += "0;\r\n";
            //                }
            //                else
            //                {
            //                    result += "\"\";\r\n";
            //                }
            //            }
            //        }
            //    }

            //}
            //CreateInitFBs(Ladder);
            //result += CreateInitOtherVars(Ladder)+"\r\n";
            result += "}\r\n";

            return result;
        }

        public void CreateAccessRead()
        {
            //			int I = 0;
            //			AddToLine("void " + "AccessRead(){");
            //			IncIndent(1);
            //			GoToNextLine();
            //			for (I = 0; I <= VariableManager.Count - 1; I ++ )
            //			{
            //				if ((VariableManager.getVariable(I).AccessAlias != "") && (VariableManager.getVariable(I).AccessType == TypeDefs.TAccessType.ReadOnly))
            //				{
            //					AddToLine(VariableManager.getVariable(I).AccessAlias + " = " + VariableManager.getVariable(I).Name + ';');
            //					GoToNextLine();
            //				}
            //			}
            //			DecIndent(1);
            //			GoToNextLine();
            //			AddToLine("}");
            //			GoToNextLine();
        }

        public void CreateAccessWrite()
        {
            //			int I = 0;
            //			AddToLine("void " + "AccessWrite(){");
            //			IncIndent(1);
            //			GoToNextLine();
            //			for (I = 0; I <= VariableManager.Count - 1; I ++ )
            //			{
            //				if ((VariableManager.getVariable(I).AccessAlias != "") && (VariableManager.getVariable(I).AccessType == TypeDefs.TAccessType.ReadWrite))
            //				{
            //					AddToLine(VariableManager.getVariable(I).Name + " = " + VariableManager.getVariable(I).AccessAlias + ';');
            //					GoToNextLine();
            //				}
            //			}
            //			DecIndent(1);
            //			GoToNextLine();
            //			AddToLine("}");
            //			GoToNextLine();
        }

        public void CreateReadRetentives()
        {
            int I;
            AddToLine("void " + "ReadRetentiveVariables(){");
            IncIndent(1);
            GoToNextLine();
            int Counter = 0;
            for (I = 0; I <= VariableManager.Count - 1; I++)
            {
                if (VariableManager.GetVariable(I).Retain)
                {
                    AddToLine("ReadRetVar(TaskId, m_nId, " + (Counter + 1) + ", " +
                              VariableManager.GetVariable(I).Name + ");");
                    Counter++;
                    GoToNextLine();
                }
            }
            DecIndent(1);
            GoToNextLine();
            AddToLine("}");
            GoToNextLine();
        }

        public void CreateWriteRetentives()
        {
            int I;
            AddToLine("void " + "WriteRetentiveVariables(){");
            IncIndent(1);
            GoToNextLine();
            int Counter = 0;
            for (I = 0; I <= VariableManager.Count - 1; I++)
            {
                if (VariableManager.GetVariable(I).Retain)
                {
                    AddToLine("WriteRetVar(TaskId, m_nId, " + (Counter + 1) + ", " +
                              VariableManager.GetVariable(I).Name + ");");
                    Counter++;
                    GoToNextLine();
                }
            }
            DecIndent(1);
            GoToNextLine();
            AddToLine("}");
            GoToNextLine();
        }

        public void CreateSetInput()
        {
            int i;
            AddToLine("void " + "setInput(int Index, TConstant AConstant) {");
            IncIndent(1);
            GoToNextLine();
            AddToLine("switch(Index) {");
            IncIndent(1);
            GoToNextLine();
            for (i = 0; i <= VariableManager.InputCount - 1; i++)
            {
                AddToLine("case " + (i) + ':');
                GoToNextLine();
                AddToLine(VariableManager.getInput(i).Name + " = AConstant.Value." +
                          VariableManager.getInput(i).TypeName + "Value;");
                GoToNextLine();
                AddToLine("break;");
                GoToNextLine();
            }
            DecIndent(1);
            GoToNextLine();
            AddToLine("};");
            DecIndent(1);
            GoToNextLine();
            AddToLine("}");
            GoToNextLine();
        }

        public void CreateGetOutput()
        {
            int i;
            AddToLine("TSimpleValue " + "getOutput(int Index) {");
            IncIndent(1);
            GoToNextLine();
            AddToLine("TSimpleValue Result;");
            GoToNextLine();
            AddToLine("switch(Index) {");
            IncIndent(1);
            GoToNextLine();
            for (i = 0; i <= VariableManager.OutputCount - 1; i++)
            {
                AddToLine("case " + (i) + ':');
                IncIndent(1);
                GoToNextLine();
                AddToLine("Result." + VariableManager.OutputVars[i].TypeName + "Value = " +
                          VariableManager.OutputVars[i].Name + ';');
                GoToNextLine();
                AddToLine("break;");
                DecIndent(1);
                GoToNextLine();
            }
            DecIndent(1);
            GoToNextLine();
            AddToLine("};");
            AddToLine("return Result;");
            GoToNextLine();
            DecIndent(1);
            GoToNextLine();
            AddToLine("}");
            GoToNextLine();
        }

        public void CreateLookupInit()
        {
            int I;
            // (*{}procedure CreateFBs(Element: TLadderElement; var CountID: Integer);{}var{}I: Integer;{}
            // begin{}for I := 0 to Element.Count - 1 do{}with Element do{}begin{}if (getElement(I) is TLDORRung) then{}else if (getElement(I) is TLDOR) then{}else if (getElement(I) is TLDRung) then{}CreateFBs(getElement(I), CountID){}else if (getElement(I) is TFunctionBlock) then{}begin{}AddToLine('/* variable # '+IntToStr(CountID)+' */');{}GoToNextLine;{}AddToLine('m_LookupTable.Set(&'{}+getElement(I).Variable+', '{}+IntToStr(CountID));{}AddToLine(', T_FB, 1, 3);');{}
            // Inc(CountID);{}GoToNextLine;{}end;{}end;{}end;{}*)
            AddToLine("int " + "LookupInit(){");
            IncIndent(1);
            GoToNextLine();
            int Count = 1;
            for (I = 0; I <= VariableManager.Count - 1; I++)
            {
                if (VariableManager.GetVariable(I).VarClass == VariableClass.Input)
                {
                    AddToLine("/* variable # " + (Count) + " */");
                    GoToNextLine();
                    AddToLine("m_LookupTable.Set(ref " + VariableManager.GetVariable(I).Name + ", " + (Count) +
                              ", T_" + VariableManager.GetVariable(I).TypeName + ", " +
                              BaseTypes.getSize(VariableManager.GetVariable(I).TypeName) + ", 1" + ");");
                    GoToNextLine();
                    Count++;
                }
                else if (VariableManager.GetVariable(I).VarClass == VariableClass.Output)
                {
                    AddToLine("/* variable # " + (Count) + " */");
                    GoToNextLine();
                    AddToLine("m_LookupTable.Set(ref " + VariableManager.GetVariable(I).Name + ", " + (Count) +
                              ", T_" + VariableManager.GetVariable(I).TypeName + ", " +
                              BaseTypes.getSize(VariableManager.GetVariable(I).TypeName) + ", 0" + ");");
                    GoToNextLine();
                    Count++;
                }
                else if (VariableManager.GetVariable(I).VarClass == VariableClass.Local)
                {
                    AddToLine("/* variable # " + (Count) + " */");
                    GoToNextLine();
                    if ((VariableManager.GetVariable(I).getVariableKind() ==
                         TVariableKind.FunctionBlock))
                    {
                        //						if (!TypeDefs.Constants.IsStandardFB(VariableManager.getVariable(I).TypeName) && (LibraryManager.IndexByName(VariableManager.getVariable(I).TypeName) ==  -1))
                        //						{
                        //							AddToLine("/* m_LookupTable.Set(" + VariableManager.getVariable(I).Name + "[: " + VariableManager.getVariable(I).TypeName + "]); UNKNOWN FUNCTION BLOCK */");
                        //						}
                        //						else
                        //						{
                        //							AddToLine("m_LookupTable.Set(ref " + VariableManager.getVariable(I).Name + ", " + (Count).ToString() + ", T_FB, 1, 3);");
                        //							Count ++;
                        //						}
                    }
                    else
                    {
                        AddToLine("m_LookupTable.Set(ref " + VariableManager.GetVariable(I).Name + ", " +
                                  (Count));
                        AddToLine(", T_" + VariableManager.GetVariable(I).TypeName + ", " +
                                  BaseTypes.getSize(VariableManager.GetVariable(I).TypeName) + ", 2" + ");");
                        Count++;
                    }
                    GoToNextLine();
                }
            }
            // //CreateFBs(Ladder, Count);   No longer needed
            AddToLine("return 0;");
            GoToNextLine();
            DecIndent(1);
            GoToNextLine();
            AddToLine("}");
            GoToNextLine();
        }

        public string CreateRun(ref LDRung alRung, List<Mapping> mapping, ref Position generatedCodePosition,
                                int identation)
        {
            string localIdent = ConfigFile.getTabs(1);
            string localIdent2 = ConfigFile.getTabs(2);
            Position tempStart = generatedCodePosition.Clone();
            string result = "";
            //if (! NetworkTreeView.StaticNums.isCSharp)
            //    result += "L" + mapping.Count + ": " + getCheckingBreakpointCode(mapping.Count);

            //Mapping mappingElem = new Mapping();
            //mapping.Add( mappingElem);

            if (!StaticNums.isCSharp)
            {
                result += "CurRungNo=0;\r\n";
                result += "NextRungNo=0;\r\n";
                result += "RungsFinished = false;\r\n";
            }
            result += "while (RungsFinished == false)\r\n";
            result += "{\r\n";
            result += localIdent + "switch (CurRungNo)\r\n";
            result += localIdent + "{\r\n";
            try
            {
                //NumOfFunctions = 0;
                generatedCodePosition = getNewPosition(tempStart, result);
                result += CompileElement(Ladder, mapping, ref generatedCodePosition, 2);
            }
            catch (Exception)
            {
                return "error";
            }
            result += localIdent2 + "default:\r\n";
            result += ConfigFile.getTabs(3) + "RungsFinished = true;\r\n";
            if (StaticNums.isCSharp)
                result += localIdent2 + "break;\r\n";
            result += localIdent + "}//switch end\r\n";
            result += localIdent + "CurRungNo = NextRungNo;\r\n";
            result += "}//while end\r\n";

            //generatedCodePosition = getNewPosition(tempStart, result);
            //mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());

            result = ConfigFile.InsertTabs(identation, result);
            return result;
        }

        #endregion

        #region Compile

        public string CompileElement(LadderElement Element, List<Mapping> mapping, ref Position generatedCodePosition,
                                     int identation)
        {
            string result = "";
            int I = 0;
            int J = 0;
            foreach (LadderElement subelem in Element.SubElements)
            {                
                if (subelem is LDORRung)
                    result += CreateOrRungCode(subelem as LDORRung, mapping, ref generatedCodePosition, identation);
                else if (subelem is LDOR)
                    result += CreateORCode(subelem as LDOR, ref J, mapping, ref generatedCodePosition, identation);
                else if ((subelem is LDRung))
                    result += CreateRungCode(subelem as LDRung,I, mapping, ref generatedCodePosition, identation);
                else if (subelem is LDContact)
                    result += CreateContactCode(subelem as LDContact , mapping, ref generatedCodePosition, identation);
                else if ((subelem is LDCoil))
                    result += CreateCoilCode(subelem as LDCoil , mapping, ref generatedCodePosition, identation);
                else if (subelem is LDReturn)
                {
                    Position tempStart = generatedCodePosition.Clone();
                    var mappingElem = new Mapping(subelem);

                    string localIdent = ConfigFile.getTabs(identation);
                    
                    mapping.Add(mappingElem);
                    result += localIdent + "return; \r\n";
                    generatedCodePosition = getNewPosition(tempStart, result);
                    mappingElem.editorLocation = new GraphicalElementLocation(Element.LocalId);
                    mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition);

                    #region Comment

                    /*										AddToLine("if(Stack.StackIsEmpty()){");
											IncIndent(1);
											GoToNextLine();
											AddToLine("printf(\"Run Time Error:Stack Empty\\r\\n\");");
											GoToNextLine();
											AddToLine("exit(0);");
											GoToNextLine();
											DecIndent(1);
											GoToNextLine();
											AddToLine("}");
											GoToNextLine();ssss
											AddToLine("switch(Stack.Pop()) of {");
											IncIndent(1);
											GoToNextLine();
											for (J = 1; J <= JumpID; J ++ )
											{
												// (*TO DO:{}find related label;{}use those jumps in switch which their destinatin is that label{}*)
												AddToLine("case " + (J).ToString() + ':');
												AddToLine("goto JUMP_" + (J).ToString() + ';');
												AddToLine("break;");
												GoToNextLine();
											}
											DecIndent(1);
											AddToLine("}");
											GoToNextLine();*/

                    #endregion

                    result = CreateDebugStatment(subelem, result);
                }
                else if (subelem is LDJump)
                    result += CreateJumpCode(subelem as LDJump, mapping, ref generatedCodePosition, identation);
                else if ((subelem is LDLabel))
                {
                }
                else if ((subelem is LDComment))
                {
                }
                else if (subelem is LDFunction_FunctionBlockBase)
                    result +=
                        CreatePOUCode(Element, I, ref J, mapping,
                                      ref generatedCodePosition, identation);
                //else if ((Element.SubElements[I] is TLDFunction))
                //    result += CreateFunctionCode(Element, I, ref J, mapping, ref generatedCodePosition);
                I++;
            }

            return result;
        }


        private string CreateOrRungCode(LDORRung orrung, List<Mapping> mapping,
                                        ref Position generatedCodePosition, int identation)
        {
            Position tempStart = generatedCodePosition.Clone();
            string result = "";

            Mapping mappingElem = new Mapping(orrung);
            mapping.Add(mappingElem /*Element.SubElements[I]*/);
            result += CompileElement(orrung, mapping, ref generatedCodePosition, 0);
            generatedCodePosition = getNewPosition(tempStart, result);
            mappingElem.editorLocation = new GraphicalElementLocation(orrung.LocalId);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());

            result = ConfigFile.InsertTabs(identation, result);
            result = CreateDebugStatment(orrung, result);
            return result;
        }

        private string CreateORCode(LDOR ldor , ref int J, List<Mapping> mapping,
                                    ref Position generatedCodePosition, int identation)
        {
            Position tempStart = generatedCodePosition.Clone();
            string result = "";
            string localIdent = ConfigFile.getTabs(1);

            result += "{// OR \r\n";
            //Position tempStart2 = getNewPosition(tempStart, result);
            for (J = 0; J <= ldor.Count - 1; J++)
            {
                tempVars += localIdent + "bool " + ldor.getLadderElement(J).ID + ";\r\n";
                if (J == 0)
                    result += localIdent + ldor.getLadderElement(J).ID + " = State; \r\n";
                else
                {
                    result += localIdent + ldor.getLadderElement(J).ID + " =" +
                              ldor.getLadderElement(J-1).ID + ";\r\n";
                    result += localIdent + ldor.getLadderElement(J-1).ID + " = State; \r\n";
                    result += localIdent + "State = " + ldor.getLadderElement(J).ID + ";\r\n";
                }
                generatedCodePosition = getNewPosition(tempStart, result);
                result += CompileElement(ldor.getLadderElement(J), mapping, ref generatedCodePosition, 1);
            }
            result += localIdent + "State = State ";
            for (J = 0; J <= ldor.Count - 2; J++)
            {
                result += "| " + ldor.getLadderElement(J).ID;
            }
            result += ";\r\n";
            result += "}//OR end" + ldor.ID;
            result += "\r\n";

            result = ConfigFile.InsertTabs(identation, result);
            result = CreateDebugStatment(ldor, result);
            
            return result;
        }

        private string CreateRungCode(LadderElement rungIn,int I, List<Mapping> mapping,
                                      ref Position generatedCodePosition, int identation)
        {
            if (rungIn == null || !(rungIn is LDRung))
                return "";
            var rung = rungIn as LDRung;
            Position tempStart = generatedCodePosition.Clone();
            string result = "";
            string localIdent = ConfigFile.getTabs(1);
            result += "case " + I + "://Rung \r\n";
            result += "{ \r\n";
            Position tempStart2 = getNewPosition(tempStart, result);

            var mappingElem = new Mapping(rung)
                                  {
                                      editorLocation = new GraphicalElementLocation(rung.LocalId)
                                  };

            mapping.Add(mappingElem /*rung*/);
            if ((rung.Count != 0))
            {
                result += localIdent + "State = true; \r\n";
                generatedCodePosition = getNewPosition(tempStart, result);
                result += CompileElement(rung, mapping, ref generatedCodePosition, 1);
                result += "\r\n";
            }

            //bool IsJump = false;
            //for (int i = 0; i < Element.Count; i++)
            //{
            //    if (rung.getElement(i) is TLDJump) IsJump = true;

            //}
            //  if (!(rung.getElement(Element.Count - 1) is TLDJump))              
            result += localIdent + "NextRungNo = CurRungNo + 1; \r\n";

            result += localIdent + "break;\r\n";
            result += "} // Rung end \r\n";
            generatedCodePosition = getNewPosition(tempStart, result);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart2, generatedCodePosition.Clone());

            result = CreateDebugStatment(rung, result);
            result = ConfigFile.InsertTabs(identation, result);
            return result;
        }

        private string CreateContactCode(LDContact contact, ICollection<Mapping> mapping,
                                         ref Position generatedCodePosition, int identation)
        {
            string result = "";
            Position tempStart = generatedCodePosition.Clone();
            string localIdent = ConfigFile.getTabs(1);
            result += "// LDContact "+contact.BindVariable+"\r\n";
            Position tempStart2 = getNewPosition(generatedCodePosition, result);
            
            //lineNumber++;
            Mapping mappingElem = new Mapping(contact);
            mapping.Add(mappingElem /*Element.SubElements[I]*/);
            switch (contact.ContactType)
            {
                case ContactType.Normal:
                    result += "State&= " + contact.BindVariable;
                    /*if (!VariableManager.LocalVars.Names.Contains(contact.BindVariable))
                        result += "Local;\r\n";
                    else*/
                    result += ";\r\n";
                    break;
                case ContactType.Negated:
                    result += "State &= !" + contact.BindVariable;
                   /* if (!VariableManager.LocalVars.Names.Contains(contact.BindVariable))
                        result += "Local;\r\n";
                    else */result += ";\r\n";
                    break;
                case ContactType.Positive:
                    result += "if(State &&" + contact.ID + "== false)\r\n";
                    result += "{\r\n";
                    result += localIdent + contact.BindVariable;
                    /*if (!VariableManager.LocalVars.Names.Contains(contact.BindVariable))
                        result += "Local = true;\r\n";
                    else */result += "= true;\r\n";

                    result += localIdent + contact.ID + "=1;\r\n";
                    result += "}else\r\n";
                    result += "{\r\n";
                    result += localIdent + contact.BindVariable;
                    /*if (!VariableManager.LocalVars.Names.Contains(contact.BindVariable))
                        result += "Local = false;\r\n";
                    else*/ result += "= false;\r\n";
                    result += localIdent + contact.ID + "=State;\r\n";
                    result += "}\r\n";
                    break;
                case ContactType.Negative:
                    result += "if(!State &&" + contact.ID + "== true)\r\n";
                    result += "{\r\n";
                    result += localIdent + contact.BindVariable;
                    /*if (!VariableManager.LocalVars.Names.Contains(contact.BindVariable))
                        result += "Local = true;\r\n";
                    else*/ result += "= true;\r\n";
                    result += localIdent + contact.ID + "=0;\r\n";
                    result += "}else\r\n";
                    result += "{\r\n";
                    result += localIdent + contact.BindVariable;
                    /*if (!VariableManager.LocalVars.Names.Contains(contact.BindVariable))
                        result += "Local = false;\r\n";
                    else*/ result += "= false;\r\n";
                    result += localIdent + contact.ID + "=State;\r\n";
                    result += "}\r\n";
                    break;
            }
            result = CreateDebugStatment(contact, result);
            result += "// LDContact end \r\n";
            result = ConfigFile.InsertTabs(identation, result);

            generatedCodePosition = getNewPosition(tempStart, result);
            mappingElem.editorLocation = new GraphicalElementLocation(contact.LocalId);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart2, generatedCodePosition.Clone());

            return result;
        }

        private string CreateCoilCode(LDCoil coil , ICollection<Mapping> mapping,
                                      ref Position generatedCodePosition, int identation)
        {
            Position tempStart = generatedCodePosition.Clone();
            string localIdent = ConfigFile.getTabs(1);
            string result = "";

            result += "// LDCoil " + coil.BindVariable + "\r\n";
            var mappingElem = new Mapping(coil);
            mapping.Add(mappingElem /*Element.SubElements[I]*/);
            switch (coil.CoilType)
            {
                case CoilType.Normal:
                    result += coil.BindVariable;
                    /*if (!VariableManager.LocalVars.Names.Contains(coil.BindVariable))
                        result += " =Local State;\r\n";
                    else*/ result += " = State;\r\n";

                    break;
                case CoilType.Negated:
                   /* if (!VariableManager.LocalVars.Names.Contains(coil.BindVariable))
                        result += coil.BindVariable + "Local = !State;\r\n";
                    else */result += coil.BindVariable + " = !State;\r\n";
                    break;
                case CoilType.Positive:
                    result += "if(State &&" + coil.ID + "== false)\r\n";
                    result += "{\r\n";
                  /*  if (!VariableManager.LocalVars.Names.Contains(coil.BindVariable))
                        result += localIdent + coil.BindVariable + "Local = true;\r\n";
                    else*/ result += localIdent + coil.BindVariable + " = true;\r\n";
                    result += localIdent + coil.ID + "=1;\r\n";
                    result += "}else\r\n";
                    result += "{\r\n";
                    //result +=localIdent + coil.Variable + "Local = false;\r\n";
                    /*if (!VariableManager.LocalVars.Names.Contains(coil.BindVariable))
                        result += localIdent + coil.BindVariable + "Local = false;\r\n";
                    else*/ result += localIdent + coil.BindVariable + " = false;\r\n";
                    result += localIdent + coil.ID + "=State;\r\n";
                    result += "}\r\n";
                    break;
                case CoilType.Negative:
                    result += "if(!State &&" + coil.ID + "== true)\r\n";
                    result += "{\r\n";
                    /*if (!VariableManager.LocalVars.Names.Contains(coil.BindVariable))
                        result += localIdent + coil.BindVariable + "Local = true;\r\n";
                    else*/ result += localIdent + coil.BindVariable + " = true;\r\n";
                    //result += localIdent + coil.Variable + "Local = true;\r\n";
                    result += localIdent + coil.ID + "=0;\r\n";
                    result += "}else\r\n";
                    result += "{\r\n";
                    /*if (!VariableManager.LocalVars.Names.Contains(coil.BindVariable))
                        result += localIdent + coil.BindVariable + "Local = false;\r\n";
                    else*/ result += localIdent + coil.BindVariable + " = false;\r\n";
                    //result +=localIdent + coil.Variable + "Local = false;\r\n";
                    result += localIdent + coil.ID + "=State;\r\n";
                    result += "}\r\n";
                    break;
                case CoilType.Set:
                    result += "if(State)\r\n";
                    /*if (!VariableManager.LocalVars.Names.Contains(coil.BindVariable))
                        result += localIdent + coil.BindVariable + "Local = true;\r\n";
                    else*/ result += localIdent + coil.BindVariable + " = true;\r\n";
                    //result += localIdent + coil.Variable + "Local = true;\r\n";
                    break;
                case CoilType.Reset:
                    result += "if(State)\r\n";
//                    result +=localIdent + coil.Variable + "Local = false;\r\n";
                    /*if (!VariableManager.LocalVars.Names.Contains(coil.BindVariable))
                        result += localIdent + coil.BindVariable + "Local = false;\r\n";
                    else*/ result += localIdent + coil.BindVariable + " = false;\r\n";
                    break;
            }
            generatedCodePosition = getNewPosition(tempStart, result);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());
            mappingElem.editorLocation = new GraphicalElementLocation(coil.LocalId);

            result = ConfigFile.InsertTabs(identation, result);
            result = CreateDebugStatment(coil, result);
            return result;
        }

        private string CreateJumpCode(LDJump jump, ICollection<Mapping> mapping,
                                      ref Position generatedCodePosition, int identation)
        {
            Position tempStart = generatedCodePosition.Clone();
            string result = "";
            result += "// Jump \r\n";
            Position tempStart2 = getNewPosition(tempStart, result);
            var mappingElem = new Mapping(jump);
            mapping.Add(mappingElem /*Element.SubElements[I]*/);

            LDRung aLDRung = FindLabel(jump.Destination);
            try
            {
                int r = int.Parse(aLDRung.ID.Substring(5, aLDRung.ID.Length - 5));
                int rungNo = r - 1;
                result += "NextRungNo=" + rungNo + ";\r\n";
                result += "break;\r\n";
            }
            catch
            {
                result += "CurRungNo=??? Invalid Element LocalID:" + aLDRung.ID + ";\r\n";
            }

            AddToLine("// Jump end \r\n");

            generatedCodePosition = getNewPosition(tempStart, result);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart2, generatedCodePosition.Clone());
            mappingElem.editorLocation = new GraphicalElementLocation(jump.LocalId);
            result = CreateDebugStatment(jump, result);

            result = ConfigFile.InsertTabs(identation, result);

            return result;
        }

        private string CreatePOUCode(LadderElement Element, int I, ref int J, ICollection<Mapping> mapping,
                             ref Position generatedCodePosition, int identation)
        {
            Position tempStart = generatedCodePosition.Clone();
            string result = "";
            string localIdent = ConfigFile.getTabs(1);
            var mappingElem = new Mapping(Element);
            mapping.Add(mappingElem);
            result += "if(State)\r\n";
            result += "{\r\n";

            if (Element.SubElements[I] is LDFunction)
            {
                var func = (LDFunction)Element.SubElements[I];
                result += "//Function " + func.PouType + " \r\n";
                var ldFunction = (LDFunction)(Element.SubElements[I]);
                string FName = ldFunction.PouType;
                string inputListType = "";

                if (StaticNums.isCSharp)
                {
                    switch (FName.ToUpper())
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
                            for (int i = 0; i <= ((LDFunction)(Element.SubElements[I])).InputCount - 1; i++)
                            {
                                string varName = ((LDFunction)(Element.SubElements[I])).Inputs[i].ConnectedTo;
                                if (varName != "")
                                {
                                    inputListType = VariableManager.FindVariable(varName).Type.GetRefrenceCode();
                                    break;
                                }
                            }
                            if (inputListType.Equals("")) inputListType = "object";
                            break;

                        case "ADD":
                        case "MUL":
                        case "AND":
                        case "OR":
                        case "XOR":
                            inputListType = "Int64";
                            break;
                    }
                }

                var funcType = ldFunction.Type;
                string s1;
                int n;
                if (funcType == LDFunctionType.Operator || funcType == LDFunctionType.CastingOperators)
                {
                    var outputName = ldFunction.OutputActual;
                    var outType = VariableManager.FindVariable(outputName).Type.GetRefrenceCode();
                    result += outputName + " = (" + outType + ")";
                    result += GetParameterAssignmentCode(ldFunction.Name, inputListType,
                        1, out s1, out n, ldFunction);
                }
                else if (funcType == LDFunctionType.Selection)
                {
                    result += GetParameterAssignmentCode(ldFunction.Name, inputListType,
                        1, out s1, out n, ldFunction);
                    var outputName = ldFunction.OutputActual;
                    var outType = VariableManager.FindVariable(outputName).Type.GetRefrenceCode();
                    result += outputName + " = (" + outType + ")";
                    var funcPouType = ldFunction.PouBase.Name;
                    if (funcPouType.Equals(DataType.BRAND_NAME+"MUX"))
                    {
                        result += funcPouType + "(" +
                            ldFunction.Inputs[0].ConnectedTo + ", "
                            + ldFunction.InstanceName + "Array, "
                            + (ldFunction.Inputs.Count - 1) + ");\r\n";
                    }
                    else
                    {
                        result += funcPouType + "(" + ldFunction.InstanceName + "Array, " + ldFunction.Inputs.Count + ");\r\n";
                    }
                }
                else //case LDFunctionType.Numerical || TypeConversion || DateTime || CharacterString
                {
                    var outputName = ldFunction.OutputActual;
                    result += localIdent + outputName + " = (" +
                              VariableManager.FindVariable(outputName).Type.GetRefrenceCode() + ")";
                    result += ldFunction.PouBase.Name + "(";
                    for (int i = 0; i < ldFunction.Inputs.Count; i++)
                    {
                        var ldParam = ldFunction.Inputs[i];
                        var paramSeparator = i < ldFunction.Inputs.Count - 1 ? ", " : "";
                        VariableBase param = ldFunction.PouBase.VariableManager.FindVariable(ldParam.Name);
                        var ANYCast = "";
                        if (param != null && param.TypeName == "ANY")
                            ANYCast = "(void *)&";
                        if (ldParam.ConnectedTo != "")
                        {
                            string ValuName = ldParam.ConnectedTo;
                            if (!string.IsNullOrEmpty(inputListType))
                            {
                                result += "new List<" + inputListType + ">()" + paramSeparator;
                                result += ValuName + paramSeparator;
                            }
                            else
                            {
                                result += /*ANYCast + */ValuName + paramSeparator;
                            }
                        }
                    }
                    result += ");\r\n";
                }
            }
            else if (Element.SubElements[I] is LDFunctionBlock)
            {
                var functionBlock = ((LDFunctionBlock)(Element.SubElements[I]));
                result += "//FunctionBlock " + functionBlock.PouType + " \r\n";
                string FBInstanceName = functionBlock.InstanceName;


                for (J = 0; J <= functionBlock.InputCount - 1; J++)
                {
                    if (functionBlock.Inputs[J].ConnectedTo != "")
                    {
                       /* if (!VariableManager.LocalVars.Names.Contains(functionBlock.Inputs[J].ConnectedTo))
                            result += localIdent + FBInstanceName + "." + functionBlock.Inputs[J].Name + "=" +
                                      functionBlock.Inputs[J].ConnectedTo + "Local;\r\n";
                        else*/
                            result += localIdent + FBInstanceName + "." + functionBlock.Inputs[J].Name + "=" +
                                      functionBlock.Inputs[J].ConnectedTo + ";\r\n";
                    }
                }

                result += localIdent + FBInstanceName + ".Run();\r\n";
                for (J = 0; J <= functionBlock.OutputCount - 1; J++)
                {
                    if (functionBlock.Outputs[J].ConnectedTo != "")
                    {
                        /*if (!VariableManager.LocalVars.Names.Contains(functionBlock.Outputs[J].ConnectedTo))
                            result += localIdent + functionBlock.Outputs[J].ConnectedTo + "Local = (" +
                                      VariableManager.FindVariable(functionBlock.Outputs[J].ConnectedTo).Type.
                                          GetRefrenceCode
                                          () + ")" + FBInstanceName + "." + functionBlock.Outputs[J].Name + ";\r\n";
                        else*/
                            result += localIdent + functionBlock.Outputs[J].ConnectedTo + " = (" +
                                      VariableManager.FindVariable(functionBlock.Outputs[J].ConnectedTo).Type.
                                          GetRefrenceCode
                                          () + ")" + FBInstanceName + "." + functionBlock.Outputs[J].Name + ";\r\n";
                    }
                }
            }

            //result +="State = 1;\r\n";
            result += "} // FB end \r\n";
            result = CreateDebugStatment(Element.getLadderElement(I), result);

            generatedCodePosition = getNewPosition(tempStart, result);
            mappingElem.editorLocation = new GraphicalElementLocation(Element.LocalId);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());

            result = ConfigFile.InsertTabs(identation, result);
            return result;
        }

        public string GetParameterAssignmentCode(string funcName,
            string inputListType, int identation, out string paramCode,
            out int extendableVarsNum, LDFunction ldFunction)
        {
            var verifier = Semantics.Verifier;
            var paramAssignments = new ParamAssignments(verifier);
            string result = "";
            paramCode = "";
            extendableVarsNum = 0;
            try
            {
                string localIdent = ConfigFile.getTabs(identation);
                var func = BlockDepository.Instance[ldFunction.PouBase.Name];
                const int varNumber = 0;
                if (func.PouType == PouType.FunctionBlock && paramAssignments.GetParamAssignmentByParamName("ENI") == null && func.VariableManager.getVariableByName("ENI") != null)
                {
                    result += localIdent + funcName + "." + "ENI" + " = true; \r\n";
                }
                extendableVarsNum = varNumber;
                if (func.IsFunction)
                {
                    var isMux = func.Name.Equals(DataType.BRAND_NAME+"MUX");
                    if (ldFunction.Inputs.Count > 0)
                    {
                        result = "";
                        if (func.Nary == 1)
                        {
                            result = func.RelatedOperator + ldFunction.Inputs[0].ConnectedTo;
                        }
                        else
                        {
                            int iterator = 0;
                            if (isMux)
                            {
                                paramCode = ldFunction.Inputs[0].Name;
                                iterator = 1;
                                extendableVarsNum = varNumber - 1;
                            }
                            for (; iterator < ldFunction.Inputs.Count - 1; ++iterator)
                            {
                                if (ldFunction.Inputs[iterator].ConnectedTo != null)
                                    result += ldFunction.Inputs[iterator].ConnectedTo + func.RelatedOperator;
                            }
                            result += ldFunction.Inputs[ldFunction.Inputs.Count - 1].ConnectedTo;
                        }
                    }
                    if (func.IsInline)
                    {
                        if (!result.Equals(""))
                            result = "(" + result + ")";
                    }
                    else if (func.ArrayInput)
                    {
                        var inputCount = isMux ? ldFunction.Inputs.Count - 1
                                             : ldFunction.Inputs.Count;

                        var outType = VariableManager.FindVariable(ldFunction.OutputActual).Type.GetRefrenceCode();
                        result = outType + " " + ldFunction.InstanceName + "Array[" + inputCount + "]  = {" + result + "}";
                    }
                    result += ";\r\n";
                }
                else
                {
                    if (func.VariableInput)
                        result += localIdent + funcName + ".Multiplicity = " + (func.InputCount - 1) + ";\r\n";
                    if (!func.UserDefined)
                    {
                        result += localIdent + funcName + ".Run(); \r\n";
                    }
                    else
                    {
                        result += localIdent + funcName + ".DoPOU(); \r\n";
                    }

                    func.VariableManager.InputVars.Collapse();
                }

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

            return result;
        }


        private string CreatePOUCode2(LadderElement Element, int I, ref int J, ICollection<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            Position tempStart = generatedCodePosition.Clone();
            string result = "";
            string localIdent = ConfigFile.getTabs(1);
            //NumOfFunctions++;
            //string FunctionName = ((TLDFunctionBlock)(Element.SubElements[I])).Name;
            // string funcName = FunctionName + NumOfFunctions;

            //result +="if(State == 1)\r\n";

            var mappingElem = new Mapping(Element);
            mapping.Add(mappingElem /*Element.SubElements[I]*/);
            result += "if(State)\r\n";
            result += "{\r\n";

            if (Element.SubElements[I] is LDFunction)
            {
                var func = (LDFunction)Element.SubElements[I];
                result += "//Function "+func.PouType +" \r\n";
                var ldFunction = (LDFunction)(Element.SubElements[I]);
                string FName = ldFunction.PouType;
                string FInstanceName = ldFunction.InstanceName;
                PouBase funcPOU = ldFunction.PouBase;//BlockDepository.Instance[(Element.SubElements[I].Name)];
                string inputListType = "";

                if (StaticNums.isCSharp)
                {
                    switch (FName.ToUpper())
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
                            for (int i = 0; i <= ((LDFunction) (Element.SubElements[I])).InputCount - 1; i++)
                            {
                                string varName = ((LDFunction) (Element.SubElements[I])).Inputs[i].ConnectedTo;
                                if (varName != "")
                                {
                                    inputListType = VariableManager.FindVariable(varName).Type.GetRefrenceCode();
                                    break;
                                }
                            }
                            if (inputListType.Equals("")) inputListType = "object";
                            break;

                        case "ADD":
                        case "MUL":
                        case "AND":
                        case "OR":
                        case "XOR":
                            inputListType = "Int64";
                            break;
                    }
                }
                foreach (LDPin ldParam in ldFunction.Inputs)
                {
                    //if (ldParam.Name
                    string ANYCast = "";
                    VariableBase param = ldFunction.PouBase.VariableManager.FindVariable(ldParam.Name);
                    if (param != null && param.TypeName == "ANY")
                        ANYCast = "(void *)&";
                    if (ldParam.ConnectedTo != "")
                    {
                        string ValuName = ldParam.ConnectedTo;
//                        if (!VariableManager.LocalVars.Names.Contains(ldParam.ConnectedTo))
//                            ValuName += "Local";


                        if (!inputListType.Equals(""))
                        {
                            result += localIdent + FInstanceName + ".IN = new List<" + inputListType + ">();\r\n";
                            result += localIdent + FInstanceName + ".IN.Add(" + ValuName + "); \r\n";
                        }
                        else
                        {
                            result += localIdent + FInstanceName + "." + ldParam.Name + "=" + ANYCast + ValuName +
                                      ";\r\n";
                        }
                    }
                }

                result += localIdent + FInstanceName + ".Run();\r\n";

                string outputName = FName;
                if (StaticNums.isCSharp && !funcPOU.UserDefined)
                    outputName = FName[0] + FName.Substring(1).ToLower();
                else if (!VariableManager.LocalVars.Names.Contains(ldFunction.OutputActual))
                    result += localIdent + ldFunction.OutputActual + /*"Local = (" */ " = ("+
                              VariableManager.FindVariable(ldFunction.OutputActual).Type.GetRefrenceCode() + ")" +
                              FInstanceName + "." + outputName + ";\r\n";
                else
                    result += localIdent + ldFunction.OutputActual + " = (" +
                              VariableManager.FindVariable(ldFunction.OutputActual).Type.GetRefrenceCode() + ")" +
                              FInstanceName + "." + outputName + ";\r\n";
            }
            else if (Element.SubElements[I] is LDFunctionBlock)
            {
                var functionBlock = ((LDFunctionBlock)(Element.SubElements[I]));
                result += "//FunctionBlock " + functionBlock.PouType + " \r\n";
                string FBInstanceName = functionBlock.InstanceName;


                for (J = 0; J <= functionBlock.InputCount - 1; J++)
                {
                    if (functionBlock.Inputs[J].ConnectedTo != "")
                    {
                        if (!VariableManager.LocalVars.Names.Contains(functionBlock.Inputs[J].ConnectedTo))
                            result += localIdent + FBInstanceName + "." + functionBlock.Inputs[J].Name + "=" +
                                      functionBlock.Inputs[J].ConnectedTo + "Local;\r\n";
                        else
                            result += localIdent + FBInstanceName + "." + functionBlock.Inputs[J].Name + "=" +
                                      functionBlock.Inputs[J].ConnectedTo + ";\r\n";
                    }
                }

                result += localIdent + FBInstanceName + ".Run();\r\n";
                for (J = 0; J <= functionBlock.OutputCount - 1; J++)
                {
                    if (functionBlock.Outputs[J].ConnectedTo != "")
                    {
                        if (!VariableManager.LocalVars.Names.Contains(functionBlock.Outputs[J].ConnectedTo))
                            result += localIdent + functionBlock.Outputs[J].ConnectedTo + "Local = (" +
                                      VariableManager.FindVariable(functionBlock.Outputs[J].ConnectedTo).Type.GetRefrenceCode
                                          () + ")" + FBInstanceName + "." + functionBlock.Outputs[J].Name + ";\r\n";
                        else
                            result += localIdent + functionBlock.Outputs[J].ConnectedTo + " = (" +
                                      VariableManager.FindVariable(functionBlock.Outputs[J].ConnectedTo).Type.GetRefrenceCode
                                          () + ")" + FBInstanceName + "." + functionBlock.Outputs[J].Name + ";\r\n";
                    }
                }
            }

            //result +="State = 1;\r\n";
            result += "} // FB end \r\n";
            result = CreateDebugStatment(Element.getLadderElement(I), result);

            generatedCodePosition = getNewPosition(tempStart, result);
            mappingElem.editorLocation = new GraphicalElementLocation(Element.LocalId);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());

            result = ConfigFile.InsertTabs(identation, result);
            return result;
        }

        //private string CreateFunctionCode(TLadderElement Element, int I, ref int J, List<Mapping> mapping, ref Position generatedCodePosition)
        //{
        //    Position tempStart = generatedCodePosition.Clone();

        //    VariableManager.FunctionInstances.Clear();
        //    string result = "";
        //    NumOfFunctions++;
        //    if (!NetworkTreeView.StaticNums.isCSharp)
        //        result += "L" + mapping.Count + ": " + getCheckingBreakpointCode(mapping.Count);

        //    Mapping mappingElem = new Mapping();
        //    mapping.Add(mappingElem /*Element.SubElements[I]*/);

        //    string FunctionName = ((TLDFunction)(Element.SubElements[I])).Name;
        //    string funcName = FunctionName + NumOfFunctions;
        //    POUBase pou = BlockDepository.PouCollection[FunctionName];
        //    VariableManager varManager = BlockDepository.PouCollection[FunctionName].VariableManager.Clone(BlockDepository, pou);
        //    POUInstance pouInstance = new POUInstance(pou, varManager, PouType.Function, funcName);
        //    VariableManager.FunctionInstances.Add(pouInstance);

        //    result += "if(State == true)\r\n";
        //    result +="{//function\r\n";
        //    bool VariableInput = false;
        //    if (NetworkTreeView.StaticNums.isCSharp)
        //    {
        //        switch (FunctionName.ToUpper())
        //        {
        //            //Generic standard functions whose input is a list
        //            case "MAX":
        //            case "MIN":
        //            case "LIMIT":
        //            case "GT":
        //            case "GE":
        //            case "EQ":
        //            case "LE":
        //            case "LT":
        //            case "NE":
        //               // pouInstance.
        //               string paramType = "";
        //               for (J = 0; J <= ((TLDFunction)(Element.SubElements[I])).Multiplicity - 1; J++)
        //               {
        //                   string varName = ((TLDFunction)(Element.SubElements[I])).Inputs[J].ConnectedTo; 
        //                   if (varName != "")
        //                    {
        //                        paramType = this.VariableManager.FindVariable(varName).Type.getRefrenceCode();
        //                        break;
        //                    }

        //               }
        //                if (!paramType.Equals(""))
        //                    result += funcName + ".IN = new List<"+ paramType +">();\r\n"; 
        //                else
        //                    result += funcName + ".IN = new List<object>();\r\n"; 
        //                VariableInput = true;
        //                break;

        //            case "ADD":
        //            case "MUL":
        //                result += funcName + ".IN = new List<Int64>();\r\n";
        //                VariableInput = true;
        //                break;

        //            case "AND":
        //            case "OR":
        //            case "XOR":
        //                result += funcName + ".IN = new List<UInt64>();\r\n";
        //                VariableInput = true;
        //                break;
        //            //default:
        //            //    result += funcName + ".Init();\r\n";
        //            //    break;
        //        }
        //    }

        //    for (J = 0; J <= ((TLDFunction)(Element.SubElements[I])).Multiplicity - 1; J++)
        //    {

        //        if (((TLDFunction)(Element.SubElements[I])).Inputs[J].ConnectedTo != "")
        //        {

        //            if (VariableInput)
        //                result += funcName + ".IN.Add(" + ((TLDFunction)(Element.SubElements[I])).Inputs[J].ConnectedTo + "Local);\r\n";
        //            else 
        //                result += funcName + "." + ((TLDFunction)(Element.SubElements[I])).Inputs[J].Name + "=" + ((TLDFunction)(Element.SubElements[I])).Inputs[J].ConnectedTo + "Local;\r\n";
        //        }
        //    }

        //    string castCode = "";
        //    result += funcName + ".Run();\r\n";
        //    if (NetworkTreeView.StaticNums.isCSharp)
        //    {
        //        if (((TLDFunction)(Element.SubElements[I])).OutputActual != "")
        //        {
        //            string varName = ((TLDFunction)(Element.SubElements[I])).OutputActual;
        //            switch (this.VariableManager.FindVariable(varName).TypeName.ToUpper())
        //            {
        //                case "SINT":
        //                case "INT":
        //                case "DINT":
        //                case "ANY_INT":
        //                case "LINT":
        //                case "USINT":
        //                case "UINT":
        //                case "UDINT":
        //                case "ULINT":
        //                case "REAL":
        //                case "ANY_NUM":
        //                    castCode = "(" + this.VariableManager.FindVariable(varName).Type.getRefrenceCode() + ")";
        //                    break;
        //            }
        //        }
        //        else
        //            castCode = funcName + "." + FunctionName;

        //       if (!pou.UserDefined)
        //           result += ((TLDFunction)(Element.SubElements[I])).OutputActual + "Local = " + castCode + funcName + "." + FunctionName[0]+ FunctionName.Substring(1).ToLower() + ";\r\n";
        //       else
        //           result += ((TLDFunction)(Element.SubElements[I])).OutputActual + "Local = " + funcName + "." + FunctionName + ";\r\n";
        //    }

        //    //result +="State = 1;\r\n";
        //    result +="} // Function end \r\n";
        //    generatedCodePosition = getNewPosition(tempStart, result);
        //    mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());

        //    return result;
        //}

        public bool Compile(ErrorElementCollection list, out Dictionary<string, string> generatedCode,
                            List<Mapping> mapping, ref Position generatedCodePosition)
        {
            generatedCode = new Dictionary<string, string>();
            LDRung LDRung = null;
            bool result = true;
            try
            {
                FErrorMessage = "";
                CreateIDs();
                Header = "";
                HeaderList.Clear();

                generatedCode.Add("constructor", "");
                string init = CreateInit();
                generatedCode.Add("Initialization", init);
                generatedCode.Add("SnapIn", VariableManager.getSnapInCode());
                generatedCode.Add("SnapOut", VariableManager.getSnapOutCode());
                tempVars = "";
                string varDeclaration = VariableManager.getDefinitionCode(mapping.Count);
                varDeclaration += "\r\n" + OtherVarDeclarations(ladder);
                generatedCode.Add("VariableDeclaration", varDeclaration);
                generatedCode.Add("Run", CreateRun(ref LDRung, mapping, ref generatedCodePosition, 1));
                string header = VariableManager.getIncludeCode();
                generatedCode.Add("Header", header);
                generatedCode.Add("lineNumber", mapping.Count.ToString());

                string jumpCode = "";
                if (!StaticNums.isCSharp && StaticNums.haveBreakpoint)
                {
                }
                generatedCode.Add("jump", jumpCode);
            }
            catch
            {
                result = false;
            }

            return result;
        }

        private string OtherVarDeclarations(LadderElement Element)
        {
            string result = "";
            for (int I = 0; I <= Element.Count - 1; I++)
            {
                if ((Element.SubElements[I] is LDORRung))
                {
                    result += "bool " + Element.getLadderElement(I).ID + ";\r\n"; //+ " = false;\r\n";
                    result += OtherVarDeclarations(Element.getLadderElement(I));
                }
                else if ((Element.SubElements[I] is LDOR))
                    result += OtherVarDeclarations(Element.getLadderElement(I));
                else if ((Element.SubElements[I] is LDRung))
                    result += OtherVarDeclarations(Element.getLadderElement(I));
                else if ((Element.SubElements[I] is LDContact))
                {
                    var contact = Element.SubElements[I] as LDContact;
                    if(contact != null && 
                        (contact.ContactType == ContactType.Positive ||contact.ContactType == ContactType.Negative))
                    {
                            result += "bool " + contact.ID + ";\r\n";
                    }
                }
                else if ((Element.SubElements[I] is LDCoil))
                {
                    LDCoil coil = Element.SubElements[I] as LDCoil;
                    switch (coil.CoilType)
                    {
                        case CoilType.Negative:
                        case CoilType.Positive:
                            result += "bool " + coil.ID + ";\r\n"; //+ " = false;\r\n";
                            break;
//                            result += "bool " + coil.ID + ";\r\n"; //+ " = false;\r\n";
//                            break;
                    }
                }
            }
            return result;
        }

        public string getCheckingBreakpointCode(int lineNumber)
        {
            string result = "if (breakPoint[" + lineNumber + "] == true)\r\n{\r\n";
            result += "\tCfileIP = " + lineNumber + ";\r\n";
            result += "\treturn;\r\n";
            result += "}\r\n";
            return result;
        }

        public Position getNewPosition(Position currPos, string generatedCode)
        {
            Position newPosition = new Position();
            StringList strList = new StringList();
            strList.Text = generatedCode;
            newPosition.LineNo = currPos.LineNo + strList.Count;
            if (strList.Count > 1)
                newPosition.ColNo = strList[strList.Count - 1].Length;
            else if (strList.Count == 1)
                newPosition.ColNo = currPos.ColNo + strList[strList.Count - 1].Length;
            return newPosition;
        }

        #endregion

        #region Other Methods

        public void GoToNextLine()
        {
            FCompiledString = FCompiledString + "\r\n" + Blanks();
        }

        public void ClearIndent()
        {
            FIndentCount = 0;
        }

        public void IncIndent(int i)
        {
            FIndentCount = LadderBaseTypes.IndentSize*i + FIndentCount;
        }

        public void DecIndent(int i)
        {
            FIndentCount = -LadderBaseTypes.IndentSize*i + FIndentCount;
            if (FIndentCount < 0)
            {
                FIndentCount = 0;
            }
        }

        public void AddToLine(string S)
        {
            FCompiledString = FCompiledString + S;
        }

        public string Blanks()
        {
            int j;
            string result = "";
            for (j = 1; j <= FIndentCount; j++)
            {
                result = result + ' ';
            }
            return result;
        }

        public string ConvertPOUName(string POUName)
        {
            string result = null;
            if ((POUName == "SR"))
            {
                // (*{}POUName := LowerCase(POUName);{}if (Pos('iec_', POUName) = 1) then{}Delete(POUName, 1, 4);{}Result := '';{}for I := 1 to Length(POUName) do{}if (POUName[I] <> '_') then{}Result := Result + POUName[I];{}Result[1] := Upcase(Result[1]);{}*)
                result = "Sr";
            }
            if ((POUName == "RS"))
            {
                result = "Rs";
            }
            if ((POUName == "SEMA"))
            {
                result = "Sema";
            }
            if ((POUName == "R_TRIG"))
            {
                result = "R_trig";
            }
            if ((POUName == "F_TRIG"))
            {
                result = "F_trig";
            }
            if ((POUName == "CTU"))
            {
                result = "Ctu";
            }
            if ((POUName == "CTD"))
            {
                result = "Ctd";
            }
            if ((POUName == "CTUD"))
            {
                result = "Ctud";
            }
            if ((POUName == "TON"))
            {
                result = "Ton";
            }
            if ((POUName == "TP"))
            {
                result = "Tp";
            }
            if ((POUName == "TOF"))
            {
                result = "Tof";
            }
            if ((POUName == "RTC"))
            {
                result = "Rtc";
            }
            return result;
        }

        public string ConvertPOUIOName(string POUName, string IOName)
        {
            string result;
            result = IOName;
            if (Constants.IsStandardFB(POUName) && (IOName.ToUpper() == "IN"))
            {
                result = "in";
            }
            return result;
        }

        public string ConvertVariableName(string Name)
        {
            return Name;
        }

        public string ConvertTypeName(string Name)
        {
            string result = Name;
            return result;
        }

        public LDRung FindLabel(string ALabel)
        {
            int J;
            LDRung LDRung;
            LDRung result = null;
            Ladder _wvar1 = Ladder;
            for (J = 0; J <= _wvar1.Count - 1; J++)
            {
                if ((_wvar1.getElement(J).Count != 0))
                {
                    // Traverse rungs
                    LDRung = ((LDRung) (_wvar1.getElement(J)));
                    if ((LDRung.getElement(0) is LDLabel))
                    {
                        var label = (LDLabel) LDRung.getElement(0);
                        if (label.Label == ALabel)
                        {
                            result = LDRung;
                            return result;
                        }
                    }
                }
            }


            return result;
        }

        public void CreateVariables(LadderElement Element)
        {
            int I;
            for (I = 0; I <= Element.Count - 1; I++)
            {
                if ((Element.SubElements[I] is LDORRung))
                {
                    AddToLine("boolean " + Element.getLadderElement(I).ID + ';');
                    GoToNextLine();
                    CreateVariables(Element.getLadderElement(I));
                }
                else if ((Element.SubElements[I] is LDOR))
                    CreateVariables(Element.getLadderElement(I));
                else if ((Element.SubElements[I] is LDRung))
                    CreateVariables(Element.getLadderElement(I));
                else if ((Element.SubElements[I] is LDContact))
                    switch (((LDContact) (Element.SubElements[I])).ContactType)
                    {
                        case ContactType.Positive:
                            AddToLine("boolean " + Element.getLadderElement(I).ID + ';');
                            GoToNextLine();
                            break;
                        case ContactType.Negative:
                            AddToLine("boolean " + Element.getLadderElement(I).ID + ';');
                            GoToNextLine();
                            break;
                    }
                else if ((Element.SubElements[I] is LDCoil))
                    switch (((LDCoil) (Element.SubElements[I])).CoilType)
                    {
                        case CoilType.Positive:
                            AddToLine("boolean " + Element.getLadderElement(I).ID + ';');
                            GoToNextLine();
                            break;
                        case CoilType.Negative:
                            AddToLine("boolean " + Element.getLadderElement(I).ID + ';');
                            GoToNextLine();
                            break;
                    }
            }
        }

        public void CreateFields()
        {
            int Idx = 0;
            VariableBase V;
            FCompiledString = "";
            ClearIndent();
            AddToLine("/* " + VariableManager.POUName + ".java */");
            GoToNextLine();
            if (
                (new ArrayList(new object[] {PouType.Program, PouType.FunctionBlock, PouType.Function}).Contains(
                    VariableManager.POUType)))
            {
                CreateLibInclude();
                if (VariableManager.POUType == PouType.Program)
                {
                    AddToLine("/* PROGRAM_NAME: " + VariableManager.POUName + " */");
                    GoToNextLine();
                    AddToLine("class " + VariableManager.POUName + " extends LadderProgram");
                    GoToNextLine();
                }
                else if (VariableManager.POUType == PouType.FunctionBlock)
                {
                    AddToLine("/* NAME : " + VariableManager.POUName + " */");
                    GoToNextLine();
                    AddToLine("class " + VariableManager.POUName + " extends LadderFunctionBlock");
                    GoToNextLine();
                }
                else if (VariableManager.POUType == PouType.Function)
                {
                    AddToLine("/* NAME : " + VariableManager.POUName + " */");
                    GoToNextLine();
                    AddToLine("class " + VariableManager.POUName + " extends LadderFunction");
                    GoToNextLine();
                }
                AddToLine("{");
                IncIndent(1);
                GoToNextLine();
                AddToLine("boolean State = true;");
                GoToNextLine();

                GoToNextLine();
                AddToLine("/* INPUTS */");
                GoToNextLine();
                for (int I = 0; I <= VariableManager.Count - 1; I++)
                {
                    if (VariableManager.GetVariable(I).VarClass == VariableClass.Input)
                    {
                        AddToLine("public " + VariableManager.GetVariable(I).TypeName + ' ' +
                                  VariableManager.GetVariable(I).Name + ';');
                        GoToNextLine();
                    }
                }
                GoToNextLine();
                AddToLine("/* LOCAL INPUTS */");
                GoToNextLine();
                for (int I = 0; I <= VariableManager.Count - 1; I++)
                {
                    if (VariableManager.GetVariable(I).VarClass == VariableClass.Input)
                    {
                        AddToLine("private " + VariableManager.GetVariable(I).TypeName + ' ' +
                                  VariableManager.GetVariable(I).Name + ";" /*+ "Local;"*/);
                        GoToNextLine();
                    }
                }

                GoToNextLine();
                AddToLine("/* OUTPUTS */");
                GoToNextLine();
                for (int I = 0; I <= VariableManager.Count - 1; I++)
                {
                    if (VariableManager.GetVariable(I).VarClass == VariableClass.Output)
                    {
                        AddToLine("public " + VariableManager.GetVariable(I).TypeName + ' ' +
                                  VariableManager.GetVariable(I).Name + ';');
                        GoToNextLine();
                    }
                }

                GoToNextLine();
                AddToLine("/* LOCAL OUTPUTS */");
                GoToNextLine();
                for (int I = 0; I <= VariableManager.Count - 1; I++)
                {
                    if (VariableManager.GetVariable(I).VarClass == VariableClass.Output)
                    {
                        AddToLine("private " + VariableManager.GetVariable(I).TypeName + ' ' +
                                  VariableManager.GetVariable(I).Name + ";" /*+ "Local;"*/);
                        GoToNextLine();
                    }
                }
                GoToNextLine();
                AddToLine("/* EXTERNAL */");
                GoToNextLine();
                for (int I = 0; I <= VariableManager.Count - 1; I++)
                {
                    if (VariableManager.GetVariable(I).VarClass == VariableClass.Extern)
                    {
                        AddToLine("public " + VariableManager.GetVariable(I).TypeName + ' ' +
                                  VariableManager.GetVariable(I).Name + ';');
                        GoToNextLine();
                    }
                }
                GoToNextLine();
                AddToLine("/* FLAGS EXTERNAL */");
                GoToNextLine();
                for (int I = 0; I <= VariableManager.Count - 1; I++)
                {
                    if (VariableManager.GetVariable(I).VarClass == VariableClass.Extern)
                    {
                        AddToLine("public " + VariableManager.GetVariable(I).TypeName + ' ' +
                                  VariableManager.GetVariable(I).Name + "_EXTRN" + ';');
                        GoToNextLine();
                    }
                }
                GoToNextLine();
                //AddToLine("protected:");
                //GoToNextLine();
                AddToLine("/* LOCAL */");
                GoToNextLine();
                for (int I = 0; I <= VariableManager.Count - 1; I++)
                {
                    if ((VariableManager.GetVariable(I).VarClass == VariableClass.Local))
                    {
                        if ((VariableManager.GetVariable(I).getVariableKind() !=
                             TVariableKind.FunctionBlock))
                        {
                            AddToLine("protected " + VariableManager.GetVariable(I).TypeName + ' ' +
                                      VariableManager.GetVariable(I).Name + ';');
                            GoToNextLine();
                        }
                        else
                        {
                            if (!Constants.IsStandardFB(VariableManager.GetVariable(I).TypeName))
                            {
                                //								Idx = LibraryManager.IndexByName(VariableManager.getVariable(I).TypeName);
                                if ((Idx == -1))
                                {
                                    DialogManager.ShowError(
                                        "Unknown function block[" + VariableManager.GetVariable(I).TypeName + ']',
                                        "Error");
                                    AddToLine("/* " + VariableManager.GetVariable(I).TypeName + ' ' +
                                              VariableManager.GetVariable(I).Name + "; UNKNOWN FUNCTION BLOCK */");
                                }
                                else
                                {
                                    AddToLine(VariableManager.GetVariable(I).TypeName + ' ' +
                                              VariableManager.GetVariable(I).Name);
                                    //									AddToLine("/*//FB - FOLDER=" + Path.GetDirectoryName(LibraryManager.getUsedPOU(Idx).FileName)+" - LIB=" + VariableManager.getVariable(I).TypeName + "*/;");
                                }
                                GoToNextLine();
                            }
                            else
                            {
                                AddToLine("protected " + ConvertPOUName(VariableManager.GetVariable(I).TypeName) + ' ' +
                                          VariableManager.GetVariable(I).Name);
                                AddToLine("/*//FB - FOLDER=" + FLibPath + " - LIB=STD_FBN*/;");
                                GoToNextLine();
                            }
                        }
                    }
                }
                // //CreateFBs(Ladder);  No longer needed
                GoToNextLine();
                //AddToLine("public:");
                //GoToNextLine();
                AddToLine("/* ACCESS */");
                GoToNextLine();
                // (*{}for I := 0 to VariableManager.Count - 1 do{}begin{}if VariableManager.getVariable(I).AccessAlias <> '' then{}begin{}
                // AddToLine(VariableManager.getVariable(I).TypeName+' '+VariableManager.getVariable(I).AccessAlias+
                // {}'; // '+VariableManager.getVariable(I).Name+', '+{}
                // AccessTypeToString(VariableManager.getVariable(I).AccessType));{}GoToNextLine;{}end;{}end;{}
                // *)
                for (int I = 0; I <= VariableManager.AccessVarCount - 1; I++)
                {
                    V = VariableManager.getVariableByName(VariableManager.getAccessVariable(I).Address);
                    AddToLine("public " + V.TypeName + ' ' + VariableManager.getAccessVariable(I).Name + "; // " +
                              V.Name + ", " +
                              LadderBaseTypes.AccessTypeToString(VariableManager.getAccessVariable(I).AccessType));
                    GoToNextLine();
                }
                GoToNextLine();
                //AddToLine("protected:");
                //GoToNextLine();
                CreateVariables(Ladder);

                AddToLine("/* FUNCTION and FB INSTANCES*/");
                GoToNextLine();
//ke860726                CreateInstances(Ladder);
                GoToNextLine();

                DecIndent(1);
                GoToNextLine();
                if (VariableManager.POUType == PouType.Program)
                {
                    GoToNextLine();
                    AddToLine("//END_Fields ");
                    GoToNextLine();
                }
                else if (VariableManager.POUType == PouType.FunctionBlock)
                {
                    GoToNextLine();
                    AddToLine("//END_Fields ");
                    GoToNextLine();
                }
            }
        }

        //public string CreateInstances(TLadderElement Element)
        //{
        //    string result = "";

        //    for (int K = 0; K <= Element.Count - 1; K++)
        //    {
        //        if ((Element.SubElements[K] is TLDORRung))
        //            result += CreateInstances(Element.SubElements[K]);
        //        else if ((Element.SubElements[K] is TLDOR))
        //            for (int J = 0; J <= Element.SubElements[K].Count - 1; J++)
        //                result += CreateInstances(Element.SubElements[K].getElement(J));
        //        else if ((Element.SubElements[K] is TLDRung) && (Element.SubElements[K].Count != 0))
        //            result += CreateInstances(Element.SubElements[K]);
        //        else if ((Element.SubElements[K] is TLDContact))
        //        {
        //        }
        //        else if ((Element.SubElements[K] is TLDCoil))
        //        {
        //        }
        //        else if ((Element.SubElements[K] is TLDReturn))
        //        {
        //        }
        //        else if ((Element.SubElements[K] is TLDJump))
        //        {
        //        }
        //        else if ((Element.SubElements[K] is TLDLabel))
        //        {
        //        }
        //        else result = CreateBlockInstance(Element, result, K);
        //    }

        //    return result;
        //}

        private string CreateBlockInstance(LadderElement Element, string result, int K)
        {
            if ((Element.SubElements[K] is LDComment))
            {
            }
            else if ((Element.SubElements[K] is LDFunctionBlock))
            {
                LDFunctionBlock ldFunctionBlock = Element.SubElements[K] as LDFunctionBlock;
                PouBase func = ldFunctionBlock.PouBase;
                //this.VariableManager.FBInstances.Add();
                //if (NetworkTreeView.StaticNums.isCSharp)
                //{
                //    string typeName = ((TLDFunctionBlock)Element.SubElements[K]).Name;
                //    if (func.UserDefined) typeName += "Class";
                //    result += typeName + " " + ((TLDFunctionBlock)Element.SubElements[K]).InstanceName + " = new " + typeName + "();\r\n";
                //}
                //else

                //    result += (((TLDFunctionBlock)Element.SubElements[K]).Name) + " " + ((TLDFunctionBlock)Element.SubElements[K]).InstanceName + ";\r\n";

                if (!(HeaderList.Contains((ldFunctionBlock.PouType))) && func.UserDefined)
                {
                    if (!StaticNums.isCSharp)
                        Header += "#include \"" + (ldFunctionBlock.PouType) + ".h\"\r\n";
                    HeaderList.Add((ldFunctionBlock.PouType));
                }
            }
            else if ((Element.SubElements[K] is LDFunction))
            {
                //NumOfFunctions++;
                LDFunction ldFunction = (LDFunction)Element.SubElements[K];
                //this.VariableManager.FunctionInstances.Add(ldFunction);
                string name = ldFunction.Name;
                PouBase func = ldFunction.PouBase;// = BlockDepository.Instance[(ldFunction.Name)];

                if (StaticNums.isCSharp)
                {
                    string inputListType = "";
                    switch (name.ToUpper())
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
                            for (int J = 0; J <= ldFunction.InputCount - 1; J++)
                            {
                                string varName = ldFunction.Inputs[J].ConnectedTo;
                                if (varName != "")
                                {
                                    inputListType = VariableManager.FindVariable(varName).Type.GetRefrenceCode();
                                    break;
                                }
                            }
                            if (inputListType.Equals("")) inputListType = "object";
                            string templateType = "<" + inputListType + ">";
                            result += name + templateType + " " + ldFunction.InstanceName + "= new " + name +
                                      templateType + "(); \r\n";
                            break;

                        case "ADD":
                        case "MUL":
                            result += name + " " + ldFunction.InstanceName + "= new " + name + "(); \r\n";
                            //inputListType = "Int64";
                            break;

                        case "AND":
                        case "OR":
                        case "XOR":
                            result += name + " " + ldFunction.InstanceName + "= new " + name + "(); \r\n";
                            //inputListType = "UInt64";
                            break;

                        default:
                            if (func.UserDefined)
                                result += name + "Class  " + ldFunction.InstanceName /*name + NumOfFunctions*/+
                                          " = new " + name + "Class();\r\n";
                            else
                                result += name + " " + ldFunction.InstanceName /*name + NumOfFunctions*/+ " = new " +
                                          name + "();\r\n";
                            break;
                    }
                }
                else
                {
                    string typeName = func.Name;
                  //  if (func.UserDefined) typeName += "Function";
                    result += typeName + " " + ldFunction.InstanceName + ";\r\n";
                    if (!(HeaderList.Contains(typeName)) && func.UserDefined)
                    {
                        Header += "#include \"" + typeName + ".h\"\r\n";
                        HeaderList.Add(typeName);
                    }
                }
            }
            return result;
        }

        public void UpdateFBInterface(LDFunctionBlock AFB, PouBase pouBase)
        {
            int J;
            string ActualName;
            string FormalName;
            string FormalType;
            string ActualType;
            VariableBase V;
            LDPin FBI;
            LDPin FBO;
            ArrayList ToBeRemoved;
            int Offset;
            PouBase FBP;
            bool OrdinaryVariable;
            string S;
            int OldEIIndex;
            int OldEOIndex;
            int Idx;
            ToBeRemoved = new ArrayList();
            J = 0;
            foreach (LDPin InParam in AFB.Inputs)
            {
                J++;
                FormalName = InParam.Name;
                ActualName = InParam.ConnectedTo;
                Idx = pouBase.InputIndexByName(FormalName);
                if ((Idx == -1))
                {
                    ToBeRemoved.Add(J);
                }
                else
                {
                    FormalType = pouBase.getInputPinType(Idx);
                    if ((ActualName != ""))
                    {
                        if (!(AFB.Inputs[J].IsConstant))
                        {
                            OrdinaryVariable = (ActualName.IndexOf('.') == -1);
                            if (OrdinaryVariable)
                            {
                                V = VariableManager.getVariableByName(ActualName);
                                if ((V == null))
                                {
                                    AFB.Inputs[J].ConnectedTo = "";
                                }
                                else
                                {
                                    ActualType = V.TypeName;
                                    if (!TypeManager.Instance.IsTypeCompatible(FormalType, ActualType))
                                    {
                                        AFB.Inputs[J].ConnectedTo = "";
                                    }
                                }
                            }
                            else
                            {
                                S = ActualName.Substring(0, ActualName.IndexOf('.'));
                                try
                                {
                                    V = VariableManager.getVariableByName(S);
                                    if ((V == null))
                                    {
                                        throw new Exception("");
                                    }
                                    FBP = FunctionBlockDepository[V.TypeName];
                                    if ((Idx == -1))
                                    {
                                        throw new Exception("");
                                    }
                                    S =
                                        ActualName.Substring(ActualName.IndexOf('.') + 1,
                                                             ActualName.Length - ActualName.IndexOf('.') - 1);
                                    Idx = FBP.OutputIndexByName(S);
                                    if ((Idx == -1))
                                    {
                                        throw new Exception("");
                                    }
                                    ActualType = FBP.getOutputPinType(Idx);
                                    if (!TypeManager.Instance.IsTypeCompatible(FormalType, ActualType))
                                    {
                                        throw new Exception("");
                                    }
                                }
                                catch
                                {
                                    AFB.Inputs[J].ConnectedTo = "";
                                }
                            }
                        }
                        else
                        {
                            if (!LiteralIsValid(ActualName, FormalType, TKind._expression))
                            {
                                AFB.Inputs[J].ConnectedTo = "";
                            }
                        }
                    }
                }
            }
            if ((ToBeRemoved.Count != 0))
            {
            }
            Offset = 0;
            for (J = 0; J <= 255; J++)
            {
                if ((new ArrayList(ToBeRemoved).Contains(J)))
                {
                    AFB.RemoveInput(J - Offset);
                    Offset++;
                }
            }
            for (J = 0; J <= pouBase.InputCount - 1; J++)
            {
                if (AFB.InputIndexByName(pouBase.getInputPinName(J)) == -1)
                {
                    FBI = new LDPin(ParamDirection.Input, pouBase.getInputPinName(J), "", pouBase.getInputPinType(J));
                    AFB.AddInput(FBI);
                }
            }

            ToBeRemoved = new ArrayList();
            for (J = 0; J <= AFB.OutputCount - 1; J++)
            {
                FormalName = AFB.Outputs[J].Name;
                ActualName = AFB.Outputs[J].ConnectedTo;
                Idx = pouBase.OutputIndexByName(FormalName);
                if ((Idx == -1))
                {
                    ToBeRemoved.Add(J);
                }
                else
                {
                    if ((ActualName != ""))
                    {
                        FormalType = pouBase.getOutputPinType(Idx);
                        OrdinaryVariable = (ActualName.IndexOf('.') == -1);
                        if (OrdinaryVariable)
                        {
                            V = VariableManager.getVariableByName(ActualName);
                            if ((V == null))
                            {
                                AFB.Outputs[J].ConnectedTo = "";
                            }
                            else
                            {
                                ActualType = V.TypeName;
                                if (!TypeManager.Instance.IsTypeCompatible(FormalType, ActualType))
                                {
                                    AFB.Outputs[J].ConnectedTo = "";
                                }
                            }
                        }
                        else
                        {
                            S = ActualName.Substring(0, ActualName.IndexOf('.'));
                            try
                            {
                                V = VariableManager.getVariableByName(S);
                                if ((V == null))
                                {
                                    throw new Exception("");
                                }
                                FBP = FunctionBlockDepository[V.TypeName];
                                if ((Idx == -1))
                                {
                                    throw new Exception("");
                                }
                                S =
                                    ActualName.Substring(ActualName.IndexOf('.') + 1,
                                                         ActualName.Length - ActualName.IndexOf('.') - 1);
                                Idx = FBP.InputIndexByName(S);
                                if ((Idx == -1))
                                {
                                    throw new Exception("");
                                }
                                ActualType = FBP.getInputPinType(Idx);
                                if (!TypeManager.Instance.IsTypeCompatible(FormalType, ActualType))
                                {
                                    throw new Exception("");
                                }
                            }
                            catch
                            {
                                AFB.Inputs[J].ConnectedTo = "";
                            }
                        }
                    }
                }
            }
            if ((ToBeRemoved.Count != 0))
            {
            }
            Offset = 0;
            for (J = 0; J <= 255; J++)
            {
                if ((new ArrayList(ToBeRemoved).Contains(J)))
                {
                    AFB.RemoveOutput(J - Offset);
                    Offset++;
                }
            }
            for (J = 0; J <= pouBase.OutputCount - 1; J++)
            {
                if ((AFB.OutputIndexByName(pouBase.getOutputPinName(J)) == -1))
                {
                    FBO = new LDPin(ParamDirection.OutPut) {Name = pouBase.getOutputPinName(J)};
                    AFB.AddOutput(FBO);
                }
            }
            OldEIIndex = AFB.EIIndex;
            OldEOIndex = AFB.EOIndex;
            if ((AFB.EIIndex >= AFB.InputCount))
            {
                AFB.EIIndex = -1;
            }
            if ((AFB.EIIndex != -1) && (pouBase.getInputPinType(AFB.EIIndex) != "BOOL"))
            {
                AFB.EIIndex = -1;
            }
            if ((AFB.EOIndex >= AFB.OutputCount))
            {
                AFB.EOIndex = -1;
            }
            if ((AFB.EOIndex != -1) && (pouBase.getOutputPinType(AFB.EOIndex) != "BOOL"))
            {
                AFB.EOIndex = -1;
            }
            if ((OldEIIndex != AFB.EIIndex) || (OldEOIndex != AFB.EOIndex))
            {
                DialogManager.ShowWarning("Invalid EI or EO!", "Warning");
            }
        }

        public void UpdateFInterface(LDFunction func, PouBase pouBase)
        {
            int J;
            VariableBase V;
            var ToBeRemoved = new ArrayList();
            for (J = 0; J <= func.InputCount - 1; J++)
            {
                string FormalName = func.Inputs[J].Name;
                string ActualName = func.Inputs[J].ConnectedTo;
                int Idx = pouBase.InputIndexByName(FormalName);
                if ((Idx == -1))
                {
                    ToBeRemoved.Add(J);
                }
                else
                {
                    if ((ActualName != ""))
                    {
                        string FormalType = pouBase.getInputPinType(Idx);
                        if (!(func.Inputs[J].IsConstant))
                        {
                            V = VariableManager.getVariableByName(ActualName);
                            if ((V == null))
                            {
                                func.Inputs[J].ConnectedTo = "";
                            }
                            else
                            {
                                string ActualType = V.TypeName;
                                if (!TypeManager.Instance.IsTypeCompatible(FormalType, ActualType))
                                {
                                    func.Inputs[J].ConnectedTo = "";
                                }
                            }
                        }
                        else
                        {
                            if (!LiteralIsValid(ActualName, FormalType, TKind._expression))
                            {
                                func.Inputs[J].ConnectedTo = "";
                            }
                        }
                    }
                }
            }
            if (ToBeRemoved.Count != 0)
            {
            }
            int Offset = 0;
            for (J = 0; J <= 255; J++)
            {
                if ((new ArrayList(ToBeRemoved).Contains(J)))
                {
                    func.RemoveInput(J - Offset);
                    Offset++;
                }
            }
            for (J = 0; J <= pouBase.InputCount - 1; J++)
            {
                if ((func.InputIndexByName(pouBase.getInputPinName(J)) == -1))
                {
                    func.AddInput(pouBase.getInputPinName(J), pouBase.getInputPinType(J));
                }
            }
            if (!TypeManager.Instance.IsTypeCompatible(pouBase.OutputType, func.OutputActual))
            {
                func.OutputActual = "";
            }
        }

        public void DoUpdate(LadderElement Father)
        {
            //LiteralEdit literalEdit = null;
            int I;
            const int Idx = 0;
            LDFunction F;
            LDFunctionBlock FB;
            if ((Father is LDFunction))
            {
                F = ((LDFunction) (Father));
                PouBase functionProperty = F.PouBase;
                if (functionProperty != null)
                {
                    //LadderEditor.RefreshOff();
                    //LadderEditor.DeselectAll();
                    //F.Selected = true;
                    //LadderEditor.RefreshOn();
                    //LadderEditor.FocusCurrentElement();
                    DialogManager.ShowWarning("Unknown function[" + F.InstanceName + ':' + F.PouType + ']', "Warning");
                    // (*{}F.Variable := '~ ' + F.Variable + ' ~';{}LadderEditor.Modified := True;{}*)
                    return;
                }
                if (!(F.PouBase.BlockPouType == BlockPouTypeEnum.Standard1131Pou))
                {
                    UpdateFInterface(F, functionProperty);
                }
            }
            else
            {
                if ((Father is LDFunctionBlock))
                {
                    FB = ((LDFunctionBlock) (Father));
                    PouBase FBp = FunctionBlockDepository[FB.PouType];
                    if ((Idx == -1))
                    {
                        ////LadderEditor.RefreshOff();
                        ////LadderEditor.DeselectAll();
                        FB.Selected = true;
                        ////LadderEditor.RefreshOn();
                        ////LadderEditor.FocusCurrentElement();
                        DialogManager.Show("Unknown function block[" + FB.InstanceName + ':' + FB.Name + ']', "Warning");
                        // (*{}FB.Variable := '~ ' + FB.Variable + ' ~';{}LadderEditor.Modified := True;{}*)
                        return;
                    }
                    if (!Constants.IsStandardFB(FB.PouType))
                    {
                        UpdateFBInterface(FB, FBp);
                    }
                }
            }
            for (I = 0; I <= Father.Count - 1; I++)
            {
                DoUpdate(Father.getLadderElement(I));
            }
        }

        public void UpdateFunctionsAndFunctionBlocks()
        {
            //			LiteralEdit literalEdit = new LiteralEdit(this.Owner);
            DoUpdate(Ladder);
            ////LadderEditor.RefreshOn();
            ////LadderEditor.Refresh();
        }

        #endregion

        #region Property Methods

        public void SetOutputFileName(string Value)
        {
            FOutputFileName = Value;
        }


        public void SetErrorMessage(string Value)
        {
            FErrorMessage = Value;
        }

        public void SetTargetPath(string Value)
        {
            FTargetPath = Value;
        }

        #endregion

        #region Debugging Methods
        public string CreateDebugStatment(LadderElement sender, string statement)
        {
            return DebuggerDesignEngine.Instance.CreateDebugStatment(new LadderProgrammingLocation(Ladder.BodyLD, sender), statement);
        }
        #endregion
    }
}

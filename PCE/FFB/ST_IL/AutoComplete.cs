using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using DXS.Components.DataTypes;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.ST_IL.Editor;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.FFB.ST_IL
{
    /// <summary>
    /// Narrow editor surface consumed by completion generation. This keeps completion
    /// logic independent of the concrete Syncfusion-based CodeEditor control.
    /// </summary>
    public interface ITextualCompletionContext
    {
        Body Body { get; }
        int CurrentLine { get; }
        int CurrentColumn { get; }
        string GetCurrentWord();
        List<ContextChoiceItem> Buffer { get; }
        BlockDepository BlockDepository { get; }
        VariableManager VariableManager { get; }
    }

    public class AutoComplete
    {
        private readonly ITextualCompletionContext editor;
        private delegate void AddItem(out bool doContinue);

        // The parser only needs the set of recognized non-terminals. Keep that
        // metadata static, but keep executable handlers per AutoComplete instance:
        // handlers capture their editor and must never be shared across documents.
        private static readonly Hashtable nonTerminalTokens = CreateNonTerminalTokens();
        private static readonly ArrayList nonExpectedTokens = CreateNonExpectedTokens();
        private readonly Hashtable nonTerminalActions = new Hashtable();

        public AutoComplete(ITextualCompletionContext editor)
        {
            if (editor == null)
                throw new ArgumentNullException("editor");

            this.editor = editor;
            initializeNonTerminalTokens();
        }

        public static Hashtable NonTerminalTokens
        {
            get { return nonTerminalTokens; }
        }

        public bool Parse(BodyContainer bodyContainer)
        {
            string currWord = editor.GetCurrentWord();
            return Parse(bodyContainer, editor.CurrentLine, editor.CurrentColumn, currWord);
        }

        /// <summary>
        /// Parses completion at an explicit document position. Native editor hosts use this
        /// overload so the parser does not accidentally use the caret of the legacy editor
        /// instance that originally created the completion context.
        /// </summary>
        public bool Parse(BodyContainer bodyContainer, int line, int column, string currentWord)
        {
            string currWord = currentWord ?? string.Empty;
            int safeLine = Math.Max(1, line);
            int safeColumn = Math.Max(1, column);
            var bodyPos = new Position(safeLine, Math.Max(1, safeColumn - currWord.Length), 0);
            SymbolCollection expected = null;
            if (editor.Body is BodyTextual)
                (editor.Body as BodyTextual).lightParse(bodyContainer, ref bodyPos, out expected);
            editor.Buffer.Clear();
            addExpected(expected);
            return true;
        }
        #region Initialize
        private static ArrayList CreateNonExpectedTokens()
        {
            var tokens = new ArrayList();
            tokens.Add("identifier");
            tokens.Add("integer_type_namePrefix");
            tokens.Add("binary_integer");
            tokens.Add("octal_integer");
            tokens.Add("hex_integer");
            tokens.Add("Float");
            tokens.Add("FloatE");
            tokens.Add("integer");
            tokens.Add("bitstring_prefix");
            tokens.Add("single_byte_character_string");
            tokens.Add("double_byte_character_string");
            tokens.Add("signed_integer_type_name");
            tokens.Add("unsigned_integer_type_name");
            tokens.Add("real_type_name");
            tokens.Add("real_type_namePrefix");
            tokens.Add("date_type_name");
            tokens.Add("identifierNumSign");
            tokens.Add("integerAddress");

            tokens.Add("(EOF)");
            tokens.Add("Body@");
            tokens.Add("Expression@");
            tokens.Add("VarInitialization@");
            //these tokens mustbe removed from grammer
            tokens.Add("non_retentive_var_declarations"); 
            tokens.Add("ladder_diagram");
            tokens.Add("function_block_diagram");
            return tokens;
        }
        private static Hashtable CreateNonTerminalTokens()
        {
            var tokens = new Hashtable();
            tokens.Add("var_specification", true);
            tokens.Add("type_specification", true);
            tokens.Add("function_call", true);
            tokens.Add("variable", true);
            tokens.Add("integerAddress", true);
            return tokens;
        }

        private void initializeNonTerminalTokens()
        {
            nonTerminalActions.Add("var_specification", new AddItem(addingVarSpecification));
            nonTerminalActions.Add("type_specification", new AddItem(addingVarSpecification));
            nonTerminalActions.Add("function_call", new AddItem(addingFunctions));
            nonTerminalActions.Add("variable", new AddItem(addingVariables));
            nonTerminalActions.Add("integerAddress", new AddItem(addNothing));
        }
        #endregion

        #region filling Buffer

        private void addExpected(SymbolCollection expected)
        {
            try
            {
                if (expected == null)
                    return;
                bool doContinue = true;
                foreach (Builder.Parser.calitha.goldparser.Symbol symbol in expected)
                {
                    var addItem = (AddItem)nonTerminalActions[symbol.Name];
                    if (addItem != null)
                        addItem(out doContinue);
                    else if(!nonExpectedTokens.Contains(symbol.Name))
                       AddItemToBuffer(symbol.Name, "");
                    if (!doContinue)
                        break;

                }

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
//        private void addingKeyWords()
//        {
//            try
//            {
//                foreach (DataRow row in lexems.Rows)
//                {
//                    if (row["Type"].Equals("KeyWord") &&
//                        (row["autoComplete"] == null || !row["autoComplete"].Equals("false")))
//                    {
//                        if (row["BeginBlock"] != null && !row["BeginBlock"].ToString().Equals(""))
//                            AddItemToBuffer(row["BeginBlock"].ToString(), "");
//                        if (row["EndBlock"] != null && !row["EndBlock"].ToString().Equals(""))
//                            AddItemToBuffer(row["EndBlock"].ToString(), "");
//                        if (row["ContinueBlock"] != null && !row["ContinueBlock"].ToString().Equals(""))
//                            AddItemToBuffer(row["ContinueBlock"].ToString(), "");
//                    }
//                }
//            }
//            catch (Exception e)
//            {
//                MainManager.WriteError(e);
//            }
//        }

        private void addingVarSpecification(out bool doContinue)
        {
            editor.Buffer.Clear();
            addingTypes();
            StringList Types = new StringList();
            Types.Add("ARRAY");
            Types.Add("STRUCT");

            for (int i = 0; i < Types.Count; ++i)
            { 
                AddItemToBuffer(Types[i], "");
            }
            doContinue = false;

        }
        private void addingTypes()
        {
            foreach (DataType dataType in TypeManager.Instance.DataTypes)
            {
                if (dataType.IsVisible && !(dataType.BaseType is GenericType))
                    AddItemToBuffer(dataType.DisplayName, "");
            }
        }

        private void addingFunctions(out bool doContinue)
        {
            addingFunctionBlocks();
            foreach (PouBase function in editor.BlockDepository.FunctionDepository.Functions)
            {
                string str = function.DisplayName;
                if (function.VariableInput)
                    str += " ( " + function.getInputPinType(0) + " input1 , ...) : " + function.OutputType +
                           "\n";
                else
                {
                    //adding input parameters
                    str += " ( BOOL ENI";
                    for (int i = 0; i < function.InputCount - 1; i++)
                        str += " , " + function.getInputPinType(i) + " " + function.getInputPinName(i + 1);

                    //adding inout parameter
                    for (int i = 0; i < function.InOutCount; i++)
                        if (i == 0)
                            str += " ( " + function.getInOutPinType(i) + " " + function.getInOutPinName(i);
                        else
                            str += " , " + function.getInOutPinType(i) + " " + function.getInOutPinName(i);

                    str += " ) "; //addinfh end of function
                    // adding output type of function
                    if (function.OutputType != "")
                        str += ": " + function.OutputType;
                }


                AddItemToBuffer(function.DisplayName + "()", str);

            }
            doContinue = true;
        }
        public void addVarsFromVariableManager(VariableManager varManager)
        {
            //adding input variables
            for (int i = 0; i < varManager.InputCount; i++)
                AddItemToBuffer(varManager.InputVars[i].Name,
                                varManager.InputVars[i].Documentation != null
                                    ?
                                        varManager.InputVars[i].Documentation.Document
                                    : varManager.InputVars[i].VariableType().Name, "inputVar");

            //adding inout variables
            if (varManager.InOutVars != null)
                for (int i = 0; i < varManager.InOutVars.Count; i++)
                    AddItemToBuffer(varManager.InOutVars[i].Name,
                                    varManager.InOutVars[i].Documentation != null
                                        ?
                                            varManager.InOutVars[i].Documentation.Document
                                        : varManager.InOutVars[i].VariableType().Name, "inoutVar");

            //adding output variables
            if (varManager.OutputVars != null)
                for (int i = 0; i < varManager.OutputVars.Count; i++)
                    AddItemToBuffer(varManager.OutputVars[i].Name,
                                    varManager.OutputVars[i].Documentation != null
                                        ?
                                            varManager.OutputVars[i].Documentation.Document
                                        : varManager.OutputVars[i].VariableType().Name,
                                        "outputVar"
                        );

            //adding local variables
            if (varManager.LocalVars != null)
                for (int i = 0; i < varManager.LocalVars.Count; i++)
                    if (varManager.LocalVars[i].getVariableKind() !=
                        TVariableKind.FunctionBlock)
                        AddItemToBuffer(varManager.LocalVars[i].Name,
                                        varManager.LocalVars[i].Documentation != null
                                            ?
                                                varManager.LocalVars[i].Documentation.Document
                                            :varManager.LocalVars[i].VariableType().Name, "localVar"
                            );

            //adding external variables 
            if (varManager.ExternalVars != null)
                for (int i = 0; i < varManager.ExternalVars.Count; i++)
                    AddItemToBuffer(varManager.ExternalVars[i].Name,
                                    varManager.ExternalVars[i].Documentation != null
                                        ?
                                            varManager.ExternalVars[i].Documentation.Document
                                        : varManager.ExternalVars[i].VariableType().Name, "externalVar"
                        );


            //adding access variables
            if (varManager.AccessVars != null)
                for (int i = 0; i < varManager.AccessVars.Count; i++)
                {
                    if (!(varManager.AccessVars[i] is AccessVariable))
                        continue;
                    var av = varManager.AccessVars[i] as AccessVariable;
                    //if (av != null)
                        //AddItemToBuffer(av.Name, av.Address);
                }
        }
        private void addingVariables(out bool doContinue)
        {

            addVarsFromVariableManager(editor.VariableManager);
            //adding Transition Name
            if (editor.Body.Parent is Transition)
            {
                var sfcTransition = editor.Body.Parent as Transition;
                if (sfcTransition != null)
                    AddItemToBuffer(sfcTransition.Name, "Transition Name");
            }
            doContinue = true;
        }
        private void addNothing(out bool doContinue)
        {
            doContinue = true;
        }
        private void addingFunctionBlocks()
        {
            foreach (PouBase fb in editor.BlockDepository.FunctionBlockDepository.FarinehFunctionBlocks)
            {
                string str = fb.DisplayName;
                //adding input parameters
                str += " ( BOOL ENI";
                for (int i = 0; i < fb.InputCount - 1; i++)
                    str += " , " + fb.getInputPinType(i) + " " + fb.getInputPinName(i + 1);

                //adding inout parameter
                for (int i = 0; i < fb.InOutCount; i++)
                    if (i == 0)
                        str += " ( " + fb.getInOutPinType(i) + " " + fb.getInOutPinName(i);
                    else
                        str += " , " + fb.getInOutPinType(i) + " " + fb.getInOutPinName(i);
                str += " )\n"; // adding end function

                AddItemToBuffer(fb.DisplayName, str);
            }
        }

        public void addFunciontBlocksToBuffer()
        {
            foreach (PouBase fb in editor.BlockDepository.FunctionBlockDepository.FarinehFunctionBlocks)
            {
                string fbName = fb.DisplayName;
                AddItemToBuffer(fbName, fbName,"FB");
            }
        }

        public void addKeywordsToBuffer(DataRow[] rows)
        {
            foreach (DataRow row in rows)
            {
                var beginWord = row["BeginBlock"];
                var endWord = row["EndBlock"];

                
                if (beginWord is string)
                {
                    string strName = (string) beginWord;
                    ContextChoiceItem newItem = new ContextChoiceItem(strName, strName);
                    newItem.Itemtext = strName;
                    newItem.Itemdesc = strName;
                    newItem.ImageKey = "keyword";
                    addChoiceItemtoBuffer(newItem);
//                    AddItemToBuffer((string)beginWord, (string)beginWord);
                }
                    

                if(endWord is string)
                {
                    string strName = (string)endWord;
                    ContextChoiceItem newItem = new ContextChoiceItem(strName, strName);
                    newItem.Itemtext = strName;
                    newItem.Itemdesc = strName;
                    newItem.ImageKey = "keyword";
                    addChoiceItemtoBuffer(newItem);
                }
            }
        }



        private void AddItemToBuffer(string nameItem, string descriptionItem)
        {
            AddItemToBuffer(nameItem, descriptionItem, null);
        }

        private void AddItemToBuffer(string nameItem, string descriptionItem, string imageKey)
        {
            var newItem = new ContextChoiceItem(nameItem, descriptionItem);

            newItem.Itemtext = nameItem;
            newItem.Itemdesc = descriptionItem;
            newItem.ImageKey = imageKey;

            addChoiceItemtoBuffer(newItem);
        }

        private void addChoiceItemtoBuffer(ContextChoiceItem item)
        {
            if (!editor.Buffer.Contains(item))
                editor.Buffer.Add(item);
        }

        #endregion
    }
}

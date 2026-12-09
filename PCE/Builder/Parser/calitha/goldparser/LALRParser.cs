using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.calitha.goldparser.lalr;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.Builder.Parser.ParseElements.CFF;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.Builder.Parser.calitha.goldparser
{
    public enum ParseResultType
    {
        POU,
        Expression,
        VarInitialization,
        POU_BODY,
        VariableRefrence,
        CFF,
    }

    /// <summary>
    /// The LALR Parser is used to parse a source string into tokens and rules.
    /// </summary>
    public class LALRParser
    {
        #region Delegates

        public delegate void AcceptHandler(LALRParser parser, AcceptEventArgs args);

        public delegate void ErrorHandler(LALRParser parser, EventArgs args);

        public delegate void GotoHandler(LALRParser parser, GotoEventArgs args);

        public delegate void ParseErrorHandler(LALRParser parser, ParseErrorEventArgs args);

        public delegate void ReduceHandler(LALRParser parser, ReduceEventArgs args);

        public delegate void ShiftHandler(LALRParser parser, ShiftEventArgs args);

        public delegate void TokenErrorHandler(LALRParser parser, TokenErrorEventArgs args);

        public delegate void TokenReadHandler(LALRParser parser, TokenReadEventArgs args);

        public delegate void VerifyErrorHandler(int StartPositionLine,
                                                int StartPositionCol,
                                                int EndPositionLine,
                                                int EndPositionCol,
                                                string Text);

        #endregion

        #region StoreTokensMode enum

        public enum StoreTokensMode
        {
            Always,
            NoUserObject,
            Never
        }

        #endregion

        private bool accepted;
        private bool continueParsing;
        private bool ContinueParsing
        {
            get
            {
                return continueParsing;
            }
            set
            { continueParsing = value;}
        }
        private TerminalToken lookahead;

        /// <summary>
        /// This event will be called if the parser is finished and the input has been
        /// accepted.
        /// </summary>
        public AcceptHandler OnAccept;

        /// <summary>
        /// This event will be called when a goto occurs (after a reduction).
        /// </summary>
        public GotoHandler OnGoto;

        /// <summary>
        /// This event will be called when the parser has a token it cannot parse.
        /// </summary>
        public ParseErrorHandler OnParseError;

        /// <summary>
        /// This event will be called when tokens are reduced.
        /// </summary>
        public ReduceHandler OnReduce;

        /// <summary>
        /// This event will be called when a token is shifted onto the stack.
        /// </summary>
        public ShiftHandler OnShift;

        /// <summary>
        /// This event will be called when the tokenizer cannot recognize the input.
        /// </summary>
        public TokenErrorHandler OnTokenError;

        /// <summary>
        /// This event will be called if a token has been read which will be parsed by
        /// the LALR parser.
        /// </summary>
        public TokenReadHandler OnTokenRead;

        public VerifyErrorHandler OnVerifyError;

        private Semantics semantics;
        private bool ShowErrorsViaDialog = false;
        private string sourceName;
        private State startState;
        private StateStack stateStack;
        private StoreTokensMode storeTokens;
        private SyntaxStack syntaxStack;
        private readonly IStringTokenizer tokenizer;
        private TokenStack tokenStack;
        private bool trimReductions;
        public Verifier verifier;
        private IParsable parseSubject;

        /// <summary>
        /// Creates a new LALR parser.
        /// </summary>
        /// <param name="pVariableManager"></param>
        /// <param name="tokenizer">A tokenizer.</param>
        /// <param name="startState">The starting state.</param>
        public LALRParser(VariableManager pVariableManager, IStringTokenizer tokenizer, State startState)
        {
            this.tokenizer = tokenizer;
            this.startState = startState;
            storeTokens = StoreTokensMode.NoUserObject;
            VariableManager = pVariableManager;
            verifier = new Verifier(this);
            semantics = new Semantics(verifier);
            OnParseError -= parser_error_handler;
            OnParseError += parser_error_handler;

            OnTokenError -= TokenErrorEvent;
            OnTokenError += TokenErrorEvent;

            //   OnParseError += ParseErrorEvent;
            OnVerifyError -= VerifyErrorEvent;
            OnVerifyError += VerifyErrorEvent;
            //   OnParseError += ParseErrorEvent;
             }

        public CompileLanguageTypeEnum CompileLanguageType
        {
            get { return semantics.CompileLanguageType; }
            set { semantics.CompileLanguageType = value; }
        }

        public VariableManager VariableManager { get; set; }

        public BlockDepository BlockDepository
        {
            get { return BlockDepository.Instance; }
        }

        public string SourceName
        {
            get
            {
                if (string.IsNullOrEmpty(sourceName) && ParseSubject!=null)
                    return ParseSubject.ParentBody.BodyName;
                return sourceName;
            }
            set { sourceName = value; }
        }

        /// <summary>
        /// Trim Reductions.
        /// When true there will be no reductions for single nonterminal rules,
        /// and no events for this will be generated.
        /// </summary>
        public bool TrimReductions
        {
            get { return trimReductions; }
            set { trimReductions = value; }
        }

        /// <summary>
        /// This property determines if reduced tokens should be stored
        /// in a reduced token after the reduce event has occured.
        /// There are three possible values:
        /// Always means that the tokens should always be kept,
        /// NoUserObject (default) means that the tokens should only be kept if there
        /// was no user object assigned in the reduced token,
        /// Never means that the tokens are no longer available after the reduce event.
        /// </summary>
        public StoreTokensMode StoreTokens
        {
            get { return storeTokens; }
            set { storeTokens = value; }
        }

        public IParsable ParseSubject
        {
            get { return parseSubject; }
            set { parseSubject = value; }
        }

        private void Reset()
        {
            stateStack = new StateStack();
            stateStack.Push(startState);
            tokenStack = new TokenStack();
            syntaxStack = new SyntaxStack();
            lookahead = null;
            ContinueParsing = true;
            accepted = false;
        }


        public bool lightParse(IParsable pParseSubject, string input, ref Position cursorPos, out SymbolCollection Expected)
        {
            ParseSubject = pParseSubject;
            Reset();
            tokenizer.SetInput(input);
            try
            {
                int i = 0;
                while (ContinueParsing)
                {
                    TerminalToken token = GetLookahead();
                    if (token != null)
                    {
                        if (!token.Symbol.Name.Equals("Body@"))
                        {
                            if (token.Location.LineNr != 0)
                                i = 0;

                            if (token.Location.LineNr + 1 > cursorPos.LineNo ||
                                (token.Location.LineNr + 1 == cursorPos.LineNo &&
                                 token.Location.ColumnNr + 1 - i >= cursorPos.ColNo))
                            {
                                Expected = findExpectedNonTandT();
                                foreach (Symbol s in Expected)
                                {
                                    Console.WriteLine(s.Name);
                                }
                                return true;
                            }
                        }
                        else
                        {
                            i = 5;
                        }
                        ParseTerminal(token);
                        if (CodeGenerator.CodeGenerator.ShouldCancelBuildThread)
                        {
                            ContinueParsing = false;
                        }
                    }
                }

               
            }
                
            catch(Exception e)
            {
                MainManager.WriteError(e);
                Expected = null;
                return false;
            }
            Expected = null;
            return false;
        }

        public ParseElement Parse(IParsable pParseSubject, String input, out bool ParseSucceed, ParseResultType resType,
                                  out Dictionary<string, string> generatedCode, List<Mapping> mapping,
                                  ref Position bodyPos)
        {
            return Parse(pParseSubject, input, out ParseSucceed, resType, false, out generatedCode, mapping, ref bodyPos);
        }

        public ParseElement Parse(IParsable pParseSubject,String input, out bool ParseSucceed, ParseResultType resType, List<Mapping> mapping,
                                  ref Position bodyPos)
        {
            Dictionary<string, string> generatedCode;
            return Parse(pParseSubject, input, out ParseSucceed, resType, false, out generatedCode, mapping, ref bodyPos);
        }


        public ParseElement Parse(IParsable pParseSubject, String input, out bool ParseSucceed, ParseResultType resType, bool ShowErrors,
                                  out Dictionary<string, string> generatedCode, List<Mapping> mapping,
                                  ref Position bodyPos)
        {

            lock (ParseExpressionLock)
            {
                ParseSubject = pParseSubject;
                generatedCode = new Dictionary<string, string>();
                Reset();
                tokenizer.SetInput(input);
                ParseSucceed = false;
                try
                {
                    while (ContinueParsing)
                    {
                        var token = GetLookahead();
                        if (token != null)
                        {
                            ParseTerminal(token);
                            if (CodeGenerator.CodeGenerator.ShouldCancelBuildThread)
                            {
                                ContinueParsing = false;
                                return null;
                            }
                        }
                    }
                    Module pModule;
                    if (accepted)
                    {
                        Object topStack = syntaxStack.Pop();
                        ConfigFile.ClearIndent();
                        ConfigFile.IncIndent();
                        if (topStack is Module)
                        {
                            if (resType != ParseResultType.POU)
                            {
                                if (ShowErrors)
                                    MainManager.WriteError(sourceName + ": Syntax error");
                                else
                                    OnVerifyError(0, 0, 0, 0, sourceName + ": Syntax error");
                            }
                            pModule = (Module) topStack;
                            verifier.VerifyError -= OnVerifyError;
                            verifier.VerifyError += OnVerifyError;
                            if (pModule.VariableManager.OutputCount == 0 && pModule.POU is Function)
                            {
                                pModule.VariableManager.OutputVars.AddVariable(pModule.POU.Name, "int");
                                //                            pModule.ContainerVariableManager.OutputVars[0].Type = "INT";// TEmP!!!!!!!!!! 850503
                            }
                            ParseSucceed = verifier.Verify(pModule);
                            //if (pModule.POU.Name != sourceName)
                            //    OnVerifyError(0, 0, 0, 0, sourceName+": Block Name does not match POUName");
                            const int identation = 1;
                            pModule.GetCode(out generatedCode, mapping, ref bodyPos, identation);
                            //     int Cutstartline ;
                            //if (pModule.POU.type_init_decls!=null)
                            //pModule.POU.type_init_decls.StartPosition.LineNo);
                            //pModule.POU.varDeclarationsList.StartPosition
                            return pModule;
                        }
                        if (topStack is Var_initialization)
                        {
                            if (resType != ParseResultType.VarInitialization)
                            {
                                OnVerifyError(0, 0, 0, 0,
                                              sourceName +
                                              ": Syntax error, \"POU\" expected but \"VarInitialization\" found");
                            }
                            var var_initialization = (Var_initialization) topStack;
                            verifier.VerifyError -= OnVerifyError;
                            verifier.VerifyError += OnVerifyError;

                            ParseSucceed = true;
                            return var_initialization;
                        }
                        if (topStack is Expression)
                        {
                            if (resType != ParseResultType.Expression)
                            {
                                if (ShowErrors)
                                    MainManager.WriteError("Expression is not a valid content for here");
                                else
                                    OnVerifyError(0, 0, 0, 0, "Expression is not a valid content for here");
                            }
                            var expression = (Expression) topStack;
                            verifier.VerifyError -= OnVerifyError;
                            verifier.VerifyError += OnVerifyError;

                            ParseSucceed = expression.Verify();
                            return expression;
                        }
                        if (topStack is VariableRefrence)
                        {
                            if (resType != ParseResultType.VariableRefrence)
                            {
                                if (ShowErrors)
                                    MainManager.WriteError("Expression is not a valid content for here");
                                else
                                    OnVerifyError(0, 0, 0, 0, "Expression is not a valid content for here");
                            }
                            var expression = (VariableRefrence) topStack;
                            verifier.VerifyError -= OnVerifyError;
                            verifier.VerifyError += OnVerifyError;

                            ParseSucceed = expression.Verify();
                            return expression;
                        }
                        if (topStack is Pou_body)
                        {
                            if (resType != ParseResultType.POU_BODY)
                            {
                                if (ShowErrors)
                                    MainManager.WriteError("Body is not a valid content for here");
                                else
                                    OnVerifyError(0, 0, 0, 0, "Body is not a valid content for here");
                            }
                            var pou_body = (Pou_body) topStack;
                            verifier.VerifyError -= OnVerifyError;
                            verifier.VerifyError += OnVerifyError;

                            ParseSucceed = pou_body.Verify();
                            const int identation = 1;
                            pou_body.GetCode(out generatedCode, mapping, ref bodyPos, identation);
                            return pou_body;
                        }
                        if (topStack is CommonCFFFile)
                        {
                            if (resType != ParseResultType.CFF)
                            {
                                if (ShowErrors)
                                    MainManager.WriteError(sourceName + ": Syntax error");
                                else
                                    OnVerifyError(0, 0, 0, 0, sourceName + ": Syntax error");
                            }
                            var commonCFFFile = (CommonCFFFile) topStack;
                            verifier.VerifyError -= OnVerifyError;
                            verifier.VerifyError += OnVerifyError;

                            ParseSucceed = true;
                            return commonCFFFile;
                        }
                    }
                    return null;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                    //pModule = null;
                    return null;
                }
            }
        }
        private static Object ParseExpressionLock=new Object();
        public Expression ParseExpression(IParsable pParseSubject, String input, out bool ParseSucceed)
        {
            Dictionary<string, string> generatedCode ;
            var bodyPos = new Position();
            var mapping =new List<Mapping>();

            return Parse(pParseSubject, "Expression@" + input, out ParseSucceed, ParseResultType.Expression, false,
                                      out generatedCode, mapping,
                                      ref bodyPos) as Expression;
        }
        private void doShift(TerminalToken token, ShiftAction action)
        {
            stateStack.Push(action.State);
            tokenStack.Push(token);
            syntaxStack.Push(token.Text,
                             new Position(token.Location.LineNr,
                                          token.Location.ColumnNr,
                                          token.Text.Length));
            lookahead = null;
            if (OnShift != null)
                OnShift(this, new ShiftEventArgs(token, action.State));
        }

        private void doReduce(ReduceAction action)
        {
            int reduceLength = action.Rule.Rhs.Length;

            State currentState;
            // Do not reduce if the rule is single nonterminal and TrimReductions is on
            bool skipReduce = ((TrimReductions) &&
                               (reduceLength == 1) && (action.Rule.Rhs[0] is SymbolNonterminal));
            if (skipReduce)
            {
                stateStack.Pop();
                currentState = stateStack.Peek();
            }
            else
            {
                try
                {
                    semantics.Apply(verifier, action.Rule, syntaxStack);
                }
                catch (Exception e)
                {
                    Token tk = tokenStack.PopToken();
                    while (!(tk is TerminalToken))
                        tk = tokenStack.PopToken();
                    MainManager.WriteError(e);
                }
                var tokens = new Token[reduceLength];
                for (int i = 0; i < reduceLength; i++)
                {
                    stateStack.Pop();
                    tokens[reduceLength - i - 1] = tokenStack.PopToken();
                }
                var nttoken = new NonterminalToken(action.Rule, tokens);
                tokenStack.Push(nttoken);
                currentState = stateStack.Peek();

                if (OnReduce != null)
                {
                    var args = new ReduceEventArgs(action.Rule,
                                                               nttoken,
                                                               currentState);
                    OnReduce(this, args);
                    doReleaseTokens(args.Token);

                    ContinueParsing = args.Continue;
                }
            }
            DXS.PCE.Builder.Parser.calitha.goldparser.lalr.Action gotoAction = currentState.Actions.Get(action.Rule.Lhs);

            if (gotoAction is GotoAction)
            {
                doGoto((GotoAction) gotoAction);
            }
            else
            {
                throw new ParserException("Invalid action table in state");
            }
        }

        private void doReleaseTokens(NonterminalToken token)
        {
            if ((StoreTokens == StoreTokensMode.Never) ||
                (StoreTokens == StoreTokensMode.NoUserObject &&
                 token.UserObject != null))
            {
                token.ClearTokens();
            }
        }

        private void doAccept()
        {
            ContinueParsing = false;
            accepted = true;
            if (OnAccept != null)
                OnAccept(this, new AcceptEventArgs((NonterminalToken) tokenStack.Peek()));
        }

        private void doGoto(GotoAction action)
        {
            stateStack.Push(action.State);
            if (OnGoto != null)
            {
                OnGoto(this, new GotoEventArgs(action.Symbol, stateStack.Peek()));
            }
        }

        private void ParseTerminal(TerminalToken token)
        {
            try
            {
                var currentState = stateStack.Peek();

                DXS.PCE.Builder.Parser.calitha.goldparser.lalr.Action action = currentState.Actions.Get(token.Symbol);
                
                if (action is ShiftAction)
                    doShift(token, (ShiftAction) action);
                else if (action is ReduceAction)
                    doReduce((ReduceAction) action);
                else if (action is AcceptAction)
                    doAccept();
                else
                {
                    ContinueParsing = false;
                    FireParseError(token);
                }
            }
            catch (Exception e)
            {
                ContinueParsing = false;
                MainManager.WriteError(e);
            }
        }

        private void FireParseError(TerminalToken token)
        {
            if (OnParseError != null)
            {
                var e =
                    new ParseErrorEventArgs(token, FindExpectedTokens());
                if (ShowErrorsViaDialog)
                    MainManager.WriteError(sourceName + ": Line " + e.UnexpectedToken.Location + "Syntax error");
                else
                    OnParseError(this, e);
                ContinueParsing = e.Continue;
                lookahead = e.NextToken;
            }
        }

        private void FireEOFError()
        {
            var eofToken = new TerminalToken(SymbolCollection.EOF,
                                                       SymbolCollection.EOF.Name,
                                                       tokenizer.GetCurrentLocation());
            FireParseError(eofToken);
        }

        private SymbolCollection FindExpectedTokens()
        {
            var symbols = new SymbolCollection();
            State state = stateStack.Peek();
        
            foreach (lalr.Action action in state.Actions)
            {
                if ((action is ShiftAction) || (action is ReduceAction)
                    || (action is AcceptAction))
                {
                    symbols.Add(action.symbol);
                }
            }
            return symbols;
        }
        private SymbolCollection findExpectedNonTandT()
        {
            var symbols = new SymbolCollection();
            State state = stateStack.Peek();
        
            foreach (lalr.Action action in state.Actions)
            {
                if (action.symbol.Name.Length > 1 && ((action.symbol.Name[0].CompareTo('A') >= 0 && action.symbol.Name[0].CompareTo('Z') <= 0) || (action.symbol.Name[0].CompareTo('a') >= 0 && action.symbol.Name[0].CompareTo('z') <= 0)))
                {
                    if (action is GotoAction && !AutoComplete.NonTerminalTokens.ContainsKey(action.symbol.Name))
                        continue;
                        symbols.Add(action.symbol);
                }
            }
            return symbols;
        }

        private bool SkipToEndOfLine()
        {
            bool result = tokenizer.SkipToChar('\n');
            if (!result)
            {
                FireEOFError();
            }
            return result;
        }

        private bool SkipAfterCommentEnd()
        {
            int commentDepth = 1;
            while (commentDepth > 0)
            {
                TerminalToken token = tokenizer.RetrieveToken();
                if (token.Symbol is SymbolCommentEnd)
                {
                    commentDepth--;
                }
                else if (token.Symbol is SymbolEnd)
                {
                    FireEOFError();
                    break;
                }
            }
            return commentDepth == 0;
        }

        private TerminalToken GetLookahead()
        {
            if (lookahead != null)
            {
                return lookahead;
            }
            do
            {
                TerminalToken token = tokenizer.RetrieveToken();
                if (token.Symbol is SymbolCommentLine)
                {
                    if (!processCommentLine())
                        ContinueParsing = false;
                }
                else if (token.Symbol is SymbolCommentStart)
                {
                    if (!processCommenStart())
                        ContinueParsing = false;
                }
                else if (token.Symbol is SymbolWhiteSpace)
                {
                    if (!processWhiteSpace())
                        ContinueParsing = false;
                }
                else if (token.Symbol is SymbolError)
                {
                    if (!processError(token))
                        ContinueParsing = false;
                }
                else
                {
                    lookahead = token;
                }
                if (!ContinueParsing)
                    break;
            } while (lookahead == null);

            if ((lookahead != null) && (OnTokenRead != null))
            {
                var args = new TokenReadEventArgs(lookahead);
                OnTokenRead(this, args);
                if (args.Continue == false)
                {
                    ContinueParsing = false;
                    lookahead = null;
                }
            }
            return lookahead;
        }

        private bool processCommentLine()
        {
            return SkipToEndOfLine();
        }

        private bool processCommenStart()
        {
            return SkipAfterCommentEnd();
        }

        private static bool processWhiteSpace()
        {
            return true;
        }

        private bool processError(TerminalToken token)
        {
            if (OnTokenError != null)
            {
                var e = new TokenErrorEventArgs(token);
                OnTokenError(this, e);
                return e.Continue;
            }
            return false;
        }

        private void parser_error_handler(LALRParser parser, EventArgs args)
        {
            TextualErrorElement ter;
            int endLine;
            if (args is TokenErrorEventArgs)
            {
                var tea = args as TokenErrorEventArgs;
                ter =
                    new TextualErrorElement(sourceName + ": Token error",
                                            tea.Token.Location.ColumnNr,
                                            tea.Token.Location.LineNr,
                                            tea.Token.Location.ColumnNr +
                                            tea.Token.Text.Length,
                                            tea.Token.Location.LineNr,
                                            "Cannot recognize token \"" + ((TokenErrorEventArgs) args).Token.Text + "\"",
                                            ParseSubject!=null?ParseSubject.ParentBody:null);
                endLine = ((TokenErrorEventArgs) args).Token.Location.LineNr + 1;
            }
            else
            {
                ter =
                    new TextualErrorElement(sourceName + ": Syntax Error",
                                            ((ParseErrorEventArgs) args).UnexpectedToken.Location.ColumnNr,
                                            ((ParseErrorEventArgs) args).UnexpectedToken.Location.LineNr,
                                            ((ParseErrorEventArgs) args).UnexpectedToken.Location.ColumnNr +
                                            ((ParseErrorEventArgs) args).UnexpectedToken.Text.Length,
                                            ((ParseErrorEventArgs) args).UnexpectedToken.Location.LineNr,
                                            "Unexpected Token \"" + ((ParseErrorEventArgs) args).UnexpectedToken.Text,
                                            ParseSubject != null ? ParseSubject.ParentBody : null);
                endLine = ((ParseErrorEventArgs) args).UnexpectedToken.Location.LineNr + 1;
            }
            ter.TextualEditorElement.EndColumnNumber = endLine;
            ter.TextualEditorElement.EndLineNumber = endLine;
            if (AfterOccursError != null)
                AfterOccursError(ter);
        }

        public event InsertError AfterOccursError;

        private void TokenErrorEvent(LALRParser parser, TokenErrorEventArgs args)
        {
            var ter =
                new TextualErrorElement(SourceName + ": Token error", args.Token.Location.ColumnNr,
                                        args.Token.Location.LineNr,
                                        args.Token.Location.ColumnNr + args.Token.Text.Length,
                                        args.Token.Location.LineNr, "Cannot recognize token \"" + args.Token.Text + "\"",
                                        ParseSubject != null ? ParseSubject.ParentBody : null);

            if (AfterOccursError != null)
                AfterOccursError(ter);
        }

        //private void ParseErrorEvent(LALRParser parser, ParseErrorEventArgs args)
        //{
        //    TextualErrorElement ter =
        //        new TextualErrorElement(sourceName + ": Syntax Error", args.UnexpectedToken.Location.ColumnNr,
        //                                args.UnexpectedToken.Location.LineNr,
        //                                args.UnexpectedToken.Location.ColumnNr + args.UnexpectedToken.Text.Length,
        //                                args.UnexpectedToken.Location.LineNr,
        //                                "Unexpected Token \"" + args.UnexpectedToken.Text,
        //                                ParseSubject != null ? ParseSubject.ParentBody : null);
        //    if (AfterOccursError != null)
        //        AfterOccursError(ter);
        //}

        private void VerifyErrorEvent(int StartPositionLine,
                                      int StartPositionCol,
                                      int EndPositionLine,
                                      int EndPositionCol,
                                      string message)
        {
            var ter =
                new TextualErrorElement(SourceName + ": Verify error", StartPositionCol, StartPositionLine,
                                        EndPositionCol, EndPositionLine, message, ParseSubject!=null?ParseSubject.ParentBody:null);
            if (AfterOccursError != null)
                AfterOccursError(ter);
        }

        public void ClearOnClose()
        {
            VariableManager = null;
        }
    }
}

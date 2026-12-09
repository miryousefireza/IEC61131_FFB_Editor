using System;
using System.Collections.Generic;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;
using DXS.PCE.Builder.Parser.calitha.goldparser;

namespace DXS.PCE.Builder
{
    /// <summary>
    /// Summary description for VarInitializationParser.
    /// </summary>
    [Serializable]
    public class ExpressionParser
    {
        internal LALRParser.ParseErrorHandler OnParseErrorEvent;
        internal LALRParser.TokenErrorHandler OnTokenErrorEvent;
        internal LALRParser.VerifyErrorHandler OnVerifyErrorEvent;
        private string parseMessage;

        public ExpressionParser()
        {
            ParseMessage = "";
            VariableManager = new VariableManager(null);
            OpenGrammar();
        }

        public ExpressionParser(VariableManager pVariableManager)
        {
            ParseMessage = "";
            VariableManager = pVariableManager;
            OpenGrammar();
        }

        private VariableManager variableManager;
        public VariableManager VariableManager
        {
            get
            {
                return variableManager;
            }
            set { variableManager = value; }
        }

        //private LALRParser parser;
        public LALRParser Parser
        {
            get { return MainManager.ExpressionParser; }
        }

        public string ParseMessage
        {
            get { return parseMessage; }
            set { parseMessage = value; }
        }

        public string SourceName { get; set; }

        private void AddViewItem(string action, Location location, string description, string value)
        {
            //			MessageBox.Show(action+": "+description+" "+(location.LineNr+1).ToString()+", "+ (location.ColumnNr+1).ToString());

            var strItems = new string[5];
            strItems[0] = action;
            if (location != null)
            {
                strItems[1] = (location.LineNr + 1).ToString();
                strItems[2] = (location.ColumnNr + 1 - 18).ToString();
            }
            strItems[3] = description;
            strItems[4] = value;
            if (location != null)
            {
                string errorAddr = location.LineNr<=1?" Character" + (location.ColumnNr - 18 + 1): " Line "+ location.LineNr + ", Column "+location.ColumnNr;
                ParseMessage = strItems[0] + ": (" + errorAddr + ") " + description;
            }
//            MainManager.WriteError(ParseMessage,false);
            //MessageBox.Show(ParseMessage);
        }

        private void TokenErrorHandler(LALRParser parser, TokenErrorEventArgs args)
        {
            AddViewItem(SourceName + ": Token error", args.Token.Location, "Cannot recognize token",
                        args.Token.Text);
        }

        private void ParseErrorHandler(LALRParser parser, ParseErrorEventArgs args)
        {
            AddViewItem(SourceName + ": Syntax Error", args.UnexpectedToken.Location, "Syntax Error",
                        /*args.ExpectedTokens.ToString()*/"");
        }

        private void VerifyErrorHandler(int StartPositionLine,
                                      int StartPositionCol,
                                      int EndPositionLine,
                                      int EndPositionCol,
                                      string message)
        {
            AddViewItem(SourceName + ": Verify error",
                        new Location(StartPositionLine, StartPositionLine, StartPositionCol), message, "");
        }

   
        private void OpenGrammar()
        {
            try
            {
                OnTokenErrorEvent -= TokenErrorHandler;
                OnParseErrorEvent -= ParseErrorHandler;
                OnVerifyErrorEvent -= VerifyErrorHandler;
                
                OnTokenErrorEvent += TokenErrorHandler;
                OnParseErrorEvent += ParseErrorHandler;
                OnVerifyErrorEvent += VerifyErrorHandler;

                Parser.OnTokenError -= OnTokenErrorEvent;
                Parser.OnParseError -= OnParseErrorEvent;
                Parser.OnVerifyError -= OnVerifyErrorEvent;
                
                Parser.OnTokenError += OnTokenErrorEvent;
                Parser.OnParseError += OnParseErrorEvent;
                Parser.OnVerifyError += OnVerifyErrorEvent;
            }
            catch(Exception e)
            {
                MainManager.WriteError(e);
            }
        }


        public static Object ParseInitValueLock=new Object();
        public bool ParseInitialValue(IParsable ParseSubject,
                                      string VarInitializationStr,
                                      out string message,
                                      out Var_initialization varInitialization)
        {
            bool result = true;
            lock (ParseInitValueLock)
            {
                message = "";
                varInitialization = null;
                if (Parser != null)
                {
                    try
                    {
                        bool ParseSucceeded;
                        message = parseMessage;
                        Parser.VariableManager = VariableManager;
                        var bodyPos = new Position(0, 0, 0);
                        var mapping = new List<Mapping>();
                        ParseElement pe =
                        Parser.Parse(ParseSubject,
//                                    "varinitialization@" + VarInitializationStr, out ParseSucceeded,
                                    "varinitialization@" + VarInitializationStr, out ParseSucceeded,
                                     ParseResultType.VarInitialization, 
                                     mapping, 
                                     ref bodyPos); //
                        if (ParseSucceeded)
                        {
                            var vi = (Var_initialization)pe;
                            Value vl = vi.toValue;
                            varInitialization = vi;
                        }
      			  message = parseMessage;
                
                        result = ParseSucceeded;
                    }
                    catch (ApplicationException e)
                {
                    MainManager.WriteError(e);
                    return false;
                }
                    //      Parser.VariableManager = vm;
                }
            }

            return result;
        }

        public static Object ParseExpressionLock=new Object();

        public bool ParseExpression(IParsable ParseSubject, string pExpression, out string message, out Expression expression)
        {
            message = "";
            expression = null;
            bool result = true;
            //   CodeGenerator.CodeGenerator.ShouldCancelBuildThread = false;
            if (Parser != null)
            {
                try
                {
                    bool ParseSucceeded;
                    message = parseMessage;
                    var bodyPos = new Position(0, 0, 0);
                    var mapping = new List<Mapping>();
                    if (ParseSubject is Body)
                    {
                        var body = (Body)ParseSubject;
                        SourceName = body.BodyName;
                    }
                    else if (ParseSubject is FFB.FBD.Control.FbdElement)
                    {
                        var fbElem = (FFB.FBD.Control.FbdElement)ParseSubject;
                        SourceName = fbElem.ParentBody.BodyName;
                    }
                    Parser.VariableManager = VariableManager;
                    var pe =
                        Parser.Parse(ParseSubject != null ? ParseSubject.ParentBody : null, "Expression@" + pExpression, out ParseSucceeded, ParseResultType.Expression,
                                     mapping, ref bodyPos);
                       message = parseMessage;
                     if (!(pe is Expression))
                        ParseSucceeded = false;
                    if (ParseSucceeded)
                    {
                        var vi = (Expression)pe;
                        expression = vi;
                    }

                    result = ParseSucceeded;
                }
                catch (ApplicationException e)
                {
                    MainManager.WriteError(e);
                    return false;
                }
            }
            return result;
        }


        public bool ParseExpression(IParsable ParseSubject,VariableManager epVM, string pExpression, out string message, out Expression expression)
        {
            bool result = true;
            lock (ParseExpressionLock)
            {
                VariableManager = epVM;
                message = "";
                expression = null;
                //   CodeGenerator.CodeGenerator.ShouldCancelBuildThread = false;
                if (Parser != null)
                {
                    try
                    {
                        bool ParseSucceeded;
                        message = parseMessage;
                        var bodyPos = new Position(0, 0, 0);
                        var mapping = new List<Mapping>();
                        if (ParseSubject is Body)
                        {
                            var body = (Body)ParseSubject;
                            SourceName = body.BodyName;
                        }
                        else if (ParseSubject is FFB.FBD.Control.FbdElement)
                        {
                            var fbElem = (FFB.FBD.Control.FbdElement)ParseSubject;
                            SourceName = fbElem.ParentBody.BodyName;
                        }
                        Parser.VariableManager = VariableManager;
                        var pe =
                        Parser.Parse(ParseSubject!=null?ParseSubject.ParentBody:null,"Expression@" + pExpression, out ParseSucceeded, ParseResultType.Expression,
                                     mapping, ref bodyPos);
                        if (!(pe is Expression))
                            ParseSucceeded = false;
                        message = parseMessage;
                        if (ParseSucceeded)
                        {
                            var vi = (Expression)pe;
                            expression = vi;
                        }

                        result = ParseSucceeded;
                    }
                    catch (ApplicationException e)

                {
                    MainManager.WriteError(e);
                    return false;
                }
                }
            }
           return result;
        }

        private static Object EPParseCodeLock= new Object();
    public bool ParseCode(IParsable ParseSubject,
        VariableManager epVM,
                              VariableManager vm, 
                              string pFileName, 
                              string pCode,
                              out Dictionary<string, string> generatedCode, 
                              out string message, 
                              List<Mapping> mapping,
                              out BasePOU resultPOU)
        {
            bool result = true;
            lock (EPParseCodeLock)
            {
                VariableManager = epVM;
                SourceName = pFileName;
                generatedCode = new Dictionary<string, string>();
                message = "";
                resultPOU = null;
                if (Parser != null)
                {
                    VariableManager vm2 = Parser.VariableManager;
                    try
                    {
                        bool ParseSucceeded;
                        Parser.VariableManager = vm.Clone(VariableManagerType.Instance);
                        Parser.CompileLanguageType = CompileLanguageTypeEnum.ST;
                        message = parseMessage;
                        //Parser.OnTokenError += OnTokenErrorEvent;
                        //Parser.OnParseError += OnParseErrorEvent;
                        //Parser.OnVerifyError += OnVerifyErrorEvent;
                        //    int LineNumber = 0;
                        var bodyPos = new Position(0, 0, 0);
                        //                    List<Mapping> mapping = new List<Mapping>();
                        Parser.SourceName = SourceName;
                        ParseElement pe =
                            Parser.Parse(ParseSubject, pCode, out ParseSucceeded, ParseResultType.POU, out generatedCode, mapping,
                                         ref bodyPos);
                        if (ParseSucceeded)
                        {
                            if (pe is Module)
                                resultPOU = ((Module)pe).POU;
                            else
                                resultPOU = (BasePOU)pe;
                        }

                            message = parseMessage;
                    //Parser.OnTokenError -= OnTokenErrorEvent;
                        //Parser.OnParseError -= OnParseErrorEvent;
                        //Parser.OnVerifyError -= OnVerifyErrorEvent;
                        result = ParseSucceeded;
                    }
                    catch (ApplicationException e)
                    {
                        MainManager.WriteError(e);
                        Parser.VariableManager = vm2;
                        return false;
                    }
                    //               Parser.VariableManager = vm2;
                }
                //			if (!result)
                //				MessageBox.Show(message);
            }
            return result;
        }

    public void ClearOnClose()
    {
        if (Parser != null)
        {
            Parser.OnTokenError -= OnTokenErrorEvent;
            Parser.OnParseError -= OnParseErrorEvent;
            Parser.OnVerifyError -= OnVerifyErrorEvent;
        }
        OnTokenErrorEvent -= TokenErrorHandler;
        OnParseErrorEvent -= ParseErrorHandler;
        OnVerifyErrorEvent -= VerifyErrorHandler;
        variableManager = null;
    }
    }
}

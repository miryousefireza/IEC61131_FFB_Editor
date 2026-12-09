using System;
using System.Collections.Generic;
using System.Xml;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.SFC;
using DXS.PCE.FFB.ST_IL.Editor;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Docking;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Debugging;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Versioning;

namespace DXS.PCE.FFB.ST_IL
{
    /// <summary>
    /// Summary description for BodyTextual.
    /// </summary>
    public abstract class BodyTextual : Body
    {
        private VariableManager _variableManager;
        private ITextualEditor editControl ;
        private string text ;
        private string headerText; //It can be Function, FunctionBlock or Program
        private string bodyText;
        private ErrorElementCollection errors;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="bodyContainer"></param>
        public BodyTextual(XmlNode parent, BodyContainer bodyContainer)
            : base(parent, bodyContainer, null)
        {
            //this.OnParseErrorEvent += new LALRParser.ParseErrorHandler(ParseErrorEvent);
            //this.OnTokenErrorEvent += new LALRParser.TokenErrorHandler(TokenErrorEvent);
            //this.OnVerifyErrorEvent += new LALRParser.VerifyErrorHandler(VerifyErrorEvent);
            //this.OnError += new LALRParser.ErrorHandler(parser_error_handler);
        }

        /// <summary>
        /// Constructor
        /// </summary>
        public BodyTextual(BodyContainer bodyContainer) : base(bodyContainer)
        {
            //SetLoadedVersion(new FullVersion());
            //this.OnParseErrorEvent += new LALRParser.ParseErrorHandler(ParseErrorEvent);
            //this.OnTokenErrorEvent += new LALRParser.TokenErrorHandler(TokenErrorEvent);
            //this.OnVerifyErrorEvent += new LALRParser.VerifyErrorHandler(VerifyErrorEvent);
            //this.OnError += new LALRParser.ErrorHandler(parser_error_handler);
        }
        public string HeaderText
        {
            get
            {
                if (headerText == null && this is BodyST)
                    if (!(Parent is SFCAction || Parent is Transition))
                        headerText = "FUNCTION_BLOCK";
                if (headerText == null)
                    return "";
                return headerText;
            }
            set
            {
                headerText = value;
            }
        }
        public string BodyText
        {
            get
            {
                if (this is BodyST && bodyText == null)
                {
                    
                    if (Parent is SFCAction || Parent is Transition)
                        bodyText = "";
                    else
                        bodyText =
                            "\tvar_input \n\t\tENI : BOOL;\n\tend_var\n\tvar_output \n\t\tENO : BOOL;\n\tend_var\n\n" +
                            "\tENO := ENI;";
                }
                if (bodyText == null)
                    return "";
                return bodyText;
            }
            set
            {
                bodyText = value;
            }
        }
        public string Text
        {
            get
            {
                if (this is BodyST && text == null)
                {
                    if (Parent is SFCAction || Parent is Transition)
                        text = BodyText;
                    else
                    text = HeaderText + " " + BodyName + "\n" +
                               BodyText+ "\n" + "END_" + HeaderText;
                }
                return text;

            }
            set
            {
                text = value;
                
            }
        }

        public override VariableManager VariableManager
        {
            get { return _variableManager; }
            set { _variableManager = value; }
        }

        /// <summary>
        /// Related ST/IL editor implementation
        /// </summary>
        public ITextualEditor Editor
        {
            get { return editControl; }
            set { editControl = value; }
        }

        public virtual CompileLanguageTypeEnum CompileLanguageType
        {
            get { return CompileLanguageTypeEnum.None; }
        }

        #region [ Parser ]

        //   private static LALRParser parser;
        public LALRParser Parser
        {
            get
            {
                if (CompileLanguageType == CompileLanguageTypeEnum.ST)
                    return MainManager.Instance.STParser;
                else
                    return MainManager.Instance.ILParser;
            }
        }
        public LALRParser LightParser
        {
           get
           {
               if (CompileLanguageType == CompileLanguageTypeEnum.ST)
                   return MainManager.LightSTParser;
               return null;
           }

        }


        //        public void OpenGrammar()
//        {
//            Assembly oAssembly = Assembly.LoadFrom(Application.ExecutablePath);
//            //Stream st;
//            string grammerFileName = "";

//            if (CompileLanguageType == CompileLanguageTypeEnum.ST)
//                grammerFileName = System.IO.Path.GetDirectoryName(Application.ExecutablePath) + @"\ST.cgt";
//            else
//                grammerFileName = System.IO.Path.GetDirectoryName(Application.ExecutablePath) + @"\IL.cgt"; 

//            MainManager.WriteInfo("Reading file...");
//            long t1 = DateTime.Now.Ticks;
//            try
//            {
//                freader = new CGTReader(grammerFileName);
////                parser = reader.CreateNewParser(variableManager);
//  //              Parser.CompileLanguageType = this.CompileLanguageType;
//                long t2 = DateTime.Now.Ticks;
//                MainManager.WriteInfo(String.Format("Reading the Compiled Grammar Table File took {0}ms", (t2 - t1) / 10000));
//                OnTokenReadEvent = new LALRParser.TokenReadHandler(TokenReadEvent);
//                OnShiftEvent = new LALRParser.ShiftHandler(ShiftEvent);
//                OnReduceEvent = new LALRParser.ReduceHandler(ReduceEvent);
//                OnGotoEvent = new LALRParser.GotoHandler(GotoEvent);
//                OnAcceptEvent = new LALRParser.AcceptHandler(AcceptEvent);
//                OnTokenErrorEvent = new LALRParser.TokenErrorHandler(TokenErrorEvent);
//                OnParseErrorEvent = new LALRParser.ParseErrorHandler(ParseErrorEvent);
//                OnVerifyErrorEvent = new LALRParser.VerifyErrorHandler(VerifyErrorEvent);
//            }
//            catch (Exception e)
//            {
//                MainManager.WriteError(e.Message);
//            }

//        }

        /// <summary>
        /// Parses Editor source for specified language.
        /// </summary>
        /// <returns></returns>
        //public bool ParseSource()
        //{
        public bool lightParse(BodyContainer bodyContainer, ref Position bodyPos, out SymbolCollection expected)
        {
            string str = Text;
            if (!(bodyContainer is PouBase) || !(bodyContainer.Body is PouBase))
                // container is either a SFCAction or Transition, so code is a a ParentBody (without header ,... such as function_block x )
                str = "Body@" + str;

            return LightParser.lightParse(this, str, ref bodyPos, out expected);
        }
                                     
        public override bool Compile(BodyContainer bodyContainer, ErrorElementCollection list,
                                     out Dictionary<string, string> generatedCode, ref Position bodyPos)
        {
            if (Parent is PouBase)
            {
                VariableManager.FBInstances.Clear();
            }
            errors = list;
            bool res =  ParseSource(Text, bodyContainer, out generatedCode, ref bodyPos);
            return res;
        }

        //}
        ///<summary>
        /// Parses Editor Given source for specified language.
        /// </summary>
        /// <returns></returns>
        public bool ParseSource(string source, BodyContainer bodyContainer,
                                out Dictionary<string, string> GeneratedCode, ref Position bodyPos)
        {
            GeneratedCode = new Dictionary<string, string>();
            //         OpenGrammar();

            DesktopManager.Instance.CodeEditorUpdate(this);

            bool varAdded = false;
            if (Parser != null)
            {
                AttachToParser();
                //				long t1 = DateTime.Now.Ticks;
                try
                {
                    string str = source;
                    bool ParseSucceeded;
                    Parser.AfterOccursError -= errorsList_AfterInsertedError;
                    Parser.AfterOccursError += errorsList_AfterInsertedError;
                    Parser.ParseSubject = bodyContainer.Body;
                    if (!(bodyContainer is PouBase))
                        // container is either a SFCAction or Transition, so code is a a ParentBody (without header ,... such as function_block x )
                        str = "Body@" + str;
                    ParseResultType expectedParseResultType;
                    if (bodyContainer is Transition)
                    {
                        var t = bodyContainer as Transition;
                        if (t.VariableManager.FindVariable(t.Name) == null)
                        {
                            t.VariableManager.ImplicitLocalVars.AddVariable(t.Name, "BOOL");
                            varAdded = true;
                        }
                    }
                    if (bodyContainer is PouBase)
                        expectedParseResultType = ParseResultType.POU;
                    else
                        expectedParseResultType = ParseResultType.POU_BODY;
                    Parser.VariableManager = VariableManager;
                    ParseElement elem =
                        Parser.Parse(this,str, out ParseSucceeded, expectedParseResultType, out GeneratedCode, CodeMapping,
                                     ref bodyPos);
                    Module module = null;
                    if (elem is Module)
                        module = elem as Module;
                    if (ParseSucceeded)
                        if (bodyContainer is PouBase)
                        {
                            PouBase pouBase = bodyContainer as PouBase;
                            if (module != null && pouBase.PouType != module.POU.pouType)
                            {
                                pouBase.PouType = module.POU.pouType;
                            }
                        }
                    if (ParseSucceeded)
                    {
                        //MainManager.WriteInfo("Parse Suceeded");
                    }

                    if (varAdded)
                    {
                        //Transition t = bodyContainer as Transition;

                        //t.VariableManager.Delete(t.Name);
                    }
                    DeAttachFromParser();
                    Parser.AfterOccursError -= errorsList_AfterInsertedError;

                    return ParseSucceeded;
                }
                catch (ApplicationException e)
                {
                    DeAttachFromParser();
                    MainManager.WriteError(e);
                    //TextualErrorElement ter = new TextualErrorElement("Internal error", 0, 0, "View log for details");
                    //this.ErrorsList.Add(ter);
                    return false;
                }
            }
            return false;
        }


        public void errorsList_AfterInsertedError(EditorErrorElementBase e)
        {
             Errors.Add(e);
        }

        //public void errorsList_AfterRemovedError(object sender, EditorErrorElementBase item)
        //{
        //    if (AfterRemoveError != null)
        //        AfterRemoveError(this, item);
        //
        //}

        #endregion

        public override bool Check(ErrorElementCollection list)
        {
            return true;
        }

        public override ILocation GeneratedCodeLocation2EditorCodeLocation(SourceCodeLocation GeneratedCodeLocation)
        {
            foreach (Mapping mapping in CodeMapping)
                if (mapping.GeneratedCodeLocation != null)
                {
                    if (mapping.GeneratedCodeLocation.IsInside(GeneratedCodeLocation))
                        return mapping.editorLocation;
                }
            return null;
        }

        public override SourceCodeLocation EditorCodeLocation2GeneratedCodeLocation(ILocation EditorCodeLocation)
        {
            //  SourceCodeLocation result = null;
            foreach (Mapping mapping in CodeMapping)
                if (mapping.editorLocation.IsInside(EditorCodeLocation))
                    return (SourceCodeLocation) mapping.GeneratedCodeLocation;
            return null;
        }

        public override IEditor EditorBase
        {
            get
            {
                return Editor;
            }
            set
            {
                if (value is ITextualEditor)
                    Editor = value as ITextualEditor;
            }
        }

        public override IContainerElement Container
        {
            get
            {
                throw new Exception("The method or operation is not implemented.");
            }
            set
            {
                throw new Exception("The method or operation is not implemented.");
            }
        }

        public ErrorElementCollection Errors
        {
            get { return errors; }
            set { errors = value; }
        }

        /*    public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            base.StoreTo(doc, node);
          //  Console.WriteLine("salam");
            //todo: write version appropriatly
            //XmlHandler.AddAttribute(doc, bodyNode, "version", FullVersion.ToString());
        }
        */
        public override List<BreakPointDetail> getBreakPoints()
        {
            if (Editor != null)
                return Editor.getBreakPoints();
            return new List<BreakPointDetail>();

        }

        public override Page GetPage()
        {
            if (Page != null && !Page.IsDisposed)
            {
                return Page;
            }
            Page = new Page();
            if (!(Editor is NativeTextualEditorAdapter nativeEditor) || nativeEditor.IsDisposed)
                Editor = new NativeTextualEditorAdapter(this, VariableManager ?? (PouBase != null ? PouBase.VariableManager : null));
            Page.Editor = Editor;
            Page.Editor.PropertyGrid = MainManager.PropertyGrid;
            EditorBase = Page.Editor;
            Page.Text = Page.Editor.BodyBase.BodyName;
            return Page;
        }

        public override void RenameVariableInstances(string oldVarName, string NewVarName, CompositeUndoRedoAction compAction)
        {
        }

        public override void RemoveVariableInstances(string varName, CompositeUndoRedoAction compAction)
        {
        }

        public override Body Clone()
        {
            throw new NotImplementedException();
        }

        public override bool IdentifierExists(string identifier)
        {
            return false;
        }

        public override void RenameBlockInstanceParameter(string pouName, string oldVarName, string NewVarName, CompositeUndoRedoAction compAction)
        {
        }

        public override void RemoveBlockInstanceParameter(string pouName, string varName, CompositeUndoRedoAction compAction)
        {
        }

         public override void PropagateAddParameter2BlockInstance(string pouName, string varName, CompositeUndoRedoAction compAction)
       {
        }

        public override void RetypeBlockInstanceParameter(string pouName, string pVarName, string pVarType)
        {
        }
    }
}

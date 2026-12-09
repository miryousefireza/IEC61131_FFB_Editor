using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using DXS.PCE.Builder.Compiler;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Debugging;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.ST_IL.Blocks;
using DXS.PCE.FFB.ST_IL.Editor;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Error;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Main.Property;
using DXS.PCE.Printing;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.Editor;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using Syncfusion.Windows.Forms.Edit;
using Syncfusion.Windows.Forms.Edit.Enums;
using Syncfusion.Windows.Forms.Edit.Implementation;
using Syncfusion.Windows.Forms.Edit.Interfaces;
using Syncfusion.Windows.Forms.Edit.Utils;
using Transition=DXS.PCE.DataTypes.Transition;

namespace DXS.PCE.FFB.ST_IL.Editor
{
    public class CodeEditor : EditControl, ITextualEditor, ITextualCompletionContext, IPrintable
    {
        #region Fields

        private readonly Block block;
        private readonly List<BreakPointItem> breakPointList;
        private readonly List<ContextChoiceItem> buffer;
        private readonly List<InActiveItem> inActiveList;
        private readonly String language;
        private Body body;
        private string bodyText;
        private CompilerClass compiler;
        private DataSet configSet;
        private int currentLineNo;
        private string headerText;
        private bool isContextChoiceOpen;
        private Keys lastKey;
        private KeyEventArgs lastKeyBase;
        private DataTable lexems;
        private VariableManager originalVariableManager;
        private bool textChanged;
        private VariableManager variableManager;
        private AutoComplete autoComplete;
        private bool doParse;
        #endregion

        #region Constructors 

        public EditorPrintManager PrintManager
        {
            get;
            set;
        }

        public CodeEditor(Body body, VariableManager varManager)
        {
            Body = body;
            VariableManager = varManager;
            InitializeComponent();
            buffer = new List<ContextChoiceItem>(1100);
            //            undoManager = new UndoRedoStack(this);
            inActiveList = new List<InActiveItem>();
            breakPointList = new List<BreakPointItem>();

            string FarinehConfigPATH = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                        "Resources",
                        "Configuration",
                        "FarinehConfig.xml");

            var reader = new StreamReader(FarinehConfigPATH);



            Stream oStream = reader.BaseStream;
            Configurator.Open(oStream);
            string BindingListPATH = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                        "Resources",
                        "Configuration",
                        "BindingList.xml");
            var bindingReader = new StreamReader(BindingListPATH);
            Stream bindingStream = bindingReader.BaseStream;
            KeyBindingProcessor.LoadBindingsFromXML(bindingStream);
            if (Body is BodyST)
            {
                language = "st";
            }
            else
                language = "il";
            ApplyConfiguration(Configurator.GetLanguage(language));
            Application.Idle += Application_Idle;
            loadLexems();

            IndicatorMarginClick += CodeEditor_IndicatorMarginClick;
            //  textChanged = true;
            TextChanged += editControl1_TextChanged;
            //textChanged = false;
            if (Body is BodyST)
            {
                autoComplete = new AutoComplete(this);
                block = new FBlock(((BodyST) body).getPouName(), (body).VariableManager);
                HeaderText = ((BodyST) body).HeaderText;
                BodyText = ((BodyST) body).BodyText;
                TextChanged -= editControl1_TextChanged;//Disable UndoAction,...
                Text = ((BodyST) body).Text;
                TextChanged += editControl1_TextChanged;//Enable UndoAction,...
                doParse = true;
            }
            TransferFocusOnTab = true;
            markFirstandEndasReadOnly();

            PrintManager = new EditorPrintManager(this);
            PrintManager.PageSetupDialog.Document = PrintDocument;
        }

        #endregion

        #region properties

        public List<ContextChoiceItem> Buffer
        {
            get { return buffer; }
        }
        public string HeaderText
        {
            get
            {
                if (headerText == null && body is BodyST)
                {
                    headerText = "function_block";
                }
                return headerText;
            }
            set { headerText = value; }
        }

        public string BodyText
        {
            get
            {
                if (Body.Parent is Transition || Body.Parent is SFCAction)
                    bodyText = Text;
                else
                {
                    bodyText = "";
                    for (int i = 1; i < Lines.GetLength(0); i++)
                    {
                        try
                        {
                            if (!string.IsNullOrEmpty(Lines[i]))
                            {
                                if (Lines[i].ToUpper().Contains("END_FUNCTION_BLOCK"))
                                {
                                    string lastLine = Lines[i].Remove(Lines[i].ToUpper().LastIndexOf("END_FUNCTION_BLOCK"),
                                                                "END_FUNCTION_BLOCK".Length);
                                    if (lastLine.Length > (lastLine.Split(' ').Length-1) + (lastLine.Split('\t').Length-1))
                                        bodyText += "\n";
                                    bodyText += lastLine;
                                }
                                else if (Lines[i].ToUpper().Contains("FUNCTION_BLOCK"))
                                {
                                    string firstLine = Lines[i];
                                    firstLine = firstLine.Remove(firstLine.ToUpper().LastIndexOf("FUNCTION_BLOCK"),
                                                                "FUNCTION_BLOCK".Length);
                                    firstLine = firstLine.Remove(firstLine.ToUpper().LastIndexOf(Body.BodyName.ToUpper()),
                                                                Body.BodyName.Length);
                                    bodyText += firstLine;
                                }
                                else
                                    bodyText += Lines[i];
                            }

                            if (i != (Lines.GetLength(0) - 2) && i != (Lines.GetLength(0) - 1))
                                bodyText += "\n";
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }
                }
                return bodyText;
            }
            set { bodyText = value; }
        }

        public Body Body
        {
            get { return body; }
            set { body = value; }
        }

        public List<BreakPointItem> BreakpointList
        {
            get { return breakPointList; }
        }

        public int CurrentLineNo
        {
            get { return currentLineNo; }
            set { currentLineNo = value; }
        }

        public BlockDepository BlockDepository
        {
            get
            {
                if (variableManager == null)
                    return null;
                return BlockDepository.Instance;
            }
        }

        public Body BodyBase
        {
            get { return body; }
            set { body = value; }
        }

        public VariableManager VariableManager
        {
            get { return variableManager; }
            set
            {
                variableManager = value;
                originalVariableManager = variableManager;
            }
        }

        public PCEPropertyGrid PropertyGrid { get; set; }

        #endregion

        #region IEditor Members

        public void DeleteSelectedElements()
        {
            SelectedText = "";
        }

        public void RemoveDebuggingUI()
        {
            ;
        }


        public bool Compile(BodyContainer bodyContainer, ErrorElementCollection ErrorsList)
        {
            if (Body is BodyST)
            {
                ResetColoringST();
            }
            else
            {
                ResetColoringIL();
            }

            VariableManager = originalVariableManager.Clone();
            UpdateUnderLines();
            Dictionary<string, string> generatedCode;
            var bodyPos = new Position(0, 0, 0);
            if (Body.Compile(bodyContainer, null, out generatedCode, ref bodyPos))
            {
                string Code = "#ifndef " + Name + "_H \r\n";
                Code += "#define " + Name + "_H \r\n";
                Code += "class " + Name + " : public POUBase \r\n";
                Code += "{\r\n";
                Code += generatedCode["TypeDeclaration"];
                Code += generatedCode["VariableDeclaration"];
                Code += generatedCode["Run"];
                Code += generatedCode["SnapIn"];
                Code += generatedCode["SnapOut"];
                Code += "};\r\n #endif";
                StreamWriter sw = File.CreateText("D:\\" + Name + ".h");
                sw.Write(Code);
                sw.Close();
                return true;
            }
            return false;
        }


        public void SetNormalMode()
        {
        }

        public void SetScrollMode()
        {
        }

        public bool Check(ErrorElementCollection ErrorsList)
        {
            return false;
        }

        public void CopySelectionToClipboard()
        {
            Copy();
        }

        public Icon Icon
        {
            get
            {
                if (body is BodyST)
                    return IconManager.GetIcon("POUsImage.ST.ico");
                else
                    return IconManager.GetIcon("POUsImage.IL.ico");
            }
        }

        public void SetInsertElementMode(int elemType, string elementName, string manidDevId)
        {
        }

        public FbdDeviceBlock MonitoredInstance { get; set; }

        public string ClickPath
        {
            get { return ""; //throw new NotImplementedException();
            } //TODO: u may change it if u want
            set { throw new NotImplementedException(); }
        }

        public FBInstance BlockInstance { get; set; }

        public FBInstance ActualBlockInstance { get; set; }

        public VariableManager BlockInstanceVM
        {
            get
            {
                return ActualBlockInstance != null ? ActualBlockInstance.InstanceVariableManager : variableManager;
            }
        }

        public IVersion SaveEditorData()
        {
            body.PouBase.PouFarinehType.SavePouToDisk();
            return body.FullVersion;
        }

        public void DiscardChanges()
        {
            body.PouBase.PouFarinehType.ReloadPou();
        }

//        public void SetUndoManager()
//        {
//            undoManager = new UndoRedoStack();
//        }

        public IUndoRedoStack UndoManager
        {
            get
            {
                if (body != null)
                    return body.UndoManager;
                return null;
            }
            set
            {
                if (body != null)
                    body.UndoManager = (VersionedUndoManager) value;
            }
        }

        public bool CanDiscardChanges
        {
            get
            {
                return UndoManager.CanDiscardChanges;
            }
        }

        public void CleanUpEditor()
        {
            
        }

        public void PushAction(IUndoRedoAction action)
        {
            UndoManager.PushAction(action);
        }

        public void ResetVersion(IVersion version)
        {
            if (version is FullVersion)
                body.FullVersion = (FullVersion) version;
        }

        public IVersion GetInitialVersion()
        {
            return body.FullVersion;
        }

        #endregion

        #region Updates

        public void UpdateUnderLines()
        {
            var listview = MainManager.ErrorManager.ErrorListView.Items;
            try
            {
                for (int i = 0; i < Lines.Length; i++)
                    if (Lines[i].Length > 0)
                    {
                        RemoveUnderline(new Point(i + 1, 1), new Point(i + 1, Lines[i].Length));
                        //codeEditor.Parser.GetCoordinatePoint(endLine, endColumn));
                        //codeEditor.RemoveUnderline(
                        //codeEditor.Parser.GetCoordinatePoint(1, 1),
                        //codeEditor.Parser.GetCoordinatePoint(endLine, endColumn));
                    }

                foreach (var item in listview)
                {
                    ApplyErrorItemUnderLine(item);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        //public void UpdateUnderLines(ListView listview)
        //{
        //    try
        //    {
        //        for (int i = 0; i <= Lines.Length - 1; i++)
        //            if (Lines[i].Length > 0)
        //            {
        //                RemoveUnderline(new Point(i + 1, 1), new Point(i + 1, Lines[i].Length));
        //                //codeEditor.Parser.GetCoordinatePoint(endLine, endColumn));
        //                //codeEditor.RemoveUnderline(
        //                //codeEditor.Parser.GetCoordinatePoint(1, 1),
        //                //codeEditor.Parser.GetCoordinatePoint(endLine, endColumn));
        //            }

        //        foreach (ListViewItem item in listview.Items)
        //        {
        //            ApplyErrorItemUnderLine(item);
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        MainManager.WriteError(e);
        //    }
        //}

        public void ApplyErrorItemUnderLine(JanusViewItem item)
        {
            var occurrence = item == null ? null : item.Tag as OccurErrorArgs;
            ApplyDiagnostic(occurrence != null ? occurrence.Error : item == null ? null : item.Tag as ErrorElementBase);
        }

        public void ApplyDiagnostic(ErrorElementBase error)
        {
            try
            {
                // The error list stores ErrorElementBase directly; older paths may wrap it
                // in OccurErrorArgs. The editor contract deliberately accepts the model type.
                var te = error as TextualErrorElement;
                if (te != null)
                {
                    int startLine = te.TextualEditorElement.StartLineNumber + 1;
                    int startCol = te.TextualEditorElement.StartColumnNumber + 1;
                    int endLine = te.TextualEditorElement.EndLineNumber + 1;
                    int endCol = te.TextualEditorElement.EndColumnNumber + 1;
                    ISnippetFormat format = RegisterUnderlineFormat(Color.Red, UnderlineStyle.Wave, UnderlineWeight.Bold);
                    if ((te.TextualEditorElement.StartLineNumber == te.TextualEditorElement.EndLineNumber) &&
                        (te.TextualEditorElement.EndColumnNumber > GetLine(endLine).LineLength))
                    {
                        te.TextualEditorElement.StartColumnNumber -= (te.TextualEditorElement.EndColumnNumber -
                                                                      te.TextualEditorElement.StartColumnNumber);
                        te.TextualEditorElement.EndColumnNumber =
                            GetLine(te.TextualEditorElement.EndLineNumber).LineLength + 1;
                    }

                    SetUnderline(
                        Parser.GetNearestParsePointLeft(startLine, startCol),
                        Parser.GetNearestParsePointRight(endLine, endCol),
                        format);
                }
            }
            catch (Exception ee)
            {
                MainManager.WriteError(ee);
            }
        }

        public void UndoBase()
        {
        }

        public void RedoBase()
        {
        }

        private void Application_Idle(object sender, EventArgs e)
        {
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            //   ((BodyTextual) Body).Text = Text;
            //   ((BodyTextual) Body).BodyText = BodyText;
        }


        private void CodeEditor_IndicatorMarginClick(object sender, IndicatorClickEventArgs e)
        {
            ToggleBreakPointStatus(e.LineIndex);
        }

        public void DebuggerAddAllBreakPoints()
        {
            foreach (BreakPointItem bpi in BreakpointList)
                AddBreakPoint(bpi.LineNumber);
        }

        private bool BreakpointExists(int iOneBaseEditorLineNumber)
        {
            return FindBreakPoint(iOneBaseEditorLineNumber) != null;
        }

        public void AddBreakPoint(int iOneBaseEditorLineNumber)
        {
            SetBreakpointVisual(iOneBaseEditorLineNumber);
            ApplyAddBreakpoint(ref iOneBaseEditorLineNumber);
        }

        private void ApplyAddBreakpoint(ref int iOneBaseEditorLineNumber)
        {
            if (iOneBaseEditorLineNumber < 1)
                iOneBaseEditorLineNumber = CurrentLineNo;
            var editorLocation =
                new SourceCodeLocation(new Position(iOneBaseEditorLineNumber - 1, 0),
                                       new Position(iOneBaseEditorLineNumber - 1, 0)); // 
            PouBase pou = body.PouBase;
            if (pou == null)
            {
                DialogManager.ShowError("UpdateBreakPointVisual: Pou\"" + Name + " not found");
                return;
            }
            FbdFunctionBlock fb;
            fb = MonitoredInstance as FbdFunctionBlock;
            
            DebuggerDesignEngine.Instance.SetBreakPoint(fb,
                                                        new TextualProgrammingLocation(body as BodyTextual,
                                                                                       editorLocation.StartLineNo));
            if (!BreakpointExists(iOneBaseEditorLineNumber))
            {
                //if (generatedCodeLocation != null)
                //    DebuggerAddBreakPoint(generatedCodeLocation.Start.LineNo);
                //else //temp
                //    DebuggerAddBreakPoint(editorLocation.Start.LineNo);
            }
        }

        public BreakPointItem FindBreakPoint(int iOneBaseEditorLineNumber)
        {
            foreach (BreakPointItem bpi in BreakpointList)
                if (bpi.LineNumber == iOneBaseEditorLineNumber)
                    return bpi;
            return null;
        }


        public InActiveItem FindInactiveItem(int iOneBaseEditorLineNumber)
        {
            foreach (InActiveItem ia in inActiveList)
                if (ia.LineNumber == iOneBaseEditorLineNumber)
                    return ia;
            return null;
        }

        public void RemoveBreakPoint(int iOneBaseEditorLineNumber)
        {
            RemoveBreakPointVisual(iOneBaseEditorLineNumber);
            ApplyRemoveBreakpoint(ref iOneBaseEditorLineNumber);
            BreakPointItem item = FindBreakPoint(iOneBaseEditorLineNumber);
            breakPointList.Remove(item);
        }

        private void ApplyRemoveBreakpoint(ref int iOneBaseEditorLineNumber)
        {
            if (iOneBaseEditorLineNumber < 1)
                iOneBaseEditorLineNumber = CurrentLineNo;
            var editorLocation =
                new SourceCodeLocation(new Position(iOneBaseEditorLineNumber - 1, 0),
                                       new Position(iOneBaseEditorLineNumber - 1, 0)); // 
            PouBase pou = body.PouBase;
            if (pou == null)
            {
                DialogManager.ShowError("UpdateBreakPointVisual: Pou\"" + Name + " not found");
                return;
            }
            var fb = (FbdFunctionBlock) MonitoredInstance;
            
            DebuggerDesignEngine.Instance.ClearBreakPoint(fb,
                                                          new TextualProgrammingLocation(body as BodyTextual,
                                                                                         editorLocation.StartLineNo));
            if (BreakpointExists(iOneBaseEditorLineNumber)) //Remove existing BreakPoint
            {
                //if (generatedCodeLocation != null)
                //    DebuggerResetBreakPoint(generatedCodeLocation.Start.LineNo);
                //else //temp
                //    DebuggerResetBreakPoint(editorLocation.Start.LineNo);
            }
        }

        public void ToggleBreakPointStatus(int iOneBaseEditorLineNumber)
        {
            if (iOneBaseEditorLineNumber < 1)
                iOneBaseEditorLineNumber = CurrentLineNo;

            PouBase pou = body.PouBase;
            if (pou == null)
            {
                DialogManager.ShowError("UpdateBreakPointVisual: Pou\"" + Name + " not found");
                return;
            }
            if (!BreakpointExists(iOneBaseEditorLineNumber)) //Remove existing BreakPoint
            {
                AddBreakPoint(iOneBaseEditorLineNumber);
            }
            else //Add New BreakPoint
            {
                RemoveBreakPoint(iOneBaseEditorLineNumber);
            }
        }

        private void RemoveBreakPointVisual(int iOneBaseEditorLineNumber)
        {
            if (!BreakpointExists(iOneBaseEditorLineNumber))
                return;

            if (iOneBaseEditorLineNumber >= 1)
                RemoveCustomBookmark(iOneBaseEditorLineNumber, BreakPointBookmarkPainter);

            if (iOneBaseEditorLineNumber >= 1)
                RemoveLineBackColor(iOneBaseEditorLineNumber);
        }

        public void UpdateLineBackColor(int iOneBaseEditorLineNumber)
        {
            if (iOneBaseEditorLineNumber < 1)
                return;
            if ((FindBreakPoint(iOneBaseEditorLineNumber) != null) &&
                (FindInactiveItem(iOneBaseEditorLineNumber) == null)) //BreakPoint
            {
                SetLineBackColor(iOneBaseEditorLineNumber, false, RegisterFormat(Color.IndianRed, Color.IndianRed));
            }
            else if ((FindBreakPoint(iOneBaseEditorLineNumber) == null) &&
                     (FindInactiveItem(iOneBaseEditorLineNumber) != null)) //InActive
            {
                SetLineBackColor(iOneBaseEditorLineNumber, false, RegisterFormat(Color.Gainsboro, Color.Gainsboro));
            }
            else if ((FindBreakPoint(iOneBaseEditorLineNumber) != null) &&
                     (FindInactiveItem(iOneBaseEditorLineNumber) != null)) //InActive
            {
                SetLineBackColor(iOneBaseEditorLineNumber, false,
                                 RegisterFormat(Color.LightGreen, Color.LightGreen));
            }
        }

        private void SetBreakpointVisual(int iOneBaseEditorLineNumber)
        {
            if (BreakpointExists(iOneBaseEditorLineNumber))
                return;
            var item = new BreakPointItem(iOneBaseEditorLineNumber);
            if (iOneBaseEditorLineNumber >= 1)
                SetCustomBookmark(iOneBaseEditorLineNumber, BreakPointBookmarkPainter);
            //this.SetCustomBookmark(iLineNumber, new PaintEventHandler(BreakPointBookmarkPainter));
            breakPointList.Add(item);
            UpdateLineBackColor(iOneBaseEditorLineNumber);
        }

        private void SetInactiveVisual(int iOneBaseEditorLineNumber)
        {
            if (iOneBaseEditorLineNumber < 1)
                return;
            if (FindInactiveItem(iOneBaseEditorLineNumber) != null)
                return;
            inActiveList.Add(new InActiveItem(iOneBaseEditorLineNumber));
            UpdateLineBackColor(iOneBaseEditorLineNumber);
        }

        private void RemoveInactiveVisual(int iOneBaseEditorLineNumber)
        {
            if (iOneBaseEditorLineNumber < 1)
                return;
            InActiveItem ia = FindInactiveItem(iOneBaseEditorLineNumber);
            if (ia == null)
                return;
            inActiveList.Remove(ia);
            UpdateLineBackColor(iOneBaseEditorLineNumber);
        }

        public void ClearCurrentVisual()
        {
//            SetCurrent(-1);
        }

        public void InitializeForDebugging()
        {
            ClearCurrentVisual();
            BreakpointList.Clear();
            DebuggerAddAllBreakPoints();
        }

        public void ApplyCurrentToUI(int iNewCurrentLineNumber)
        {
            if (iNewCurrentLineNumber == currentLineNo)
                return;
            if (CurrentLineNo >= 1)
                RemoveCustomBookmark(CurrentLineNo, CurrentBookmarkPainter);
            CurrentLineNo = iNewCurrentLineNumber;
            if (iNewCurrentLineNumber >= 1)
                SetCustomBookmark(iNewCurrentLineNumber, CurrentBookmarkPainter);
            if (iNewCurrentLineNumber > 0)
                GoTo(iNewCurrentLineNumber);
        }

        public void ApplyInactiveToUI(int iOneBaseLineNumber, bool InActiveStatus)
        {
            if (InActiveStatus)
                SetInactiveVisual(iOneBaseLineNumber);
            else
                RemoveInactiveVisual(iOneBaseLineNumber);
        }

        public void RemoveCurrentFromUI()
        {
            if (CurrentLineNo >= 1)
                RemoveCustomBookmark(CurrentLineNo, CurrentBookmarkPainter);
        }

        private IBackgroundFormat RegisterFormat(Color background, Color foreground)
        {
            HatchStyle style = HatchStyle.SolidDiamond;

            IBackgroundFormat format =
                RegisterBackColorFormat(background, foreground,
                                        style, true);
            return format;
        }

        private static void CurrentBookmarkPainter(object sender, PaintEventArgs args)
        {
            var points = new Point[7];
            //           2\
            //           | \
            //  0--------1  \
            //               3
            //  |           /
            //  6--------5 /
            //           |/
            //           4        
            var rect =
                new Rectangle(args.ClipRectangle.Left + 3, args.ClipRectangle.Top + 2, args.ClipRectangle.Width - 6,
                              args.ClipRectangle.Height - 4);
            points[0] = new Point(rect.Left, rect.Top + rect.Height/4);
            points[1] = new Point((int) (rect.Left + rect.Width*0.6), (int) (rect.Top + rect.Height/4.0));
            points[2] = new Point((int) (rect.Left + rect.Width*0.6), rect.Top);
            points[3] = new Point(rect.Right, rect.Top + rect.Height/2);
            points[4] = new Point((int) (rect.Left + rect.Width*0.6), rect.Bottom);
            points[5] = new Point((int) (rect.Left + rect.Width*0.6), rect.Top + rect.Height*3/4);
            points[6] = new Point(rect.Left, rect.Top + rect.Height*3/4);

            var brush = new LinearGradientBrush(points[0], points[3], Color.MintCream, Color.Yellow);
            var path = new GraphicsPath();
            path.AddLines(points);
            args.Graphics.DrawPath(new Pen(Color.DarkBlue, 1), path);
            args.Graphics.FillPath(brush, path);
        }

        #endregion

        #region Events

        protected override void OnKeyDown(KeyEventArgs e)
        {
            lastKeyBase = e;
            lastKey = e.KeyData;
            if (e.KeyData == Keys.F9)
            {
                ToggleBreakPointStatus(CurrentLine);
            }
        }

        private void control_OnKeyUp(object sender, KeyEventArgs e)
        {
            autoCompleteKeyPressed();
            if (ModifierKeys == Keys.Control)
            {
                if (e.KeyValue == (int) Keys.Z)
                    Undo();

                else if (e.KeyValue == (int) Keys.Y)
                    Redo();
            }
        }

        private void control_OnKeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void editControl1_CanUndoRedoChanged(object sender, EventArgs e)
        {
        }

        private void editControl1_ContextChoiceClose(IContextChoiceController controller, DialogResult dialogresult)
        {
            isContextChoiceOpen = false;
        }

        private void editControl1_ContextPromptBeforeOpen(object sender, CancelEventArgs e)
        {
            if (GetCurrentWord() == ")")
                e.Cancel = true;
        }

        private void editControl1_ReadOnlyChanged(object sender, EventArgs e)
        {
        }

        private void editControl1_OnClosing(object sender, StreamCloseEventArgs e)
        {
        }

        private void editControl1_ContextChoiceUpdate(IContextChoiceController controller)
        {
            if (controller.SelectedItem == null)
            {
                CloseContextChoice();
            }
        }

        private void editControl1_ChoiceBeforeOpen(object sender, CancelEventArgs e)
        {
            try
            {
                if(doParse)
                    autoComplete.Parse(Body.PouBase);
                doParse = true;
                buffer.Sort(new ContextChoiceItemComparer());
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception.Message);
            }

            e.Cancel = (buffer == null) || (buffer.Count == 0);
        }

        private void editControl1_ContextChoiceOpen(IContextChoiceController controller)
        {
            controller.Items.Capacity = buffer.Capacity;
            controller.UseAutocomplete = true;
            if (buffer.Count > 0)
                isContextChoiceOpen = true;

            buffer.Sort(new ContextChoiceItemComparer());

            foreach (ContextChoiceItem item in buffer)
            {
                // Resolve the semantic icon key at the Syncfusion UI boundary. The
                // completion model itself no longer depends on Syncfusion image types.
                var image = String.IsNullOrEmpty(item.ImageKey)
                    ? null
                    : ContextChoiceController.Images[item.ImageKey];
                controller.Items.Add(item.Itemtext, item.Itemdesc, item.ForeColor, item.BackColor, image);
            }
            
        }

        private void editControl1_ContextChoiceTextInsert(IContextChoiceController sender,
                                                          ContextChoiceTextInsertEventArgs e)
        {
            try
            {
                string currentWord = GetCurrentWord();
                string startBlock = e.InsertText;
                string endBlock = getEndBlock(startBlock);

                if (!String.IsNullOrEmpty(endBlock))
                {
                    string startBlockContinouse = getStartBlockContinouse(startBlock, currentWord);

                    int lastCurrentLine = CurrentLine;

                    int lastCurrentColumn = CurrentColumn;
                    int lastCurrentRealColumn = getCurrentColumnRealNumber();
                    int startOfCurrentColumn = lastCurrentRealColumn - currentWord.Length;

                    InsertText(lastCurrentLine, lastCurrentColumn, "\n\n");
                    InsertText(lastCurrentLine + 1, startOfCurrentColumn, endBlock);

                    InsertText(lastCurrentLine, lastCurrentColumn, startBlockContinouse + "\n");
                    InsertText(lastCurrentLine + 1, startOfCurrentColumn, "\t");


                    e.Cancel = true;
                }
            }
            catch (Exception)
            {
                /*   Empty   */
            }
        }

        private string getStartBlockContinouse(string startBlock, string currentWord)
        {

            int i = 1;

            while (currentWord.Length >= i && startBlock.Length >= i)
            {
                string subString = currentWord.Substring(currentWord.Length - i, i);
                if (startBlock.ToUpper().IndexOf(subString.ToUpper()) == 0)
                    return startBlock.Substring(i, startBlock.Length - i);

                i++;
            }

            return startBlock;
        }


        private int getCurrentColumnRealNumber()
        {
            string currLine = CurrentLineText;
            currLine = currLine.Substring(0, CurrentColumn-1);

            return currLine.Length + ((currLine.Split('\t').Length -1)* (TabSize -1)+1);
            
        }



        private void editControl1_ContextChoiceItemSelected(IContextChoiceController sender,
                                                            ContextChoiceItemSelectedEventArgs e)
        {
/*            string currentWord = base.GetCurrentWord();   */

//            if (ContextChoiceController.SelectedItem == null || !ContextChoiceController.SelectedItem.Text.ToUpper().StartsWith(currentWord.ToUpper()))
//            {
//                foreach (IContextChoiceItem item in ContextChoiceController.Items)
//                {
//                    if (item.Text.ToUpper().StartsWith(currentWord.ToUpper()))
//                    {
//                        ContextChoiceController.SelectedItem = item;
//                        break;
//                    }
//                }
//            }
        }

        private void editControl1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (textChanged)
                    return;

                if (lexems == null)
                {
                    loadLexems();
                }

                var tea = new TextualEditorAction((BodyTextual) Body, UndoManager, this);
                if (!UndoManager.ContainsActionOfType(ActionType.logicalAction))
                    UndoManager.PushAction(tea);
                ((BodyTextual) Body).Text = Text;
                ((BodyTextual) Body).BodyText = BodyText;
            }
            catch (Exception)
            {
                /*   Empty   */
            }
        }

        #endregion

        // Interface adapters keep consumers independent of this Syncfusion-based control.
        public void RefreshEditorText() { refreshEditorText(); }
        public void CutSelection() { Cut(); }
        public void RefreshDiagnostics() { UpdateUnderLines(); }

        public void refreshEditorText()
        {
            if (body is BodyST && !(Body.Parent is SFCAction || Body.Parent is Transition))
            {
                Text = HeaderText.ToUpper() + " " + Body.BodyName + "\n" + BodyText + "\n" +
                       getEndBlock(HeaderText).ToUpper();
                markFirstandEndasReadOnly();
            }
        }

        private void InitializeComponent()
        {
            TabSize = 4;
            ((ISupportInitialize) (this)).BeginInit();
            SuspendLayout();
            BackColor = SystemColors.Window;
            Font = new Font("Courier New", 10F);
            ForeColor = SystemColors.WindowText;
            Location = new Point(0, 28);
            Name = "CodeEditor";
            Size = new Size(765, 353);
            StatusBarSettings.StatusPanel.MinWidth = 70;
            StatusBarSettings.TextPanel.AutoSize = StatusBarPanelAutoSize.Spring;
            StatusBarSettings.Visible = true;
            ContextPromptBeforeOpen += editControl1_ContextPromptBeforeOpen;
            ContextChoiceOpen += editControl1_ContextChoiceOpen;
            ContextChoiceBeforeOpen += editControl1_ChoiceBeforeOpen;
            ContextChoiceUpdate += editControl1_ContextChoiceUpdate;
            ReadOnlyChanged += editControl1_ReadOnlyChanged;
            CanUndoRedoChanged += editControl1_CanUndoRedoChanged;
            Closing += editControl1_OnClosing;
            ContextChoiceClose += editControl1_ContextChoiceClose;
            ContextChoiceItemSelected += editControl1_ContextChoiceItemSelected;
            ContextChoiceSelectedTextInsert += editControl1_ContextChoiceTextInsert;
            KeyPress += control_OnKeyPress;
            KeyUp += control_OnKeyUp;
            ((ISupportInitialize) (this)).EndInit();
            ResumeLayout(false);
            ShowOutliningCollapsers = true;
            ShowIndentationGuidelines = true;
            ShowVerticalSplitters = false;
            ShowHorizontalSplitters = false;
            currentLineNo = -1;
            AutoCompleteSingleLexem = false;
            AutoIndentMode = AutoIndentMode.Smart;
            AutoIndentGuideline = true;
            isContextChoiceOpen = false;
            SelectionMarginBackgroundColor = Color.LightBlue;
            AllowInsertBeforeReadonlyNewLine = true;
            SaveOnClose = false; //ST would be save in different way as xml!

            FilterAutoCompleteItems = true;
            this.ContextChoiceBeforeOpen += new System.ComponentModel.CancelEventHandler(this.CodeEditor_ContextChoiceBeforeOpen);

            addIconToContextChoiceController("keyword", "keyword.ico");
            addIconToContextChoiceController("inputVar","input.ico");
            addIconToContextChoiceController("inoutVar", "inout.ico");
            addIconToContextChoiceController("outputVar","output.ico");
            addIconToContextChoiceController("localVar", "local.ico");
            addIconToContextChoiceController("external", "external.ico");
            addIconToContextChoiceController("FB", "ffb.ico");

            //   this.AutoFormattingManager.Parser.InsertText;

            //    MessageBox.Show("hi");
        }

        private void addIconToContextChoiceController(string keyName, string iconName)
        {
            const string iconsPath = @"VariablesImage\\";
            Icon icon = IconManager.GetIcon(iconsPath + iconName);
            if(icon != null)
                ContextChoiceController.Images.AddImage(keyName, icon.ToBitmap());
        }

    

        private void loadLexems()
        {
            try
            {
                configSet = new DataSet();
                string FarinehConfiglangPATH = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                        "Resources",
                        "Configuration",
                        "FarinehConfig" + language.ToUpper() + ".xml");
                configSet.ReadXml(FarinehConfiglangPATH);
                configSet.BeginInit();
                lexems = configSet.Tables["lexem"];
            }
            catch (Exception)
            {
                /*   Empty   */
            }
        }

        private void markFirstandEndasReadOnly()
        {
            try
            {
                if (!(Body.Parent is SFCAction || Body.Parent is Transition) && Lines.Length >= 2)
                {
                    String FirstLine = Lines[0];
                    CoordinatePoint startPoint = ConvertVirtualPointToCoordinatePoint(1, 1);
                    CoordinatePoint endPoint = ConvertVirtualPointToCoordinatePoint(FirstLine.Length + 1, 1);

                    MarkAsReadOnly(startPoint, endPoint, BackColor, ForeColor);


                    String EndLine = Lines[Lines.Length - 1];

                    startPoint = ConvertVirtualPointToCoordinatePoint(1, Lines.Length);
                    endPoint = ConvertVirtualPointToCoordinatePoint(EndLine.Length + 1, Lines.Length);
                    MarkAsReadOnly(startPoint, endPoint, BackColor, ForeColor);
                }
            }
            catch (Exception)
            {
                /*   Empty   */
            }
        }

        private void autoCompleteKeyPressed()
        {
            try
            {
                if (lastKeyBase == null) return;
                if ((lastKeyBase.KeyCode >= Keys.A && lastKeyBase.KeyCode <= Keys.Z) &&
                    lastKeyBase.Modifiers != Keys.ControlKey)
                {
                    string currentLexem = null;
                    currentLexem = getLastLexem(CurrentColumn - 2).Word;
                    if ((string.IsNullOrEmpty(currentLexem) || currentLexem.StartsWith(" ") ||
                         currentLexem.StartsWith("\t")) && !isContextChoiceOpen)
                    {
                        var timeCounter = new TimeCounter();
                        timeCounter.Start();

//                    ShowContextChoice();

                        timeCounter.Finish();
                        Console.WriteLine("Interval is:" + timeCounter.Result);
                    }
                }
                if (lastKey == Keys.Back)
                    //Back Space would change current word to "" and because of that openning new autocomplete is useless
                {
                    string currentLexem;
                    if (CurrentColumn >= 1)
                    {
                        currentLexem = getLastLexem(CurrentColumn - 1).Word;

                        if ((string.IsNullOrEmpty(currentLexem) || currentLexem.StartsWith(" ") ||
                             currentLexem.StartsWith("\t")) && isContextChoiceOpen)
                            CloseContextChoice();
                    }
                }
/*            else if(lastKeyBase.KeyValue == 190)
            {
                string currentWord = GetCurrentWord();
                currentWord = currentWord.Substring(0, currentWord.Length - 1);
                PouBase fb = BlockDepository.FunctionBlockDepository[currentWord];
                if(fb != null)
                {
                    buffer.Clear();
                    autoComplete.addVarsFromVariableManager(fb.VariableManager);
                    doParse = false;
                    ShowContextChoice();
                }
            }
 */
            }
            catch (Exception)
            {
                /*   Empty    */
            }
        }

        
        public string GetCurrentWord()
        {
            string currWord = CurrentLineText.Substring(0, CurrentColumn - 1);
            char[] separators = new char[2];
            separators[0] = ' ';
            separators[1] = '\t';
            string[] strTokenized = new string[20];
            strTokenized = currWord.Split(separators, StringSplitOptions.None);
            currWord = strTokenized[strTokenized.Length - 1];
            return currWord;
        }


        public void updateBody()
        {
            ((FBlock) block).updateVars();
            Text = block.getBody();
        }

        private int countedSpace()
        {
            int numberOfTabs = CurrentLineText.Length - CurrentLineText.TrimStart('\t').Length;
            int numberOfSpaces = CurrentLineText.TrimStart('\t').Length -
                                 CurrentLineText.TrimStart('\t').TrimStart(' ').Length;
            return numberOfTabs + numberOfSpaces/2;
        }

        private String getEndBlock(String lexem)
        {
            if (lexem != null && !lexem.Equals(""))
            {
                DataRow[] rows = lexems.Select("BeginBlock = '" + lexem + "'");
                int numOfRows = rows.Length;
                DataRow row;
                if (numOfRows > 0)
                {
                    row = rows[0];
                    if (row != null && row["EndBlock"] != null)
                        return row["EndBlock"].ToString();
                }
            }
            return null;
        }

        public Lexem getLastLexem(int culNumber)
        {
            try
            {
                string curLine = GetLineText(CurrentLine);
                if (!string.IsNullOrEmpty(curLine) && culNumber > 0)
                    return new Lexem(curLine.Substring(culNumber - 1, 1));
                return new Lexem("");
            }
            catch (NullReferenceException ee)
            {
                return new Lexem("");
            }
            catch (ArgumentOutOfRangeException e)
            {
                return new Lexem("");
            }
        }

        private void codeCompeletion(String code)
        {
            textChanged = true;
            InsertText(CurrentLine, CurrentColumn, code);
            MoveUp();
            MoveUp();
            MoveToLineStart();
            textChanged = false;
        }

        private int getCurrentPosition()
        {
            String[] lines = Text.Split('\n');
            int currentPosition = 0;
            for (int i = 0; i < CurrentLine - 1; i ++)
            {
                currentPosition += lines[i].Length + 1;
            }

            currentPosition += CurrentColumn;
            return currentPosition;
        }

        public void ResetColoringST()
        {
            SuspendLayout();
            int scrollOffsetBottom = ScrollOffsetBottom;
            int scrollOffsetTop = ScrollOffsetTop;
            int scrollOffsetLeft = ScrollOffsetLeft;
            int scrollOffsetRight = ScrollOffsetRight;

            int line = CurrentLine;
            int col = CurrentColumn;
            AutoScroll = false;
            ApplyConfiguration(Configurator.GetLanguage("st"));
            try
            {
                CurrentLine = line;
                MoveToLineStart();
                for (int i = 1; i < col; i++)
                    MoveRight();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

            AutoScroll = true;

            ScrollOffsetBottom = scrollOffsetBottom;
            ScrollOffsetTop = scrollOffsetTop;
            ScrollOffsetLeft = scrollOffsetLeft;
            ScrollOffsetRight = scrollOffsetRight;

            ResumeLayout(false);
        }

        public void ResetColoringIL()
        {
            SuspendLayout();
            int scrollOffsetBottom = ScrollOffsetBottom;
            int scrollOffsetTop = ScrollOffsetTop;
            int scrollOffsetLeft = ScrollOffsetLeft;
            int scrollOffsetRight = ScrollOffsetRight;

            int line = CurrentLine;
            int col = CurrentColumn;
            AutoScroll = false;
            ApplyConfiguration(Configurator.GetLanguage("il")); //ResetColoring(Configurator.GetLanguage("il"));
            try
            {
                CurrentLine = line;
                MoveToLineStart();
                for (int i = 1; i < col; i++)
                    MoveRight();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

            AutoScroll = true;

            ScrollOffsetBottom = scrollOffsetBottom;
            ScrollOffsetTop = scrollOffsetTop;
            ScrollOffsetLeft = scrollOffsetLeft;
            ScrollOffsetRight = scrollOffsetRight;

            ResumeLayout(false);
        }

        private Stack ScannerFields(int line, int column)
        {
            var words = new Stack(); // stack of fields 
            ILexemLine currentline = GetLine(line);

            // is using for saving last word that is scanned.
            string oldWordScann = "";
            try
            {
                while (column >= 0)
                {
                    string currentWord = currentline.FindLexemByColumn(column).Text;


                    //scanner is scanning '.'
                    if (currentWord == ".")
                    {
                        column--;
                        oldWordScann = ".";
                        continue; // loop is continued
                    }

                        //scanner is scanning '[ ... ]'
                    else if (currentWord == "]")
                    {
                        column = MoveToLeftBracketPreviousColumn(column, 1);
                        oldWordScann = "[";
                        continue; // loop is continued
                    }

                        //scanner is not scanning any new word.
                    else if (oldWordScann == currentWord)
                    {
                        column--;
                        continue; // loop is continued
                    }

                        //scanner is scanning new word.
                    else if (oldWordScann == "." || oldWordScann == "[")
                    {
                        words.Push(currentWord);
                        oldWordScann = currentline.FindLexemByColumn(column).Text;
                        column--;
                        continue; // loop is continued
                    }

                    // loop is terminated
                    break;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

            return words;
        }

        private int MoveToLeftBracketPreviousColumn(int columnRightBrucket, int leftBracketParsed)
        {
            while (columnRightBrucket > 0 && leftBracketParsed != 0)
            {
                columnRightBrucket--;

                string preWord = GetLine(CurrentLine).
                    FindLexemByColumn(columnRightBrucket).Text;

                if (preWord == "]")
                    leftBracketParsed++;

                else if (preWord == "[")
                    leftBracketParsed--;
            }
            return columnRightBrucket - 1;
        }

        private static void BreakPointBookmarkPainter(object sender, PaintEventArgs args)
        {
            int diameter = Math.Min(args.ClipRectangle.Width, args.ClipRectangle.Height);
            args.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            args.Graphics.ClipBounds.Inflate(-5, -5);

            var graphicsPath = new GraphicsPath();
            graphicsPath.AddEllipse(args.ClipRectangle.Left, args.ClipRectangle.Top, diameter, diameter);
            var brush = new PathGradientBrush(graphicsPath);

            brush.CenterColor = Color.White;
            brush.SurroundColors = new[] {Color.Maroon};
            brush.CenterPoint = new PointF(brush.CenterPoint.X - 2, brush.CenterPoint.Y - 2);
            //System.Drawing.Drawing2D.LinearGradientBrush brush = new LinearGradientBrush(args.ClipRectangle, Color.White, Color.Maroon, 0.0);
            args.Graphics.FillEllipse(brush, args.ClipRectangle.Left, args.ClipRectangle.Top, diameter, diameter);
            args.Graphics.DrawEllipse(Pens.Maroon, args.ClipRectangle.Left, args.ClipRectangle.Top, diameter, diameter);
        }

        public void NavigateToPosition(int lineNumber, int columnNumber)
        {
            CurrentLine = lineNumber;
            MoveToLineStart();
            for (int i = 1; i < columnNumber; i++)
                MoveRight();
            Select();
            Focus();
        }

        public List<BreakPointDetail> getBreakPoints()
        {
            var res = new List<BreakPointDetail>();
            foreach (BreakPointItem bpi in breakPointList)
            {
                var bpdetail = new BreakPointDetail();
                bpdetail.FbInstance = MonitoredInstance as FbdFunctionBlock;
               
                bpdetail.ProgrammingLocation = new TextualProgrammingLocation(body as BodyTextual, bpi.LineNumber);
                res.Add(bpdetail);
            }
            return res;
        }
       

        public void refreshView()
        {
            
        }

        public void StopMonitoring()
        {
            
        }

        public ulong ReadSeqNo { get; set; }

        private void CodeEditor_ContextChoiceBeforeOpen(object sender, CancelEventArgs e)
        {
            try
            {
                string currentWord = GetCurrentWord();
                if (currentWord.Length > 0 && (currentWord.Substring(currentWord.Length - 1, 1).CompareTo(".") == 0))
                {
                    currentWord = currentWord.Substring(0, currentWord.Length - 1);
                    PouBase fb = BlockDepository.FunctionBlockDepository[currentWord];
                    if (fb != null)
                    {
                        buffer.Clear();
                        autoComplete.addVarsFromVariableManager(fb.VariableManager);
                        doParse = false;
                        e.Cancel = false;
                        //                ShowContextChoice();
                    }
                    else
                        e.Cancel = true;
                }
                else if (currentWord.Length == 0 || currentWord.Length > 0)
                {
                    if (lexems == null)
                        loadLexems();
                    DataRow[] rows = lexems.Select("Type = 'KeyWord'");

                    //Adding keywords to Context Choice Menue
                    autoComplete.addKeywordsToBuffer(rows);

                    //Adding Function Blocks to Context Choice Menue    
                    autoComplete.addFunciontBlocksToBuffer();

                    //Add current ST's variables to Context Choice Menue
                    autoComplete.addVarsFromVariableManager(VariableManager);

                    e.Cancel = false;
                }
            }
            catch (Exception)
            {
                /*  Empty   */
            }
        }

        public void PrintPreview()
        {
            base.PrintPreview();
        }

        public void BeforePrint(bool isRefresh)
        {
            throw new NotImplementedException();
        }

        public void DrawPartialOn(Graphics Graphics, Rectangle rectangle, bool drawBgrRect, Point DrawingPositionTopLeft, float DrawScale)
        {
            throw new NotImplementedException();
        }

        public Size getWholePrintSize(float scale)
        {
            throw new NotImplementedException();
        }

    }
}

internal class ContextChoiceItemComparer : IComparer<ContextChoiceItem>
{
    /// <summary>
    /// compare 2 parametetes x , y to text feild
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns> (x.Text).ComparetTo(y.Text) </returns>

    #region IComparer<ContextChoiceItem> Members

    public int Compare(ContextChoiceItem x, ContextChoiceItem y)
    {
        return x.Itemtext.CompareTo(y.Itemtext);
    }

    #endregion
}


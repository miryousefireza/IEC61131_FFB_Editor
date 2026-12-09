using System;
using DevComponents.DotNetBar;
using DXS.PCE.DataTypes.Depository;
using System.Collections.Generic;
using Bar=DevComponents.DotNetBar.Bar;

namespace DXS.PCE.Debugging
{
    public delegate void UpdateDebuggingBar(DebuggerState state);

    public class DebuggingBar : Bar 
    {
        private ButtonItem biStepIn;
        private ButtonItem biStepOver;
        private ButtonItem biStepOut;
        private ButtonItem biStop;
        private ButtonItem biRun;
        private ButtonItem biPause;
        private CustomizeItem customizeItem6;
        
        public DebuggingBar()
        {
//            DebugCallBackEventHandler += CallBackEventHandler;
            DebuggerDesignEngine.Instance.UpdateUI += Instance_UpdateUI;
            InitializeComponent();
            Instance_UpdateUI(DebuggerState.Detached);
        }

        void Instance_UpdateUI(DebuggerState state)
        {
            switch(state)
            {
                case DebuggerState.Detached:
                    biStepOut.Enabled = false;
                    biStepIn.Enabled = false;
                    biStepOver.Enabled = false;
                    biPause.Enabled = false;
                    biRun.Enabled = true;
                    biStop.Enabled = false;
                    break;
                case DebuggerState.AttachedRunning:
                    biStepOut.Enabled = false;
                    biStepIn.Enabled = false;
                    biStepOver.Enabled = false;
                    biPause.Enabled = false;
                    biRun.Enabled = false;
                    biStop.Enabled = true;
                    break;
                case DebuggerState.AttachedDebugging:
                    biStepOut.Enabled = true;
                    biStepIn.Enabled = true;
                    biStepOver.Enabled = true;
                    biPause.Enabled = false;
                    biRun.Enabled = true;
                    biStop.Enabled = true;
                    break;
                default:
                    throw new ArgumentOutOfRangeException("state");
            }
        }

        private void InitializeComponent()
        {
            BeginInit();
            this.biStepIn = new ButtonItem();
            this.biStepOver = new ButtonItem();
            this.biStepOut = new ButtonItem();
            this.biStop = new ButtonItem();
            this.biRun = new ButtonItem();
            this.biPause = new ButtonItem();
            this.customizeItem6 = new CustomizeItem();
            Items.AddRange(new BaseItem[]
                                         {
                                             this.biStepIn,
                                             this.biStepOver,
                                             this.biStepOut,
                                             this.biStop,
                                             this.biRun,
                                             this.biPause,
                                             this.customizeItem6
                                         });
            // 
            // biStepIn
            // 
            this.biStepIn.ImageIndex = 76;
            this.biStepIn.ImagePaddingHorizontal = 8;
            this.biStepIn.Name = "biStepIn";
            this.biStepIn.Text = "buttonItem81";
            this.biStepIn.Click += this.biStepInClick;
            this.biStepIn.Shortcuts.Add(eShortcut.F7); 
            this.biStepIn.Tooltip = "Step Into"; 
            // 
            // biStepOver
            // 
            this.biStepOver.ImageIndex = 78;
            this.biStepOver.ImagePaddingHorizontal = 8;
            this.biStepOver.Name = "biStepOver";
            this.biStepOver.Text = "buttonItem82";
            this.biStepOver.Click += this.biStepOverClick;
            this.biStepOver.Shortcuts.Add(eShortcut.F8);
            this.biStepOver.Tooltip = "Step Over";
            // 
            // biStepOut
            // 
            this.biStepOut.ImageIndex = 77;
            this.biStepOut.ImagePaddingHorizontal = 8;
            this.biStepOut.Name = "biStepOut";
            this.biStepOut.Text = "buttonItem83";
            this.biStepOut.Click += biStepOutClick;
            this.biStepOut.Shortcuts.Add(eShortcut.ShiftF7 );
            this.biStepOut.Tooltip = "Step Out";
            // 
            // biStop
            // 
            this.biStop.ImageIndex = 79;
            this.biStop.ImagePaddingHorizontal = 8;
            this.biStop.Name = "biStop";
            this.biStop.Text = "buttonItem84";
            this.biStop.Click += this.biStopClick;
            this.biStop.Tooltip = "Stop";
            // 
            // biRun
            // 
            this.biRun.ImageIndex = 81;
            this.biRun.ImagePaddingHorizontal = 8;
            this.biRun.Name = "biRun";
            this.biRun.Text = "buttonItem85";
            this.biRun.Click += this.biResumeClick;
            this.biRun.Shortcuts.Add(eShortcut.F5);
            this.biRun.Tooltip = "Run";
            // 
            // biPause
            // 
            this.biPause.ImageIndex = 80;
            this.biPause.ImagePaddingHorizontal = 8;
            this.biPause.Name = "biPause";
            this.biPause.Text = "buttonItem86";
            this.biPause.Click += this.biPauseClick;
            this.biPause.Tooltip = "Pause";
            // 
            // customizeItem6
            // 
            this.customizeItem6.Name = "customizeItem6";
            this.customizeItem6.Text = "&Add or Remove Buttons";
            this.customizeItem6.Tooltip = "Bar Options";
            EndInit();
        }

        private static void biStepOutClick(object sender, EventArgs e)
        {
            DebuggerDesignEngine.Instance.StepOut();
            // CSharp Debugging
            //            if (((Page) ActiveMdiChild).Editor is CodeEditor)
            //            {
            //                CodeEditor ed = ((Page) ActiveMdiChild).Editor as CodeEditor;
            //                ed.SetCurrent(-1);
            //            }
            //            else if (((Page) ActiveMdiChild).Editor is GoFbdEditorBase)
            //            {
            //                GoFbdEditorBase fbdEditor = ((Page) ActiveMdiChild).Editor as GoFbdEditorBase;
            //                fbdEditor.SetCurrentNode(new GraphicalElementLocation(-1));
            //            }
            //            AsyncStepOut();
        }

        private void biStepInClick(object sender, EventArgs e)
        {
            DebuggerDesignEngine.Instance.StepIn();
            //            AsyncStepOver();
        }

        private void biResumeClick(object sender, EventArgs e)
        {
            if (DebuggerDesignEngine.Instance.IsAttached)
            {
                DebuggerDesignEngine.Instance.Run();
            }
            else
            {
                List<BreakPointDetail> bpList = new List<BreakPointDetail>();
                foreach (DataTypes.PouBase pou in BlockDepository.Instance.UserDefinedPous)
                    bpList.AddRange(pou.Body.getBreakPoints().ToArray());
                DebuggerDesignEngine.Instance.Attach(bpList);
            }
        

        //            if (((Page) ActiveMdiChild).Editor is CodeEditor)
            //            {
            //                CodeEditor ed = ((Page) ActiveMdiChild).Editor as CodeEditor;
            //                ed.SetCurrent(-1);
            //            }
            //            else if (((Page) ActiveMdiChild).Editor is GoFbdEditorBase)
            //            {
            //                GoFbdEditorBase fbdEditor = ((Page) ActiveMdiChild).Editor as GoFbdEditorBase;
            //                fbdEditor.SetCurrentNode(new GraphicalElementLocation(-1));
            //            }
            //            AsyncResume();
        }

        private void biStopClick(object sender, EventArgs e)
        {
            DebuggerDesignEngine.Instance.Detach();
            //Detach();
        }

        private void biPauseClick(object sender, EventArgs e)
        {
            DebuggerDesignEngine.Instance.Pause();
        }

        private void biStepOverClick(object sender, EventArgs e)
        {
            /*            if (((Page) ActiveMdiChild).Editor is CodeEditor)
                        {
                            CodeEditor ed = ((Page) ActiveMdiChild).Editor as CodeEditor;
                            ed.SetCurrent(-1);
                        }
                        else if (((Page) ActiveMdiChild).Editor is GoFbdEditorBase)
                        {
                            GoFbdEditorBase fbdEditor = ((Page) ActiveMdiChild).Editor as GoFbdEditorBase;
                            fbdEditor.SetCurrentNode(new GraphicalElementLocation(-1));
                        }
                        AsyncStepOver();
             */
            DebuggerDesignEngine.Instance.StepOver();
        }

        public void SetDebuggingEnable(bool pDebuggingEnable)
        {
            biPause.Enabled = pDebuggingEnable;
            biRun.Enabled = pDebuggingEnable;
            biStepIn.Enabled = pDebuggingEnable;
            biStepOver.Enabled = pDebuggingEnable;
            biStop.Enabled = pDebuggingEnable;
            biStepOut.Enabled = pDebuggingEnable;
        }

//        #region [ Debugger ]
//
//        private Process debugProcess = null;
//        private DalNodeDataChangeEventRaiser dalNodeDataChangeEventRaiser = new DalNodeDataChangeEventRaiser();
//        private string debugFileName = "";
//        private FunctionBlockNode debuggingFB = null;
//        public RemoteDebugger Debugger
//        {
//            get { return debugger; }
//            set { debugger = value; }
//        }
//        //private string remoteAddress = "localhost";
//        private RemoteDebugger debugger;
//        private Object debugObjcetLocker = new Object();
//
//        private bool allowNextActionRun = true;
//        private ExecutorAction ExecutorDebuggerAction;
//
//        public void AsyncStepInto()
//        {
//            if (allowNextActionRun)
//            {
//                allowNextActionRun = false;
//                ExecutorDebuggerAction = StepInto;
//                ExecutorDebuggerAction.BeginInvoke(CallBackDebuggerExecutedAction, null);
//            }
//        }
//
//        public void AsyncStepOver()
//        {
//            if (allowNextActionRun)
//            {
//                allowNextActionRun = false;
//                ExecutorDebuggerAction = StepOver;
//                ExecutorDebuggerAction.BeginInvoke(CallBackDebuggerExecutedAction, null);
//            }
//        }
//
//        public void AsyncStepOut()
//        {
//            if (allowNextActionRun)
//            {
//                allowNextActionRun = false;
//                ExecutorDebuggerAction = StepOut;
//                ExecutorDebuggerAction.BeginInvoke(CallBackDebuggerExecutedAction, null);
//            }
//        }
//
//        public void AsyncResume()
//        {
//            if (allowNextActionRun)
//            {
//                allowNextActionRun = false;
//                ExecutorDebuggerAction = Resume;
//                ExecutorDebuggerAction.BeginInvoke(CallBackDebuggerExecutedAction, null);
//            }
//        }
//
//        private void CallBackDebuggerExecutedAction(IAsyncResult result)
//        {
//            try
//            {
//                ExecutorDebuggerAction.EndInvoke(result);
//                allowNextActionRun = true;
//            }
//            catch (Exception e)
//            {
//                MainManager.MainPage.EwsEventLogger.WriteError(this, e);
//            }
//        }
//
//        private delegate void ExecutorAction();
//
//        private bool processExited = false;
//
//        public bool ProcessExited
//        {
//            get { return processExited; }
//        }
//
//        private void Resume()
//        {
//            lock (debugObjcetLocker)
//            {
//                if (debugger.AllowDebug)
//                {
//                    ClearStopLocation();
//
//                    debugger.Resume();
//
//                    if (ProcessExited)
//                    {
//                        CallDebugCallBackEvent();
//                        return;
//                    }
//                    if (!HighlightStopLocation(debugger.CurrentSourcePosition()))
//                        StepOut();
//                    CallDebugCallBackEvent();
//                }
//            }
//        }
//
//        private void StepInto()
//        {
//            lock (debugObjcetLocker)
//            {
//                if (debugger.AllowDebug)
//                {
//                    ClearStopLocation();
//                    debugger.StepInto();
//                    SourcePosition prePosition = debugger.CurrentSourcePosition();
//                    if (!HighlightStopLocation(prePosition))
//                        StepOut();
//
//                    CallDebugCallBackEvent();
//                }
//            }
//        }
//
//        private void StepOver()
//        {
//            lock (debugObjcetLocker)
//            {
//                if (debugger.AllowDebug)
//                {
//                    ClearStopLocation();
//
//                    debugger.StepOver();
//                    if (!HighlightStopLocation(debugger.CurrentSourcePosition()))
//                        StepOut();
//
//                    CallDebugCallBackEvent();
//                }
//            }
//        }
//
//        private void StepOut()
//        {
//            lock (debugObjcetLocker)
//            {
//                if (debugger.AllowDebug)
//                {
//                    if (debugger.LastDebugCallbackType != DebugCallbackType.OnProcessExit)
//                    {
//                        ClearStopLocation();
//
//                        debugger.StepOut();
//                        if (!HighlightStopLocation(debugger.CurrentSourcePosition()))
//                            StepOut();
//                        CallDebugCallBackEvent();
//                    }
//                }
//            }
//        }
//
//        private Process debugProcess2;
//
//        public void StartDebug(string machineName, string debuggerFileName)
//        {
//            debugProcess2 = new Process();
//            debugProcess2.StartInfo.FileName = debuggerFileName;
//            debugProcess2.SynchronizingObject = this;
//            debugProcess2.Start();
//        }
//
//        public void StartDebug(string debuggerFileName)
//        {
//            StartDebug("localhost", debuggerFileName);
//        }
//
//        public void InitializeRemoteDebugger(string remoteAddress)
//        {
//            try
//            {
//                ChannelServices.RegisterChannel(new TcpChannel(), true);
//            }
//            catch (Exception e)
//            {
//                MainManager.MainPage.EwsEventLogger.WriteError(this, e);
//            }
//
//            try
//            {
//                debugger = (RemoteDebugger)Activator.GetObject(
//                                                typeof(RemoteDebugger),
//                                                "tcp://" + remoteAddress + ":" + DebuggerChannel.RemotePort +
//                                                "/RemoteDebugger");
//            }
//            catch (Exception e)
//            {
//                MainManager.WriteError(e);
//            }
//        }
//
////        private bool HighlightStopLocation(SourcePosition sourcePosition)
////        {
////            if (sourcePosition == null) return false;
////            if (sourcePosition.Path.ToLower() != debugFileName.ToLower())
////                return false;
////            PouBase pou = null;
////            foreach (PouBase p in BlockDepository.Instance.FunctionBlockDepository.FarinehFunctionBlocks)
////                if (p.Body != null)
////                    pou = p;
////
////
////            if (pou != null)
////            {
////                Page page = MainManager.MainPage.DesktopManager.OpenEditor(pou.Body.GetPage(), null);
////                IEditor editor = page.Editor;
////
////                SourceCodeLocation generatedCodeLocation =
////                    new SourceCodeLocation(new Position(sourcePosition.StartLine, sourcePosition.StartColumn),
////                                           new Position(sourcePosition.EndLine, sourcePosition.EndColumn));
////                ILocation editorLocation =
////                    pou.Body.GeneratedCodeLocation2EditorCodeLocation(generatedCodeLocation);
////                if (editorLocation == null)
////                {
////                    AsyncStepOver();
////                    return true;
////                }
////
////                if (editor is CodeEditor)
////                {
////                    SourceCodeLocation texteditorLocation = (SourceCodeLocation)editorLocation;
////                    CodeEditor textualEditor = (CodeEditor)editor;
////                    textualEditor.SetCurrent(texteditorLocation.StartLineNo + 1);
////                }
////                else
////                {
////                    IGraphicalEditor graphicalEditor = (IGraphicalEditor)editor;
////                    if (graphicalEditor is GoFbdEditorBase)
////                    {
////                        GoFbdEditorBase fbdEditor = (GoFbdEditorBase)graphicalEditor;
////                        fbdEditor.SetCurrentNode((GraphicalElementLocation)editorLocation);
////                    }
////                }
////            }
////
////            foreach (BNode groupNode in debuggingFB.Children)
////            {
////                foreach (VariableNode childNode in groupNode.Children)
////                {
////                    try
////                    {
////                        if (childNode.ReadWrite == ReadWrite.Both || childNode.ReadWrite == ReadWrite.Write)
////                        {
////                            childNode.dataBNode.MainDA.CurrentValue =
////                                Convert.ChangeType(
////                                    GetLocalVariableFromDebugger(childNode.Name, childNode.VariableClass),
////                                    childNode.MainDA.CurrentValue.GetType());
////
////                            //childNode.MainDA.CurrentValue = Convert.ChangeType(functionBlock.GetType().GetField(childNode.Name).GetValue(functionBlock), childNode.MainDA.CurrentValue.GetType());
////                            dalNodeDataChangeEventRaiser.RaiseEvent(childNode.dataBNode,
////                                                                    childNode.ParentNode.ParentNode.Name.
////                                                                        Remove(
////                                                                        childNode.ParentNode.ParentNode.Name
////                                                                            .
////                                                                            Length - 5) + "." + childNode.Name,
////                                                                    Convert.ChangeType(
////                                                                        childNode.dataBNode.MainDA.CurrentValue,
////                                                                        ((FunctionBlockNode)
////                                                                         childNode.ParentNode.ParentNode).
////                                                                            FunctionBlock
////                                                                            .GetType().GetField(childNode.Name).
////                                                                            FieldType));
////                        }
////                    }
////                    catch (Exception e)
////                    {
////                        MainManager.WriteError(e);
////                    }
////                }
////            }
////
////            return true;
////        }
//
//        private static string GetLocalVariableFromDebugger(string childNodeName, variableClass variableClass)
//        {
//            string variableListString = "";
//            if (variableClass != variableClass.Local)
//                childNodeName = childNodeName + "Local";
//            string valueString =
//                variableListString.Substring(
//                    variableListString.IndexOf("=", variableListString.IndexOf(childNodeName + "=")) + 1,
//                    variableListString.IndexOf("\n", variableListString.IndexOf(childNodeName + "=")) -
//                    (variableListString.IndexOf("=", variableListString.IndexOf(childNodeName + "=")) + 1));
//            return valueString;
//        }
//
//        private static void ClearStopLocation()
//        {
//            foreach (Page page in MainManager.MainPage.DesktopManager.Pages)
//                if (page.Editor is CodeEditor)
//                {
//                    CodeEditor ed = (CodeEditor)page.Editor;
//                    ed.ClearCurrentVisual();
//                }
//        }
//
//        public void CloseDebugger()
//        {
//            if (debugProcess != null)
//            {
//                Detach();
//                debugProcess.Kill();
//                debugProcess.Close();
//            }
//        }
//
//
//        #region << Connect & (De/A)ttach >>
//
////        public void Connect(string processName, string symbolPath)
////        {
////            try
////            {
////                processExited = false;
////
////                //Step 2                 
////                debugger.Connect(processName, symbolPath);
////
////                //Step 3 ,adding designer breakpoits
////                //          SetBreakPoint(debugFileName, 23);
////                CodeEditor ed;
////                if (MainManager.Instance.ActiveMdiChild != null &&
////                    MainManager.Instance.ActiveMdiChild is Page &&
////                    ((Page) MainManager.Instance.ActiveMdiChild).Editor is CodeEditor)
////                {
////                    ed = ((Page) MainManager.Instance.ActiveMdiChild).Editor as CodeEditor;
////                    if (ed != null)
////                    {
////                        PouBase pou = BlockDepository.Instance[ed.Name];
////                        if (pou == null)
////                        {
////                            MessageBox.Show("Pou \"" + ed.Name + "\" not found");
////                            return;
////                        }
////                    }
////
////                    if (ed != null) ed.InitializeForDebugging();
////                    RemoveAllBreakpoint();
////                }
////
////                if (!HighlightStopLocation(debugger.CurrentSourcePosition()))
////                    AsyncResume();
////            }
////            catch (Exception e)
////            {
////                throw new Exception("Error in connecting", e);
////            }
////        }
//
//        public DebugCallbackType Detach()
//        {
//            ClearStopLocation();
//            debugger.Detach();
//            processExited = true;
//            return DebugCallbackType.OnProcessExit;
//        }
//
//        #endregion
//
//        #region << Breakpoint >>
//
//        /// <summary>
//        /// Sets the breakpoint to specifed line in coordinate file if any breakpoint was not set to it, otherwise
//        /// removes thet breakpoint that is set to specified line .
//        /// </summary>
//        public void SetBreakPoint(string fileName, int iLineNumber)
//        {
//            if (StaticNums.isCSharp)
//            {
//                if (debugger != null)
//                    debugger.AddBreakpoint(debugFileName /* fileName*/, iLineNumber);
//            }
//        }
//
//        public void RemoveAllBreakpoint()
//        {
//            if (debugger != null)
//                debugger.RemoveAllBreakPoints();
//        }
//
//        public void RemoveBreakPoint(string fileName, int iLineNumber)
//        {
//            if (debugger != null)
//                debugger.RemoveBreakPoint(debugFileName /* fileName*/, iLineNumber);
//        }
//
//        #endregion
//
//        #region << CallBack Debugger >>
//
//        public event DebugCallBackEventHandler DebugCallBackEventHandler;
//
//        public void CallBackEventHandler( /*object sender, */ DebugCallBackEventArgs e)
//        {
//            //HighlightStopLocation(debugger.CurrentSourcePosition());
//        }
//
//        private void debugger_DebugCallBackEvent(DebugCallBackEventArgs e)
//        {
//            if (DebugCallBackEventHandler != null)
//                DebugCallBackEventHandler(e);
//        }
//
//        private void CallDebugCallBackEvent()
//        {
//            debugger_DebugCallBackEvent(new DebugCallBackEventArgs(debugger.LastDebugCallbackType));
//        }
//
//        #endregion
//
//        #endregion

    }
}

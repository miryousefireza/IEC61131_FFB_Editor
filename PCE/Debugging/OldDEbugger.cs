using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.Main;
using DXS.PCE.NetworkTreeView;

namespace DXS.PCE.Debugging
{
    class OldDEbugger
    {
//        private void DebuggerAddBreakpoint_()
//        {
//            if (StaticNums.isCSharp)
//            {
//                MainManager.MainPage.debuggingBar.SetBreakPoint("", toSetBreakPointLineNo);
//                toSetBreakPointLineNo = -1;
//            }
//            else
//            {
//                GraphicalElementLocation editorLocation =
//                    new GraphicalElementLocation(toSetCurrentElemLocalID); // 
//                PouBase pou = BlockDepository.Instance[Name];
//                if (pou == null)
//                {
//                    MessageBox.Show("UpdateBreakPointVisual: Pou\"" + Name + " not found");
//                    return;
//                }
//                //            SourceCodeLocation generatedCodeLocation = Body.EditorCodeLocation2GeneratedCodeLocation(editorLocation);
//                //                Debugging.DebuggerDesignEngine.Instance.SetBreakPoint(Main.MainManager.Instance.ProjectExplorerTree.ControlStrategiesRoot.getPouInstance(variableManager.Pou),
//                //                    ParentBody.EditorCodeLocation2ProgrammingToolsElement(editorLocation));                
//            }
//        }
//
//        public void DebuggerRemoveBreakPoint(int pResetBreakPoint)
//        {
//            toResetBreakPointLineNo = pResetBreakPoint;
//        }
//        public void RemoveBreakPoint(FbdElement fbdElem)
//        {
//            GraphicalElementLocation editorLocation = new GraphicalElementLocation(fbdElem.LocalId); // 
//            editorLocation.LocalId = fbdElem.LocalId;
//
//            PouBase pou = BlockDepository.Instance[Name];
//            if (pou == null)
//            {
//                MessageBox.Show("UpdateBreakPointVisual: Pou\"" + Name + " not found");
//                return;
//            }
//
//            SourceCodeLocation stCodeLoc = new SourceCodeLocation(
//                new Position(fbdElem.STCodeStartLine, fbdElem.STCodeStartColumn),
//                new Position(fbdElem.STCodeEndLine, fbdElem.STCodeEndColumn));
//
//            SourceCodeLocation cCodeLoc = new SourceCodeLocation(
//                new Position(fbdElem.STCodeStartLine, fbdElem.STCodeStartColumn),
//                new Position(fbdElem.STCodeEndLine, fbdElem.STCodeEndColumn));
//
//            pou.Body.EditorCodeLocation2GeneratedCodeLocation(stCodeLoc);
//            DebuggerRemoveBreakPoint(cCodeLoc.Start.LineNo);
//        }
//
//
//        public void SetCurrent(int iNewCurrentLineNumber)
//        {
//            toSetCurrentElemLocalID = iNewCurrentLineNumber;
//        }
//
//        private void Application_Idle(object sender, EventArgs e)
//        {
//            try
//            {
//                //                if (toSetCurrentElemLocalID != CurrentElemLocalID)
//                //                    ApplyCurrentToUI(toSetCurrentElemLocalID);
//                //                if (toSetBreakPointLineNo != -1)
//                //                    DebuggerAddBreakpoint_();
//                //                if (toResetBreakPointLineNo != -1)
//                //                    DebuggerRemoveBreakpoint_();
//            }
//            catch (Exception ee)
//            {
//                MainManager.MainPage.EwsEventLogger.WriteError(this, ee);
//            }
//        }
//
//
//        public void AddBreakPoint(FbdElement fbdElem)
//        {
//            GraphicalElementLocation editorLocation = new GraphicalElementLocation(fbdElem.LocalId); // 
//            PouBase pou = BlockDepository.Instance[Name];
//            // SourceCodeLocation stCodeLoc =
//            //     new SourceCodeLocation(new Position(fbdElem.STCodeStartLine, fbdElem.STCodeStartColumn),
//            //                            new Position(fbdElem.STCodeEndLine, fbdElem.STCodeEndColumn));
//            if (pou == null)
//                pou = MainManager.Instance.ProjectExplorerTree.getControlStrategy(Name).Pou;
//            GraphicalElementLocation fbdLoc = new GraphicalElementLocation(fbdElem.LocalId);
//            SourceCodeLocation cCodeLoc = pou.Body.EditorCodeLocation2GeneratedCodeLocation(fbdLoc);
//            DebuggerAddBreakPoint(cCodeLoc.Start.LineNo);
//            //else //temp
//            //    ;//                DebuggerAddBreakPoint(editorLocation.Start.LineNo);
//        }
//
//        public void DebuggerAddBreakPoint(int pSetBreakPoint)
//        {
//            toSetBreakPointLineNo = pSetBreakPoint;
//        }
//
//        public void DebuggerResetBreakPoint(int pResetBreakPoint)
//        {
//            toResetBreakPointLineNo = pResetBreakPoint;
//        }
//
//
//        private int toResetBreakPointLineNo = -1;
//        private int toSetBreakPointLineNo = -1;
//        private int toSetCurrentElemLocalID = -1;

//        public void SetCurrentNode(GraphicalElementLocation iEditorLocation)
//        {
//            GraphicalElementLocation GraphicalElementLocation = iEditorLocation;
//            toSetCurrentElemLocalID = GraphicalElementLocation.LocalId;
//        }

    }
}

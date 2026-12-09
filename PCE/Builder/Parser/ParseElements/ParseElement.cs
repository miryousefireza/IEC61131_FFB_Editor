using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using DXS.PCE.DataTypes;
using DXS.PCE.Debugging;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.FFB.ST_IL.Editor;
using DXS.PCE.HSENetwork;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    [Serializable]
    public abstract class ParseElement : ProgrammingToolsElement, IParseElement
    {
        
        private Verifier _verifier;

        
        private Position endPosition;

        public ArrayList MappingIPs;

        
        //    public int lineNumber;
        private Position startPosition;

        public ParseElement(Verifier pVerifier)
        {
            verifier = pVerifier;
        }
        [Browsable(false)]
        public Body Body
        {
            get { return verifier.VariableManager.Pou.Body; }
        }

        [Browsable(false)]
        public VariableManager VariableManager
        {
            get
            {
                if (verifier == null)
                    return null;
                return verifier.VariableManager;
            }
            set { verifier.VariableManager = value; }
        }

        public Position GeneratedCodeStartPosition { get; set; }

        public Position GeneratedCodeEndPosition { get; set; }

        [Browsable(false)]
        public override Body ParentBody
        {
            get { return verifier.VariableManager.Pou.Body; }
        }

        #region IParseElement Members

        public Position StartPosition
        {
            get { return startPosition; }
            set { startPosition = value; }
        }

        public Position EndPosition
        {
            get { return endPosition; }
            set { endPosition = value; }
        }

        public Verifier verifier
        {
            get { return _verifier; }
            set { _verifier = value; }
        }

        
        public void ValidatePosition()
        {
            try
            {
                if ((EndPosition.LineNo == 0) || (EndPosition.ColNo == 0))
                {
                    EndPosition.LineNo = StartPosition.LineNo;
                    if(startPosition.Len == 0 && verifier != null)
         //               verifier.ShowVerificationError(StartPosition, new Position(StartPosition.LineNo, StartPosition.ColNo + 5), "Empty Position is set");
                        
                    EndPosition.ColNo = StartPosition.ColNo + StartPosition.Len;
                    EndPosition.Len = 0;
                    StartPosition.Len = 0;
                }
            }
            catch(Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        
        public void StartFromEndPoint()
        {
            EndPosition.ColNo = EndPosition.ColNo + EndPosition.Len;
            EndPosition.Len = 0;
        }

       
        public virtual bool Verify()
        {
            return false;
        }

        public string GetCode(int identation)
        {
            string initializationCode;
            List<Mapping> mapping = new List<Mapping>();
            Dictionary<string, string> generatedCode;
            Position generatedCodePosition = new Position();
            return GetCode(out initializationCode, out generatedCode, mapping, ref generatedCodePosition, identation);
        }

        public SourceCodeLocation SourceCodeLocation
        {
            get { return new SourceCodeLocation(startPosition, EndPosition); }
        }

        #endregion

        protected string CreateDebugStatement(ref Position generatedCodePosition, string result)
        {
            if (Body is BodyFbd)
            {
                var bodyFbd = Body as BodyFbd;
                if (bodyFbd != null)
                {
                    FbdElement fbdElem = bodyFbd.FBD.getFbdElement(SourceCodeLocation);
                    if (fbdElem is FBDVariable)
                        return result;
                    generatedCodePosition.LineNo += 2; //Two lines (one for Check and One for Uncheck is added
                    return
                        DebuggerDesignEngine.Instance.CreateDebugStatment(
                            new FbdProgrammingLocation(Body as BodyFbd, fbdElem), result);
                }
            }
            return
                DebuggerDesignEngine.Instance.CreateDebugStatment(
                    new TextualProgrammingLocation(Body as BodyTextual, SourceCodeLocation.StartLineNo + 1), result);
        }

        protected string CreateCheckStatement(ref Position generatedCodePosition, out int Id)
        {
            if (Body is BodyFbd)
            {
                var bodyFbd = Body as BodyFbd;
                if (bodyFbd != null)
                {
                    FbdElement fbdElem = bodyFbd.FBD.getFbdElement(SourceCodeLocation);
                    return
                        DebuggerDesignEngine.Instance.CreateCheckStatment(
                            new FbdProgrammingLocation(Body as BodyFbd, fbdElem), out Id);
                }
            }
            generatedCodePosition.LineNo++; // A check Code is Added to the Generated Code
            return
                DebuggerDesignEngine.Instance.CreateCheckStatment(
                    new TextualProgrammingLocation(Body as BodyTextual, SourceCodeLocation.StartLineNo + 1), out Id);
        }

        protected static string CreateUncheckStatment(ref Position generatedCodePosition, int Id)
        {
            generatedCodePosition.LineNo++; // A check Code is Added to the Generated Code
            return DebuggerDesignEngine.Instance.CreateUncheckStatment(Id);
        }

        
        public virtual DataType getResultType()
        {
            return null;
        }

        public string GetCode(out string initializationCode, List<Mapping> mapping, int identation)
        {
            Dictionary<string, string> generatedCode;
            var generatedCodePosition = new Position();
            return GetCode(out initializationCode, out generatedCode, mapping, ref generatedCodePosition, identation);
        }

        public string GetCode(out string initializationCode, int identation)
        {
            var mapping = new List<Mapping>();
            Dictionary<string, string> generatedCode;
            var generatedCodePosition = new Position();
            return GetCode(out initializationCode, out generatedCode, mapping, ref generatedCodePosition, identation);
        }

        public string GetCode(List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            string initializationCode;
            Dictionary<string, string> generatedCode;
            return GetCode(out initializationCode, out generatedCode, mapping, ref generatedCodePosition, identation);
        }

        public string GetCode(out Dictionary<string, string> generatedCode, List<Mapping> mapping,
                              ref Position generatedCodePosition, int identation)
         {
            string initializationCode;
            return GetCode(out initializationCode, out generatedCode, mapping, ref generatedCodePosition, identation);
        }

        public string GetCode(out string initializationCode, List<Mapping> mapping, ref Position generatedCodePosition,
                              int identation)
        {
            Dictionary<string, string> generatedCode;
            return GetCode(out initializationCode, out generatedCode, mapping, ref generatedCodePosition, identation);
        }

        //public virtual string GetCode(List<Mapping> mapping, ref Position generatedCodePosition)
        //{
        //    string initializationCode;
        //    Dictionary<string, string> generatedCode;
        //    return GetCode(out initializationCode, out generatedCode, List < Mapping > mapping, ref generatedCodePosition);
        //}

        public virtual string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                      List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();
            return "";
        }

        //TAHSAROFI
        public virtual string GetFFBBaseVariableCode(bool IsContained, out string totalCode)
        {
            totalCode = "";
            return "";
        }

        public string getCheckingBreakpointCode(int lineNumber, int identation)
        {
            string localIdent = ConfigFile.getTabs(identation);
            string result = "if (breakPoint[" + lineNumber + "] == true)\r\n" + localIdent + "{\r\n";
            result += localIdent + "\tCfileIP = " + lineNumber + ";\r\n";
            result += localIdent + "\treturn;\r\n";
            result += localIdent + "}\r\n";
            return result;
        }

        public Position getNewPosition(Position currPos, string generatedCode)
        {
            var newPosition = new Position();
            var strList = new StringList {Text = generatedCode};
            newPosition.LineNo = currPos.LineNo + strList.Count;
            if (!generatedCode.Equals("") && !generatedCode.EndsWith("\r\n"))
                newPosition.LineNo--;
            if (strList.Count > 1)
                newPosition.ColNo = strList[strList.Count - 1].Length;
            else if (strList.Count == 1)
                newPosition.ColNo = currPos.ColNo + strList[strList.Count - 1].Length;
            return newPosition;
        }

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

        public override void AddError(string errrorDesc)
        {
            throw new System.NotImplementedException();
        }

        public override bool Check()
        {
            return true;
        }

        public override void HitActive(FbdFunctionBlock fbInstance)
        {
            if (verifier != null && verifier.VariableManager != null && verifier.VariableManager.Pou != null)
                if (verifier.VariableManager.Pou.Body != null)
                {
                    if (verifier.VariableManager.Pou.Body is BodyTextual)
                    {
                        var bt = verifier.VariableManager.Pou.Body as BodyTextual;
                        if (bt != null)
                            if (bt.Editor != null)
                            {
                                ITextualEditor ce = bt.Editor;
                                ce.ApplyCurrentToUI(startPosition.LineNo + 1);
                            }
                    }
                    else // ST Code made of FBD 
                    {
                        //                      foreach (Mapping m in verifier.ContainerVariableManager.Pou.Body.CodeMapping)
                        //                            if (m.GeneratedCodeLocation.IsInside(SourceCodeLocation))
                        if (verifier.VariableManager.Pou.Body is BodyFbd)
                        {
                            var bodyFbd =
                                verifier.VariableManager.Pou.Body as BodyFbd;
                            if (bodyFbd != null)
                            {
                                FbdElement fbdElem =
                                    bodyFbd.FBD.getFbdElement(SourceCodeLocation);
                                //verifier.ContainerVariableManager.Pou.Body.CodeMapping.g
                                //                                GraphicalElementLocation gel = m.GeneratedCodeLocation as G;
                                //    DXS.PCE.FFB.FBD.Control.FbdElement e = m.ProgrammingToolsElement as DXS.PCE.FFB.FBD.Control.FbdElement;
                                fbdElem.IsActive = true;
                            }
                        }
                    }
                }
        }

        public override void HitInactive()
        {
            if (verifier != null && verifier.VariableManager != null && verifier.VariableManager.Pou != null)
                if (verifier.VariableManager.Pou.Body != null)
                {
                    if (verifier.VariableManager.Pou.Body is BodyTextual)
                    {
                        BodyTextual bt = verifier.VariableManager.Pou.Body as BodyTextual;
                        if (bt != null)
                            if (bt.Editor != null)
                            {
                                ITextualEditor ce = bt.Editor;
                                ce.ApplyInactiveToUI(startPosition.LineNo + 1, true);
                            }
                    }
                    else // ST Code made of FBD 
                    {
                        foreach (Mapping m in verifier.VariableManager.Pou.Body.CodeMapping)
                            if (m.GeneratedCodeLocation.IsInside(SourceCodeLocation))
                            {
                                //verifier.ContainerVariableManager.Pou.Body.CodeMapping.g
                                //GraphicalElementLocation gel = m.GeneratedCodeLocation;
                                FbdElement e =
                                    m.ProgrammingToolsElement as FbdElement;
                                if (e != null)
                                    e.IsActive = true;
                            }
                    }
                }
        }

        public override void RemoveActive_Inacitve()
        {
            if (verifier != null && verifier.VariableManager != null && verifier.VariableManager.Pou != null)
                if (verifier.VariableManager.Pou.Body != null)
                {
                    if (verifier.VariableManager.Pou.Body is BodyTextual)
                    {
                        BodyTextual bt = verifier.VariableManager.Pou.Body as BodyTextual;
                        if (bt != null)
                            if (bt.Editor != null)
                            {
                                ITextualEditor ce = bt.Editor;
                                int newCurrentLine = startPosition.LineNo + 1;
                                if (newCurrentLine == ce.CurrentLineNo)
                                    return;
                                ce.RemoveCurrentFromUI();
                                ce.ApplyInactiveToUI(startPosition.LineNo + 1, false);
                            }
                    }
                    else
                    {
                        if (verifier.VariableManager.Pou.Body is BodyFbd)
                        {
                            BodyFbd bodyFbd =
                                verifier.VariableManager.Pou.Body as BodyFbd;
                            if (bodyFbd != null)
                            {
                                FbdElement fbdElem = bodyFbd.FBD.getFbdElement(SourceCodeLocation);
                                //verifier.ContainerVariableManager.Pou.Body.CodeMapping.g
                                //                                GraphicalElementLocation gel = m.GeneratedCodeLocation as G;
                                //    DXS.PCE.FFB.FBD.Control.FbdElement e = m.ProgrammingToolsElement as DXS.PCE.FFB.FBD.Control.FbdElement;
                                fbdElem.IsActive = false;
                            }
                        }
                    }
                }
        }
    }

}
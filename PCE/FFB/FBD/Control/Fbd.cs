using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Xml;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using Enum=System.Enum;

namespace DXS.PCE.FFB.FBD.Control
{
    [Serializable]
    public class Fbd : ProgrammingToolsElement, IContainerElement
    {
        #region Fields

        private readonly BodyFbd bodyFBD;
        private bool bKCALLinksVisible;
        //private Color defColor1;//= Color.FromArgb(0xA8, 0xB8, 0xDA);
        //private Color defColor2 = Color.White;
        private Color defFontColor = Color.Black;
        private string defFontName = "Arial";
        private int defFontSize = 6;
        private FontStyle defFontStyle = FontStyle.Regular;
        private Color defFrameColor = Color.Black;
        private FbdElementCollection elements =     new FbdElementCollection();
      //  private GoFbdElementCollection goelements = new GoFbdElementCollection();

        private int lastExecutionOrder;
        private VariableManager variableManager;
        

        #endregion

        #region Properties

        public FbdElementCollection Elements
        {
            get { return elements; }
            set { elements = value; }
        }
 /*
        public GoFbdElementCollection GoElements         //add miryousefi 99/05/30
        {
            get { return goelements; }
            set { goelements = value; }
        } */


        public int DefFontSize
        {
            get { return defFontSize; }
            set { defFontSize = value; }
        }

        public string DefFontName
        {
            get { return defFontName; }
            set { defFontName = value; }
        }

        public FontStyle DefFontStyle
        {
            get { return defFontStyle; }
            set { defFontStyle = value; }
        }

        public Color DefFontColor
        {
            get { return defFontColor; }
            set { defFontColor = value; }
        }

        public Color DefColor1
        {
            get {
                return MainManager.CurrentProject.DefUndeployedColor1;//defColor1; 
            }
        }

        public Color DefColor2
        {
            get 
            {
                return MainManager.CurrentProject.DefUndeployedColor2;//defColor2; 
            }
        }

        public Color DefFrameColor
        {
            get { return defFrameColor; }
            set { defFrameColor = value; }
        }

        private Font _defFont;
        public Font DefFont
        {
            get
            {
                if (_defFont != null && string.Equals(_defFont.Name, DefFontName))
                    return _defFont;                
                try
                {
                    var f = SystemFonts.GetFontByName(DefFontName);
                    if (f != null)
                        _defFont = new Font(DefFontName, DefFontSize, DefFontStyle);
                    else
                    {
                        _defFont = SystemFonts.DefaultFont;
                        DefFontName = _defFont.Name;
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                    _defFont = SystemFonts.DefaultFont;
                }
                return _defFont;
            }
        }

        public FbdElement FindByLocalID(int localID)
        {
            foreach(FbdElement cur in Elements)
                if(cur.LocalId == localID)
                    return cur;
            return null;
        }

     /*
        public GoFbdElement FindByExeOrder(int ExecutionOrder_Id)
        {
            foreach (GoFbdElement cur in GoElements)
                if (cur.FbdElement.ExecutionOrderId == ExecutionOrder_Id)
                    return cur;
            return null;
        } 
		*/

        public Dictionary<string, string> GeneratedCode { get; set; }
        /* kourosh
        public FbdElementCollection ElementsByExecutionOrder
        {
            get
            {
                AssignExecOrderId();
                bKCALLinksVisible = false;
                var elems = new SortedDictionary<int, FbdElement>();
                foreach (FbdElement elem in Elements)
                    if (elem.ExecutionOrderId >= 0)
                        elems.Add(elem.ExecutionOrderId, elem);
                    else
                    {
                        if (elem is FbdFunctionBlock)
                        {
                            var b = elem as FbdFunctionBlock;
                            MainManager.WriteInfo(b.BlockTag + " ExecutionOrderId is -1");
                        }
                    }

                var result = new FbdElementCollection();
                foreach (FbdElement el in elems.Values)
                    result.Add(el);
                bKCALLinksVisible = true;
                return result;
            }
        }
        */
        public bool BKCALLinksVisible
        {
            get { return bKCALLinksVisible; }
        }

        public override Body ParentBody
        {
            get { return bodyFBD; }
        }

        public override VariableManager VariableManager
        {
            get { return variableManager; }
            set { variableManager = value; }
        }

        public int LastExecutionOrder
        {
            get { return lastExecutionOrder; }
            set
            {
                lastExecutionOrder = value;
            }
        }

        public BodyFbd BodyFBD
        {
            get { return bodyFBD; }
        }

        public IOPinViewableText IOPinViewableText { get; set; }

        public List<GraphicalEditorElement> GraphicalElementsBase
        {
            get
            {
                var res = new List<GraphicalEditorElement>();
                if (elements != null)
                {
                    res.AddRange((IEnumerable<GraphicalEditorElement>) elements);
                    return res;
                }
                return null;
            }
        }

        public List<ProgrammingToolsElement> ElementsBase
        {
            get
            {
                var res = new List<ProgrammingToolsElement>();
                if (elements != null)
                {
                    res.AddRange((IEnumerable<ProgrammingToolsElement>) elements);
                    return res;
                }
                return null;
            }
        }

        public List<FbdElement> ElementsSortedByExectionOrder
        {
            get
            {
                var sortedElements = new List<FbdElement>();
                foreach (FbdElement elem in Elements)
                {
                    if (sortedElements.Count == 0)
                    {
                        sortedElements.Add(elem);
                        continue;
                    }
                    for (int w = 0; w < sortedElements.Count; w++)/// Locate new Execution Id in list of Sorted FBD Elements
                    {
                        if (elem.ExecutionOrderId <= sortedElements[w].ExecutionOrderId)//should be added to w'th position
                        {
                            sortedElements.Insert(w, elem);
                            break;
                        }
                        if (w == sortedElements.Count - 1)//reached list end
                        {
                            sortedElements.Add(elem);
                            break;
                        }
                        //    if (elem.ExecutionOrderId >= sortedElements[w].ExecutionOrderId &&
                        //    elem.ExecutionOrderId <= sortedElements[w + 1].ExecutionOrderId)
                        //{
                        //    sortedElements.Insert(w + 1, elem);
                        //    break;
                        //}
                        //else
                        //{
                        //    sortedElements.Insert(0, elem);
                        
                        //}
                    }
                }
         //sortedElements.Sort(
         //  var linqSortedElems = from Elements
   //             sortedElements.Sort((a, b) => {
  // compare b to a to get descending order
     //               int result = b.ExecutionOrderId.CompareTo(a.ExecutionOrderId);
  //if (result == 0) {
    // if categories are the same, sort by product
 //  // result = a.E.CompareTo(b.Product);
 // }
 // return result;
//});
                return sortedElements;//.Ord;
            }
        }
        #endregion

        #region Methods

        public List<Mapping> FBD_STMapping
        {
            get
            {
                var fbd_stMapping = new List<Mapping>();
                foreach (FbdElement elem in elements)
                    if (!(elem is FBDInputVariable || elem is FBDInputExpression))
                    {
                        var map = new Mapping(elem)
                                      {
                                          editorLocation = new GraphicalElementLocation(elem.LocalId),
                                          GeneratedCodeLocation = elem.STSourceCodeLocation
                                      };
                        fbd_stMapping.Add(map);
                    }
                return fbd_stMapping;
            }
        }

        public bool LabelExists(string pLabel)
        {
            foreach (FbdElement element in elements)
                if (element is FBDLabel)
                {
                    var label = element as FBDLabel;
                    if (string.IsNullOrEmpty(label.Label) || string.IsNullOrEmpty(pLabel))
                        continue;
                    if (label.Label.ToLower() == pLabel.ToLower())
                        return true;
                }
            return false;
        }

        public bool Check(ErrorElementCollection list)
        {
            return CheckFBD(list);
        }

        private string getVariableManagerCode()
        {
            string result = "";
            if (VariableManager.InputCount > 0)
            {
                result += "var_input ";
                for (int i = 0; i < VariableManager.InputCount; i++)
                    result += VariableManager.InputVars[i].Name + ":" +
                              VariableManager.InputVars[i].Type.GetRefrenceCode() + "; \r\n";
                result += "end_var\r\n";
            }
            if (variableManager.OutputCount > 0)
            {
                result += "var_output ";
                for (int i = 0; i < VariableManager.OutputCount; i++)
                    result += VariableManager.OutputVars[i].Name + ":" +
                              VariableManager.OutputVars[i].Type.GetRefrenceCode() + "; \r\n";
                result += "end_var\r\n";
            }

            if (variableManager.FBInstances.Count > 0)
            {
                result += "var ";
                for (int i = 0; i < VariableManager.FBInstances.Count; i++)
                    result += VariableManager.FBInstances[i].Name + ":" +
                              VariableManager.FBInstances[i].Type.GetRefrenceCode() + "; \r\n";
                result += "end_var\r\n";
            }

            return result;
        }

        public void getConnectionInfo(FbdFunctionFunctionBlockBase fb1, FbdFunctionFunctionBlockBase fb2,
                                      out List<string> fb1PinNames, out List<string> fb2PinNames)
        {
            fb1PinNames = new List<string>();
            fb2PinNames = new List<string>();
            if (fb1.ConnectedRHSBlocks.IndexOf(fb2) < 0)
                return;
            fb2.getLinkingInPinNames(fb1, out fb1PinNames, out fb2PinNames);
        }

        internal List<string> getRefferedFFBs()
        {
            var result = new List<string>();
            foreach (FbdElement elem in Elements)
                if (elem is FbdFunctionFunctionBlockBase)
                {
                    var pou = elem as FbdFunctionFunctionBlockBase;
                    if (pou.Pou.UserDefined)
                    {
                        if (pou.Pou != null)
                            result.Add(pou.Pou.Name);
                        else
                            result.Add(pou.TypeName);
                    }
                }
            return result;
        }

        public void InsertAt(FbdElement elem)
        {
            Elements.Add(elem);
        }

        internal bool LocalIdExists(int pLocalId, FbdElement ignoreElem)
        {
            foreach (FbdElement e in elements)
                if (e != ignoreElem && e.LocalId == pLocalId)
                    return true;
            return false;
        }

        public int getLocalId()
        {
            var LocalIdList = new BitArray(10000, false);
            int pLocalId = 1;
            LocalIdList[0] = true; // 0 is avoided
            foreach (FbdElement elem in Elements)
            {
                if (elem.LocalId < 0)
                    continue;
                if (elem.LocalId >= 0 && elem.LocalId <= LocalIdList.Count)
                    LocalIdList[elem.LocalId] = true;
            }
            for (int i = 0; i < LocalIdList.Count; i++)
                if (!LocalIdList[i])
                {
                    pLocalId = i;
                    break;
                }
            return pLocalId;
        }

        public int GetLinkLocalId()
        {
            var LocalIdList = new BitArray(10000, false);
            int pLocalId = 1;
            LocalIdList[0] = true; // 0 is avoided
            foreach (FbdLink fbdLink in FbdLinks)
            {
                if (fbdLink.LinkLocalId < 0)
                    continue;
                if (fbdLink.LinkLocalId >= 0 && fbdLink.LinkLocalId <= LocalIdList.Count)
                    LocalIdList[fbdLink.LinkLocalId] = true;
            }
            for (int i = 0; i < LocalIdList.Count; i++)
                if (!LocalIdList[i])
                {
                    pLocalId = i;
                    break;
                }
            return pLocalId;
        }


        /* kourosh
        public int getExecId()
        {
            var ExecOrderIdList = new BitArray(1000, false);
            int pExecId = 1;
            ExecOrderIdList[0] = true; // 0 is avoided
            foreach (FbdElement elem in Elements)
            {
                if ((elem).ExecutionOrderId < 0)
                    continue;
                ExecOrderIdList[elem.ExecutionOrderId] = true;
                if (elem.ExecutionOrderId >= 0)
                    ExecOrderIdList[elem.ExecutionOrderId] = true;
            }
            for (int i = 0; i <= ExecOrderIdList.Count - 1; i++)
                if (!ExecOrderIdList[i])
                {
                    pExecId = i;
                    break;
                }
            return pExecId;
        }
        */
        //public FbdElementCollection getDependentElements(FbdElement element)
        //{
        //    var collec = new FbdElementCollection {element};
        //    return getDependentElements(collec);
        //}
        public FbdElementCollection getDependentElements(FbdElement element)
        {
            // Note: the Depenent elements collection includes all elements that
            // are dependent to the elemCollection and are not dependent to any another element
            try
            {
                var result = new FbdElementCollection();
                foreach (FbdElement elem in Elements)
                {
                    try
                    {
                        var title = "";
                        if (elem is FBDFunction)
                            title = (elem as FBDFunction).BlockTag;
                        if (elem.IsDependentTo(element))
                        {
                            if (elem is FbdFunctionFunctionBlockBase && (elem as FbdFunctionFunctionBlockBase).CodeAdded)
                                continue;
                            if (result.IndexOf(elem)<0)
                                result.Add(elem);
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                return result;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return new FbdElementCollection();
            }
        }

        public FbdElementCollection getDependentElements(FbdElementCollection elementCollection)
        {
            // Note: the Depenent elements collection includes all elements that
            // are dependent to the elemCollection and are not dependent to any another element
            try
            {
                var result = new FbdElementCollection();
                var elems = new List<FbdElement>();
                foreach (FbdElement elem in elementCollection)
                {
                    elems.Add(elem);
                }
                foreach (FbdElement elem in Elements)
                {
                    try
                    {
                        var title = "";
                        if (elem is FBDFunction)
                            title = (elem as FBDFunction).BlockTag;
                        if (elem.IsCoveringDependency(elems))
                        {
                            if (elem is FbdFunctionFunctionBlockBase && (elem as FbdFunctionFunctionBlockBase).CodeAdded)
                                continue;
                            if (elementCollection.IndexOf(elem) < 0) // if element is not one of the current collection
                                result.Add(elem);
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                return result;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return new FbdElementCollection();
            }
        }

        private FbdElementCollection getInputElements()
        {
            var result = new FbdElementCollection();
            foreach (FbdElement elem in Elements)
            {
                if (elem is FBDInputVariable || elem is FBDInputExpression)
                    result.Add(elem);
                else if (elem is FbdFunctionFunctionBlockBase)
                {
                    var block = elem as FbdFunctionFunctionBlockBase;
                    if (block.InputPins.Count == 0)
                        result.Add(block);
                }
            }
            return result;
        }

        private string getFBInstanceCode()
        {
            string result = "";
            //foreach (FBDElement elem in this.Elements)
            //    if (elem is FBInstance) 
            //    {
            //        FBDFunction_FunctionBlockBase fb = (FBDFunction_FunctionBlockBase)elem;
            //        string instanceName = "";
            //    //ke 851026    if (fb is FBDFunctionBlock)
            //            instanceName = fb.BlockTag;
            //    //ke 851026  else
            //    //ke 851026 instanceName = getNewFBInstanceName(-1);
            //        result += instanceName + ":" + fb.TypeName + ";" + ConfigFile.InsertEndLine();
            //    }
            //if (result != "")
            //    result = "VAR" + ConfigFile.InsertEndLine() + result + "end_var" + ConfigFile.InsertEndLine();

            if (variableManager.FBInstances.Count > 0)
            {
                result += "var ";
                for (int i = 0; i < VariableManager.FBInstances.Count; i++)
                    result += VariableManager.FBInstances[i].Name + ":" +
                              VariableManager.FBInstances[i].Type.GetRefrenceCode() + "; \r\n";
                result += "end_var\r\n";
            }
            /*
            if (variableManager.FunctionInstances.Count > 0)
            {
                result += "var ";
                for (int i = 0; i < VariableManager.FunctionInstances.Count; i++)
                    result += VariableManager.FunctionInstances[i].Name + ":" +
                              VariableManager.FunctionInstances[i].Type.GetRefrenceCode() + "; \r\n";
                result += "end_var\r\n";
            }
            */
            return result;
        }

        public void AddLatchVariablesToVariableManager()
        {
            foreach (FbdElement elem in Elements)
                if (elem is FBDFunction)
                {
                    var funcelem = (FBDFunction) elem;
                    // if (funcelem.ShouldUseTempVar)
                    {
                        if (!string.IsNullOrEmpty(funcelem.ResultVariableName) &&
                            variableManager.FindVariable(funcelem.ResultVariableName) == null)
                            variableManager.ImplicitLocalVars.AddVariable(funcelem.ResultVariableName,
                                                                          funcelem.ActualOutputDataType.Name);
                        if (!string.IsNullOrEmpty(funcelem.TempVariableNameENO) &&
                            variableManager.FindVariable(funcelem.TempVariableNameENO) == null)
                            variableManager.ImplicitLocalVars.AddVariable(funcelem.TempVariableNameENO, "BOOL");
                    }
                }
        }

        private string getLatchVariableCode()
        {
            string result = "";
            try
            {
                foreach (FbdElement elem in Elements)
                    if (elem is FBDFunction)
                    {
                        var funcelem = (FBDFunction) elem;
                        //        if (funcelem.ShouldUseTempVar)
                        {
                            DataType tempVarType = funcelem.ActualOutputDataType;
                            if (tempVarType.GetLeafType().BaseType is LiteralVirtualType)
                            {
                                var lv = tempVarType.GetLeafType().BaseType as LiteralVirtualType;
                                tempVarType = lv == null
                                                  ? TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY]
                                                  : lv.getElementaryType();
                            }
                            result += funcelem.ResultVariableName + ":" + tempVarType.Name + ";\r\n";
                            result += funcelem.TempVariableNameENO + ":" + "BOOL" + ";\r\n";
                        }
                    }
                if (result != "")
                    result = "var" + ConfigFile.InsertEndLine() + result + "end_var\r\n";
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return result;
        }

        private void InitElementsForCodeGen()
        {
            lastExecutionOrder = 0;
            foreach (FbdElement elem in Elements)
                //if (elem is FbdFunctionFunctionBlockBase || elem is FBDExpression || elem is FBDOutputVariable)
                {
                    //FbdElement blockElem = elem;
                    elem.CodeAdded = false;
                    //blockElem.ExecutionOrderId = -1;
                    //if (blockElem is FBDFunction)
                    //((FBDFunction)blockElem).ClearTempVarName();
                }
        }

        private static void CheckLinkTypeMatching()
        {
            // TODO: ke: This comment should be removed 850324
            //foreach (FBDElement elem in this.Elements)
            //    foreach (FBDElement e in elem.R
            //    if (goObj is GoLink)
            //    {
            //        GoLink link = (GoLink)goObj;

            //        DataType sourceDataType = null;
            //        DataType destDataType = null;
            //        if (link.ToNode is GoFunction_FunctionBlockBase)
            //        {
            //            GoFunction_FunctionBlockBase destGofunc = (GoFunction_FunctionBlockBase)link.ToNode;

            //            GoFBPin dest = (GoFBPin)(((GoPort)link.ToPort).Parent);
            //            GoObject source = (((CustomPort)link.FromPort).Parent);

            //            destDataType = TypeManager.Instance.getDataType(dest.FbdPin.ActualStorage);
            //            string pinName = (dest).Name;
            //            GoFBPin pinView = destGofunc.getPinViewByName(pinName);
            //            FBDPin destPin = destGofunc.getPinByName(pinName);

            //            PointF RelativePosition = new PointF();
            //            RelativePosition.X = (int)(pinView.Position.X - destGofunc.Position.X);
            //            RelativePosition.Y = (int)(pinView.Position.Y - destGofunc.Position.Y);
            //            if (source is GoFBPin)
            //            {
            //                sourceDataType = TypeManager.Instance.getDataType(((GoFBPin)source).FbdPin.ActualStorage);
            //            }
            //            else//(source is GoNonBlockElement) 
            //            {
            //                if (source is GoVariable)
            //                {
            //                    sourceDataType = TypeManager.Instance.getDataType(((GoVariable)source).Variable.Type.Name);
            //                }
            //            }
            //        }
            //        else if (link.ToNode is GoNonBlockElement)
            //        {
            //            GoNonBlockElement Dest_NonBlockElement = (GoNonBlockElement)link.ToNode;
            //            FbdLink connec = null;
            //            CustomPort destPort = Dest_NonBlockElement.LeftPort;//((CustomPort)link.ToPort);
            //            CustomPort sourcePort = (CustomPort)link.FromPort;
            //            GoFBDElement dest = (GoFBDElement)(destPort).Parent;
            //            GoObject source = (sourcePort).Parent; // source is either "Pin" or "Bloack"(Variable,...)
            //            if (dest is GoVariable)
            //                destDataType = TypeManager.Instance.getDataType(((GoVariable)dest).RelatedFBDVariable.VariableType);
            //            string pinName = (dest).Text;
            //            //GoFBPin pinView = null ;//gb.getPinViewByName(pinName);
            //            //FBDPin pin = null ;//gb.getPinByName(pinName);


            //            if (source is GoVariable)
            //            {
            //                sourceDataType = TypeManager.Instance.getDataType(((GoVariable)source).Variable.Type.Name);
            //            }
            //            else if (source is GoFBPin)
            //            {
            //                GoFBPin sourcepin = (GoFBPin)source;
            //                sourceDataType = TypeManager.Instance.getDataType(((GoFBPin)source).FbdPin.ActualStorage);
            //            }
            //            if (Dest_NonBlockElement is GoVariable)
            //            {
            //                if (Dest_NonBlockElement.FBDElement is FBDOutputVariable)
            //                {
            //                }
            //                else if (Dest_NonBlockElement.FBDElement is FBDLocalVariable)
            //                {
            //                }
            //                else return false;
            //            }
            //            else if (Dest_NonBlockElement is GoJump)
            //            {
            //            }
            //            else if (Dest_NonBlockElement is GoReturn)
            //            {
            //            }
            //            else return false;

            //        }
            //        if (sourceDataType != null && destDataType != null)
            //            if (!(TypeManager.Instance.IsSubType(sourceDataType, destDataType)))
            //            {
            //                MainManager.WriteInfo("Warning: Type \"" + sourceDataType.Name + "\" cannot be assigned to type \"" + destDataType.Name + "\"");
            //                //                       link.Remove();
            //                return false;
            //            }
            //    }
            return;
        }

        internal bool MultipleElementsConnectedTo(FBDFunction func)
        {
            int connectedCount = 0;
            foreach (FbdElement elem in Elements)
                if (elem is FbdFunctionFunctionBlockBase)
                {
                    if (elem is FBDFunction)
                    {
                        var destfunc = (FBDFunction) elem;
                        foreach (FbdInputPin pin in destfunc.InputPins)
                            if (pin.HasInputLink() &&
                                pin.ConnectedLHSBlock == func)
                                connectedCount++;
                    }
                    else if (elem.LeftConnectedTo(func))
                        connectedCount++;
                }
            return connectedCount > 1;
        }

        public bool Check(ErrorElementCollection list, out string runCode)
        {
            bool result;
            try
            {
                result = CheckFBD(list);
                runCode = result ? getCode() : "";
                while (runCode.IndexOf("\r") >= 0)
                    runCode = runCode.Remove(runCode.IndexOf("\r"), 1);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                runCode = "";
                result = false;
            }

            return result;
        }

        private bool CheckFBD(ErrorElementCollection list)
        {
            //kourosh
//            InitElementsForCodeGen();
            bool result = true;
            var duplicateList = new Dictionary<FbdElement, FbdElement>();
            var localIDList = new Dictionary<int,FbdElement>();
            foreach (FbdElement elem in this.Elements)
                if (localIDList.ContainsKey(elem.LocalId))
                {
                    duplicateList.Add(elem, localIDList[elem.LocalId]);
                }
                else
                {
                    localIDList.Add(elem.LocalId, elem);
                }
            if (duplicateList.Count > 0)
            {
                foreach (KeyValuePair<FbdElement,FbdElement> duplication in duplicateList)
                {
                    var ErrElem = new FBDErrorElement(this.ParentBody.BodyName + ": Duplicate LocalID First " + ((FbdElement)duplication.Key).LocalId + " for \"" + ((FbdElement)duplication.Key).Name + "\" and \"" + ((FbdElement)duplication.Value).Name + "\"", ((FbdElement)duplication.Key));
                    var ErrElem2 = new FBDErrorElement(this.ParentBody.BodyName + ": Duplicate LocalID Second " + ((FbdElement)duplication.Key).LocalId + " for \"" + ((FbdElement)duplication.Key).Name + "\" and \"" + ((FbdElement)duplication.Value).Name + "\"", ((FbdElement)duplication.Value));
                    list.Add(ErrElem);
                    list.Add(ErrElem2);
                    result = false;
                }
            }
            CheckLinkTypeMatching();
            int BlockCount = 0;
            foreach (FbdElement e in elements)
            {
                if (e is FbdFunctionFunctionBlockBase)
                    BlockCount++;
            }
            //#if !IsEmbedConfigurator
           
                ParentBody.PouBase.VariableManager.DataVars.Clear();
           


            var hasBlockOrExpression = false;
            foreach (var elem in ParentBody.Elements)
                if (elem is FBDExpression || elem is FBDVariable || elem is FBDFunction || elem is FbdFunctionBlock)
                    hasBlockOrExpression = true;
            if ((!hasBlockOrExpression/*|| BlockCount == 0*/ ) && (ParentBody.PouBase!=null && !ParentBody.PouBase.IsExternal && !ParentBody.PouBase.IsExternalSource))
            {
                if (this.ParentBody!=null&& this.ParentBody.PouBase!=null/*&& this.ParentBody.PouBase.HasDeployedInstance*/)
                {
                    result = false;
                    var e = new GraphicalErrorElement(("FBD") + " can not be empty (It should contain at least one Block)", ParentBody);
                    list.Add(e);
                }
            }
//#endif
            foreach (FbdElement elem in Elements)
            {
                try
                {
                    elem.Error = false;
                    try
                    {
                        System.Windows.Forms.Application.DoEvents();
                        bool b = elem.Check();
                        
                        result &= b;
                        foreach (var error in elem.Errors)
                        {
                            list.Add(error);
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                    if (elem.GoFbdElement != null)
                        elem.GoFbdElement.UpdateFrameUI();
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            //result &= CheckCFFLimits(list);
            return result;
        }

		/* HIST
        private bool CheckCFFLimits(ErrorElementCollection list)
        {
            bool result = true;
            var fbdFunctionBlocks = Elements.OfType<FbdFunctionBlock>().Where(fb => fb.Pou != null && fb.DeployedOnDevice != null).ToList();
            foreach (var fb in fbdFunctionBlocks)
            {
                var cffManager = fb.DeployedOnDevice.DeviceInfo.CFFManager;
                bool success = cffManager.ReleaseInstantiatedBlock(fb.Pou.DDItemID);
                if (!success)
                    cffManager.ReleasePermanentBlock(fb.Pou.DDItemID);
            }
            foreach (var fb in fbdFunctionBlocks)
            {
                try
                {
                    var cffManager = fb.DeployedOnDevice.DeviceInfo.CFFManager;
                    cffManager.CheckBlockWithCFFLimitsThenInstantiate(fb.Pou.DDItemID);
                }
                catch (Exception e)
                {
                    fb.Error = true;
                    result = false;
                    list.Add(new FBDErrorElement("Use of function block more than cff limits",fb));
                }
            }

            return result;
        }*/

        public void RemoveBlockInstances(VariableManager pVariableManager)
        {
            foreach (FbdElement elem in Elements)
                if (elem is FbdFunctionBlock)
                {
                    var b = elem as FbdFunctionBlock;
                    pVariableManager.Delete(b.BlockTag);
                }
        }

        public void AddBlockInstances(VariableManager pVariableManager)
        {
            foreach (FbdElement elem in Elements)
            {
                if (elem is FbdFunctionBlock)
                {
                    var b = elem as FbdFunctionBlock;
                    b.AddFbToVariableManager(VariableManager);
                }
                else if (elem is FBDFunction)
                {
                    var b = elem as FBDFunction;
                    b.AddFbToVariableManager(VariableManager);
                }
            }
        }
        /*
        public void AssignExecOrderId()
        {
            //      foreach (
            bKCALLinksVisible = false;
            FbdElementCollection independentElemCollection = getInputElements();
            foreach (FbdElement elem in Elements)
                if (elem is FbdFunctionFunctionBlockBase)
                {
                    elem.ExecutionOrderId = -1;
                    elem.CodeAdded = false;
                }
            foreach (FbdElement elem in independentElemCollection)
                if (elem is FbdFunctionFunctionBlockBase &&
                    elem.ExecutionOrderId < 0)
                {
                    elem.ExecutionOrderId = getExecId();
                }
            FbdElementCollection newDepenentElems = getDependentElements(independentElemCollection);

            var dependentElemCollection = new FbdElementCollection {independentElemCollection, newDepenentElems};
            while (newDepenentElems.Count > 0)
            {
                foreach (FbdElement elem in dependentElemCollection)
                    if (elem is FbdFunctionFunctionBlockBase)
                    {
                        //   if (elem.CodeAdded)
                        if (elem.ExecutionOrderId >= 0)
                            continue;
                        if (elem is FbdFunctionFunctionBlockBase)
                        {
                            var blockElem = (FbdFunctionFunctionBlockBase) elem;
                            if (elem is FBDInputVariable)
                                continue;
                            blockElem.ExecutionOrderId = getExecId();
                        }
                    }
                newDepenentElems = getDependentElements(dependentElemCollection);
                dependentElemCollection.Add(newDepenentElems);
            }
            bKCALLinksVisible = true;
        }
        */
        public FbdElement getFbdElement(SourceCodeLocation sourceCodeLocation)
        {
            foreach (Mapping m in FBD_STMapping)
            {
                if (m.GeneratedCodeLocation.IsInside(sourceCodeLocation))
                    return m.ProgrammingToolsElement as FbdElement;
            }
            return null;
        }
        
        private bool ExcOrderAssigned()
        {
            foreach (FbdElement e in elements)
                if (e.ExecutionOrderId < 0)
                    return false;
            return true;
        }

        public string getCode()
        {
            string HeaderSTCode;
            InitElementsForCodeGen();
            string codeBody = "";
            if (VariableManager.Pou.PouType != PouType.Function)
            {
                HeaderSTCode = "Function_block " + VariableManager.Pou.SingleName + "\r\n";
            }
            else
            {
                HeaderSTCode = VariableManager.Pou.PouType + " " + VariableManager.Pou.SingleName + ":" +
                               VariableManager.ReturnType.Name + "\r\n";
            }
            string code = HeaderSTCode;
            var sl = new StringList {Text = HeaderSTCode};

            RemoveBlockInstances(VariableManager);
            AddBlockInstances(VariableManager);
            string variableManagerCode = getVariableManagerCode();
            sl.Text = variableManagerCode;

            string LatchVariableCode = getLatchVariableCode();
            code += LatchVariableCode;

            string FBInstanceVariableCode = getFBInstanceCode();
            sl.Text = FBInstanceVariableCode;

            code += FBInstanceVariableCode;

            sl.Text = code;
            int curLineNo = sl.Count;
            try
            {

                var externalVarCode = "";
                var dataVarSnapInCode = "";
                var dataVarSnapOutCode = "";
                var dataVarSnapInToInternalCode = "";
                var dataVarSnapOutFromInternalCode = "";
                foreach (DataVariable dataVariable in variableManager.DataVars)
                    if (dataVariable.RelatedVariable != null)
                    {
                        
                        if (dataVariable.ReadWriteType == ParamReadWriteType.Read || dataVariable.ReadWriteType == ParamReadWriteType.ReadWrite)
                        {
                            dataVarSnapInToInternalCode += dataVariable.RelatedVariable.Name + " = " + dataVariable.Name + ";";
                        }
                        if (dataVariable.ReadWriteType == ParamReadWriteType.Write || dataVariable.ReadWriteType == ParamReadWriteType.ReadWrite)
                        {
                            dataVarSnapOutCode += dataVariable.Name + " = " + dataVariable.RelatedVariable.Name + ";";
                        }
                    }
                foreach (FbdElement fbdElement in Elements)
                    if (fbdElement is FBDExternalVariable)
                    {
                        {
                            try
                            {
                                var fbdExternVar = fbdElement as FBDExternalVariable;
                                getExternalVarCode(fbdExternVar, ref externalVarCode);
                            }
                            catch (Exception e)
                            {
                                MainManager.WriteError(e);
                            }
                        }
                    }
                if (!string.IsNullOrEmpty(externalVarCode))
                    externalVarCode = "^asm " + externalVarCode + "asm_end^;\r\n";
                
               
                
                

                codeBody += externalVarCode;
                codeBody += dataVarSnapInCode ;
            //    for (int i = 0; i < Elements.Count; i++)  //add miryousefi for execution order test
                {
                    foreach (FbdElement elem in Elements) //changing sortedElements to Elements
                        if ((elem is FbdFunctionFunctionBlockBase ||
                             elem is FBDOutputVariable ||
                             elem is FBDOutputExpression ||
                             (elem is FBDExternalVariable && ((FBDExternalVariable)elem).InputPin.InputLink != null) ||
                             (elem is FBDLocalVariable && (elem).ConnectedLHSPins.Count > 0)) ||
                             (elem is FBDDataVariable && ((FBDDataVariable)elem).InputPin.InputLink != null) ||
                            (elem is FBDTempVariable && (elem).ConnectedLHSPins.Count > 0) &&
                            !elem.CodeAdded) // ke 850919
                        {
                            try

                            {
                               // if (elem.ExecutionOrderId == i) //add miryousefi for execution order test
                                {
                                    string elemcode = elem.GetSTCode(curLineNo, 0 /*curColNo*/);
                                    codeBody += elemcode;
                                }
                                //sl = new StringList();
                                //sl.Text = elemcode;
                                //curLineNo += sl.Count;
                            }
                            catch (Exception e)
                            {
                                MainManager.WriteError(e);
                            }
                        }
                }
                codeBody += dataVarSnapOutCode;

                if (VariableManager.Pou.PouType != PouType.Function)
                {
                    code += codeBody + "end_Function_block";
                }
                else
                {
                    code += codeBody + "end_" + VariableManager.Pou.PouType;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return code;
        }

        internal static void getExternalVarCode(FBDExternalVariable fbdExternalVar, ref string ExternalVarCode)
        {
            ExternalVariable externalVariable = fbdExternalVar.ExternalVariable;
            GetExternalVarCode(externalVariable,ref ExternalVarCode);

//                        b1->Parameters["+fbdExternalVar.Variable.RelativeIndex+"]))->SubIndex
//                        "if(((IOParam_Float *)( b1->Parameters["+fbdExternalVar.Variable.RelativeIndex+"]))->SubIndex.Value < 3.4 )                                                                        
        }

        //internal static void getDataVarCode(FBDDataVariable fbdDataVar, ref string dataSnapInCode,ref string dataSnapOutCode)
        //{
        //    DataVariable dataVariable = fbdDataVar.DataVariable;
        //     GetDataVarCode(dataVariable, ref dataSnapInCode,ref dataSnapOutCode);

        //    //                        b1->Parameters["+fbdExternalVar.Variable.RelativeIndex+"]))->SubIndex
        //    //                        "if(((IOParam_Float *)( b1->Parameters["+fbdExternalVar.Variable.RelativeIndex+"]))->SubIndex.Value < 3.4 )                                                                        
        //}

        public static void GetExternalVarCode(ExternalVariable externalVariable,ref string ExternalVarCode)
        {

            if (ExternalVarCode == null)
                ExternalVarCode = "";
            if (externalVariable.ResultFuncionBlock == null || externalVariable.RelativeIndex < 0 ||
                externalVariable.RelativeIndex > 5000)
                return;
            var atNL = ""; // "@nl";
            //  ExternalVarCode += "";
            //ExternalVarCode = "printf(\"		" + this.BodyFBD.PouBase.Name + " Run\");" + atNL;
            ExternalVarCode += "if (blockManager !=NULL) {" + atNL;
            //ExternalVarCode += "printf(\"		blockManager !=NULL       " + atNL;

            var tagLength32 = externalVariable.ResultFuncionBlock.BlockTag;
            tagLength32 += "                                ".Substring(0,
                                                                        32 -
                                                                        externalVariable.ResultFuncionBlock.BlockTag.Length);
            ExternalVarCode += "Block *b1 = blockManager->GetBlockPtrByTag(" +
                               externalVariable.ResultFuncionBlock.Pou.DDItemID + ",\"" + tagLength32 + "\");" + atNL;
            ExternalVarCode += "if( b1 != NULL )" + atNL;
            ExternalVarCode += "{" + atNL;
            //ExternalVarCode += fbdExternalVar.Name + " = b1->Parameters[" +
            //                   fbdExternalVar.Variable.RelativeIndex + "]))->SubIndex;";
            var paramVarName = "param_" + externalVariable.Name;

            var resVar = externalVariable.ResultVariable;
            if (resVar != null)
                ExternalVarCode += "Parameter* " + paramVarName + " =b1->Parameters[" + resVar.RelativeIndex + "];" + atNL;
            else
            {
                Builder.CodeGenerator.CodeGenerator.ShowMessageBox(
                    "paramVarName: \"" + externalVariable.Expression + "\" Result Variable not found",
                    "ExternalVariable Validation", System.Windows.Forms.MessageBoxButtons.OK);
            }

            var extVarFFType = externalVariable. /*Variable*/ResultExternVariable.Type.SourceDT.GetLeafType();
            var ffbBaseType = extVarFFType.CodeGenName;
            //if (!ffbBaseType.StartsWith("DS"))
            ffbBaseType = GeneratedCodeTypeManager.CMappedType(ffbBaseType);
            extVarFFType = TypeManager.Instance.GetDataType(ffbBaseType);

            var extFFVarBaseType = extVarFFType.BaseType;
            var ffSubIndexPart = "";
            if (extFFVarBaseType is Struct)
            {
                var extTypeStruct = extFFVarBaseType as Struct;
                if (extTypeStruct.Fields["SubIndex"] != null)
                {
                    ffSubIndexPart = "->SubIndex";
                }
            }
            var ffFieldSep = string.IsNullOrEmpty(ffSubIndexPart) ? "->" : ".";

            var paramCastName = externalVariable.Name + "_" + ffbBaseType;
            ExternalVarCode += ffbBaseType + "* " + paramCastName + " = (" + ffbBaseType + "*) " + paramVarName
                               /*fbdExternalVar.Name*/+ ";" + atNL;

            var subIndexPart = "";
            if (externalVariable.ReadWriteType == ParamReadWriteType.Write)
            {
                if (string.IsNullOrEmpty(externalVariable.FieldName))
                {
                    var t = externalVariable.Type.SourceDT.GetLeafType().BaseType;
                    if (t is Struct)
                    {
                        var extTypeStruct = t as Struct;
                        if (extTypeStruct.Fields["SubIndex"] != null)
                        {
                            subIndexPart = "->SubIndex";
                        }
                    }
                    ExternalVarCode += paramCastName + ffSubIndexPart + "= " + externalVariable.Name + subIndexPart + ";" + atNL;
                }
                else
                {
                    var v = externalVariable.ResultVariable;
                    var t = v.Type.SourceDT.GetLeafType().BaseType;
                    if (t is Struct)
                    {
                        var extTypeStruct = t as Struct;
                        if (extTypeStruct.Fields["SubIndex"] != null)
                        {
                            subIndexPart = "->SubIndex";
                        }
                    }


                    if ( /*fbdExternalVar.ExternalVariable*/v.TypeName == "DS66_Flexible")
                        ExternalVarCode += "if (" + externalVariable.Name + ") " + paramCastName + ffSubIndexPart +ffFieldSep+
                                           externalVariable.FieldName + "= 1" + "; else " + paramCastName + ffSubIndexPart + ffFieldSep +
                                           externalVariable.FieldName + "=0;" + atNL;
                    else
                    {

                        ExternalVarCode += paramCastName + ffSubIndexPart + ffFieldSep + externalVariable.FieldName + "= " +
                                           externalVariable.Name + subIndexPart + ";" + atNL;
                    }
                }
            }
            else //Its a Read External Variable
            {
                if (string.IsNullOrEmpty(externalVariable.FieldName))
                {
                    ExternalVarCode += externalVariable.Name + "= " + paramCastName + ffSubIndexPart + ";" + atNL;
                }
                else
                {
                    if ( /*fbdExternalVar.ExternalVariable*/externalVariable.ResultVariable.TypeName == "DS66_Flexible")
                        ExternalVarCode += externalVariable.Name + "= " + paramCastName + ffSubIndexPart + ffFieldSep +
                                           externalVariable.FieldName + subIndexPart + "!=0;" + atNL;
                    else
                    {
                        ExternalVarCode += externalVariable.Name + "= " + paramCastName + ffSubIndexPart + ffFieldSep +
                                           externalVariable.FieldName + subIndexPart + ";" + atNL;

                    }
                }
            }

            ExternalVarCode += "}" + atNL;
            ExternalVarCode += "}/*blockManager!=null condition*/" + atNL;
        }

        public static void GetDataVarCode(DataVariable dataVariable, ref string snapInDataVarCode, ref string snapOutDataVarCode)
        {

            try
            {
                if (dataVariable.Name.ToLower() == "description" ||
                    dataVariable.Name.ToLower() == "descriptiondata")
                    return;
                if (dataVariable.TypeName.ToLower() == "string")
                    return;
                if (snapInDataVarCode == null)
                    snapInDataVarCode = "";
                if (snapOutDataVarCode == null)
                    snapOutDataVarCode = "";
                if (dataVariable.DataAddress < 0 && dataVariable.DataRelativeAddress<0)
                {
                    MainManager.WriteError("Invalid address for Data Variable \"" + dataVariable.Name + "\"");
                    return;
                }
                var atNL = ""; // "@nl";

                var extVarFFType = dataVariable. /*Variable*/Type.SourceDT.GetLeafType();
                
                var ffbBaseType = extVarFFType.BaseType.GetRefrenceCode();
                
                if (dataVariable.ReadWriteType == ParamReadWriteType.Read || dataVariable.ReadWriteType == ParamReadWriteType.ReadWrite)
                {
                    string newCode = "";
                    if (dataVariable.DataAddress>=0)
                        newCode = dataVariable.RefferenceName + "= *(" + ffbBaseType + "*) (MB_Register+ " + dataVariable.DataEffectiveAddress + ") ;";
                    if (dataVariable.DataRelativeAddress >= 0)
                        newCode = dataVariable.RefferenceName + "= *(" + ffbBaseType + "*) (MB_Register + StartDataAddress +" + dataVariable.DataRelativeAddress + ") ;";
                    snapInDataVarCode += newCode;
                    //(*(MB_Register + 8))
                }
                if (dataVariable.ReadWriteType == ParamReadWriteType.Write || dataVariable.ReadWriteType == ParamReadWriteType.ReadWrite)
                {
                    if (dataVariable.DataAddress > 0)
                        snapOutDataVarCode += "* (" + ffbBaseType + " *) (MB_Register+ " + dataVariable.DataEffectiveAddress + ") = " + dataVariable.RefferenceName + ";";
                    else if (dataVariable.DataRelativeAddress >= 0)
                        snapOutDataVarCode += " *(" + ffbBaseType + " *) (MB_Register+StartDataAddress +" + dataVariable.DataRelativeAddress + ") = " + dataVariable.RefferenceName + ";";

                }

                //if (!ffbBaseType.StartsWith("DS"))
                // ffbBaseType = GeneratedCodeTypeManager.CMappedType(ffbBaseType);
                //  extVarFFType = TypeManager.Instance.GetDataType(ffbBaseType);

                //   var extFFVarBaseType = extVarFFType.BaseType;
                //var ffSubIndexPart = "";
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public string GetNewBlockTag(string blockType)
        {
            return GetNewBlockTag(blockType, null);
        }

        public string GetNewBlockTag(string blockType, FbdDeviceBlock byPassElem)
        {
            return GetNewBlockName(blockType, byPassElem, NamingElementType.FunctionBlock);
        }

        public string GetNewBlockName(string blockType, FbdFunctionFunctionBlockBase byPassElem, NamingElementType namingElemType)
        {
            try
            {
                var pou = bodyFBD.PouBase;
                if (pou != null)
                {
                    var mgr = pou.NameManager;
                    var names = MainManager.Instance.ProjectExplorerTree.XmlTreeView.NameManager.NodeNamesList;
                    if(mgr is FFBNameManager)
                        names.AddRange(NameManagerBase.ConvertToArray(((FFBNameManager)mgr).VariableNames));

                    if (pou.UserDefined)
                    {
                        var pouVarNames = variableManager.LinearVariables.NamesToLower;

                        names.AddRange(pouVarNames);
                    }
                    string newName;
                    string conflictStr;
                    do
                    {
                        newName = pou.NameManager.GetNewName(namingElemType, blockType, names);
                    }
                    while (newName != null && BlockTagExists(byPassElem.ManIdDevId, newName, byPassElem, out conflictStr));

                    return newName;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        public string GetNewFunctionResultVarName(string blockType, FbdFunctionBlock byPassElem)
        {
            return GetNewBlockName(blockType, byPassElem, NamingElementType.Function);
        }

        public bool IsMultiLevelDependentTo(FbdElement source, FbdElement dest, ref FbdElementCollection pathNodes,
                                            ref ArrayList PathPinNames)
        {
            try
            {
                string PinName;
                var sourceTag = "";
                var destTag = "";
                if (source is FBDFunction)
                    sourceTag = (source as FBDFunction).BlockTag;
                if (dest is FBDFunction)
                    destTag = (dest as FBDFunction).BlockTag;
                if (source.LeftConnectedTo(dest))
                {
                    pathNodes.Add(dest);
                    if (source is FbdFunctionFunctionBlockBase)
                    {
                        var sourceBlock = source as FbdFunctionFunctionBlockBase;
                        PinName = sourceBlock.getOutgoingPinNameTo(dest);
                        PathPinNames.Add(PinName);
                    }
                    return true;
                }
                FbdElementCollection dependentElemCollection = getDependentElements(source);
                if (dependentElemCollection.Count > 0)
                {
                    //				GoElementCollection tempPathNodes = new GoElementCollection();
                    //				ArrayList tempPathPinNames = new ArrayList();
                    foreach (FbdElement elem in dependentElemCollection)
                    {
                        if (!(elem is FBDFunction) ||
                            !source.LeftConnectedTo(elem, out PinName)
                            || pathNodes.Contains(elem))
                            continue; //this is not happening at all
                        //					tempPathNodes.Clear();
                        //					tempPathPinNames.Add(pathNodes);
                        //					tempPathNodes.Add(elem);
                        //					tempPathPinNames.Clear();
                        //					tempPathPinNames.Add(ParameterName);
                        //if (((FBDFunction) elem).ShouldUseTempVar)
                        //    continue;
                        //pathNodes.Add(elem);
                        //PathPinNames.Add(ParameterName);
                        //if (IsMultiLevelDependentTo(elem, dest, ref pathNodes, ref PathPinNames))
                        //    return true;
                        //pathNodes.RemoveAt(pathNodes.Count - 1);
                        //PathPinNames.RemoveAt(PathPinNames.Count - 1);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return false;
        }

        internal FBDElementBase getElement(int localId, string formalParameter)
        {
            FbdElement elem = getBlock(localId);
            if (elem == null)
                return null;
            if (elem.LocalId == localId)
            {
                if (string.IsNullOrEmpty(formalParameter))
                    return elem;
                if (elem is FbdFunctionFunctionBlockBase)
                    return ((FbdFunctionFunctionBlockBase) elem).getPinByName(formalParameter);
            }
            return null;
        }

        internal List<FbdFunctionFunctionBlockBase> Blocks
        {
            get
            {
                var res = new List<FbdFunctionFunctionBlockBase>();
                foreach (FBDElementBase elem in Elements)
                    if (elem is FbdFunctionFunctionBlockBase)
                        res.Add((FbdFunctionFunctionBlockBase) elem);
                return res;
            }
        }
        internal List<FbdElement> ExecutableOrderElements
        {
            get
            {
                var res = new List<FbdElement>();
                foreach (FBDElementBase elem in Elements)
                    if (elem is FbdFunctionFunctionBlockBase || elem is FBDVariable || elem is FBDExpression)
                        res.Add((FbdElement)elem);
                return res;
            }
        }

        internal List<FbdFunctionBlock> FunctionBlocks
        {
            get
            {
                var res = new List<FbdFunctionBlock>();
                foreach (FBDElementBase elem in Elements)
                    if (elem is FbdFunctionBlock)
                        res.Add((FbdFunctionBlock) elem);
                    //else if (elem is Composite.CompositeBlock)
                    //{
                    //    var comElem = (Composite.CompositeBlock)elem;
                    //    res.AddRange(comElem.SubBlocks);
                    //}
                return res;
            }
        }


        internal FbdElement getBlock(int localId)
        {
            foreach (FBDElementBase elem in Elements)
                if (elem is FbdElement)
                    if (elem.LocalId == localId)
                        return (FbdElement) elem;
            return null;
        }

        internal FbdElement getBlock(Guid guid)
        {
            foreach (FBDElementBase elem in Elements)
                if (elem is FbdFunctionBlock)
                {
                    var fb = elem as FbdFunctionBlock;

                    if (string.Equals(fb.Guid , guid.ToString(),StringComparison.InvariantCultureIgnoreCase))
                        return fb;
                }
            return null;
        }

        internal FBDFunction getFunction(string functionResultVarName)
        {
            foreach (FBDElementBase elem in Elements)
                if (elem is FBDFunction)
                {
                    var func = (FBDFunction) elem;
                    if (string.Equals(((FBDFunction) elem).ResultVariableName, functionResultVarName,
                                      StringComparison.CurrentCultureIgnoreCase))
                        return func;
                }
            return null;
        }

        internal FbdFunctionFunctionBlockBase getBlock(string BlockTag)
        {
            if (!string.IsNullOrEmpty(BlockTag))
                foreach (FBDElementBase elem in Elements)
                    if (elem is FbdFunctionBlock)
                    {
                        var fb = elem as FbdFunctionBlock;
                        //if (fb.BlockTag != null && fb.BlockTag.ToLower() == BlockTag.ToLower())
                        if (string.Equals(fb.BlockTag, BlockTag, StringComparison.OrdinalIgnoreCase))                            
                            return fb;
                    }
            return null;
        }

        internal FbdFunctionBlock getBlock(string blockTag, string deviceTag)
        {
            if (!string.IsNullOrEmpty(blockTag))
                foreach (FBDElementBase elem in Elements)
                {
                    var fb = elem as FbdFunctionBlock;
                    //if (fb != null && fb.BlockTag != null && fb.BlockTag.ToLower() == blockTag.ToLower() && fb.DeviceName.ToLower() == deviceTag.ToLower())
                    if (fb != null && string.Equals(fb.BlockTag, blockTag, StringComparison.OrdinalIgnoreCase) && string.Equals(fb.DeviceName, deviceTag, StringComparison.CurrentCultureIgnoreCase))
                        return fb;
                }
            return null;
        }

        internal FbdFunctionBlock getBlockByGuid(string guid)
        {
            if (!string.IsNullOrEmpty(guid))
                foreach (FBDElementBase elem in Elements)
                    if (elem is FbdFunctionBlock)
                    {
                        var fb = elem as FbdFunctionBlock;
                        if (string.Equals(guid,fb.Guid,StringComparison.InvariantCultureIgnoreCase))
                            return fb;
                    }
            return null;
        }

        public List<FbdLink> FbdLinks
        {
            get
            {
                var res = new List<FbdLink>();
                foreach (FbdElement fbdElement in elements)
                {
                    res.AddRange(fbdElement.FbdInputLinks);
                }
                return res;
            }
        }
        private void AssignPinToLinksAfterLoad()
        {
            var myList = new List<FbdLink>();

            foreach (FbdElement elem in elements)
            {
                myList.AddRange(elem.FbdInputLinks);
            }

            foreach (FbdLink link in myList)
            {
                foreach (FbdElement fbElements in elements)
                {
            //        var fbElements = getElement(link.RefLocalId, link.FormalParameter);
                    if (fbElements.LocalId == link.RefLocalId)//fbElements!=null)/
                    {
                        if (fbElements is FBDNonBlockElelemnt)
                        {
                            link.SourceConnection = (fbElements as FBDNonBlockElelemnt).OutputPin;
                            break;
                        }
                        if (fbElements is FbdFunctionFunctionBlockBase)
                        {
                            foreach (FbdOutputPin pin in (fbElements as FbdFunctionFunctionBlockBase).OutputPins)
                            {
                                if (pin.Name == link.FormalParameter)
                                {
                                    link.SourceConnection = pin;
                                    break;
                                }
                            }
                        }
                    }
                }
                if (link.SourceConnection == null)
                {
                    link.DestinationConnection.InputLink = null;
                }
            }
        }

        public void UpdateFunctionResultVariableTypes()
        {
            foreach (var elem in elements)
                if (elem is FBDFunction)
                {
                    var func = (FBDFunction) elem;
                    func.ResultVariable.TypeName = func.ActualOutputType;
                    BlockDepository.PropagateRetypeVariableToBlockInstance(ParentBody.PouBase.DisplayName,
                                                                           func.ResultVariable,
                                                                           func.ResultVariable.TypeName);
                }
        }

        #region Save & Load

        private Object LoadElement(XmlNode Node,out string fbTypeName)
        {
            string NodeName = Node.Name.ToUpper();
            fbTypeName = "";
            try
            {
                switch (NodeName)
                {
                    case "FarineFBDDocument":
                        if (VariableManager.Pou != null)
                        {
                            VariableManager.Pou.PouType = FarinehConvert.StringToPOUType(Node.Attributes[0].Value);
                            VariableManager.Pou.Name = Node.Attributes[1].Value;
                            VariableManager.Pou.Name = Node.Attributes[1].Value;
                        }
                        break;
                    case "BLOCK":
                        try
                        {
                            string typeName = Node.Attributes.GetNamedItem("typeName").Value;
                            fbTypeName = typeName;
                            PouType pouType = PouType.None;
                            if (Node.Attributes.GetNamedItem("pouType") != null &&
                                !string.IsNullOrEmpty(Node.Attributes.GetNamedItem("pouType").Value))
                            {
                                string pt = Node.Attributes.GetNamedItem("pouType").Value;

                                pouType = (PouType) Enum.Parse(typeof (PouType), pt);
                            }

                            if (pouType == PouType.Function ||
                                BlockDepository.Instance.FunctionDepository[typeName] != null)
                                return FBDFunction.Load(this, Node);
                            return FbdFunctionBlock.Load(this, Node);
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                        return null;
                   
                    case "INVARIABLE":
                    case "OUTVARIABLE":
                    case "INOUTVARIABLE":
                    case "LOCALVARIABLE":
                    case "EXTERNALVARIABLE":
                    case "MODBUSVARIABLE":
                    case "DATAVARIABLE":
                        {
                            if (Node.Attributes.GetNamedItem("expression") == null ||
                                Node.Attributes.GetNamedItem("expression").Value == null)
                            {
                                return null;
                            }
                            return FBDVariable.Load(null, Node);
                        }
                    case "LABEL":
                        {
                            return FBDLabel.Load(this, Node);
                        }
                    case "TEXT":
                        {
                            return FBDText.Load(this, Node);
                        }
                    case "JUMP":
                        {
                            return FBDJump.Load(this, Node);
                        }
                    case "RETURN":
                        {
                            return FBDReturn.Load(this, Node);
                        }
                    case "INPUTEXPRESSION":
                    case "OUTPUTEXPRESSION":
                        {
                            if (Node.Name == "inputexpression")
                                return FBDInputExpression.Load(null, Node);
                            return FBDOutputExpression.Load(null, Node);
                        }
                    default:
                        return null;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }
        private static List<string> GetNodeDependentPous(XmlNode Node)
        {
            var res = new List<string>();
            string NodeName = Node.Name.ToUpper();
            try
            {
                switch (NodeName)
                {
                    case "BLOCK":
                        try
                        {
                            string typeName = Node.Attributes.GetNamedItem("typeName").Value;
                            res.Add(typeName);
                            //PouType pouType = PouType.None;
                            //if (Node.Attributes.GetNamedItem("pouType") != null &&
                            //    !string.IsNullOrEmpty(Node.Attributes.GetNamedItem("pouType").Value))
                            //{
                            //    string pt = Node.Attributes.GetNamedItem("pouType").Value;

                            //    pouType = (PouType) Enum.Parse(typeof (PouType), pt);
                            //}

                            //if (pouType == PouType.Function ||
                            //    BlockDepository.Instance.FunctionDepository[typeName] != null)
                            //    return FBDFunction.Load(this, Node);
                            //return FbdFunctionBlock.Load(this, Node);
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                        return null;
                    //case "INPUTEXPRESSION":
                    //case "OUTPUTEXPRESSION":
                    //    {
                    //        if (Node.Name == "inputexpression")
                    //            return FBDInputExpression.Load(null, Node);
                    //        return FBDOutputExpression.Load(null, Node);
                    //    }
                    default:
                        return null;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        public static PointF LoadPoint(XmlNode Node)
        {
            var result = new PointF();
            try
            {
                result =
                    new PointF(float.Parse(Node.Attributes.GetNamedItem("x").Value),
                               float.Parse(Node.Attributes.GetNamedItem("y").Value));
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return result;
        }

        public static void SavePoint(XmlDocument doc, XmlElement node, PointF position)
        {
            XmlElement newNode = doc.CreateElement("Position");
            XmlHandler.AddAttribute(doc, newNode, "x", position.X.ToString());
            XmlHandler.AddAttribute(doc, newNode, "y", position.Y.ToString());
            node.AppendChild(newNode);
        }

        public void StoreTo(XmlDocument doc, XmlElement node)
        {
            XmlHandler.AddAttribute(doc, node, "IOPinsView", IOPinViewableText.ToString());
            foreach (FbdElement element in Elements)
            {
                element.Save(doc, node);
            }
        }

        public static List<string> GetDepenentPous(XmlNode node)
        {
            var dependentPous = new List<string>();
            try
            {
                foreach (XmlNode child in node)
                {
                    try
                    {
                        var r = GetDepenentPous(child);
                        foreach (string dependentPouName in r)
                        if (dependentPous.IndexOf(dependentPouName)<0)
                        {
                            dependentPous.Add(dependentPouName);
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return dependentPous;
        }
        public FbdElementCollection LoadElements(XmlNode node)
        {            
            Elements = new FbdElementCollection();
            try
            {
                if (node.Attributes.GetNamedItem("IOPinsView") != null)
                    IOPinViewableText =
                        (IOPinViewableText)
                        Enum.Parse(typeof (IOPinViewableText), node.Attributes.GetNamedItem("IOPinsView").Value);

                foreach (XmlNode child in node)
                {
                    try
                    {
                        string fbTypeName;
                        object o = LoadElement(child,out fbTypeName);
                        if(o is FbdFunctionFunctionBlockBase)
                        {
                            var fb = o as FbdFunctionFunctionBlockBase;
                            if (fb.Pou != null && fbTypeName != fb.Pou.Name && string.Equals(fbTypeName, fb.Pou.DisplayName, StringComparison.CurrentCultureIgnoreCase))
                                MainManager.SetShouldForceSaveForCompatibility(true, fb);
                        }
                        if (o is FbdElement)
                        {
                            Elements.Add((FbdElement) o);
                            bodyFBD.PouBase.NameManager.AddElement(o);
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }

                foreach (FbdElement elem in Elements)
                    try
                    {
                         elem.AttachTo(this, AttachType.LoadElement);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                AssignPinToLinksAfterLoad();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return Elements;
        }

        #endregion

        #endregion

        #region Constructores

        public Fbd(VariableManager vm, BodyFbd bodyFBD)
        {
            this.bodyFBD = bodyFBD;
            VariableManager = vm;
            bKCALLinksVisible = true;
            //          parser = new ExpressionParser(VariableManager);
        }

        #endregion

        internal bool BlockTagExists(string manIdDevId,string value, FbdElement ByPassElem)
        {
            string s;
            return BlockTagExists(manIdDevId, value, ByPassElem, out s);
        }

        internal bool BlockTagExists(string ManIDDevId ,string blockTag, FbdElement ByPassElem, out string conflictingPouName)
        {
            conflictingPouName = "";
            if (MainManager.Loading)
                return false;

            try
            {
                PouBase pou;
                if ((pou = BodyFBD.PouBase) != null && pou.NameManager != null)
                {
                    var manager = pou.NameManager;
                    var found = manager.GetElement(blockTag.ToLowerInvariant());
                    if (found is FbdFunctionBlock)
                    {
                        var fb = found as FbdFunctionBlock;
                    }
                    if (found != null && found.GetHashCode() != ByPassElem.GetHashCode()&& (!(found is FbdFunctionBlock)|| string.IsNullOrEmpty(ManIDDevId)||((FbdFunctionBlock)found).DeployedOnDevice==null))
                    {
                        conflictingPouName = pou.Name +
                                              (!(bodyFBD.Parent is PouBase) ? ("." + bodyFBD.Parent.Name) : "") + "." +
                                              blockTag;
                        return true;
                    }
                }

                /* foreach (var o in elements)
                    if (o is FbdFunctionFunctionBlockBase) //is  FbdFunctionBlock) //ke
                    {
                        var bl = (FbdFunctionFunctionBlockBase) o;
                        if (bl != ByPassElem &&
                            (!string.IsNullOrEmpty(bl.BlockTag) &&
                             string.Equals(bl.BlockTag, blockTag, StringComparison.CurrentCultureIgnoreCase)))
                        {
                            conflictingPouName = bodyFBD.PouBase.Name +
                                                 (!(bodyFBD.Parent is PouBase) ? ("." + bodyFBD.Parent.Name) : "") + "." +
                                                 blockTag;
                            return true;
                        }
                    }*/
                return false;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return true;
        }

        internal bool VariableIsAssignedElsewhere(FBDVariable fbdVar)
        {
            foreach (FbdElement e in Elements)
                if (e is FBDInternalVariable /*|| e is FBDInoutVariable*/)
                {
                    var internalVar = (FBDInternalVariable) e;
                    if (internalVar != fbdVar && fbdVar.Name.ToLower() == internalVar.Name.ToLower())
                    {
                        if (internalVar.InputPin.InputLink != null)
                            return true;
                    }
                }
            return false;
        }


        public override void AddError(string errrorDesc)
        {
            AddError(new FBDErrorElement(errrorDesc, bodyFBD));
        }

        public override bool Check()
        {
            var er = new ErrorElementCollection();
            return CheckFBD(er);
        }

        public override void HitActive(FbdFunctionBlock fbInstance)
        {
        }

        public override void HitInactive()
        {
        }

        public override void RemoveActive_Inacitve()
        {
        }

        public void DoBeforeDelete()
        {
            foreach (FbdElement element in elements)
            {
                element.DoBeforeDelete();
            }
        }

        public void ImportAllHMIExportedNodesFromDal()
        {
           
        }

        public void PreDispose()
        {
            foreach (FBDElementBase fbdElementBase in Elements)
            {
                fbdElementBase.PreDispose();
            }
            foreach (FbdLink fbdLink in FbdLinks)
            {
                fbdLink.PreDispose();
            }
        }
    }
}

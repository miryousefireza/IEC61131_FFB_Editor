using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.Xml;
using DXS.PCE.Builder.Compiler;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.HSENetwork;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.FFB.Ladder
{
    public class NumberInputFunctionEditor : UITypeEditor
    {
        private ListBox counter = new ListBox();

        private IWindowsFormsEditorService wfes;

        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.DropDown;
        }

        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            wfes = provider.GetService(
                       typeof (IWindowsFormsEditorService)) as
                   IWindowsFormsEditorService;

            if (wfes != null)
            {
                var _TLDFunction = (LDFunction) context.Instance;

                counter.DoubleClick += CounterControlClose;
                counter.Click += CounterControlClose;
                counter.ScrollAlwaysVisible = true;
                PouBase functionProperty =
                    BlockDepository.Instance.FunctionDepository[_TLDFunction.PouType];


                if (functionProperty != null && functionProperty.VariableInput)
                {
                    counter.Enabled = true;
                    var maxInputCount = Math.Min(functionProperty.MaxInputCount, 32);
                    for (int i = 2; i <= maxInputCount; i++)
                        counter.Items.Add(i);

                    wfes.DropDownControl(counter);
                }
                else
                    counter.Enabled = false;

                if (counter.SelectedItem != null)
                    value = counter.SelectedItem;
            }

            return Convert.ToInt32(value);
        }

        private void CounterControlClose(object sender, EventArgs e)
        {
            if (wfes != null)
                wfes.CloseDropDown();
        }
    }

    public class FunctionTypeConverter : StringConverter
    {
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }

        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            return true;
        }

        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
        {
            var temp = new ArrayList();
            foreach (PouBase function in BlockDepository.Instance.FunctionDepository.Functions)
            {
                if(!temp.Contains(function.DisplayName))
                    temp.Add(function.DisplayName);
            }
            return new StandardValuesCollection
                (temp.ToArray());
        }
    }

    /// <summary>
    /// Function visual element
    /// </summary>
    [Serializable]
    public class LDFunction : LDFunction_FunctionBlockBase
    {
        private static readonly Hashtable functionTypes;

        #region Constructor

        static LDFunction()
        {
            functionTypes = new Hashtable();

            var file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                        "Resources",
                        "Configuration",
                        "LDFunctionCategories.xml");
            try
            {
                if (File.Exists(file))
                {
                    var funcsFile = new XmlDocument();
                    funcsFile.Load(file);
//                    XmlElement categories = XMLReader.GetElementByTagName(funcsFile, "categories");
                    XmlElement categories = funcsFile.GetElementsByTagName("categories")[0] as XmlElement;
                    if (categories != null)
                        foreach (XmlNode cat in categories)
                        {
                            if (!(cat is XmlElement))
                                continue;
                            var funcs = new List<string>();
                            var catName = GetAttribueValueByName((XmlElement)cat, "name");
                            foreach (XmlNode func in cat.ChildNodes)
                            {
                                if (!(func is XmlElement))
                                    continue;
                                var funcName = GetAttribueValueByName((XmlElement)func, "name");
                                if (!string.IsNullOrEmpty(funcName))
                                    funcs.Add(funcName);
                            }
                            functionTypes.Add(catName, funcs);
                        }
                }
                else
                {
                    var msg = file + " not found! you may have problems building Ladders";
                    MessageBox.Show(msg);
                    MainManager.WriteError("LDFunction:"+ msg);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError("LDFunction", e);
            }
        }

        private static string GetAttribueValueByName(XmlElement node, string attrName)
        {
            if (node.Attributes != null)
            {
                XmlNode attr = node.Attributes.GetNamedItem(attrName);
                if (attr != null && attr.Name.Equals(attrName))
                {
                    return attr.Value;
                }
            }
            if (node.ChildNodes != null && node.ChildNodes.Count > 0)
                foreach (object element in node.ChildNodes)
                {
                    if (!(element is XmlElement))
                        continue;

                    string res = GetAttribueValueByName((XmlElement)element, attrName);
                    if (res != null)
                        return res;
                }

            return null;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        public LDFunction(Ladder ladder)
            : base(ladder)
        {
            AddFunctionReturnPin();
            Output.Tag = "";
            ElementType = LadderElementType.Function;
        }

        internal void AddFunctionReturnPin()
        {
            var functionResult = new LDPin(ParamDirection.OutPut, PouType,"",Function.ReturnType.Name) {Name = PouType};
            AddOutput(functionResult);
        }

        #endregion

        #region Properties

        [Browsable(true)]
        [TypeConverter(typeof (FunctionTypeConverter))]
        public override string PouType
        {
            get
            {
                if (pou == null)
                {
                    pou = BlockDepository.Instance.FunctionDepository[pouType];
                }
                if (pou != null)
                    pouType = pou.DisplayName;
                return pou == null ? pouType : pou.DisplayName;
            }
            set
            {
                if (value==pouType)
                    return;                
                SetFunctionType(value);
                if (Editor != null)
                {
                    Editor.Refresh();
                }
                if (Output != null)
                    Output.Name = value;
            }
        }

        [Browsable(true)]
        [Editor(typeof (NumberInputFunctionEditor), typeof (UITypeEditor))]
        public override int InputCount
        {
            get { return Inputs.Count; }
            set
            {
                int newValue = value;
                PouBase functionProperty = BlockDepository.Instance.FunctionDepository[PouType];
                if (functionProperty != null)
                {
                    if (functionProperty.VariableInput)
                    {
                        if (functionProperty.MaxInputCount >= value && value >= 2)
                            newValue = value;
                        else
                            newValue = Inputs.Count;
                    }
                    else
                        newValue = Inputs.Count;
                }
                if (Inputs.Count != newValue)
                {
                    int PrevCount = Inputs.Count;
//                    PushAction(new PropertyChangedAction(this, "Multiplicity", PrevCount, newValue));
                    //Setting New Input Count

                    if (VariableManager.MultipleVar != null)
                        VariableManager.MultipleVar.Multiplicity = VariableManager.NonEIInputPins.Count;

                    if (value > PrevCount) //Increasing the number of inputs
                        for (int i = PrevCount + 1; i <= value; i++)
                        {
                            var multiVar = pou.VariableManager.MultipleVar;
                            AddInput(multiVar.PureMultiVarName + i, multiVar.TypeName);
                        }

                    else //Decreasing the number of inputs
                        for (int i = PrevCount - 1; i >= value; i--)
                            Inputs.RemoveAt(i);
                }
                if (Editor != null)
                {
                    RefreshGrid();
                    LadderEditor.RefreshLadder(this);
                }
            }
        }

        internal string OutputActual
        {
            get { return Output.ConnectedTo; }
            set { Output.ConnectedTo = value; }
        }

        internal string OutputValue
        {
            get { return Output.Tag; }
            set { Output.Tag = value; }
        }

        [Browsable(false)]
        public PouBase Function
        {
            get { return BlockDepository.Instance.FunctionDepository[PouType]; }
        }

        [Browsable(false)]
        public LDPin Output
        {
            get
            {
                if (Outputs.Count == 0)
                    return null;
                return Outputs[0];
            }
        }

        #endregion

        #region Methods

        [Browsable(false)]
        public LDFunctionType Type
        {
            get
            {
                foreach (string funcCategory in functionTypes.Keys)
                    if (((List<string>)functionTypes[funcCategory]).Contains(PouBase.DisplayName))
                    {
                        return (LDFunctionType)System.Enum.Parse(typeof(LDFunctionType), funcCategory);
                    }
                return LDFunctionType.None;
            }
        }
        
        internal void SetFunctionType(string AType)
        {
            try
            {
                pouType = AType;
                PouBase pouBase = BlockDepository.Instance.FunctionDepository[AType];

                if (pouBase == null)
                {
                    return;
                }
                pou = pouBase;
                if (Editor != null)
                {
                    ParentLadder.BodyLD.ToBeModified();
                }
                Clear();
                AddFunctionReturnPin();
                foreach (VariableBase variableBase in pouBase.VariableManager.NonEIInputPins)
                {
                    var pin = new LDPin(ParamDirection.Input, variableBase.Name,"", variableBase.TypeName);
                    AddInput(pin);
                }
                InstanceName = ((BodyLD)ParentBody).GetNewBlockInstanceName(pou.DisplayName);
                if (pouBase.VariableManager.InputVars.MultiVar!=null)
                    InputCount = pouBase.VariableManager.InputVars.MultiVar.Multiplicity;
                ComputeSize();
                if (Editor != null)
                {
                    Editor.Modified = true;
                    LadderEditor.RefreshLadder(this);
                    RefreshGrid();
                }
                if (AType == "UNKOWN")
                {
                    pou = null;
                    return;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        /// <summary>
        /// Overrided ToString
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return InstanceName;
        }

        internal override void CopyParams(ref LadderElement ACopy)
        {
            base.CopyParams(ref ACopy);
            var copy = ACopy as LDFunction;
            if(copy != null)
            {
                copy.InputsHeight = InputsHeight;
                copy.InputsFormalMaxWidth = InputsFormalMaxWidth;
                int Counter;
                for (Counter = 0; Counter <= Inputs.Count - 1; Counter++)
                {
                    var copyInput = copy.Inputs[Counter];
                    var curInput = Inputs[Counter];
                    copyInput.ConnectedTo = curInput.ConnectedTo;
                    copyInput.Name = curInput.Name;
                    copyInput.ParamDirection = curInput.ParamDirection;
                    copyInput.Tag = curInput.Tag;
                    copyInput.TypeName = curInput.TypeName;
                }
            }
        }

        public void SaveFunctionInput(XmlDocument doc, XmlElement parent, LDPin pin)
        {
            XmlElement Node = doc.CreateElement("Input");

            Node = XmlHandler.AddAttribute(doc, Node, "Name", pin.Name);
            Node = XmlHandler.AddAttribute(doc, Node, "Bind", pin.ConnectedTo);
            Node = XmlHandler.AddAttribute(doc, Node, "Type", pin.TypeName);

            parent.AppendChild(Node);
        }

        public override XmlElement SaveElement(XmlDocument doc, XmlElement parent)
        {
            XmlElement Node = doc.CreateElement("Function");

            Node = XmlHandler.AddAttribute(doc, Node, "Variable", InstanceName);
            Node = XmlHandler.AddAttribute(doc, Node, "Type", Name);
            Node = XmlHandler.AddAttribute(doc, Node, "pouName", PouType);
            Node = XmlHandler.AddAttribute(doc, Node, "OUT", OutputActual);
            Node = XmlHandler.AddAttribute(doc, Node, "OUTType", Output.TypeName);
            Node = XmlHandler.AddAttribute(doc, Node, "Comment", Comment);
            Node =
                XmlHandler.AddAttribute(doc, Node, "Multiplicity",
                                        InputCount + "");
            for (int J = 0; J <= InputCount - 1; J ++)
            {
                SaveFunctionInput(doc, Node, Inputs[J]);
            }
            parent.AppendChild(Node);
            return Node;
        }

        protected override LadderElement DoCreateCopy()
        {
            LadderElement ACopy = new LDFunction(ParentLadder);
            LadderElement result = ACopy;
            return result;
        }



        //internal TBlockHitTestResult FHitTest(int x, int y)
        //{
        //    return base.BlockHitTest(x, y);

        //    TBlockHitTestResult result;
        //    TBlockHitTestResult Res;
        //    Res = new TBlockHitTestResult();
        //    if (y >=
        //        (Top + Height - Math.Max(InputsHeight, OutputsHeight) - Editor.SmallSpace * 5 / 2 - 2 -
        //         LadderBaseTypes.ShadePixels))
        //    {
        //        if (x < FrameRect.Left + FrameRect.Width/ 2)
        //        {
        //            if (Multiplicity > 0)
        //            {
        //                Res.HTType = TBlockHitTestType.Input;
        //                //						Res.HTPos = (y - (this.Top + this.Height - Math.Max(InputsHeight, OutputsHeight) - this.Editor.SmallSpace * 5 / 2 - 2 - LadderBaseTypes.ShadePixels)) * inputCount / InputsHeight;
        //                Res.HTPos =
        //                    (int)((y - /*(this.Top+ Editor.SmallSpace / 2)*/ InputPinStartY) * Multiplicity / InputsHeight);
        //                if (Res.HTPos >= Multiplicity)
        //                {
        //                    Res.HTPos = Multiplicity - 1;
        //                }
        //            }
        //            else
        //            {
        //                Res.HTType = TBlockHitTestType.Body;
        //            }
        //        }
        //        else
        //        {
        //            Res.HTType = TBlockHitTestType.Output;
        //        }
        //    }
        //    else
        //    {
        //        Res.HTType = TBlockHitTestType.Body;
        //    }
        //    result = Res;
        //    return result;
        //}

        public GraphicsPath MakePath()
        {
            var path = new GraphicsPath(FillMode.Winding);
            var r = new RectangleF(Left, Top, Width, Height);
            /*
			   -1-------------------8-
			 /                         \
			|                           |
			2                           7
			|                           |
			3                           6
			|                           |
			 \                         /
			   -4-------------------5-
			*/

            float y1 = r.Y;
            float y2 = y1 + Editor.Roundness.Height;
            float y4 = r.Bottom;
            float y3 = y4 - Editor.Roundness.Height;

            float x2 = r.X;
            float x1 = x2 + Editor.Roundness.Width;
            float x6 = r.Right;
            float x5 = x6 - Editor.Roundness.Width;

            path.AddLine(x1, y1, x5, y1);
            path.AddArc(x5 - Editor.Roundness.Width, y1, Editor.Roundness.Width*2, Editor.Roundness.Height*2, -90, 90);
            path.AddLine(x6, y2, x6, y3);
            path.AddArc(x5 - Editor.Roundness.Width, y3 - Editor.Roundness.Height, Editor.Roundness.Width*2,
                        Editor.Roundness.Height*2, 0, 90);
            path.AddLine(x5, y4, x1, y4);
            path.AddArc(x2, y3 - Editor.Roundness.Height, Editor.Roundness.Width*2, Editor.Roundness.Height*2, 90, 90);
            path.AddLine(x2, y3, x2, y2);
            path.AddArc(x2, y1, Editor.Roundness.Width*2, Editor.Roundness.Height*2, 180, 90);
            path.CloseAllFigures();
            return path;
        }

        internal void setInputBindWidth(int Value)
        {
            InputsActualMaxWidth = Value;
        }

        internal void setOutputBindWidth(int Value)
        {
            OutputBindWidth = Value;
        }

        //internal override int NoOfBindings(string aVar)
        //{
        //    int Index;
        //    int result = 0;
        //    for (Index = 0; Index <= Multiplicity - 1; Index++)
        //    {
        //        if (getInput(Index).ConnectedTo == aVar)
        //        {
        //            result = result + 1;
        //        }
        //    }
        //    if (OutputActual == aVar)
        //    {
        //        result = result + 1;
        //    }
        //    return result;
        //}

        /*private void FindLabelsStrings(TLadderElement Father)
		{
			int Counter = 0;
			int I = 0;
			if (Father is TLDLabel)
			{
				strLabels.Add(Father.Variable);
				Counter = Counter + 1;
			}
			for (I = 0; I <= Father.Count - 1; I ++ )
			{
				FindLabels(Father.getElement(I));
			}
			Counter = 0;
			FindLabels(Ladder);
		}*/

        internal int InputIndexByName(string AName)
        {
            int I;
            int result = -1;
            for (I = 0; I <= InputCount - 1; I++)
            {
                if ((getInput(I).Name == AName))
                {
                    result = I;
                    return result;
                }
            }
            return result;
        }

        internal bool RemoveInput(int Index)
        {
            Inputs.RemoveAt(Index);
            return true;
        }

        protected override string getHint()
        {
            string result = base.getHint() + " [" + PouType + ']';
            if (!string.IsNullOrEmpty(Comment))
            {
                result = result + "\r\n" + Comment;
            }
            return result;
        }

        public override bool Check()
        {
            Error = false;
            bool result = base.Check();
            bool IsStandard = PouBase.BlockPouType == BlockPouTypeEnum.Standard1131Pou;
            string ActualName;
            string FormalName = "";
            string FormalType;
            string ActualType;
            PouBase FB;
            string S;
            VariableBase V;
            if (!IsStandard)
            {
                PouBase fp = BlockDepository.Instance.FunctionDepository[PouType];
                if (fp == null || fp.DisplayName.ToUpper() == "UNKNOWN")
                {
                    Error = true;
                    AddError("Unknown function [" + PouType + ']');
                    result = false;
                }
            }
            foreach (var variable in Inputs)
            {
                ActualName = variable.ConnectedTo;
                FormalName = variable.Name;
                if (IsStandard && (ActualName == ""))
                {
                    ParentLadder.LadderCompiler.ErrorAndRaise(
                        "Standard function input should be binded [" + FormalName + ']', this);
                    result = false;
                }
                FormalType = variable.TypeName;
                if (!string.IsNullOrEmpty(ActualName))
                {
                    if (!(variable.IsConstant))
                    {
                        if ((ActualName.IndexOf('.') != -1))
                        {
                            S = ActualName.Substring(0, ActualName.IndexOf('.'));
                            V = ParentLadder.LadderCompiler.VariableManager.getVariableByName(S);
                            if ((V == null))
                            {
                                ParentLadder.LadderCompiler.ErrorAndRaise(
                                    "Function block instance not found[" + S + "].", this);
                                continue;
                            }
                            PouBase fb =
                                ParentLadder.LadderCompiler.FunctionBlockDepository[V.TypeName];
                            if (fb == null)
                            {
                                ParentLadder.LadderCompiler.ErrorAndRaise(
                                    "Function block not found[" + V.TypeName + "].", this);
                                continue;
                            }
                            S =
                                ActualName.Substring(ActualName.IndexOf('.') + 1,
                                                     ActualName.Length - ActualName.IndexOf('.') - 1);
                            int Idx = fb.OutputIndexByName(S);
                            if ((Idx == -1))
                            {
                                ParentLadder.LadderCompiler.ErrorAndRaise(
                                    "Function block output not found[" + S + "].", this);
                            }
                            ActualType = fb.getOutputPinType(Idx);
                            if (!TypeManager.Instance.IsTypeCompatible(FormalType, ActualType))
                            {
                                ParentLadder.LadderCompiler.ErrorAndRaise(
                                    "Type mismatch [" + ActualName + ": " + ActualType + " and " + FormalName + ": " +
                                    FormalType + ']', this);
                                result = false;
                            }
                        }
                        else
                        {
                            V = ParentLadder.LadderCompiler.VariableManager.getVariableByName(ActualName);
                            if ((V == null))
                            {
                                ParentLadder.LadderCompiler.ErrorAndRaise("Unknown variable [" + ActualName + ']', this);
                                result = false;
                            }
                            else
                            {
                                ActualType = V.TypeName;
                                if (
                                    !TypeManager.Instance.IsTypeCompatible(
                                         FormalType, ActualType))
                                {
                                    ParentLadder.LadderCompiler.ErrorAndRaise(
                                        "Type mismatch [" + ActualName + ": " + ActualType + " and " + FormalName + ": " +
                                        FormalType + ']', this);
                                    result = false;
                                }
                            }
                        }
                    }
                    else
                    {
                        //							aliteralEdit.Text = ActualName;
                        //							aliteralEdit.ExpectedType = FormalType;
                        if (!ParentLadder.LadderCompiler.LiteralIsValid(ActualName, FormalType, TKind._expression))
                        {
                            ParentLadder.LadderCompiler.ErrorAndRaise(
                                "Invalid constant type[" + ActualName + " and " + FormalType + ']', this);
                            result = false;
                        }
                    }
                }
            }
            ActualName = (this).OutputActual;
            if (IsStandard && (ActualName == ""))
            {
                ParentLadder.LadderCompiler.ErrorAndRaise("Standard function output should be binded.", this);
                result = false;
            }
            if (!string.IsNullOrEmpty(ActualName))
            {
                FormalType = ParentLadder.LadderCompiler.FunctionDepository.GetOutputType(PouType);
                if ((ActualName.IndexOf('.') != -1))
                {
                    S = ActualName.Substring(0, ActualName.IndexOf('.'));
                    V = ParentLadder.LadderCompiler.VariableManager.getVariableByName(S);
                    if ((V == null))
                    {
                        ParentLadder.LadderCompiler.ErrorAndRaise("Function block instance not found[" + S + "].", this);
                        return false;
                    }
                    FB = ParentLadder.LadderCompiler.FunctionBlockDepository[V.TypeName];
                    if (FB == null)
                    {
                        ParentLadder.LadderCompiler.ErrorAndRaise("Function block not found[" + V.TypeName + "].", this);
                        return false;
                    }
                    S =
                        ActualName.Substring(ActualName.IndexOf('.') + 1,
                                             ActualName.Length - ActualName.IndexOf('.') - 1);
                    int Idx = FB.InputIndexByName(S);
                    if ((Idx == -1))
                    {
                        ParentLadder.LadderCompiler.ErrorAndRaise("Function block output not found[" + S + "].", this);
                        result = false;
                    }
                    ActualType = FB.getInputPinType(Idx);
                    if (
                        !TypeManager.Instance.IsTypeCompatible(FormalType,
                                                               ActualType))
                    {
                        ParentLadder.LadderCompiler.ErrorAndRaise(
                            "Type mismatch [" + ActualName + ": " + ActualType + " and " + FormalName + ": " +
                            FormalType + ']', this);
                        result = false;
                    }
                }
                else
                {
                    V = ParentLadder.LadderCompiler.VariableManager.getVariableByName(ActualName);
                    if (V == null)
                    {
                        ParentLadder.LadderCompiler.ErrorAndRaise(
                            "Unknown variable binded to getOutput(" + ActualName + ']', this);
                        return false;
                    }
                    ActualType = V.TypeName;
                    if (
                        !TypeManager.Instance.IsTypeCompatible(FormalType,
                                                               ActualType))
                    {
                        ParentLadder.LadderCompiler.ErrorAndRaise(
                            "Type mismatch [" + ActualName + ": " + ActualType + " and " + FormalName + ": " +
                            FormalType + ']', this);
                        return false;
                    }
                }
            }
            return result;
        }

        public override void CreateInstance(ArrayList HeaderList, ref string code, ref string Header)
        {
            PouBase func = BlockDepository.Instance[(PouType)];

            if (StaticNums.isCSharp)
            {
                string inputListType = "";
                switch (PouType.ToUpper())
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
                        for (int J = 0; J <= InputCount - 1; J++)
                        {
                            string varName = Inputs[J].ConnectedTo;
                            if (varName != "")
                            {
                                inputListType =
                                    ParentLadder.VariableManager.FindVariable(varName).Type.GetRefrenceCode();
                                break;
                            }
                        }
                        if (inputListType.Equals("")) inputListType = "object";
                        string templateType = "<" + inputListType + ">";
                        code += PouType + templateType + " " + InstanceName + "= new " + PouType +
                                templateType + "(); \r\n";
                        break;

                    case "ADD":
                    case "MUL":
                        code += PouType + " " + InstanceName + "= new " + PouType + "(); \r\n";
                        //inputListType = "Int64";
                        break;

                    case "AND":
                    case "OR":
                    case "XOR":
                        code += PouType + " " + InstanceName + "= new " + PouType + "(); \r\n";
                        //inputListType = "UInt64";
                        break;

                    default:
                        if (func.UserDefined)
                            code += PouType + "Class  " + InstanceName /*name + NumOfFunctions*/+
                                    " = new " + PouType + "Class();\r\n";
                        else
                            code += PouType + " " + InstanceName /*name + NumOfFunctions*/+ " = new " +
                                    PouType + "();\r\n";
                        break;
                }
            }
            else
            {
                string typeName = func.Name;
           //     if (func.UserDefined) typeName += "Function";
                code += typeName + " " + InstanceName + ";\r\n";
                if (!(HeaderList.Contains(typeName)) && func.UserDefined)
                {
                    Header += "#include \"" + typeName + ".h\"\r\n";
                    HeaderList.Add(typeName);
                }
            }
        }

        #endregion

        public override string ElemTypeName
        {
            get { return "LDFunction"; }
        }
    }

    public enum LDFunctionType
    {
        Numerical,
        Operator,
        TypeConversion,
        DateTime,
        CharacterString,
        CastingOperators,
        Selection,
        None
    }
}

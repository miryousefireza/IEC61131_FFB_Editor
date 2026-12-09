using System;
using System.Collections;
using System.Collections.Generic;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.DataTypes.Depository
{
    [Serializable]
    public class FunctionDepository
    {
        private static FunctionDepository instance;
        public static FunctionDepository Instance
        {
            get
            {
                if (instance == null)
                    instance = new FunctionDepository();
                return instance;
            }
        }
        public event TNotifyEvent OnChange;

        private void AddBasicFunctions()
        {
            //move
            #region NumericFunctions 
            var currentFunction = AddFunction(DataType.BRAND_NAME+"ADD", true, 2-1, "Numerical",BlockPouTypeEnum.Standard1131Pou);
            currentFunction.VariableInput = true;
            //currentFunction.FullDisplayName
            currentFunction.MaxInputCount = Constants.MAX_INPUT_COUNT;
            currentFunction.OutputType = "ANY_NUM";
            VariableManagement.VariableManager vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="ANY_NUM";
            ((Variable)vm.NonEIInputPins[0]).MaxCount = Constants.MAX_INPUT_COUNT;
            ((Variable)vm.NonEIInputPins[0]).Multiplicity = 2;
            
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "+";

            currentFunction = AddFunction(DataType.BRAND_NAME+"MUL", true, 2 - 1, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            ((Variable)vm.NonEIInputPins[0]).MaxCount = Constants.MAX_INPUT_COUNT;
            ((Variable)vm.NonEIInputPins[0]).Multiplicity = 2;
            vm.NonEIInputPins[0].TypeName = "ANY_NUM";
            currentFunction.OutputType = "ANY_NUM";
            
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "*";

            currentFunction = AddFunction(DataType.BRAND_NAME+"SUB", 2/*+1 ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_NUM";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName = "ANY_NUM";
            vm.NonEIInputPins[1].Name = "IN2";
            vm.NonEIInputPins[1].TypeName = "ANY_NUM";
            
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "-";

            currentFunction = AddFunction(DataType.BRAND_NAME+"DIV", false,2 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_NUM";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName = "ANY_NUM";
            vm.NonEIInputPins[1].Name = "IN2";
            vm.NonEIInputPins[1].TypeName = "ANY_NUM";
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "/";
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"MOD", 2 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_INT";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName = "ANY_INT";
            vm.NonEIInputPins[1].Name = "IN2";
            vm.NonEIInputPins[1].TypeName = "ANY_INT";

            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "%";

            currentFunction = AddFunction(DataType.BRAND_NAME+"EXPT", 2 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_NUM";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName = "ANY_NUM";
            vm.NonEIInputPins[1].Name = "IN2";
            vm.NonEIInputPins[1].TypeName = "ANY_NUM";
            

                                 
            currentFunction = AddFunction(DataType.BRAND_NAME+"MOVE", 1 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName = "ANY";
            vm.NonEIInputPins[0].IsGenericParameter = false;
            
            currentFunction.IsTemplateStructure = true;
            
            currentFunction.RelatedOperator = "";
            currentFunction.Nary = 1;
            currentFunction.IsInline = true;

            currentFunction = AddFunction(DataType.BRAND_NAME+"ABS", 1 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_NUM";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_NUM";
            
            
            currentFunction = AddFunction(DataType.BRAND_NAME+"SQRT", 1 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_REAL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_REAL";
                        

            currentFunction = AddFunction(DataType.BRAND_NAME+"LN", 1 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_REAL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_REAL";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"LOG", 1 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_REAL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_REAL";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"EXP", 1 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_REAL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_REAL";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"SIN", 1 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_REAL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_REAL";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"COS", 1 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_REAL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_REAL";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"TAN", 1 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_REAL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_REAL";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"ASIN", 1 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_REAL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_REAL";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"ACOS", 1 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_REAL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_REAL";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"ATAN", 1 /*+ 1*//*ENI*/, "Numerical", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_REAL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_REAL";
            vm.NonEOOutputPins[0].TypeName = "ANY_REAL";
            
            

            #endregion
            
            #region BitString
            currentFunction = AddFunction(DataType.BRAND_NAME+"SHL", 2 /*+ 1*//*ENI*/, "Bit String", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_BIT";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_BIT";
            vm.NonEIInputPins[1].Name ="N";
            vm.NonEIInputPins[1].TypeName ="ANY_INT";
            vm.NonEIInputPins[1].IsGenericParameter = false;
            vm.NonEOOutputPins[0].TypeName = "ANY_BIT";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"SHR", 2 /*+ 1*//*ENI*/, "Bit String", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_BIT";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_BIT";
            vm.NonEIInputPins[1].Name ="N";
            vm.NonEIInputPins[1].TypeName ="ANY_INT";
            vm.NonEIInputPins[1].IsGenericParameter = false;
            vm.NonEOOutputPins[0].TypeName = "ANY_BIT";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"ROR", 2 /*+ 1*//*ENI*/, "Bit String", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_BIT";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_BIT";
            vm.NonEIInputPins[1].Name ="N";
            vm.NonEIInputPins[1].TypeName ="ANY_INT";
            vm.NonEIInputPins[1].IsGenericParameter = false;
            vm.NonEOOutputPins[0].TypeName = "ANY_BIT";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"ROL", 2 /*+ 1*//*ENI*/, "Bit String", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_BIT";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_BIT";
            vm.NonEIInputPins[1].Name ="N";
            vm.NonEIInputPins[1].TypeName ="ANY_INT";
            vm.NonEIInputPins[1].IsGenericParameter = false;
            vm.NonEOOutputPins[0].TypeName = "ANY_BIT";
            
            
#endregion

            #region bitwiseBooleanFunctions

            currentFunction = AddFunction(DataType.BRAND_NAME+"BitwiseAND", true, 2 - 1/*+ 1*//*ENI*/, "Bitwise Boolean", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.MaxInputCount = Constants.MAX_INPUT_COUNT;
            currentFunction.OutputType = "ANY_BIT";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            ((Variable)vm.NonEIInputPins[0]).MaxCount = Constants.MAX_INPUT_COUNT;
            ((Variable)vm.NonEIInputPins[0]).Multiplicity = 2;
            vm.NonEIInputPins[0].TypeName = "ANY_BIT";                        
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "&";

            currentFunction = AddFunction(DataType.BRAND_NAME + "BitwiseOR", true, 2 - 1/*+ 1*//*ENI*/, "Bitwise Boolean", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.MaxInputCount = Constants.MAX_INPUT_COUNT;
            vm = currentFunction.VariableManager;
            currentFunction.OutputType = "ANY_BIT";
            vm.NonEIInputPins[0].Name = "IN1";
            ((Variable)vm.NonEIInputPins[0]).MaxCount = Constants.MAX_INPUT_COUNT;
            ((Variable)vm.NonEIInputPins[0]).Multiplicity = 2;
            vm.NonEIInputPins[0].TypeName = "ANY_BIT";                        
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "|";

            currentFunction = AddFunction(DataType.BRAND_NAME + "XOR", true, 2 - 1 /*+ 1*//*ENI*/, "Bitwise Boolean", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.MaxInputCount = Constants.MAX_INPUT_COUNT;
            currentFunction.OutputType = "ANY_BIT";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            ((Variable)vm.NonEIInputPins[0]).MaxCount = Constants.MAX_INPUT_COUNT;
            ((Variable)vm.NonEIInputPins[0]).Multiplicity = 2;
            vm.NonEIInputPins[0].TypeName = "ANY_BIT";                        
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "^";

            currentFunction = AddFunction(DataType.BRAND_NAME + "BitwiseNOT", 1 /*+ 1*//*ENI*/, "Bitwise Boolean", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_BIT";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_BIT";                        
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "~";
            currentFunction.Nary = 1;

            #endregion
            #region LogicalBooleanFunctions

            currentFunction = AddFunction(DataType.BRAND_NAME+"AND", true, 2 - 1/*+ 1*//*ENI*/, "Logical Boolean", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.MaxInputCount = Constants.MAX_INPUT_COUNT;
            currentFunction.OutputType = "BOOL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            ((Variable)vm.NonEIInputPins[0]).MaxCount = Constants.MAX_INPUT_COUNT;
            ((Variable)vm.NonEIInputPins[0]).Multiplicity = 2;
            vm.NonEIInputPins[0].TypeName = "BOOL";                        
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "&&";

            currentFunction = AddFunction(DataType.BRAND_NAME + "OR", true, 2 - 1/*+ 1*//*ENI*/, "Logical Boolean", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.MaxInputCount = Constants.MAX_INPUT_COUNT;
            vm = currentFunction.VariableManager;
            currentFunction.OutputType = "BOOL";
            vm.NonEIInputPins[0].Name = "IN1";
            ((Variable)vm.NonEIInputPins[0]).MaxCount = Constants.MAX_INPUT_COUNT;
            ((Variable)vm.NonEIInputPins[0]).Multiplicity = 2;
            vm.NonEIInputPins[0].TypeName = "BOOL";                        
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "||";


            currentFunction = AddFunction(DataType.BRAND_NAME + "NOT", 1 /*+ 1*//*ENI*/, "Logical Boolean", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "BOOL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName = "BOOL";
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "!";
            currentFunction.Nary = 1;

            #endregion

            #region SelectionFunctions
            currentFunction = AddFunction(DataType.BRAND_NAME+"SEL", false, 3 /*+ 1*//*ENI*/, "Selection", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "G";
            vm.NonEIInputPins[0].TypeName ="BOOL";
            vm.NonEIInputPins[0].IsGenericParameter = false;
            vm.NonEIInputPins[1].Name = "IN1";
            vm.NonEIInputPins[1].TypeName = "ANY";
            vm.NonEIInputPins[2].Name = "IN2";
            vm.NonEIInputPins[2].TypeName = "ANY";                       
            currentFunction.IsTemplateStructure = true;
            vm.NonEIInputPins[1].IsGenericParameter = true;

            currentFunction = AddFunction(DataType.BRAND_NAME+"SEL4", false, 6 /*+ 1*//*ENI*/, "Selection", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "G1";
            vm.NonEIInputPins[0].TypeName ="BOOL";
            vm.NonEIInputPins[1].Name = "G0";
            vm.NonEIInputPins[1].TypeName ="BOOL";
            vm.NonEIInputPins[0].IsGenericParameter = false;
            vm.NonEIInputPins[1].IsGenericParameter = false;
            vm.NonEIInputPins[2].Name = "IN1";
            vm.NonEIInputPins[2].TypeName = "ANY";
            vm.NonEIInputPins[3].Name = "IN2";
            vm.NonEIInputPins[3].TypeName = "ANY";                       
            vm.NonEIInputPins[4].Name = "IN3";
            vm.NonEIInputPins[4].TypeName = "ANY";
            vm.NonEIInputPins[5].Name = "IN4";
            vm.NonEIInputPins[5].TypeName = "ANY";                       
            currentFunction.IsTemplateStructure = true;
            vm.NonEIInputPins[2].IsGenericParameter = true;
            vm.NonEIInputPins[3].IsGenericParameter = true;
            vm.NonEIInputPins[4].IsGenericParameter = true;
            vm.NonEIInputPins[5].IsGenericParameter = true;


            currentFunction = AddFunction(DataType.BRAND_NAME+"MAX", true, 2 - 1/*+ 1*//*ENI*/, "Selection", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.MaxInputCount = Constants.MAX_INPUT_COUNT;
            currentFunction.OutputType = "ANY";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName = "ANY";
            ((Variable)vm.NonEIInputPins[0]).MaxCount = Constants.MAX_INPUT_COUNT;
            ((Variable)vm.NonEIInputPins[0]).Multiplicity = 2;
            ((Variable) vm.NonEIInputPins[0]).IsGenericParameter = true;
            currentFunction.ArrayInput = true;
            currentFunction.IsTemplateStructure = true;


            currentFunction = AddFunction(DataType.BRAND_NAME+"MIN", true, 2 - 1/*+ 1*//*ENI*/, "Selection", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.MaxInputCount = Constants.MAX_INPUT_COUNT;
            currentFunction.OutputType = "ANY";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName = "ANY";
            ((Variable)vm.NonEIInputPins[0]).MaxCount = Constants.MAX_INPUT_COUNT;
            ((Variable)vm.NonEIInputPins[0]).Multiplicity = 2;                        
            currentFunction.ArrayInput = true;
            currentFunction.IsTemplateStructure = true;

            currentFunction = AddFunction(DataType.BRAND_NAME+"LIMIT", 3 /*+ 1*//*ENI*/, "Selection", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "MN";
            vm.NonEIInputPins[0].TypeName ="ANY";
            vm.NonEIInputPins[1].Name ="IN";
            vm.NonEIInputPins[1].TypeName ="ANY";
            vm.NonEIInputPins[2].Name ="MX";
            vm.NonEIInputPins[2].TypeName ="ANY";                        
            currentFunction.IsTemplateStructure = true;

            currentFunction = AddFunction(DataType.BRAND_NAME+"MUX", 2 /*+ 1*//*ENI*/, "Selection", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.MaxInputCount = Constants.MAX_INPUT_COUNT;
            currentFunction.OutputType = "ANY";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "K";
            vm.NonEIInputPins[0].TypeName = "ANY_INT";
            vm.NonEIInputPins[0].IsGenericParameter = false;
            vm.NonEIInputPins[1].Name = "IN1";
            vm.NonEIInputPins[1].TypeName = "ANY";
            ((Variable)vm.NonEIInputPins[1]).MaxCount = Constants.MAX_INPUT_COUNT;
            ((Variable)vm.NonEIInputPins[1]).Multiplicity = 2;                        
            currentFunction.ArrayInput = true;
            currentFunction.IsTemplateStructure = true;


            #endregion

            #region ComparisonFunctions
            currentFunction = AddFunction(DataType.BRAND_NAME+"GT", true, 2 /*+ 1*//*ENI*/, "Comparison", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "BOOL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName = GenericTypesEnum.ANY_ELEMENTARY.ToString();
            vm.NonEIInputPins[1].Name = "IN2";
            vm.NonEIInputPins[1].TypeName = GenericTypesEnum.ANY_ELEMENTARY.ToString();            
            currentFunction.IsTemplateStructure = true;            
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = ">";

            currentFunction = AddFunction(DataType.BRAND_NAME+"GE", true, 2 /*+ 1*//*ENI*/, "Comparison", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "BOOL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName = GenericTypesEnum.ANY_ELEMENTARY.ToString();
            vm.NonEIInputPins[1].Name = "IN2";
            vm.NonEIInputPins[1].TypeName = GenericTypesEnum.ANY_ELEMENTARY.ToString();            
            currentFunction.IsTemplateStructure = true;            
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = ">=";

            currentFunction = AddFunction(DataType.BRAND_NAME+"EQ", true, 2 /*+ 1*//*ENI*/, "Comparison", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "BOOL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName = GenericTypesEnum.ANY_ELEMENTARY.ToString();
            vm.NonEIInputPins[1].Name = "IN2";
            vm.NonEIInputPins[1].TypeName = GenericTypesEnum.ANY_ELEMENTARY.ToString();            
            currentFunction.IsTemplateStructure = true;            
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "==";

            currentFunction = AddFunction(DataType.BRAND_NAME+"LE", true, 2/*+ 1*//*ENI*/, "Comparison", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "BOOL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName = GenericTypesEnum.ANY_ELEMENTARY.ToString();
            vm.NonEIInputPins[1].Name = "IN2";
            vm.NonEIInputPins[1].TypeName = GenericTypesEnum.ANY_ELEMENTARY.ToString();            
            currentFunction.IsTemplateStructure = true;            
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "<=";

            currentFunction = AddFunction(DataType.BRAND_NAME+"LT", true, 2/*+ 1*//*ENI*/, "Comparison", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "BOOL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName = GenericTypesEnum.ANY_ELEMENTARY.ToString();
            vm.NonEIInputPins[1].Name = "IN2";
            vm.NonEIInputPins[1].TypeName = GenericTypesEnum.ANY_ELEMENTARY.ToString();            
            currentFunction.IsTemplateStructure = true;            
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "<";

            currentFunction = AddFunction(DataType.BRAND_NAME+"NE", 2 /*+ 1*//*ENI*/, "Comparison", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "BOOL";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName = GenericTypesEnum.ANY_ELEMENTARY.ToString();
            vm.NonEIInputPins[1].Name = "IN2";
            vm.NonEIInputPins[1].TypeName = GenericTypesEnum.ANY_ELEMENTARY.ToString();            
            currentFunction.IsTemplateStructure = true;            
            currentFunction.IsInline = true;
            currentFunction.RelatedOperator = "!=";

            #endregion
            //string in simulation always is extended to 32bit with spaces
            #region CharacterString
            currentFunction = AddFunction(DataType.BRAND_NAME+"LEN", 1 /*+ 1*//*ENI*/, "Character String", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "INT";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="STRING";
                        
            currentFunction = AddFunction(DataType.BRAND_NAME+"LEFT", 2 /*+ 1*//*ENI*/, "Character String", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "STRING";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="STRING";
            vm.NonEIInputPins[1].Name ="L";
            vm.NonEIInputPins[1].TypeName ="ANY_INT";
                        
            currentFunction = AddFunction(DataType.BRAND_NAME+"RIGHT", 2 /*+ 1*//*ENI*/, "Character String", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "STRING";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="STRING";
            vm.NonEIInputPins[1].Name ="L";
            vm.NonEIInputPins[1].TypeName ="ANY_INT";
                        
            currentFunction = AddFunction(DataType.BRAND_NAME+"MID", 3 /*+ 1*//*ENI*/, "Character String", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "STRING";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="STRING";
            vm.NonEIInputPins[0].IsGenericParameter = false;
            vm.NonEIInputPins[1].Name ="L";
            vm.NonEIInputPins[1].TypeName ="ANY_INT";
            vm.NonEIInputPins[2].Name ="P";
            vm.NonEIInputPins[2].TypeName ="ANY_INT";                        

            currentFunction = AddFunction(DataType.BRAND_NAME+"CONCAT", true, 1 /*+ 1*//*ENI*/, "Character String", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.VariableInput = true;
            currentFunction.MaxInputCount = Constants.MAX_INPUT_COUNT;
            currentFunction.OutputType = "STRING";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName = "STRING";
            ((Variable) vm.NonEIInputPins[0]).MaxCount = 32;// Constants.MAX_INPUT_COUNT;
            ((Variable)vm.NonEIInputPins[0]).Multiplicity = 2;                        
            currentFunction.ArrayInput = true;
  
            currentFunction = AddFunction(DataType.BRAND_NAME+"INSERT", 3 /*+ 1*//*ENI*/, "Character String", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "STRING";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="STRING";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="STRING";
            vm.NonEIInputPins[2].Name ="P";
            vm.NonEIInputPins[2].TypeName ="ANY_INT";                     

            currentFunction = AddFunction(DataType.BRAND_NAME+"DELETE", 3 /*+ 1*//*ENI*/, "Character String", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "STRING";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="STRING";
            vm.NonEIInputPins[1].Name ="L";
            vm.NonEIInputPins[1].TypeName ="ANY_INT";
            vm.NonEIInputPins[2].Name ="P";
            vm.NonEIInputPins[2].TypeName ="ANY_INT";
                        
            currentFunction = AddFunction(DataType.BRAND_NAME+"REPLACE", 4 /*+ 1*//*ENI*/, "Character String", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "STRING";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="STRING";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="STRING";
            vm.NonEIInputPins[2].Name ="L";
            vm.NonEIInputPins[2].TypeName ="ANY_INT";
            vm.NonEIInputPins[3].Name ="P";
            vm.NonEIInputPins[3].TypeName ="ANY_INT";                        

            currentFunction = AddFunction(DataType.BRAND_NAME+"FIND", 2 /*+ 1*//*ENI*/, "Character String", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "INT";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="STRING";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="STRING";
                        
            #endregion
            // not implemented !!!!!
            #region Time
            currentFunction = AddFunction(DataType.BRAND_NAME+"ADD_T_T", 2 /*+ 1*//*ENI*/, "Time", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "TIME";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="TIME";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="TIME";
                        
            currentFunction = AddFunction(DataType.BRAND_NAME+"ADD_TD_T", 2 /*+ 1*//*ENI*/, "Time", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "TIME_OF_DAY";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="TIME_OF_DAY";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="TIME";
                        
            currentFunction = AddFunction(DataType.BRAND_NAME+"ADD_DT_T", 2 /*+ 1*//*ENI*/, "Time", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "DATE_AND_TIME";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="DATE_AND_TIME";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="TIME";                       

            currentFunction = AddFunction(DataType.BRAND_NAME+"SUB_T_T", 2/*+1 ENI*/, "Time", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "TIME";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="TIME";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="TIME";
                       
            currentFunction = AddFunction(DataType.BRAND_NAME+"SUB_D_D", 2/*+1 ENI*/, "Time", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "TIME";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="DATE";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="DATE";                        

            currentFunction = AddFunction(DataType.BRAND_NAME+"SUB_TD_T", 2/*+1 ENI*/, "Time", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "TIME_OF_DAY";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="TIME_OF_DAY";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="TIME";
                        
            currentFunction = AddFunction(DataType.BRAND_NAME+"SUB_TD_TD", 2/*+1 ENI*/, "Time", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "TIME";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="TIME_OF_DAY";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="TIME_OF_DAY";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"SUB_DT_T", 2/*+1 ENI*/, "Time", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "DATE_AND_TIME";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="DATE_AND_TIME";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="TIME";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"SUB_DT_DT", 2/*+1 ENI*/, "Time", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "TIME";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="DATE_AND_TIME";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="DATE_AND_TIME";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"MUL_T", 2/*+1 ENI*/, "Time", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "TIME";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="TIME";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="ANY_NUM";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"DIV_T", 2/*+1 ENI*/, "Time", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "TIME";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="TIME";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="ANY_NUM";
            
            

            currentFunction = AddFunction(DataType.BRAND_NAME+"CONCAT_D_TD", 2/*+1 ENI*/, "Time", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "DATE_AND_TIME";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN1";
            vm.NonEIInputPins[0].TypeName ="DATE";
            vm.NonEIInputPins[1].Name ="IN2";
            vm.NonEIInputPins[1].TypeName ="TIME_OF_DAY";
            
            

            #endregion

            #region typeConversions
            currentFunction = AddFunction(DataType.BRAND_NAME+"TRUNC", 1/*+1 ENI*/, "Type Conversion", BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "ANY_INT";
            vm = currentFunction.VariableManager;
            vm.NonEIInputPins[0].Name = "IN";
            vm.NonEIInputPins[0].TypeName ="ANY_REAL";
            vm.NonEIInputPins[0].IsGenericParameter = false;



            foreach (var unsignedElementaryTypeNames in Constants.UnsignedNumericElementaryTypeNames)
            {
                foreach (var bitWiseElementaryTypes in Constants.BitWiseElementaryTypes)
                {

                    currentFunction =
                        AddFunction(DataType.BRAND_NAME+"" + bitWiseElementaryTypes + "_BCD_TO_" + unsignedElementaryTypeNames, 1
                                    /*+1 ENI*/, "Type Conversion",
                                    BlockPouTypeEnum.Standard1131Pou);
                    currentFunction.OutputType = unsignedElementaryTypeNames;
                    vm = currentFunction.VariableManager;
                    vm.NonEIInputPins[0].Name = "IN";
                    vm.NonEIInputPins[0].TypeName = bitWiseElementaryTypes;

                    currentFunction =
                        AddFunction(DataType.BRAND_NAME+"" + unsignedElementaryTypeNames + "_TO_BCD_" + bitWiseElementaryTypes, 1
                                    /*+1 ENI*/, "Type Conversion",
                                    BlockPouTypeEnum.Standard1131Pou);
                    currentFunction.OutputType = bitWiseElementaryTypes;
                    vm = currentFunction.VariableManager;
                    vm.NonEIInputPins[0].Name = "IN";
                    vm.NonEIInputPins[0].TypeName = unsignedElementaryTypeNames;

                }
            }

            var numeric_bitwise_types = new List<string>();
            numeric_bitwise_types.AddRange(Constants.BitWiseElementaryTypes.ToArray());
            numeric_bitwise_types.AddRange(Constants.NumericElementaryTypeNames.ToArray());
            foreach (string typeName1 in numeric_bitwise_types)
            {
                foreach (string typeName2 in numeric_bitwise_types)
                {
                    if ((typeName1 != typeName2))
                    {
                        currentFunction =
                            AddFunction(
                                DataType.BRAND_NAME+"" + typeName1 + "_TO_" +
                                typeName2, 1 /*+ 1*/ /*ENI*/, "Type Conversion",
                                BlockPouTypeEnum.Standard1131Pou);
                        currentFunction.OutputType = typeName2;
                        vm = currentFunction.VariableManager;
                        vm.NonEIInputPins[0].Name = "IN";
                        vm.OutputVars[0].TypeName = typeName2;
                        vm.NonEIInputPins[0].TypeName = typeName1;


                        currentFunction.IsInline = true;
                        DataType outputType = TypeManager.Instance.GetDataType(currentFunction.OutputType);
                        currentFunction.RelatedOperator = outputType != null
                                                              ? "(" +
                                                                outputType.getRefrenceCode() + ")"
                                                              : "";
                        currentFunction.Nary = 1;
                    }
                }
            }
            foreach (string numericTypeName in numeric_bitwise_types/*NumericElementaryTypeNames*/)
            {
                currentFunction = AddFunction(DataType.BRAND_NAME + "" + numericTypeName + "_TO_STRING", 1 /*+ 1*//*ENI*/, "Type Conversion", BlockPouTypeEnum.Standard1131Pou);
                currentFunction.OutputType = "STRING";
                vm = currentFunction.VariableManager;
                vm.NonEIInputPins[0].Name = "IN";
                vm.NonEIInputPins[0].TypeName = numericTypeName;
            }

            var timeConvertableTypeNames = new List<string>();
            timeConvertableTypeNames.Add(ElementaryTypesEnum.REAL.ToString());
         //   timeConvertableTypeNames.Add(ElementaryTypesEnum.UINT.ToString());
            timeConvertableTypeNames.Add(ElementaryTypesEnum.ULINT.ToString());

            foreach (string numericTypeName in timeConvertableTypeNames/*NumericElementaryTypeNames*/)
            {
                currentFunction = AddFunction(DataType.BRAND_NAME  +"TIME_TO_"+ numericTypeName , 1 /*+ 1*//*ENI*/, "Type Conversion", BlockPouTypeEnum.Standard1131Pou);
                currentFunction.OutputType = numericTypeName;
                vm = currentFunction.VariableManager;
                vm.NonEIInputPins[0].Name = "IN";
                vm.NonEIInputPins[0].TypeName = "Time";
                
            }

            foreach (string numericTypeName in timeConvertableTypeNames/*NumericElementaryTypeNames*/)
            {
                currentFunction = AddFunction(DataType.BRAND_NAME + numericTypeName +"_TO_TIME" , 1 /*+ 1*//*ENI*/, "Type Conversion", BlockPouTypeEnum.Standard1131Pou);
                currentFunction.OutputType = "Time";
                vm = currentFunction.VariableManager;
                vm.NonEIInputPins[0].Name = "IN";
                vm.NonEIInputPins[0].TypeName = numericTypeName;
                
            }

            #endregion

            currentFunction = AddFunction("UNKNOWN", 0 /*+ 1*//*ENI*/, BlockPouTypeEnum.Standard1131Pou);
            currentFunction.OutputType = "BOOL";
                       
            LoadFunctionsCache();
        }

        public PouBase AddFunction(string name, int inputCount, string category, BlockPouTypeEnum blockPouType)
        {
            return AddFunction(name, false, inputCount, category, blockPouType);
        }
        
        public PouBase AddFunction(string name, bool variableInput, int inputCount, string category, BlockPouTypeEnum blockPouType)
        {
            if (this[name] != null)
                return this[name];

            var tmpFunction = new PouBase(variableInput, inputCount, name,PouType.Function, blockPouType);
            tmpFunction.VariableManager.UpdateFunctionSpecificPins();
            if (tmpFunction.OutputPin != null &&
                (!string.IsNullOrEmpty(tmpFunction.OutputPin.Name)))
                tmpFunction.OutputPin.Name = tmpFunction.DisplayName; // AName;
            tmpFunction.Category = category;
            if (OnChange != null)
                OnChange(this);
            BlockDepository.Instance.DefaultDevicePous.Add(tmpFunction);
            tmpFunction.ManIdDevIdCache =FunctionBlockDepository.DefaultManIdDevId;
            return tmpFunction;
        }

        public PouBase AddFunction(string name, int inputCount, BlockPouTypeEnum blockPouType)
        {
            if (this[name] != null)
                return this[name];

            var tmpFunction = new PouBase(inputCount, name, PouType.Function, blockPouType);
            if (OnChange != null)
                OnChange(this);
            BlockDepository.Instance.DefaultDevicePous.Add(tmpFunction);
            tmpFunction.ManIdDevIdCache = FunctionBlockDepository.DefaultManIdDevId;
            return tmpFunction;
        }

        public PouBase this[string key]
        {
            get
            {
                try
                {
                    string displayName = key;
                    if (displayName.Length > 8 && displayName.Substring(0, 9) == DataType.BRAND_NAME+"")
                        displayName = displayName.Remove(0, 9);

                    if (Functions!=null)
                    foreach (PouBase pou in Functions)
                        try
                        {
                            //if (string.Equals(pou.DisplayName, displayName, StringComparison.CurrentCultureIgnoreCase))
                            //if (pou.DisplayName.ToUpper() == displayName.ToUpper())
                            if (pou.DisplayName == displayName)
                                return pou;
                        }
                        catch (Exception e)
                        {
                            Main.Migrate.MainManager.WriteError(e);
                        }
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
                ;
                return null;
            }
        }

        public Hashtable manIdDevIdToFBList
        {
            get
            {
                if (BlockDepository.Instance == null)
                    return null;
                return BlockDepository.Instance.ManIdDevIdToFBList;
            }
        }

        private List<PouBase> functionsCache;
        public void LoadFunctionsCache()
        {
            functionsCache = GetFunctions();
        }

        public List<PouBase> GetFunctions()
        {
            var res = new List<PouBase>();
            try
            {
                var cell = manIdDevIdToFBList[FunctionBlockDepository.DefaultManIdDevId];
                if (cell == null)
                    return null;
                var pous = (POUCollection)cell;
                foreach (PouBase pou in pous)
                    if (pou.PouType == PouType.Function)
                    {
                        res.Add(pou);
                        pou.UpdateStructDTCache();
                    }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return res;
        }
        
        public List<PouBase> Functions
        {
            get {
                if (functionsCache == null)
                    functionsCache = GetFunctions();
                return functionsCache; }
        }

        public int GetFunctionInputCount(string FunctionName)
        {
            int result = 0;
            PouBase functionProperty = this[FunctionName];
            if (functionProperty != null)
            {
                result = functionProperty.InputCount;
            }
            return result;
        }

        public string GetInputName(string FunctionName, int InputNo)
        {
            string result = "";
            PouBase functionProperty = this[FunctionName];
            if (functionProperty != null)
            {
                if (!functionProperty.VariableInput)
                {
                    result = functionProperty.InputPins[InputNo].Name;
                }
                else
                {
                    result = "IN" + (InputNo /*+ 1*/);
                }
            }
            return result;
        }

        public string GetInputType(string FunctionName, int InputNo)
        {
            string result = null;
            var functionProperty = this[FunctionName];
            if (functionProperty!=null)
            {
                result = !functionProperty.VariableInput ? functionProperty.InputPins[InputNo].TypeName : functionProperty.InputPins[0].TypeName;
            }
            return result;
        }

        public string GetOutputType(string FunctionName)
        {
            string result = "";
            var functionProperty = this[FunctionName];
            if (functionProperty!=null)
            {
                result = functionProperty.OutputType;
            }
            return result;
        }

        public void RemoveFunction(string AName)
        {
            PouBase pou = BlockDepository.Instance.DefaultDevicePous[AName];
            if ( pou!=null)
            {
                BlockDepository.Instance.Remove( pou );
                pou.ManIdDevIdCache = "";
            }

            if (OnChange != null)
                OnChange(this);
        }

        public ArrayList GetCategories()
        {
            var result = new ArrayList();
            foreach (PouBase func in Functions)
                if (result.IndexOf(func.Category) < 0)
                    result.Add(func.Category);
            return result;
        }

        public ArrayList GetFunctionsByCategory(string category)
        {
            var result = new ArrayList();
            foreach (PouBase functionProperty in Functions)
                if (functionProperty.Category == category)
                    result.Add(functionProperty);
            return result;
        }

        public PouBase AddFunction(PouBase func)
        {
            if (Functions.IndexOf(func)<0)
            {
                BlockDepository.Instance.DefaultDevicePous.Add(func);
                func.ManIdDevIdCache = FunctionBlockDepository.DefaultManIdDevId;
            }
            return func;
        }

        public void AddBasicPous()
        {
            AddBasicFunctions();
        }

        public void ClearOnClose()
        {
            if (MainManager.LogOnClose)
            {
                MainManager.WriteInfo("Starting FunctionDepository.Instance.ClearOnClose: ");
                MainManager.WriteInfo("\tfunctionsCache.Count: " + (functionsCache != null ? functionsCache.Count.ToString(): "NULL"));
            }
            functionsCache = null;
            if (MainManager.LogOnClose)
            {
                MainManager.WriteInfo("FunctionDepository.Instance.ClearOnClose Done. ");
            }

        }
    }
}

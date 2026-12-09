namespace DXS.PCE.Builder.Parser.ParseElements.IL
{
    public class IL_ParamElement_ilOperand : IL_ParamElement
    {
        // variable_name ':=' il_operand 
        public IL_ParamElement_ilOperand(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public string ParameterName; // it is "variable_name" in grammer
        public bool IsAccomolator_Parameter = false;
        public Il_operand il_operand;

        public ParamAssignment toParamAssignment(int index)
        {
            string ParamName = ParameterName;
            var paramAssignment = new ParamAssignment_InParam(verifier);
            paramAssignment.Index = index;
            paramAssignment.ParameterName = ParamName;
            paramAssignment.IsAccomolator_ParamVal = IsAccomolator_Parameter;

            //			paramAssignment.Negate = false;
            paramAssignment.StartPosition = StartPosition;
            paramAssignment.EndPosition = EndPosition;
            //			if (this is IL_ParamElement_ilOperandBoolean)
            //				if(((IL_ParamElement_ilOperandBoolean)this).IsNot)
            //					paramAssignment.Negate = true;

            if (il_operand is Il_operand_Constant)
            {
                paramAssignment.expression = ((Il_operand_Constant)il_operand).constantValue;
            }
            else if (il_operand is Il_operand_Enumerated_Value)
            {
                paramAssignment.expression = ((Il_operand_Enumerated_Value)il_operand).enumeratedValue;
            }
            else if (il_operand is Il_operand_Variable)
            {
                paramAssignment.expression = ((Il_operand_Variable)il_operand).variableRefrenceValue;
            }
            return paramAssignment;
        }

        // TODO: implementing GetCode method should consider the case that Accomolator is being used as Parameter
        
        public override bool Verify()
        {
            if (il_operand != null)
                return il_operand.Verify();
            return true;
        }
    }
}
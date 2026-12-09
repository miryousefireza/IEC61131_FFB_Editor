using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.HSENetwork;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_Instructions : PositionableList
    {
        public Il_Instructions(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Il_Instruction this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (Il_Instruction) (List[index]);
                return null;
            }
        }

        public void Add(Il_Instruction Il_Instruction)
        {
            List.Add(Il_Instruction);
        }

        public void Add(Il_Instructions Il_Instructions)
        {
            foreach (Il_Instruction Il_Instruction in Il_Instructions)
                Add(Il_Instruction);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        /// <summary>
        /// Overrided Verify
        /// </summary>
        /// <returns></returns>
        public override bool Verify()
        {
            bool result = true;
            verifier.CurAccumulatorType = null;
            foreach (Il_Instruction il_Instruction in this)
            {
                if (il_Instruction.label != null)
                    verifier.LabelList.Add(il_Instruction.label.ToUpper());
            }

            foreach (Il_Instruction il_Instruction in this)
            {
                if (!il_Instruction.Verify())
                    result = false;
            }
            return result;
        }

        public DataType getFinalAccumulatorType()
        {
            DataType AccumulatorType = null;
            foreach (Il_Instruction il_Instruction in this)
            {
                DataType il_ins_operandType = il_Instruction.getOperandType();
                if (il_ins_operandType != null)
                    if (il_Instruction is Il_Instruction_SimpleOp)
                    {
                        if (((Il_Instruction_SimpleOp) il_Instruction).il_simple_operator.IsSetAccumulatorOperator())
                        {
                            AccumulatorType = il_Instruction.getOperandType();
                        }
                        else
                        {
                            if (AccumulatorType == null)
                            {
                                verifier.ShowVerificationError(il_Instruction.StartPosition, il_Instruction.EndPosition,
                                                               "Using \"Unassigned\" Accumulator");
                                return null;
                            }
                            if (true /*il_ins_operandType != null*/)
                                if (!(TypeManager.Instance.IsSubType(AccumulatorType, il_ins_operandType)))
                                {
                                    verifier.ShowVerificationError(il_Instruction.StartPosition,
                                                                   il_Instruction.EndPosition,
                                                                   string.Format(
                                                                       "Type mismatch: Current Accumulator Type=\"{0}\" Instruction Type=\"{1}\"({2})",
                                                                       AccumulatorType.Name, il_ins_operandType.Name,
                                                                       ((Il_Instruction_SimpleOp) il_Instruction).
                                                                           il_simple_operator.Value));
                                }
                        }
                    }
                    else if (il_Instruction is Il_Instruction_Expression)
                    {
                        if (AccumulatorType == null)
                        {
                            verifier.ShowVerificationError(il_Instruction.StartPosition, il_Instruction.EndPosition,
                                                           "Using \"Unassigned\" Accumulator");
                            return null;
                        }
                        if (true /*il_ins_operandType != null*/)
                            if (!(TypeManager.Instance.IsSubType(AccumulatorType, il_ins_operandType)))
                            {
                                verifier.ShowVerificationError(il_Instruction.StartPosition, il_Instruction.EndPosition,
                                                               string.Format(
                                                                   "Type mismatch: Current Accumulator Type=\"{0}\" Instruction Type=\"{1}\"({2})",
                                                                   AccumulatorType.Name, il_ins_operandType.Name,
                                                                   ((Il_Instruction_Expression) il_Instruction).
                                                                       il_expr_operator.Value));
                            }
                    }
            }
            return AccumulatorType;
        }

        public override string GetCode(List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            string result = "";
            string localIdent = ConfigFile.getTabs(identation);
            Position tempStart = generatedCodePosition.Clone();
            Il_Instruction_function.numOfFunctions = 0;

            if (StaticNums.isCSharp)
            {
                // ..case true:
                //result += "Accumulator = null; \r\n";
                for (int i = 0; i <= Count - 1; i++)
                    if (this[i].label == null)
                    {
                        result += "\r\n";
                        generatedCodePosition = getNewPosition(tempStart, result);
                        result += this[i].GetCode(mapping, ref generatedCodePosition, identation);
                    }
                    else
                        result += "\r\n" + this[i].label + ": " + this[i].GetCode(identation);

                result += "\r\n";
                //      break;
            }

                //                case false:
            else
            {
                //result += "Accumulator = NULL; \r\n";
                for (int i = 0; i <= Count - 1; i++)
                    if (this[i].label == null)
                    {
                        result += "\r\n";
                        generatedCodePosition = getNewPosition(tempStart, result);
                        result += /*localIdent + */ this[i].GetCode(mapping, ref generatedCodePosition, identation);
                    }
                    else
                        result += "\r\n" + /*localIdent +*/ this[i].label + ": " + this[i].GetCode(identation);

                result += "\r\n" + localIdent + "free(Accumulator); \r\n";
                //        break;
            }
            return result;
        }
    }
}
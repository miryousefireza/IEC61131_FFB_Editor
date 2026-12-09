using System;

namespace DXS.PCE.FFB.Ladder.Compiler
{
    /// <summary>
    /// Summary description for TCompilerStack.
    /// </summary>
    public class CompilerStack : Object
    {
        public int FCurrentIndex = 0;
        public string[] FData;
        //Constructor  Create()
        public void Push(string AValue)
        {
            if ((FCurrentIndex == LadderBaseTypes.MAX_STACK_SIZE))
            {
                throw new Exception("Stack Overflow");
            }
            FData[FCurrentIndex] = AValue;
            FCurrentIndex ++;
        }

        public string Pop()
        {
            string result;
            if ((FCurrentIndex == 0))
            {
                throw new Exception("Stack Empty");
            }
            FCurrentIndex -= 1;
            result = FData[FCurrentIndex];
            return result;
        }

        public string Peek()
        {
            string result;
            if ((FCurrentIndex == 0))
            {
                throw new Exception("Stack Empty");
            }
            result = FData[FCurrentIndex - 1];

            return result;
        }

        public bool StackIsEmpty()
        {
            bool result = false;
            if (FCurrentIndex <= 0)
            {
                result = true;
            }
            return result;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.Builder.Parser.ParseElements.Literals;

namespace DXS.PCE.Builder.Parser
{
    public class SyntaxStack
    {
        private Stack m_PositionStack = new Stack(100);
        private Stack m_Stack = new Stack(100);

        public Stack Stack
        {
            get { return m_Stack; }
        }

        public virtual Token PopToken()
        {
            m_PositionStack.Pop();
            return (Token)m_Stack.Pop();
        }

        public object Pop()
        {
            m_PositionStack.Pop();
            return m_Stack.Pop();
        }

        public object Peek()
        {
            return m_Stack.Peek();
        }

        /*public void Push(object value)
		{
			m_PositionStack.Push(new Position(0,0));
			m_Stack.Push(value);
		}*/

        public void Pop(int count)
        {
            while (count-- > 0)
            {
                m_Stack.Pop();
                m_PositionStack.Pop();
            }
        }


        /// <summary>
        /// Remove item at specified depth off the stack. 0 means top of stack.
        /// </summary>
        public void Remove(int depth)
        {
            Stack temp = new Stack();
            Stack tempPosition = new Stack();
            for (; depth > 0; depth--)
            {
                temp.Push(m_Stack.Pop());
                tempPosition.Push(m_PositionStack.Pop());
            }
            m_Stack.Pop();
            m_PositionStack.Pop();
            while (temp.Count > 0)
            {
                m_Stack.Push(temp.Pop());
                m_PositionStack.Push(tempPosition.Pop());
            }
        }

        public string PopString()
        {
            m_PositionStack.Pop();
            return (string)m_Stack.Pop();
        }

        public CollectionBase PeekCollection()
        {
            m_PositionStack.Pop();
            return (CollectionBase)m_Stack.Peek();
        }

        public long PopInteger()
        {
            object o = Pop();
            long Value = 0;
            if (o is int)
                Value = (int)o;
            else if (o is ANY_INTLiteral)
                Value = ((ANY_INTLiteral)o).ANYINT_Value;
            else Value = int.Parse(TypeDefsGeneral.RemoveUnderLine((string)o));
            return Value;
        }

        public float PopFloat(out Position position)
        {
            string str = (string)Stack.Pop();
            str = TypeDefsGeneral.RemoveUnderLine(str);
            position = (Position)m_PositionStack.Pop();
            return float.Parse(str);
        }

        public Expression PopExpression()
        {
            m_PositionStack.Pop();
            return (Expression)m_Stack.Pop();
        }

        public Statement PopStatement()
        {
            m_PositionStack.Pop();
            return (Statement)m_Stack.Pop();
        }

        public Enumerated_Value popEnumerated_Value()
        {
            m_PositionStack.Pop();
            return (Enumerated_Value)(m_Stack.Pop());
        }

        public Enumerated_Values popEnumerated_Values()
        {
            m_PositionStack.Pop();
            return (Enumerated_Values)(m_Stack.Pop());
        }

        #region With Position methods

        public object Pop(out Position pPosition)
        {
            pPosition = (Position)m_PositionStack.Pop();

            return m_Stack.Pop();
        }

        public object Peek(out Position pPosition)
        {
            pPosition = (Position)m_PositionStack.Pop();

            return m_Stack.Peek();
        }

        public void Push(object value, Position pPosition)
        {
            m_PositionStack.Push(pPosition);

            m_Stack.Push(value);
        }

        public string PopString(out Position pPosition)
        {
            pPosition = (Position)m_PositionStack.Pop();

            string res = (string)m_Stack.Pop();
            return Semantics.RemoveCoutes(res);
        }

        public CollectionBase PeekCollection(out Position pPosition)
        {
            pPosition = (Position)m_PositionStack.Peek();

            return (CollectionBase)m_Stack.Peek();
        }

        public long PopInteger(out Position pPosition)
        {
            pPosition = (Position)m_PositionStack.Pop();

            object o = m_Stack.Pop();
            long Value = 0;
            if (o is int)
                Value = (int)o;
            else if (o is ANY_INTLiteral)
                Value = ((ANY_INTLiteral)o).ANYINT_Value;
            else Value = long.Parse(TypeDefsGeneral.RemoveUnderLine((string)o));
            return Value;
        }

        public Expression PopExpression(out Position pPosition)
        {
            pPosition = (Position)m_PositionStack.Pop();

            return (Expression)m_Stack.Pop();
        }

        public Statement PopStatement(out Position pPosition)
        {
            pPosition = (Position)m_PositionStack.Pop();

            return (Statement)m_Stack.Pop();
        }

        public Enumerated_Value popEnumerated_Value(out Position pPosition)
        {
            pPosition = (Position)m_PositionStack.Pop();

            return (Enumerated_Value)(m_Stack.Pop());
        }

        public Enumerated_Values popEnumerated_Values(out Position pPosition)
        {
            pPosition = (Position)m_PositionStack.Pop();

            return (Enumerated_Values)(m_Stack.Pop());
        }

        #endregion
    }
}

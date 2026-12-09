using System;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.Builder.Parser.ParseElements.Literals;
using DXS.PCE.DataTypes;
using Enum=System.Enum;

namespace DXS.PCE.Builder.Parser.Semantic
{
    public static class SemanticIL_Declarations
    {
        public static void Apply(Rule production, SyntaxStack stack)
        {
            #region Declarations

            switch ((RuleConstantsIL) production.Id)
            {
                    /// <c> <constant> ::= <numeric_literal> </c>3
                case RuleConstantsIL.RULE_CONSTANT:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <constant> ::= <character_string> </c>4
                case RuleConstantsIL.RULE_CONSTANT2:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <constant> ::= <time_literal> </c>5
                case RuleConstantsIL.RULE_CONSTANT3:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <constant> ::= <bit_string_literal> </c>
                case RuleConstantsIL.RULE_CONSTANT4:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <constant> ::= <boolean_literal> </c>
                case RuleConstantsIL.RULE_CONSTANT5:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <numeric_literal> ::= <integer_literal> </c>8
                case RuleConstantsIL.RULE_NUMERIC_LITERAL:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <numeric_literal> ::= <real_literal> </c>
                case RuleConstantsIL.RULE_NUMERIC_LITERAL2:
                    {
                        //Do nothing
                        break;
                    }

                    /// <c> <signed_integer> ::= &#39;+&#39; integer </c>	10
                case RuleConstantsIL.RULE_SIGNED_INTEGER_PLUS_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        string s = stack.PopString(out eposition);

                        stack.Pop(out position); //remove + from stack
                        string s2 = "";
                        for (int i = 0; i < s.Length; i++)
                        {
                            if (s[i] != '_')
                                s2 = s2 + s[i];
                        }
                        var intLiteralVal = new INTLiteral(short.Parse(s2), Semantics.Verifier);
                        intLiteralVal.StartPosition = position;
                        intLiteralVal.EndPosition = eposition;
                        intLiteralVal.ValidatePosition();
                        intLiteralVal.StartFromEndPoint();

                        stack.Push(intLiteralVal, position);
                        break;
                    }
                    /// <c> <signed_integer> ::= &#39;-&#39; integer </c>	11
                case RuleConstantsIL.RULE_SIGNED_INTEGER_MINUS_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        string s = stack.PopString(out eposition);
                        stack.Pop(out position); //remove - from stack
                        string s2 = "";
                        for (int i = 0; i < s.Length; i++)
                        {
                            if (s[i] != '_')
                                s2 = s2 + s[i];
                        }
                        var intLiteralVal = new INTLiteral((short) -short.Parse(s2), Semantics.Verifier);
                        intLiteralVal.StartPosition = position;
                        intLiteralVal.EndPosition = eposition;
                        intLiteralVal.ValidatePosition();
                        intLiteralVal.StartFromEndPoint();

                        stack.Push(intLiteralVal, position);
                        break;
                    }
                    /// <c> <signed_integer> ::= integer </c>= 13,    
                case RuleConstantsIL.RULE_SIGNED_INTEGER_INTEGER:
                    {
                        Position position;
                        string s = stack.PopString(out position);
                        Position eposition = position;
                        string s2 = "";
                        for (int i = 0; i < s.Length; i++)
                        {
                            if (s[i] != '_')
                                s2 = s2 + s[i];
                        }
                        var Value = new INTLiteral(short.Parse(s2), Semantics.Verifier);
                        Value.StartPosition = position;
                        Value.EndPosition = eposition;
                        Value.ValidatePosition();
                        Value.StartFromEndPoint();

                        stack.Push(Value, position);
                        break;
                    }

                    /// <c> <bit_string_literal> ::= &#39;bitstring_prefix&#39; integer </c>
                case RuleConstantsIL.RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        var Value = (ulong) stack.PopInteger(out eposition);
                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // remove "#"
                        ANYLiteral Val =
                            ParseElementsGeneral.getBitStringLiteralObject(Type_Name, Value, Semantics.Verifier);
                        Val.StartPosition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }
                    /// <c> <bit_string_literal> ::= &#39;bitstring_prefix&#39; &#39;binary_integer&#39; </c>
                case RuleConstantsIL.RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_BINARY_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        string s = stack.PopString(out eposition);
                        var Value = (ulong) TypeDefsGeneral.BinaryIntString2Integer(s.Trim());
                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // remove "#"
                        ANYLiteral Val =
                            ParseElementsGeneral.getBitStringLiteralObject(Type_Name, Value, Semantics.Verifier);
                        Val.StartPosition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }
                    /// <c> <bit_string_literal> ::= &#39;bitstring_prefix&#39; &#39;octal_integer&#39; </c>
                case RuleConstantsIL.RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_OCTAL_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        string s = stack.PopString(out eposition);
                        var Value = (ulong) TypeDefsGeneral.OctIntString2Integer(s.Trim());
                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // remove "#"
                        ANYLiteral Val =
                            ParseElementsGeneral.getBitStringLiteralObject(Type_Name, Value, Semantics.Verifier);
                        Val.StartPosition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }
                    /// <c> <bit_string_literal> ::= &#39;bitstring_prefix&#39; &#39;hex_integer&#39; </c>
                case RuleConstantsIL.RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_HEX_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        string s = stack.PopString(out eposition);
                        var Value = (ulong) TypeDefsGeneral.HexIntString2Integer(s.Trim());
                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // remove "#"
                        ANYLiteral Val =
                            ParseElementsGeneral.getBitStringLiteralObject(Type_Name, Value, Semantics.Verifier);
                        Val.StartPosition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }
                    /// <c> <boolean_literal> ::= TRUE </c>
                case RuleConstantsIL.RULE_BOOLEAN_LITERAL_TRUE:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out position); // remove "TRUE"				
                        var boolLiteralLiteral = new BOOLLiteral(true, Semantics.Verifier);
                        boolLiteralLiteral.StartPosition = position;
                        eposition = position;
                        boolLiteralLiteral.EndPosition = eposition;
                        boolLiteralLiteral.ValidatePosition();
                        boolLiteralLiteral.StartFromEndPoint();

                        stack.Push(boolLiteralLiteral, position);
                        break;
                    }
                    /// <c> <boolean_literal> ::= FALSE </c>
                case RuleConstantsIL.RULE_BOOLEAN_LITERAL_FALSE:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out position); // remove "FALSE"				
                        var boolLiteralLiteral = new BOOLLiteral(false, Semantics.Verifier);
                        boolLiteralLiteral.StartPosition = position;
                        eposition = position;
                        boolLiteralLiteral.EndPosition = eposition;
                        boolLiteralLiteral.ValidatePosition();
                        boolLiteralLiteral.StartFromEndPoint();

                        stack.Push(boolLiteralLiteral, position);
                        break;
                    }
                    /// <c> <boolean_literal> ::= &#39;BOOL#0&#39; </c>
                case RuleConstantsIL.RULE_BOOLEAN_LITERAL_BOOLNUM0:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out position); // remove "bool#0"				
                        var boolLiteralLiteral = new BOOLLiteral(false, Semantics.Verifier);
                        boolLiteralLiteral.StartPosition = position;
                        eposition = position;
                        boolLiteralLiteral.EndPosition = eposition;
                        boolLiteralLiteral.ValidatePosition();
                        boolLiteralLiteral.StartFromEndPoint();

                        stack.Push(boolLiteralLiteral, position);
                        break;
                    }
                    /// <c> <boolean_literal> ::= &#39;BOOL#1&#39; </c>
                case RuleConstantsIL.RULE_BOOLEAN_LITERAL_BOOLNUM1:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out position); // remove "bool#1"				
                        var boolLiteralLiteral = new BOOLLiteral(true, Semantics.Verifier);
                        boolLiteralLiteral.StartPosition = position;
                        eposition = position;
                        boolLiteralLiteral.EndPosition = eposition;
                        boolLiteralLiteral.ValidatePosition();
                        boolLiteralLiteral.StartFromEndPoint();

                        stack.Push(boolLiteralLiteral, position);
                        break;
                    }
                    /// <c> <boolean_literal> ::= &#39;BOOL#&#39; TRUE </c>
                case RuleConstantsIL.RULE_BOOLEAN_LITERAL_BOOLNUM_TRUE:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove "bool#"				
                        stack.PopString(out position); // remove "true"				
                        var boolLiteralLiteral = new BOOLLiteral(true, Semantics.Verifier);
                        boolLiteralLiteral.StartPosition = position;
                        boolLiteralLiteral.EndPosition = eposition;
                        boolLiteralLiteral.ValidatePosition();
                        boolLiteralLiteral.StartFromEndPoint();

                        stack.Push(boolLiteralLiteral, position);
                        break;
                    }
                    /// <c> <boolean_literal> ::= &#39;BOOL#&#39; FALSE </c>
                case RuleConstantsIL.RULE_BOOLEAN_LITERAL_BOOLNUM_FALSE:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove "bool#"				
                        stack.PopString(out position); // remove "false"				
                        var boolLiteralLiteral = new BOOLLiteral(false, Semantics.Verifier);
                        boolLiteralLiteral.StartPosition = position;
                        boolLiteralLiteral.EndPosition = eposition;
                        boolLiteralLiteral.ValidatePosition();
                        boolLiteralLiteral.StartFromEndPoint();

                        stack.Push(boolLiteralLiteral, position);
                        break;
                    }
                    /// <c> <integer_literal> ::= <signed_integer> </c>		13
                case RuleConstantsIL.RULE_INTEGER_LITERAL:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <integer_literal> ::= &#39;binary_integer&#39; </c>	14
                case RuleConstantsIL.RULE_INTEGER_LITERAL_BINARY_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        string s = stack.PopString(out position);
                        s = TypeDefsGeneral.RemoveUnderLine(s);
                        long Value = TypeDefsGeneral.BinaryIntString2Integer(s.Trim());
                        var lValue = new LINTLiteral(Value, Semantics.Verifier);
                        lValue.StartPosition = position;
                        eposition = position;
                        lValue.EndPosition = eposition;
                        lValue.ValidatePosition();
                        lValue.StartFromEndPoint();

                        stack.Push(lValue, position);
                        break;
                    }
                    /// <c> <integer_literal> ::= &#39;octal_integer&#39; </c>	15
                case RuleConstantsIL.RULE_INTEGER_LITERAL_OCTAL_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        string s = stack.PopString(out position);
                        s = TypeDefsGeneral.RemoveUnderLine(s);
                        long Value = TypeDefsGeneral.OctIntString2Integer(s.Trim());
                        var lVal = new LINTLiteral(Value, Semantics.Verifier);
                        lVal.StartPosition = position;
                        eposition = position;
                        lVal.EndPosition = eposition;
                        lVal.ValidatePosition();
                        lVal.StartFromEndPoint();

                        stack.Push(lVal, position);
                        break;
                    }
                    /// <c> <integer_literal> ::= &#39;hex_integer&#39; </c>	16
                case RuleConstantsIL.RULE_INTEGER_LITERAL_HEX_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        string s = stack.PopString(out position);
                        s = TypeDefsGeneral.RemoveUnderLine(s);
                        long Value = TypeDefsGeneral.HexIntString2Integer(s.Trim());
                        var lVal = new LINTLiteral(Value, Semantics.Verifier);
                        lVal.StartPosition = position;
                        eposition = position;
                        lVal.EndPosition = eposition;
                        lVal.ValidatePosition();
                        lVal.StartFromEndPoint();

                        stack.Push(lVal, position);
                        break;
                    }
                    /// <c> <integer_literal> ::= &#39;integer_type_namePrefix&#39; <signed_integer> </c>
                case RuleConstantsIL.RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX:
                    {
                        Position position;
                        Position eposition;
                        long intVal = stack.PopInteger(out eposition);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(eposition, eposition,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // Remove "#"
                        ANYLiteral Val =
                            ParseElementsGeneral.getIntLiteralObject(Type_Name, intVal, Semantics.Verifier);
                        Val.StartPosition = position;
                        eposition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }

                    /// <c> <integer_literal> ::= &#39;integer_type_namePrefix&#39; &#39;binary_integer&#39; </c>
                case RuleConstantsIL.RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_BINARY_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        string s = stack.PopString(out eposition);
                        s = TypeDefsGeneral.RemoveUnderLine(s);
                        long Value = TypeDefsGeneral.BinaryIntString2Integer(s.Trim());
                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // Remove "#"
                        ANYLiteral Val =
                            ParseElementsGeneral.getIntLiteralObject(Type_Name, Value, Semantics.Verifier);
                        Val.StartPosition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }
                    /// <c> <integer_literal> ::= &#39;integer_type_namePrefix&#39; &#39;octal_integer&#39; </c>
                case RuleConstantsIL.RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_OCTAL_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        string s = stack.PopString(out eposition);
                        s = TypeDefsGeneral.RemoveUnderLine(s);
                        var Value = (int) TypeDefsGeneral.OctIntString2Integer(s.Trim());
                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // Remove "#"
                        ANYLiteral Val =
                            ParseElementsGeneral.getIntLiteralObject(Type_Name, Value, Semantics.Verifier);
                        Val.StartPosition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }
                    /// <c> <integer_literal> ::= &#39;integer_type_namePrefix&#39; &#39;hex_integer&#39; </c>
                case RuleConstantsIL.RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_HEX_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        string s = stack.PopString(out eposition);
                        s = TypeDefsGeneral.RemoveUnderLine(s);
                        var Value = (int) TypeDefsGeneral.HexIntString2Integer(s.Trim());
                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // Remove "#"
                        ANYLiteral Val =
                            ParseElementsGeneral.getIntLiteralObject(Type_Name, Value, Semantics.Verifier);
                        Val.StartPosition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }
                    /// <c> <real_literal> ::= Float </c>
                case RuleConstantsIL.RULE_REAL_LITERAL_FLOAT:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out position);
                        var realLiteral =
                            new REALLiteral(float.Parse(TypeDefsGeneral.RemoveUnderLine(str)), Semantics.Verifier);
                        realLiteral.StartPosition = position;
                        eposition = position;
                        realLiteral.EndPosition = eposition;
                        realLiteral.ValidatePosition();
                        realLiteral.StartFromEndPoint();

                        stack.Push(realLiteral, position);
                        break;
                    }
                    /// <c> <real_literal> ::= &#39;+&#39; Float </c>
                case RuleConstantsIL.RULE_REAL_LITERAL_PLUS_FLOAT:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out eposition);
                        stack.PopString(out position); //remove "+"
                        var realLiteral =
                            new REALLiteral(float.Parse(TypeDefsGeneral.RemoveUnderLine(str)), Semantics.Verifier);
                        realLiteral.StartPosition = position;
                        realLiteral.EndPosition = eposition;
                        realLiteral.ValidatePosition();
                        realLiteral.StartFromEndPoint();

                        stack.Push(realLiteral, position);
                        break;
                    }
                    /// <c> <real_literal> ::= &#39;-&#39; Float </c>
                case RuleConstantsIL.RULE_REAL_LITERAL_MINUS_FLOAT:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out eposition);
                        stack.PopString(out position); //remove "-"
                        var realLiteral =
                            new REALLiteral(-float.Parse(TypeDefsGeneral.RemoveUnderLine(str)), Semantics.Verifier);
                        realLiteral.StartPosition = position;
                        realLiteral.EndPosition = eposition;
                        realLiteral.ValidatePosition();
                        realLiteral.StartFromEndPoint();

                        stack.Push(realLiteral, position);
                        break;
                    }
                    /// <c> <real_literal> ::= FloatE <signed_integer> </c>
                case RuleConstantsIL.RULE_REAL_LITERAL_FLOATE:
                    {
                        Position position;
                        Position eposition;
                        long intVal = stack.PopInteger(out eposition);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(eposition, eposition,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var exponent = (int) intVal;
                        string str = stack.PopString(out position);
                        str = str.Substring(0, str.Length - 1); // remove "e"
                        var realLiteral =
                            new REALLiteral(
                                (float)
                                (float.Parse(TypeDefsGeneral.RemoveUnderLine(str))*
                                 Math.Pow(10, exponent)), Semantics.Verifier);
                        realLiteral.StartPosition = position;
                        realLiteral.EndPosition = eposition;
                        realLiteral.ValidatePosition();
                        realLiteral.StartFromEndPoint();

                        stack.Push(realLiteral, position);
                        break;
                    }
                    /// <c> <real_literal> ::= &#39;+&#39; FloatE <signed_integer> </c>
                case RuleConstantsIL.RULE_REAL_LITERAL_PLUS_FLOATE:
                    {
                        Position position;
                        Position eposition;
                        long intVal = stack.PopInteger(out eposition);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(eposition, eposition,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var exponent = (int) intVal;
                        string str = stack.PopString();
                        str = str.Substring(0, str.Length - 1); // remove "e"
                        stack.PopString(out position); //remove "+"
                        var realLiteral =
                            new REALLiteral(
                                (float)
                                (float.Parse(TypeDefsGeneral.RemoveUnderLine(str))*
                                 Math.Pow(10, exponent)), Semantics.Verifier);
                        realLiteral.StartPosition = position;
                        realLiteral.EndPosition = eposition;
                        realLiteral.ValidatePosition();
                        realLiteral.StartFromEndPoint();

                        stack.Push(realLiteral, position);
                        break;
                    }
                    /// <c> <real_literal> ::= &#39;-&#39; FloatE <signed_integer> </c>
                case RuleConstantsIL.RULE_REAL_LITERAL_MINUS_FLOATE:
                    {
                        Position position;
                        Position eposition;
                        long intVal = stack.PopInteger(out eposition);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(eposition, eposition,
                                                                     string.Format(
                                                                         "{0} Is out of range.( Integer expected )",
                                                                         intVal));
                        }
                        var exponent = (int) intVal;
                        string str = stack.PopString();
                        str = str.Substring(0, str.Length - 1); // remove "e"
                        stack.PopString(out position); //remove "-"
                        var realLiteral =
                            new REALLiteral(
                                (float)
                                (-float.Parse(TypeDefsGeneral.RemoveUnderLine(str))*
                                 Math.Pow(10, exponent)), Semantics.Verifier);
                        realLiteral.StartPosition = position;
                        realLiteral.EndPosition = eposition;
                        realLiteral.ValidatePosition();
                        realLiteral.StartFromEndPoint();

                        stack.Push(realLiteral, position);
                        break;
                    }
                    /// <c> <real_literal> ::= &#39;real_type_namePrefix&#39; Float </c>
                case RuleConstantsIL.RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_FLOAT:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out eposition);
                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // remove "#"
                        double Value = (double.Parse(TypeDefsGeneral.RemoveUnderLine(str)));
                        ANYLiteral Val =
                            ParseElementsGeneral.getRealLiteralObject(Type_Name, Value, Semantics.Verifier);
                        Val.StartPosition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }
                    /// <c> <real_literal> ::= &#39;real_type_namePrefix&#39; &#39;+&#39; Float </c>
                case RuleConstantsIL.RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_PLUS_FLOAT:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out eposition);
                        stack.PopString(); //remove "+"
                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // remove "#"
                        double Value = (double.Parse(TypeDefsGeneral.RemoveUnderLine(str)));
                        ANYLiteral Val =
                            ParseElementsGeneral.getRealLiteralObject(Type_Name, Value, Semantics.Verifier);
                        Val.StartPosition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }
                    /// <c> <real_literal> ::= &#39;real_type_namePrefix&#39; &#39;-&#39; Float </c>
                case RuleConstantsIL.RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_MINUS_FLOAT:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out eposition);
                        stack.PopString(); //remove "-"
                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // remove "#"
                        double Value = (-double.Parse(TypeDefsGeneral.RemoveUnderLine(str)));
                        ANYLiteral Val =
                            ParseElementsGeneral.getRealLiteralObject(Type_Name, Value, Semantics.Verifier);
                        Val.StartPosition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }
                    /// <c> <real_literal> ::= &#39;real_type_namePrefix&#39; FloatE <signed_integer> </c>
                case RuleConstantsIL.RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_FLOATE:
                    {
                        Position position;
                        Position eposition;
                        long intVal = stack.PopInteger(out eposition);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(eposition, eposition,
                                                                     string.Format(
                                                                         "{0} Is out of range.( Integer expected )",
                                                                         intVal));
                        }
                        var exponent = (int) intVal;
                        string str = stack.PopString();
                        str = str.Substring(0, str.Length - 1); // remove "e"
                        double Value = (double.Parse(TypeDefsGeneral.RemoveUnderLine(str))*
                                        Math.Pow(10, exponent));

                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // remove "#"
                        ANYLiteral Val =
                            ParseElementsGeneral.getRealLiteralObject(Type_Name, Value, Semantics.Verifier);
                        Val.StartPosition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }
                    /// <c> <real_literal> ::= &#39;real_type_namePrefix&#39; &#39;+&#39; FloatE <signed_integer> </c>
                case RuleConstantsIL.RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_PLUS_FLOATE:
                    {
                        Position position;
                        Position eposition;
                        long intVal = stack.PopInteger(out eposition);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(eposition, eposition,
                                                                     string.Format(
                                                                         "{0} Is out of range.( Integer expected )",
                                                                         intVal));
                        }
                        var exponent = (int) intVal;
                        string str = stack.PopString();
                        str = str.Substring(0, str.Length - 1); // remove "e"
                        stack.PopString(out position); // remove "+"
                        double Value = (double.Parse(TypeDefsGeneral.RemoveUnderLine(str))*
                                        Math.Pow(10, exponent));

                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // remove "#"
                        ANYLiteral Val =
                            ParseElementsGeneral.getRealLiteralObject(Type_Name, Value, Semantics.Verifier);
                        Val.StartPosition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }
                    /// <c> <real_literal> ::= &#39;real_type_namePrefix&#39; &#39;-&#39; FloatE <signed_integer> </c>
                case RuleConstantsIL.RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_MINUS_FLOATE:
                    {
                        Position position;
                        Position eposition;
                        long intVal = stack.PopInteger(out eposition);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(eposition, eposition,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var exponent = (int) intVal;
                        string str = stack.PopString();
                        str = str.Substring(0, str.Length - 1); // remove "e"
                        stack.PopString(out position); // remove "-"
                        double Value = (-double.Parse(TypeDefsGeneral.RemoveUnderLine(str))*
                                        Math.Pow(10, exponent));

                        string Type_Name = stack.PopString(out position).Trim().ToUpper();
                        Type_Name = Type_Name.Substring(0, Type_Name.Length - 1); // remove "#"
                        ANYLiteral Val =
                            ParseElementsGeneral.getRealLiteralObject(Type_Name, Value, Semantics.Verifier);
                        Val.StartPosition = position;
                        Val.EndPosition = eposition;
                        Val.ValidatePosition();
                        Val.StartFromEndPoint();

                        stack.Push(Val, position);
                        break;
                    }

                    /// <c> <character_string> ::= &#39;single_byte_character_string&#39; </c>	21
                case RuleConstantsIL.RULE_CHARACTER_STRING_SINGLE_BYTE_CHARACTER_STRING:
                    {
                        Position position;
                        string Value = stack.PopString(out position);
                        Position eposition;
                        //Value = Value.Substring(1,Value.Length-2);
                        var lit = new SINGLE_CHAR_STRING_LITERAL(Value, Semantics.Verifier);
                        eposition = position;
                        lit.StartPosition = position;
                        lit.EndPosition = eposition;
                        lit.ValidatePosition();
                        lit.StartFromEndPoint();

                        stack.Push(lit, position);
                        break;
                    }
                    /// <c> <character_string> ::= &#39;double_byte_character_string&#39; </c>	22
                case RuleConstantsIL.RULE_CHARACTER_STRING_DOUBLE_BYTE_CHARACTER_STRING:
                    {
                        Position position;
                        Position eposition;
                        string Value = stack.PopString(out position);
                        //Value = Value.Substring(1,Value.Length-2);
                        var lit = new DOUBLE_CHAR_STRING_LITERAL(Value, Semantics.Verifier);
                        eposition = position;
                        lit.StartPosition = position;
                        lit.EndPosition = eposition;
                        lit.ValidatePosition();
                        lit.StartFromEndPoint();

                        stack.Push(lit, position);
                        break;
                    }
                    /// <c> <time_literal> ::= <duration> </c>	23	
                case RuleConstantsIL.RULE_TIME_LITERAL:
                    {
                        break;
                    }
                    /// <c> <time_literal> ::= <time_of_day> </c>	24
                case RuleConstantsIL.RULE_TIME_LITERAL2:
                    {
                        break;
                    }
                    /// <c> <time_literal> ::= <date> </c>	25
                case RuleConstantsIL.RULE_TIME_LITERAL3:
                    {
                        break;
                    }
                    /// <c> <time_literal> ::= <date_and_time> </c>		26
                case RuleConstantsIL.RULE_TIME_LITERAL4:
                    {
                        break;
                    }
                    /// <c> <duration> ::= &#39;T#&#39; <interval> </c>	
                case RuleConstantsIL.RULE_DURATION_TNUM:
                    {
                        stack.Remove(1);
                        break;
                    }
                    /// <c> <duration> ::= &#39;T#-&#39; <interval> </c>	
                case RuleConstantsIL.RULE_DURATION_TNUMMINUS:
                    {
                        stack.Remove(1);
                        break;
                    }
                    /// <c> <duration> ::= &#39;TIME#&#39; <interval> </c>
                case RuleConstantsIL.RULE_DURATION_TIMENUM:
                    {
                        stack.Remove(1);
                        break;
                    }
                    /// <c> <duration> ::= &#39;TIME#-&#39; <interval> </c>
                case RuleConstantsIL.RULE_DURATION_TIMENUMMINUS:
                    {
                        stack.Remove(1);
                        break;
                    }
                    /// <c> <interval> ::= <days> </c>	31
                case RuleConstantsIL.RULE_INTERVAL:
                    {
                        break;
                    }
                    /// <c> <interval> ::= <hours> </c>		32
                case RuleConstantsIL.RULE_INTERVAL2:
                    {
                        break;
                    }
                    /// <c> <interval> ::= <minutes> </c>	33
                case RuleConstantsIL.RULE_INTERVAL3:
                    {
                        break;
                    }
                    /// <c> <interval> ::= <seconds> </c>	34
                case RuleConstantsIL.RULE_INTERVAL4:
                    {
                        break;
                    }
                    /// <c> <interval> ::= <milliseconds> </c>	35
                case RuleConstantsIL.RULE_INTERVAL5:
                    {
                        break;
                    }
                    /// <c> <days> ::= integerd </c>
                case RuleConstantsIL.RULE_DAYS_INTEGERD:
                    {
                        Position position;
                        Position eposition;
                        string days = stack.PopString(out position);
                        days = days.Substring(0, days.Length - 1);
                        var dayLiteral = new DayLiteral(int.Parse(days), Semantics.Verifier);
                        eposition = position;
                        dayLiteral.StartPosition = position;
                        dayLiteral.EndPosition = eposition;
                        dayLiteral.ValidatePosition();
                        dayLiteral.StartFromEndPoint();

                        stack.Push(dayLiteral, position);
                        break;
                    }
                    /// <c> <days> ::= floatd </c>
                case RuleConstantsIL.RULE_DAYS_FLOATD:
                    {
                        Position position;
                        Position eposition;
                        string fl = stack.PopString(out position); //integerd 

                        float Value = float.Parse(fl);
                        var duration = new Duration(Value, 0, 0, 0, 0, Semantics.Verifier);
                        eposition = position;
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <days> ::= integerdu <hours> </c>
                case RuleConstantsIL.RULE_DAYS_INTEGERDU:
                    {
                        Position position;
                        Position eposition;
                        var HD = (Duration) stack.Pop(); // remove "<hours>"
                        eposition = HD.EndPosition;

                        string str = stack.PopString(out position); //integeru 
                        str = str.Substring(0, str.Length - 1);
                        int DayValue = int.Parse(str);
                        var Duration =
                            new Duration(DayValue, HD.Hour, HD.Minutes, HD.Seconds, HD.MilliSeconds,
                                         Semantics.Verifier);
                        Duration.StartPosition = position;
                        Duration.EndPosition = eposition;
                        Duration.ValidatePosition();
                        Duration.StartFromEndPoint();

                        stack.Push(Duration, position);
                        break;
                    }
                    /// <c> <days> ::= integerd <hours> </c>
                case RuleConstantsIL.RULE_DAYS_INTEGERD2:
                    {
                        Position position;
                        Position eposition;
                        var HD = (Duration) stack.Pop(); // <hours>
                        eposition = HD.EndPosition;
                        string str = stack.PopString(out position); //integerd 
                        str = str.Substring(0, str.Length - 1);
                        int DayValue = int.Parse(str);

                        var duration =
                            new Duration(DayValue, HD.Hour, HD.Minutes, HD.Seconds, HD.MilliSeconds,
                                         Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <hours> ::= integerh </c>
                case RuleConstantsIL.RULE_HOURS_INTEGERH:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out position); //integerh
                        str = str.Substring(0, str.Length - 1);
                        int Value = int.Parse(str); // remove "h"
                        var duration = new Duration(Value, 0, 0, 0, Semantics.Verifier);
                        eposition = position;
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }

                    /// <c> <hours> ::= floath <minutes> </c>
                case RuleConstantsIL.RULE_HOURS_FLOATH:
                    {
                        Position position;
                        Position eposition;
                        var MD = (Duration) stack.Pop(out eposition); // <hours>
                        string str = stack.PopString(out position); //integerh					
                        float Value = float.Parse(str);
                        var duration =
                            new Duration(0, Value, MD.Minutes, MD.Seconds, MD.MilliSeconds, Semantics.Verifier);
                        eposition = position;
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <hours> ::= integerhu <minutes> </c>
                case RuleConstantsIL.RULE_HOURS_INTEGERHU:
                    {
                        Position position;
                        Position eposition;
                        var MD = (Duration) stack.Pop(out eposition); // <minutes>			
                        eposition = MD.EndPosition;

                        string str = stack.PopString(out position); //integerhu
                        str = str.Substring(0, str.Length - 2); // remove "h_"					
                        int HourValue = int.Parse(str);
                        var duration =
                            new Duration(HourValue, MD.Minutes, MD.Seconds, MD.MilliSeconds, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <hours> ::= integerh <minutes> </c>
                case RuleConstantsIL.RULE_HOURS_INTEGERH2:
                    {
                        Position position;
                        Position eposition;
                        var Duration = (Duration) stack.Pop(); // remove <minutes>			
                        eposition = Duration.EndPosition;

                        string str = stack.PopString(out position); //integerh
                        str = str.Substring(0, str.Length - 1); // remove "h"					
                        int HourValue = int.Parse(str);
                        var duration =
                            new Duration(HourValue, Duration.Minutes, Duration.Seconds,
                                         Duration.MilliSeconds, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <minutes> ::= integerm </c>
                case RuleConstantsIL.RULE_MINUTES_INTEGERM:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out position); //integerm
                        str = str.Substring(0, str.Length - 1); // remove "m"					
                        int MinuteValue = int.Parse(str);
                        var duration = new Duration(MinuteValue, 0, 0, Semantics.Verifier);
                        eposition = position;
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <minutes> ::= floatm </c>
                case RuleConstantsIL.RULE_MINUTES_FLOATM:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out position); //integerm					
                        float MinValue = float.Parse(str);
                        var duration = new Duration(0,0,MinValue, 0, 0, Semantics.Verifier);
                        eposition = position;
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <minutes> ::= integermu <seconds> </c>
                case RuleConstantsIL.RULE_MINUTES_INTEGERMU:
                    {
                        Position position;
                        Position eposition;
                        var Duration = (Duration) stack.Pop(); // remove <Secondes>			
                        eposition = Duration.EndPosition;

                        string str = stack.PopString(out position); //integermu
                        str = str.Substring(0, str.Length - 2); // remove "m_"					
                        int MinValue = int.Parse(str);
                        var duration =
                            new Duration(MinValue, Duration.Seconds, Duration.MilliSeconds, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <minutes> ::= integerm <seconds> </c>
                case RuleConstantsIL.RULE_MINUTES_INTEGERM2:
                    {
                        Position position;
                        Position eposition;
                        var Duration = (Duration) stack.Pop(); // remove <Secondes>			
                        eposition = Duration.EndPosition;

                        string str = stack.PopString(out position); //integerm
                        str = str.Substring(0, str.Length - 1); // remove "m"					
                        int MinValue = int.Parse(str);
                        var duration =
                            new Duration(MinValue, Duration.Seconds, Duration.MilliSeconds, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <seconds> ::= integers </c>
                case RuleConstantsIL.RULE_SECONDS_INTEGERS:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out position); //integers
                        str = str.Substring(0, str.Length - 1); // remove "s"					

                        int SecValue = int.Parse(str);
                        var duration = new Duration(SecValue, 0, Semantics.Verifier);
                        duration.StartPosition = position;
                        eposition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <seconds> ::= floats </c>
                case RuleConstantsIL.RULE_SECONDS_FLOATS:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out position); //integers					
                        float SecValue = float.Parse(str);
                        var duration = new Duration(0,0,0,SecValue, 0, Semantics.Verifier);
                        eposition = position;
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();
                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <seconds> ::= integersu <milliseconds> </c>
                case RuleConstantsIL.RULE_SECONDS_INTEGERSU:
                    {
                        Position position;
                        Position eposition;
                        var Duration = (Duration) stack.Pop();
                        eposition = Duration.EndPosition;

                        string str = stack.PopString(out position); //integersu
                        str = str.Substring(0, str.Length - 2); // remove "s_"					
                        int SecValue = int.Parse(str);
                        var duration = new Duration(SecValue, Duration.MilliSeconds, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <seconds> ::= integers <milliseconds> </c>
                case RuleConstantsIL.RULE_SECONDS_INTEGERS2:
                    {
                        Position position;
                        Position eposition;
                        var Duration = (Duration) stack.Pop();
                        eposition = Duration.EndPosition;

                        string str = stack.PopString(out position); //integers
                        str = str.Substring(0, str.Length - 1); // remove "s"					
                        int SecValue = int.Parse(str);
                        var duration = new Duration(SecValue, Duration.MilliSeconds, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <milliseconds> ::= integerms </c>
                case RuleConstantsIL.RULE_MILLISECONDS_INTEGERMS:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out position); //integerms
                        str = str.Substring(0, str.Length - 2); // remove "ms"					
                        int MilliSecValue = int.Parse(str);
                        var duration = new Duration(MilliSecValue, Semantics.Verifier);
                        duration.StartPosition = position;
                        eposition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <milliseconds> ::= floatms </c>
                case RuleConstantsIL.RULE_MILLISECONDS_FLOATMS:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out position); //integerms
                        float MilliSecValue = float.Parse(str);
                        var duration = new Duration(0,0,0,0,MilliSecValue, Semantics.Verifier);
                        eposition = position;
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <time_of_day> ::= &#39;TIME_OF_DAY#&#39; <daytime> </c>
                case RuleConstantsIL.RULE_TIME_OF_DAY_TIME_OF_DAYNUM:
                    {
                        stack.Remove(1); // remove "TIME_OF_DAY#"
                        break;
                    }
                    /// <c> <time_of_day> ::= &#39;TOD#&#39; <daytime> </c>
                case RuleConstantsIL.RULE_TIME_OF_DAY_TODNUM:
                    {
                        stack.Remove(1); // remove "TOD#"
                        break;
                    }
                    /// <c> <daytime> ::= <day_hour> &#39;:&#39; <day_minute> &#39;:&#39; <day_second> </c>	56
                case RuleConstantsIL.RULE_DAYTIME_COLON_COLON:
                    {
                        Position position;
                        Position eposition;
                        var daySecLiteral = (DaySecLiteral) stack.Pop();
                        eposition = daySecLiteral.EndPosition;

                        stack.PopString(); // Removing ":"
                        var dayMinLiteral = (DayMinLiteral) stack.Pop();
                        stack.PopString(); // Removing ":"
                        var dayHourLiteral = (DayHourLiteral) stack.Pop();
                        position = dayHourLiteral.StartPosition;
                        var dayTime =
                            new DayTime(dayHourLiteral.Value, dayMinLiteral.Value, daySecLiteral.Value,
                                        Semantics.Verifier);
                        dayTime.StartPosition = position;
                        dayTime.EndPosition = eposition;
                        dayTime.ValidatePosition();
                        dayTime.StartFromEndPoint();

                        stack.Push(dayTime, position);
                        break;
                    }
                    /// <c> <day_hour> ::= integer </c>	57
                case RuleConstantsIL.RULE_DAY_HOUR_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        long intVal = stack.PopInteger(out position);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(position, position,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var dayHourLiteral = new DayHourLiteral((int) intVal, Semantics.Verifier);
                        dayHourLiteral.StartPosition = position;
                        eposition = position;
                        dayHourLiteral.EndPosition = eposition;
                        dayHourLiteral.ValidatePosition();
                        dayHourLiteral.StartFromEndPoint();

                        stack.Push(dayHourLiteral, position);
                        break;
                    }
                    /// <c> <day_minute> ::= integer </c>	58
                case RuleConstantsIL.RULE_DAY_MINUTE_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        long intVal = stack.PopInteger(out position);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(position, position,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var dayMinLiteral = new DayMinLiteral((int) intVal, Semantics.Verifier);
                        dayMinLiteral.StartPosition = position;
                        eposition = position;
                        dayMinLiteral.EndPosition = eposition;
                        dayMinLiteral.ValidatePosition();
                        dayMinLiteral.StartFromEndPoint();

                        stack.Push(dayMinLiteral, position);
                        break;
                    }
                    /// <c> <day_second> ::= integer </c>	59
                case RuleConstantsIL.RULE_DAY_SECOND_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        var daySecLiteral =
                            new DaySecLiteral(stack.PopInteger(out position), Semantics.Verifier);
                        daySecLiteral.StartPosition = position;
                        eposition = position;
                        daySecLiteral.EndPosition = eposition;
                        daySecLiteral.ValidatePosition();
                        daySecLiteral.StartFromEndPoint();

                        stack.Push(daySecLiteral, position);
                        break;
                    }
                    /// <c> <day_second> ::= Float </c>
                case RuleConstantsIL.RULE_DAY_SECOND_FLOAT:
                    {
                        Position position;
                        Position eposition;
                        float DaySecValue = stack.PopFloat(out position);
                        eposition = position;
                        var daySecLiteral = new DaySecLiteral(DaySecValue, Semantics.Verifier);
                        daySecLiteral.StartPosition = position;
                        daySecLiteral.EndPosition = eposition;
                        daySecLiteral.ValidatePosition();
                        daySecLiteral.StartFromEndPoint();

                        stack.Push(daySecLiteral, position);
                        break;
                    }
                    /// <c> <date> ::= &#39;DATE#&#39; <date_literal> </c>
                case RuleConstantsIL.RULE_DATE_DATENUM:
                    {
                        Position position;
                        Position eposition;
                        var date = (DATE) stack.Pop();
                        eposition = date.EndPosition;
                        stack.Pop(out position); // Remove "DATE#" 

                        date.StartPosition = position;
                        date.EndPosition = eposition;
                        date.ValidatePosition();
                        date.StartFromEndPoint();

                        stack.Push(date, position);
                        break;
                    }
                    /// <c> <date> ::= &#39;D#&#39; <date_literal> </c>
                case RuleConstantsIL.RULE_DATE_DNUM:
                    {
                        goto case RuleConstantsIL.RULE_DATE_DATENUM;
                    }
                    /// <c> <date_literal> ::= <year> &#39;-&#39; <month> &#39;-&#39; <day> </c>	63
                case RuleConstantsIL.RULE_DATE_LITERAL_MINUS_MINUS:
                    {
                        Position position;
                        Position eposition;
                        var dayLiteral = (DayLiteral) stack.Pop();
                        eposition = dayLiteral.EndPosition;
                        stack.PopString(); // remove "-"
                        var monthLiteral = (MonthLiteral) stack.Pop();
                        stack.PopString(); // remove "-"
                        var yearLiteral = (YearLiteral) stack.Pop(out position);

                        var date =
                            new DATE(yearLiteral.Value, monthLiteral.Value, dayLiteral.Value, Semantics.Verifier);
                        date.StartPosition = position;
                        date.EndPosition = eposition;
                        date.ValidatePosition();
                        date.StartFromEndPoint();

                        stack.Push(date, position);
                        break;
                    }
                    /// <c> <year> ::= integer </c>	64
                case RuleConstantsIL.RULE_YEAR_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        long intVal = stack.PopInteger(out position);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(position, position,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var yearLiteral = new YearLiteral((int) intVal, Semantics.Verifier);
                        yearLiteral.StartPosition = position;
                        eposition = position;
                        yearLiteral.EndPosition = eposition;
                        yearLiteral.ValidatePosition();
                        yearLiteral.StartFromEndPoint();

                        stack.Push(yearLiteral, position);
                        break;
                    }
                    /// <c> <month> ::= integer </c>	65
                case RuleConstantsIL.RULE_MONTH_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        long intVal = stack.PopInteger(out position);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(position, position,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        eposition = position;
                        var monthLiteral = new MonthLiteral((int) intVal, Semantics.Verifier);
                        monthLiteral.StartPosition = position;
                        monthLiteral.EndPosition = eposition;
                        monthLiteral.ValidatePosition();
                        monthLiteral.StartFromEndPoint();

                        stack.Push(monthLiteral, position);
                        break;
                    }
                    /// <c> <day> ::= integer </c>	66
                case RuleConstantsIL.RULE_DAY_INTEGER:
                    {
                        Position position;
                        Position eposition;
                        long intVal = stack.PopInteger(out position);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(position, position,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var dayLiteral = new DayLiteral((int) intVal, Semantics.Verifier);
                        dayLiteral.StartPosition = position;
                        eposition = position;
                        dayLiteral.EndPosition = eposition;
                        dayLiteral.ValidatePosition();
                        dayLiteral.StartFromEndPoint();

                        stack.Push(dayLiteral, position);
                        break;
                    }
                    /// <c> <date_and_time> ::= &#39;DATE_AND_TIME&#39; &#39;#&#39; <date_literal> &#39;-&#39; <daytime> </c>	67
                case RuleConstantsIL.RULE_DATE_AND_TIME_DATE_AND_TIMENUM_MINUS:
                    {
                        Position position;
                        Position eposition;
                        var dayTime = (DayTime) stack.Pop();
                        eposition = dayTime.EndPosition;
                        stack.PopString(); // remove "-"
                        var date = (DATE) stack.Pop(out position); //<date_literal>
                        stack.PopString(out position); // remove "DATE_AND_TIME#"
                        var date_and_time = new DATE_AND_TIME(date, dayTime, Semantics.Verifier);
                        date_and_time.StartPosition = position;
                        date_and_time.EndPosition = eposition;
                        date_and_time.ValidatePosition();
                        date_and_time.StartFromEndPoint();

                        stack.Push(date_and_time, position);
                        break;
                    }
                    /// <c> <date_and_time> ::= DT &#39;#&#39; <date_literal> &#39;-&#39; <daytime> </c>	68
                case RuleConstantsIL.RULE_DATE_AND_TIME_DTNUM_MINUS:
                    {
                        goto case RuleConstantsIL.RULE_DATE_AND_TIME_DATE_AND_TIMENUM_MINUS;
                    }
                    /// <c> <non_generic_type_name> ::= <elementary_type_name> </c>	69
                case RuleConstantsIL.RULE_NON_GENERIC_TYPE_NAME:
                    {
                        break;
                    }
                    /// <c> <elementary_type_name> ::= <numeric_type_name> </c>	70
                case RuleConstantsIL.RULE_ELEMENTARY_TYPE_NAME: // It works for all "Elementary Types"
                    {
                        //						Position position ;
                        //						Position eposition ;
                        //						string type_name = stack.PopString(out position);					
                        //						TypeRefrence typeRefrence = new TypeRefrence(type_name) ;
                        //						typeRefrence.StartPosition = position;
                        //						typeRefrence.EndPosition   = eposition;
                        //						typeRefrence.ValidatePosition();
                        //						typeRefrence.StartFromEndPoint();
                        //
                        //						stack.Push(typeRefrence,position);
                        break;
                    }
                    /// <c> <elementary_type_name> ::= &#39;date_type_name&#39; </c>
                case RuleConstantsIL.RULE_ELEMENTARY_TYPE_NAME_DATE_TYPE_NAME:
                    {
                        break;
                    }
                    /// <c> <elementary_type_name> ::= <bit_string_type_name> </c>	72
                case RuleConstantsIL.RULE_ELEMENTARY_TYPE_NAME2:
                    {
                        break;
                    }
                    /// <c> <elementary_type_name> ::= STRING </c>	73
                case RuleConstantsIL.RULE_ELEMENTARY_TYPE_NAME_STRING:
                    {
                        break;
                    }
                    /// <c> <elementary_type_name> ::= WSTRING </c>	74
                case RuleConstantsIL.RULE_ELEMENTARY_TYPE_NAME_WSTRING:
                    {
                        break;
                    }
                    /// <c> <elementary_type_name> ::= TIME </c>	75
                case RuleConstantsIL.RULE_ELEMENTARY_TYPE_NAME_TIME:
                    {
                        break;
                    }
                    /// <c> <numeric_type_name> ::= <real_type_name> </c>	77
                case RuleConstantsIL.RULE_NUMERIC_TYPE_NAME_REAL_TYPE_NAME:
                    {
                        break;
                    }
                    /*					/// <c> <real_type_name> ::= REAL </c>	88
                            case RuleConstants.RULE_REAL_TYPE_NAME_REAL:
                            {
                                break;
                            }
                                /// <c> <real_type_name> ::= LREAL </c>	89
                            case RuleConstants.RULE_REAL_TYPE_NAME_LREAL:
                            {
                                break;
                            }*/
                    /// <c> <bit_string_type_name> ::= BOOL </c>	95
                case RuleConstantsIL.RULE_BIT_STRING_TYPE_NAME_BOOL:
                    {
                        break;
                    }
                    /// <c> <bit_string_type_name> ::= BYTE </c>	96
                case RuleConstantsIL.RULE_BIT_STRING_TYPE_NAME_BYTE:
                    {
                        break;
                    }
                    /// <c> <bit_string_type_name> ::= WORD </c>	97	
                case RuleConstantsIL.RULE_BIT_STRING_TYPE_NAME_WORD:
                    {
                        break;
                    }
                    /// <c> <bit_string_type_name> ::= DWORD </c>	98
                case RuleConstantsIL.RULE_BIT_STRING_TYPE_NAME_DWORD:
                    {
                        break;
                    }
                    /// <c> <bit_string_type_name> ::= LWORD </c>	99
                case RuleConstantsIL.RULE_BIT_STRING_TYPE_NAME_LWORD:
                    {
                        break;
                    }
                    /// <c> <array_initialization> ::= &#39;[&#39; <array_initial_elementsList> &#39;]&#39; </c>	109
                case RuleConstantsIL.RULE_ARRAY_INITIALIZATION_LBRACKET_RBRACKET:
                    {
                        Position eposition;
                        stack.Pop(out eposition); // remove "]"
                        stack.Remove(1); // remove "["

                        break;
                    }
                    /// <c> <array_initial_elementsList> ::= <array_initial_elements> </c>	110
                case RuleConstantsIL.RULE_ARRAY_INITIAL_ELEMENTSLIST:
                    {
                        Position position;
                        Position eposition;
                        var arrayCell_initialization =
                            (ArrayCell_initialization) stack.Pop();
                        var newArray_Initialization =
                            new Array_Initialization(Semantics.Verifier);
                        newArray_Initialization.Add(arrayCell_initialization);
                        position = arrayCell_initialization.StartPosition;
                        eposition = arrayCell_initialization.EndPosition;
                        newArray_Initialization.StartPosition = position;
                        newArray_Initialization.EndPosition = eposition;
                        newArray_Initialization.ValidatePosition();
                        newArray_Initialization.StartFromEndPoint();

                        stack.Push(newArray_Initialization, position);
                        break;
                    }
                    /// <c> <array_initial_elementsList> ::= <array_initial_elements> &#39;,&#39; <array_initial_elementsList> </c>111
                case RuleConstantsIL.RULE_ARRAY_INITIAL_ELEMENTSLIST_COMMA:
                    {
                        Position position;
                        Position eposition;
                        var array_Initialization = (Array_Initialization) stack.Pop();
                        stack.Pop();
                        var arrayCell_initialization =
                            (ArrayCell_initialization) stack.Pop();
                        var newArray_Initialization =
                            new Array_Initialization(Semantics.Verifier);
                        newArray_Initialization.Add(arrayCell_initialization);
                        newArray_Initialization.Add(array_Initialization);
                        position = arrayCell_initialization.StartPosition;
                        eposition = array_Initialization.EndPosition;
                        newArray_Initialization.StartPosition = position;
                        newArray_Initialization.EndPosition = eposition;
                        newArray_Initialization.ValidatePosition();
                        newArray_Initialization.StartFromEndPoint();

                        stack.Push(newArray_Initialization, position);
                        break;
                    }
                    /// <c> <array_initial_elements> ::= <array_initial_element> </c>	112
                case RuleConstantsIL.RULE_ARRAY_INITIAL_ELEMENTS:
                    {
                        // Do nothing
                        break;
                    }
                    /// <c> <array_initial_elements> ::= integer &#39;(&#39; &#39;)&#39; </c>	113
                case RuleConstantsIL.RULE_ARRAY_INITIAL_ELEMENTS_INTEGER_LPARAN_RPARAN:
                    {
                        //TODO: fill (question: what is the meaning of "integer ()" )
                        break;
                    }
                    /// <c> <array_initial_elements> ::= integer &#39;(&#39; <array_initial_element> &#39;)&#39; </c>	114
                case RuleConstantsIL.RULE_ARRAY_INITIAL_ELEMENTS_INTEGER_LPARAN_RPARAN2:
                    {
                        Position position;
                        Position eposition;
                        var arrayCellInitialization =
                            new ArrayCell_initialization_Simple(Semantics.Verifier);
                        stack.PopString(out eposition); // remove ")" 
                        stack.PopString(); // remove "(" 
                        long intVal = stack.PopInteger(out position);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(position, position,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var RepetitionValue = (int) intVal;
                        arrayCellInitialization.Value = new Var_Initialization_Constant(Semantics.Verifier);
                        arrayCellInitialization.RepetitionValue = RepetitionValue;
                        arrayCellInitialization.StartPosition = position;
                        arrayCellInitialization.EndPosition = eposition;
                        arrayCellInitialization.ValidatePosition();
                        arrayCellInitialization.StartFromEndPoint();

                        stack.Push(arrayCellInitialization, position);
                        break;
                    }
                    /// <c> <array_initial_element> ::= <var_initialization> </c>
                case RuleConstantsIL.RULE_ARRAY_INITIAL_ELEMENT:
                    {
                        var arrayCell_initialization_Simple =
                            new ArrayCell_initialization_Simple(Semantics.Verifier);
                        var var_initialization = (Var_initialization) stack.Pop();
                        arrayCell_initialization_Simple.Value = var_initialization;
                        arrayCell_initialization_Simple.StartPosition = var_initialization.StartPosition;
                        arrayCell_initialization_Simple.EndPosition = var_initialization.EndPosition;

                        stack.Push(arrayCell_initialization_Simple,
                                   arrayCell_initialization_Simple.StartPosition);
                        break;
                    }
                    /// <c> <structure_initialization> ::= &#39;(&#39; <structure_element_initializations> &#39;)&#39; </c>		119
                case RuleConstantsIL.RULE_STRUCTURE_INITIALIZATION_LPARAN_RPARAN:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove ")"
                        var structure_initialization =
                            (Structure_initialization) stack.Pop();
                        stack.PopString(out position); // remove "("
                        var var_Initialization_structure =
                            new Var_Initialization_structure(Semantics.Verifier);
                        var_Initialization_structure.structure_initialization = structure_initialization;
                        var_Initialization_structure.StartPosition = position;
                        var_Initialization_structure.EndPosition = eposition;
                        var_Initialization_structure.ValidatePosition();
                        var_Initialization_structure.StartFromEndPoint();

                        stack.Push(var_Initialization_structure, position);
                        break;
                    }
                    /// <c> <structure_element_initializations> ::=  <structure_element_initialization> &#39;,&#39;<structure_element_initializations> </c>	120
                case RuleConstantsIL.RULE_STRUCTURE_ELEMENT_INITIALIZATIONS_COMMA:
                    {
                        Position position;
                        Position eposition;
                        var structure_initialization =
                            (Structure_initialization) stack.Pop();
                        eposition = structure_initialization.EndPosition;
                        var structure_element_initialization =
                            (Structure_element_initialization) stack.Pop(out position);
                        position = structure_initialization.StartPosition;
                        structure_initialization.Add(structure_element_initialization);
                        structure_initialization.StartPosition = position;
                        structure_initialization.EndPosition = eposition;
                        structure_initialization.ValidatePosition();
                        structure_initialization.StartFromEndPoint();

                        stack.Push(structure_initialization, position);
                        break;
                    }
                    /// <c> <structure_element_initializations> ::= <structure_element_initialization> </c>		120
                case RuleConstantsIL.RULE_STRUCTURE_ELEMENT_INITIALIZATIONS:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove ";"
                        var structure_element_initialization =
                            (Structure_element_initialization) stack.Pop();
                        position = structure_element_initialization.StartPosition;
                        eposition = structure_element_initialization.EndPosition;
                        var structure_element_initializations =
                            new Structure_initialization(Semantics.Verifier);
                        structure_element_initializations.Add(structure_element_initialization);
                        structure_element_initializations.StartPosition = position;
                        structure_element_initializations.EndPosition = eposition;
                        structure_element_initializations.ValidatePosition();
                        structure_element_initializations.StartFromEndPoint();

                        stack.Push(structure_element_initializations, position);
                        break;
                    }
                    /// <c> <structure_element_declarations> ::= <structure_element_declaration> &#39;;&#39; </c>	121
                case RuleConstantsIL.RULE_STRUCTURE_ELEMENT_DECLARATIONS_SEMI:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove ";"
                        var structure_element_declaration =
                            (Structure_element_declaration) stack.Pop();
                        position = structure_element_declaration.StartPosition;
                        var structure_element_declarations =
                            new Structure_element_declarations(Semantics.Verifier);
                        structure_element_declarations.Add(structure_element_declaration);
                        structure_element_declarations.StartPosition = position;
                        structure_element_declarations.EndPosition = eposition;
                        structure_element_declarations.ValidatePosition();
                        structure_element_declarations.StartFromEndPoint();

                        stack.Push(structure_element_declarations, position);
                        break;
                    }
                    /// <c> <structure_element_declarations> ::= <structure_element_declaration> &#39;;&#39; <structure_element_declarations> </c>	122
                case RuleConstantsIL.RULE_STRUCTURE_ELEMENT_DECLARATIONS_SEMI2:
                    {
                        Position position;
                        Position eposition;
                        var structure_element_declarations =
                            (Structure_element_declarations) stack.Pop();
                        eposition = structure_element_declarations.EndPosition;
                        stack.PopString(); // remove ";"
                        var structure_element_declaration =
                            (Structure_element_declaration) stack.Pop();
                        position = structure_element_declaration.StartPosition;
                        var newstructure_element_declarations =
                            new Structure_element_declarations(Semantics.Verifier);
                        newstructure_element_declarations.Add(structure_element_declaration);
                        newstructure_element_declarations.Add(structure_element_declarations);
                        newstructure_element_declarations.StartPosition = position;
                        newstructure_element_declarations.EndPosition = eposition;
                        newstructure_element_declarations.ValidatePosition();
                        newstructure_element_declarations.StartFromEndPoint();

                        stack.Push(newstructure_element_declarations, position);
                        break;
                    }
                    /// <c> <structure_element_name> ::= identifier </c>	123
                case RuleConstantsIL.RULE_STRUCTURE_ELEMENT_NAME_IDENTIFIER:
                    {
                        break;
                    }
                    /// <c> <structure_element_declaration> ::= <structure_element_name> &#39;:&#39; <var_spec_init> </c>	124
                case RuleConstantsIL.RULE_STRUCTURE_ELEMENT_DECLARATION_COLON:
                    {
                        Position position;
                        Position eposition;
                        var structure_element_declaration =
                            new Structure_element_declaration(Semantics.Verifier);
                        structure_element_declaration.spec_init = (Spec_init) stack.Pop();
                        eposition = structure_element_declaration.spec_init.EndPosition;
                        stack.PopString(); // remove ":"
                        structure_element_declaration.Structure_element_name =
                            stack.PopString(out position);

                        structure_element_declaration.StartPosition = position;
                        structure_element_declaration.EndPosition = eposition;
                        structure_element_declaration.ValidatePosition();
                        structure_element_declaration.StartFromEndPoint();

                        stack.Push(structure_element_declaration, position);
                        break;
                    }
                    /// <c> <structure_element_initialization> ::= <structure_element_name> &#39;:=&#39; <var_initialization> </c>
                case RuleConstantsIL.RULE_STRUCTURE_ELEMENT_INITIALIZATION_COLONEQ:
                    {
                        Position position;
                        Position eposition;
                        var struct_elem_init =
                            new Structure_element_initialization(Semantics.Verifier);
                        struct_elem_init.Value = (Var_initialization) stack.Pop();
                        stack.Pop(); // remove ":="
                        struct_elem_init.FieldName = stack.PopString(out position);
                        eposition = struct_elem_init.Value.EndPosition;

                        struct_elem_init.StartPosition = position;
                        struct_elem_init.EndPosition = eposition;
                        struct_elem_init.ValidatePosition();
                        struct_elem_init.StartFromEndPoint();

                        stack.Push(struct_elem_init, position);
                        break;
                    }
                    /// <c> <variable> ::= <direct_variable> </c>	126
                case RuleConstantsIL.RULE_VARIABLE:
                    {
                        break;
                    }
                    /// <c> <variable> ::= <symbolic_variable> </c>	127
                case RuleConstantsIL.RULE_VARIABLE2:
                    {
                        break;
                    }
                    /// <c> <symbolic_variable> ::= identifier </c>
                case RuleConstantsIL.RULE_SYMBOLIC_VARIABLE_IDENTIFIER:
                    {
                        Position position;
                        Position eposition;
                        var symbolicVariable_simple =
                            new SimpleVarRefrence(Semantics.Verifier, stack.PopString(out position));
                        symbolicVariable_simple.StartPosition = position;
                        eposition = position;
                        symbolicVariable_simple.EndPosition = eposition;
                        symbolicVariable_simple.ValidatePosition();
                        symbolicVariable_simple.StartFromEndPoint();

                        stack.Push(symbolicVariable_simple, position);
                        break;
                    }
                    /// <c> <symbolic_variable> ::= <multi_element_variable> </c>	129
                case RuleConstantsIL.RULE_SYMBOLIC_VARIABLE:
                    {
                        break;
                    }
                    /// <c> <direct_variable> ::= integerAddress
                case RuleConstantsIL.RULE_DIRECT_VARIABLE_INTEGERADDRESS:
                    {
                        Position position;
                        Position eposition;
                        var integers = new Integers(Semantics.Verifier);

                        string IntegerAddres = stack.PopString(out position);
                        string prefix = "";
                        for (int i = 0; i <= IntegerAddres.Length - 1; i++) //bypass first char "%"
                        {
                            if (!Char.IsDigit(IntegerAddres[i]))
                                prefix = prefix + IntegerAddres[i];
                            else
                            {
                                string strint = "";
                                for (int j = i; j <= IntegerAddres.Length - 1; j++)
                                {
                                    if ((IntegerAddres[j] != '.') && (j != IntegerAddres.Length - 1))
                                        strint = strint + IntegerAddres[j];
                                    else
                                    {
                                        if ((j == IntegerAddres.Length - 1))
                                            strint = strint + IntegerAddres[j];
                                        integers.Add(int.Parse(strint));
                                        strint = "";
                                    }
                                }
                                break;
                            }
                        }
                        string locationPrefix = prefix.Substring(1, 1);
                        string sizePrefix = "";
                        if (prefix.Length > 2)
                            sizePrefix = prefix.Substring(2, 1);
                        DirectVarLocation directVarLocation;
                        directVarLocation =
                            (DirectVarLocation) Enum.Parse(typeof (DirectVarLocation), locationPrefix);
                        DirectVarSize directVarSize = DirectVarSize.None;
                        if (sizePrefix != null)
                        {
                            directVarSize =
                                (DirectVarSize) Enum.Parse(typeof (DirectVarSize), sizePrefix);
                        }
                        var directVariableName =
                            new DirectVariableName(integers, Semantics.Verifier);
                        directVariableName.directVarLocation = directVarLocation;
                        directVariableName.directVarSize = directVarSize;
                        directVariableName.integers = integers;
                        var directVarRefrence =
                            new SimpleVarRefrence(Semantics.Verifier, directVariableName);
                        directVarRefrence.StartPosition = position;
                        eposition = position;
                        directVarRefrence.EndPosition = eposition;
                        directVarRefrence.ValidatePosition();
                        directVarRefrence.StartFromEndPoint();

                        stack.Push(directVarRefrence, position);
                        break;
                    }
                    /// <c> <multi_element_variable> ::= <array_variable> </c>	143
                case RuleConstantsIL.RULE_MULTI_ELEMENT_VARIABLE:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <multi_element_variable> ::= <structured_variable> </c>	144
                case RuleConstantsIL.RULE_MULTI_ELEMENT_VARIABLE2:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <array_variable> ::= <subscripted_variable> <subscript_list> </c>	145
                case RuleConstantsIL.RULE_ARRAY_VARIABLE:
                    {
                        Position position;
                        Position eposition;
                        var arrayVarRefrence = new ArrayVarRefrence(Semantics.Verifier);

                        arrayVarRefrence.subScripts = (SubScripts) stack.Pop();
                        ;
                        eposition = arrayVarRefrence.subScripts.EndPosition;
                        arrayVarRefrence.SubscriptedVariableRefrence = (VariableRefrence) stack.Pop();
                        position = arrayVarRefrence.SubscriptedVariableRefrence.StartPosition;
                        arrayVarRefrence.StartPosition = position;
                        arrayVarRefrence.EndPosition = eposition;
                        arrayVarRefrence.ValidatePosition();
                        arrayVarRefrence.StartFromEndPoint();

                        stack.Push(arrayVarRefrence, position);
                        break;
                    }
                    /// <c> <subscripted_variable> ::= <symbolic_variable> </c>	146
                case RuleConstantsIL.RULE_SUBSCRIPTED_VARIABLE:
                    {
                        break;
                    }
                    /// <c> <structured_variable> ::= <symbolic_variable> &#39;.&#39; identifier </c>
                case RuleConstantsIL.RULE_STRUCTURED_VARIABLE_DOT_IDENTIFIER:
                    {
                        Position position;
                        Position eposition;
                        string field = stack.PopString(out eposition);
                        stack.PopString(); // remove "."
                        var recordVariableRefrence = (VariableRefrence) stack.Pop();
                        position = recordVariableRefrence.StartPosition;

                        var structure_variable = new StructureVarRefrence(Semantics.Verifier);
                        structure_variable.recordVariableRefrence = recordVariableRefrence;
                        structure_variable.FieldName = field;
                        structure_variable.StartPosition = position;
                        structure_variable.EndPosition = eposition;
                        structure_variable.ValidatePosition();
                        structure_variable.StartFromEndPoint();


                        stack.Push(structure_variable, position);
                        break;
                    }
                    /// <c> <input_declarationlist> ::= <input_declaration> &#39;;&#39; </c>	154
                case RuleConstantsIL.RULE_INPUT_DECLARATIONLIST_SEMI:
                    {
                        goto case RuleConstantsIL.RULE_VAR_INIT_DECLS_SEMI;
                    }

                    /// <c> <input_declarationlist> ::= <input_declaration> &#39;;&#39; <input_declarationlist> </c>
                case RuleConstantsIL.RULE_INPUT_DECLARATIONLIST_SEMI2:
                    {
                        goto case RuleConstantsIL.RULE_VAR_INIT_DECLS_SEMI2;
                    }

                    /// <c> <input_declarations> ::= &#39;VAR_INPUT&#39; <input_declarationlist> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_INPUT_DECLARATIONS_VAR_INPUT_END_VAR:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove "end_var"
                        var var_init_decls = (Var_init_decls) stack.Pop();

                        stack.PopString(out position); // remove "VAR_INPUT"
                        var Var_declarations =
                            new Var_declarations(VariableClass.Input, Semantics.Verifier, false, false,
                                                 var_init_decls);
                        Var_declarations.Declarations = var_init_decls;
                        Var_declarations.StartPosition = position;
                        Var_declarations.EndPosition = eposition;
                        Var_declarations.ValidatePosition();
                        Var_declarations.StartFromEndPoint();

                        stack.Push(Var_declarations, position);
                        break;
                    }
                    /// <c> <input_declarations> ::= &#39;VAR_INPUT NON_RETAIN&#39; <input_declarationlist> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_INPUT_DECLARATIONS_VAR_INPUT_NON_RETAIN_END_VAR:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove "end_var"
                        var var_init_decls = (Var_init_decls) stack.Pop();
                        stack.PopString(); // remove "NON_RETAIN"
                        stack.PopString(out position); // remove "VAR_INPUT"
                        var Var_declarations =
                            new Var_declarations(VariableClass.Input, Semantics.Verifier, false, false,
                                                 var_init_decls);
                        Var_declarations.Declarations = var_init_decls;
                        Var_declarations.StartPosition = position;
                        Var_declarations.EndPosition = eposition;
                        Var_declarations.ValidatePosition();
                        Var_declarations.StartFromEndPoint();

                        stack.Push(Var_declarations, position);
                        break;
                    }
                    /// <c> <input_declaration> ::= <var_init_decl> </c>
                case RuleConstantsIL.RULE_INPUT_DECLARATION:
                    {
                        // do nothing
                        break;
                    }
                    /// <c> <input_declaration> ::= <edge_declaration> </c>
                case RuleConstantsIL.RULE_INPUT_DECLARATION2:
                    {
                        // do nothing
                        break;
                    }
                    /// <c> <edge_declaration> ::= <var_list> &#39;:&#39; BOOL &#39;R_EDGE&#39; </c>
                case RuleConstantsIL.RULE_EDGE_DECLARATION_COLON_BOOL_R_EDGE:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove "R_Edge"
                        stack.PopString(); // remove "BOOL"
                        stack.PopString(); // remove ":"
                        var var_init_decl = new Var_init_decl(Semantics.Verifier);
                        var_init_decl.var_list = (VarName_List) stack.Pop();
                        position = var_init_decl.var_list.StartPosition;
                        var_init_decl.spec_init = new Spec_init(Semantics.Verifier);
                        var varSpec = new Var_Specification_Edge(Semantics.Verifier);
                        varSpec.edgeType = EdgeType.R_Edge;
                        var_init_decl.spec_init.var_specification = varSpec;
                        var_init_decl.StartPosition = position;
                        var_init_decl.EndPosition = eposition;
                        var_init_decl.ValidatePosition();
                        var_init_decl.StartFromEndPoint();

                        stack.Push(var_init_decl, position);
                        break;
                    }
                    /// <c> <edge_declaration> ::= <var_list> &#39;:&#39; BOOL &#39;F_EDGE&#39; </c>
                case RuleConstantsIL.RULE_EDGE_DECLARATION_COLON_BOOL_F_EDGE:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove "R_Edge"
                        stack.PopString(); // remove "BOOL"
                        stack.PopString(); // remove ":"
                        var var_init_decl = new Var_init_decl(Semantics.Verifier);
                        var_init_decl.var_list = (VarName_List) stack.Pop();
                        position = var_init_decl.var_list.StartPosition;
                        var_init_decl.spec_init = new Spec_init(Semantics.Verifier);
                        var varSpec = new Var_Specification_Edge(Semantics.Verifier);
                        varSpec.edgeType = EdgeType.F_Edge;
                        var_init_decl.spec_init.var_specification = varSpec;
                        var_init_decl.StartPosition = position;
                        var_init_decl.EndPosition = eposition;
                        var_init_decl.ValidatePosition();
                        var_init_decl.StartFromEndPoint();

                        stack.Push(var_init_decl, position);
                        break;
                    }
                    /// <c> <var_init_decl> ::= <var_list> &#39;:&#39; <var_spec_init> </c>
                case RuleConstantsIL.RULE_VAR_INIT_DECL_COLON:
                    {
                        Position position;
                        Position eposition;
                        var var_init_decl = new Var_init_decl(Semantics.Verifier);
                        var_init_decl.spec_init = (Spec_init) stack.Pop();
                        eposition = var_init_decl.spec_init.EndPosition;
                        stack.PopString(); // Remove ":"
                        var_init_decl.var_list = (VarName_List) stack.Pop(out position);
                        position = var_init_decl.var_list.StartPosition;
                        var_init_decl.StartPosition = position;
                        var_init_decl.EndPosition = eposition;
                        var_init_decl.ValidatePosition();
                        var_init_decl.StartFromEndPoint();

                        stack.Push(var_init_decl, position);
                        break;
                    }
                    /// <c> <var_spec_init> ::= <var_specification> </c>
                case RuleConstantsIL.RULE_VAR_SPEC_INIT:
                    {
                        Position position;
                        Position eposition;
                        var spec_init = new Spec_init(Semantics.Verifier);
                        spec_init.var_specification = (Var_specification) stack.Pop();
                        position = spec_init.var_specification.StartPosition;
                        eposition = spec_init.var_specification.EndPosition;
                        spec_init.StartPosition = position;
                        spec_init.EndPosition = eposition;
                        spec_init.ValidatePosition();
                        spec_init.StartFromEndPoint();

                        stack.Push(spec_init, position);
                        break;
                    }
                    /// <c> <var_spec_init> ::= <var_specification> &#39;:=&#39; <var_initialization> </c>
                case RuleConstantsIL.RULE_VAR_SPEC_INIT_COLONEQ:
                    {
                        Position position;
                        Position eposition;
                        var spec_init = new Spec_init(Semantics.Verifier);
                        spec_init.var_Initialization = (Var_initialization) stack.Pop();
                        eposition = spec_init.var_Initialization.EndPosition;
                        stack.PopString(); // Remove ":="
                        spec_init.var_specification = (Var_specification) stack.Pop();
                        position = spec_init.var_specification.StartPosition;
                        spec_init.StartPosition = position;
                        spec_init.EndPosition = eposition;
                        spec_init.ValidatePosition();
                        spec_init.StartFromEndPoint();

                        stack.Push(spec_init, position);
                        break;
                    }
                    /// <c> <var_specification> ::= &#39;signed_integer_type_name&#39; </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION_SIGNED_INTEGER_TYPE_NAME:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER;
                    }
                    /// <c> <var_specification> ::= &#39;unsigned_integer_type_name&#39; </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION_UNSIGNED_INTEGER_TYPE_NAME:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER;
                    }
                    /// <c> <var_specification> ::= &#39;real_type_name&#39; </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION_REAL_TYPE_NAME:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER;
                    }
                    /// <c> <var_specification> ::= <date_type_name> </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION_DATE_TYPE_NAME:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER;
                    }
                    /// <c> <var_specification> ::= <bit_string_type_name> </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER;
                    }
                    /// <c> <var_specification> ::= identifier </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER:
                    {
                        Position position;
                        Position eposition;
                        var var_specification =
                            new Var_specification_Simple(Semantics.Verifier);
                        var_specification.Type_name = stack.PopString(out position);
                        var_specification.StartPosition = position;
                        eposition = position;
                        var_specification.EndPosition = eposition;
                        var_specification.ValidatePosition();
                        var_specification.StartFromEndPoint();

                        stack.Push(var_specification, position);
                        break;
                    }
                    /// <c> <var_specification> ::= identifier &#39;(&#39; <subrange> &#39;)&#39; </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER_LPARAN_RPARAN:
                    {
                        Position position;
                        Position eposition;
                        var var_specification =
                            new Var_specification_Subrange(Semantics.Verifier);
                        stack.PopString(); // Remove ")"
                        var_specification.subRange = (Subrange) stack.Pop(out eposition);
                        stack.PopString(); // Remove "("
                        var_specification.TypeName = stack.PopString(out position);
                        var_specification.StartPosition = position;
                        var_specification.EndPosition = eposition;
                        var_specification.ValidatePosition();
                        var_specification.StartFromEndPoint();

                        stack.Push(var_specification, position);
                        break;
                    }
                    /// <c> <var_specification> ::= &#39;(&#39; <enumerated_values> &#39;)&#39; </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION_LPARAN_RPARAN:
                    {
                        Position position;
                        Position eposition;
                        var var_specification =
                            new Var_specification_enumerated(Semantics.Verifier);
                        stack.PopString(out eposition); // Remove ")"
                        //	var_specification.enumerated_Values = (Enumerated_Values) stack.Pop(out position);
                        stack.PopString(out position); // Remove "("
                        var_specification.StartPosition = position;
                        var_specification.EndPosition = eposition;
                        var_specification.ValidatePosition();
                        var_specification.StartFromEndPoint();

                        stack.Push(var_specification, position);
                        break;
                    }
                    /// <c> <var_specification> ::= ARRAY &#39;[&#39; <subranges> &#39;]&#39; OF <non_generic_type_name> </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION_ARRAY_LBRACKET_RBRACKET:
                    {
                        Position position;
                        Position eposition;
                        var var_specification =
                            new Var_specification_ARRAY(Semantics.Verifier);
                        var_specification.ArrayTypeName = stack.PopString(out eposition);
                        stack.PopString(); // Remove "OF"
                        stack.PopString(); // Remove "]"

                        var_specification.ArraySubranges = (Subranges) stack.Pop(out position);
                        stack.PopString(); // Remove "["
                        stack.PopString(out position); // Remove "ARRAY"
                        var_specification.StartPosition = position;
                        var_specification.EndPosition = eposition;
                        var_specification.ValidatePosition();
                        var_specification.StartFromEndPoint();

                        stack.Push(var_specification, position);
                        break;
                    }
                    /// <c> <var_specification> ::= STRUCT <structure_element_declarations> &#39;END_STRUCT&#39; </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION_STRUCT_END_STRUCT:
                    {
                        Position position;
                        Position eposition;
                        var var_specification =
                            new Var_specification_STRUCT(Semantics.Verifier);
                        stack.PopString(out eposition); // Remove "END_STRUCT"
                        var_specification.structure_element_declarations =
                            (Structure_element_declarations) stack.Pop(out position);
                        stack.PopString(out position); // Remove "STRUCT"
                        var_specification.StartPosition = position;
                        var_specification.EndPosition = eposition;
                        var_specification.ValidatePosition();
                        var_specification.StartFromEndPoint();

                        stack.Push(var_specification, position);
                        break;
                    }
                    /// <c> <var_specification> ::= STRING </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION_STRING:
                    {
                        Position position;
                        Position eposition;
                        var var_specification =
                            new Var_specification_STRING(Semantics.Verifier);
                        stack.PopString(out position);
                        var_specification.StartPosition = position;
                        eposition = position;
                        var_specification.EndPosition = eposition;
                        var_specification.ValidatePosition();
                        var_specification.StartFromEndPoint();

                        stack.Push(var_specification, position);
                        break;
                    }
                    /// <c> <var_specification> ::= STRING &#39;[&#39; integer &#39;]&#39; </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION_STRING_LBRACKET_INTEGER_RBRACKET:
                    {
                        Position position;
                        Position eposition;
                        var var_specification =
                            new Var_specification_STRING_integer(Semantics.Verifier);
                        stack.PopString(); // Remove "]"
                        long intVal = stack.PopInteger(out eposition);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(eposition, eposition,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var_specification.Length = (int) intVal;
                        stack.PopString(); // Remove "["
                        stack.PopString(out position);
                        var_specification.StartPosition = position;
                        var_specification.EndPosition = eposition;
                        var_specification.ValidatePosition();
                        var_specification.StartFromEndPoint();

                        stack.Push(var_specification, position);
                        break;
                    }
                    /// <c> <var_specification> ::= WSTRING </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION_WSTRING:
                    {
                        Position position;
                        Position eposition;
                        var var_specification =
                            new Var_specification_WSTRING(Semantics.Verifier);
                        var_specification.Value = stack.PopString(out position);
                        var_specification.StartPosition = position;
                        eposition = position;
                        var_specification.EndPosition = eposition;
                        var_specification.ValidatePosition();
                        var_specification.StartFromEndPoint();

                        stack.Push(var_specification, position);
                        break;
                    }
                    /// <c> <var_specification> ::= WSTRING &#39;[&#39; integer &#39;]&#39; </c>
                case RuleConstantsIL.RULE_VAR_SPECIFICATION_WSTRING_LBRACKET_INTEGER_RBRACKET:
                    {
                        Position position;
                        Position eposition;
                        var var_specification =
                            new Var_specification_WSTRING_integer(Semantics.Verifier);
                        stack.PopString(); // Remove "]"
                        long intVal = stack.PopInteger(out eposition);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(eposition, eposition,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var_specification.Length = (int) intVal;
                        stack.PopString(); // Remove "["
                        var_specification.Value = stack.PopString(out position);
                        var_specification.StartPosition = position;
                        var_specification.EndPosition = eposition;
                        var_specification.ValidatePosition();
                        var_specification.StartFromEndPoint();

                        stack.Push(var_specification, position);
                        break;
                    }
                    /// <c> <var_initialization> ::= <constant> </c>
                case RuleConstantsIL.RULE_VAR_INITIALIZATION:
                    {
                        Position position;
                        Position eposition;
                        var constant = (Constant) stack.Pop(out position);
                        var var_initialization =
                            new Var_Initialization_Constant(Semantics.Verifier);
                        position = constant.StartPosition;
                        eposition = constant.EndPosition;
                        var_initialization.Value = constant;
                        var_initialization.StartPosition = position;
                        var_initialization.EndPosition = eposition;
                        var_initialization.ValidatePosition();
                        var_initialization.StartFromEndPoint();

                        stack.Push(var_initialization, position);
                        break;
                    }
                    /// <c> <var_initialization> ::= <enumerated_value> </c>
                case RuleConstantsIL.RULE_VAR_INITIALIZATION2:
                    {
                        Position position;
                        Position eposition;
                        var enumerated_Value = (Enumerated_Value) stack.Pop(out position);
                        var var_initialization =
                            new Var_Initialization_EnumeratedValue(Semantics.Verifier);
                        var_initialization.Value = enumerated_Value;
                        var_initialization.StartPosition = position;
                        eposition = position;
                        var_initialization.EndPosition = eposition;
                        var_initialization.ValidatePosition();
                        var_initialization.StartFromEndPoint();

                        stack.Push(var_initialization, position);
                        break;
                    }
                    /// <c> <var_initialization> ::= <array_initialization> </c>
                case RuleConstantsIL.RULE_VAR_INITIALIZATION3:
                    {
                        Position position;
                        Position eposition;
                        var array_Initialization =
                            (Array_Initialization) stack.Pop(out position);
                        var var_initialization =
                            new Var_Initialization_array(Semantics.Verifier);
                        var_initialization.array_Initialization = array_Initialization;
                        position = array_Initialization.StartPosition;
                        eposition = array_Initialization.EndPosition;
                        var_initialization.StartPosition = position;
                        var_initialization.EndPosition = eposition;
                        var_initialization.ValidatePosition();
                        var_initialization.StartFromEndPoint();

                        stack.Push(var_initialization, position);
                        break;
                    }
                    /// <c> <var_initialization> ::= <structure_initialization> </c>
                case RuleConstantsIL.RULE_VAR_INITIALIZATION4:
                    {
                        // Do Nothing
                        break;
                    }
                    /// <c> <var_list> ::= identifier </c>
                case RuleConstantsIL.RULE_VAR_LIST_IDENTIFIER:
                    {
                        Position position;
                        Position eposition;
                        var varName_List = new VarName_List(Semantics.Verifier);
                        varName_List.Add(new SimpleVarRefrence(Semantics.Verifier, stack.PopString(out position)));
                        varName_List.StartPosition = position;
                        eposition = position;
                        varName_List.EndPosition = eposition;
                        varName_List.ValidatePosition();
                        varName_List.StartFromEndPoint();
                        varName_List[0].StartPosition = position;
                        varName_List[0].EndPosition = eposition;
                        varName_List[0].ValidatePosition();
                        varName_List[0].StartFromEndPoint();

                        stack.Push(varName_List, position);
                        break;
                    }
                    /// <c> <var_list> ::= identifier &#39;,&#39; <var_list> </c>
                case RuleConstantsIL.RULE_VAR_LIST_IDENTIFIER_COMMA:
                    {
                        Position position;
                        Position eposition;
                        var varName_List = (VarName_List) stack.Pop();
                        eposition = varName_List.EndPosition;
                        stack.PopString(); // remove ","
                        var newvarList = new VarName_List(Semantics.Verifier);
                        newvarList.Add(new SimpleVarRefrence(Semantics.Verifier, stack.PopString(out position)));
                        newvarList[0].StartPosition = eposition;
                        newvarList[0].EndPosition = eposition;
                        newvarList[0].ValidatePosition();
                        newvarList[0].StartFromEndPoint();
                        newvarList.Add(varName_List);
                        newvarList.StartPosition = position;
                        newvarList.EndPosition = eposition;
                        newvarList.ValidatePosition();
                        newvarList.StartFromEndPoint();

                        stack.Push(newvarList, position);
                        break;
                    }
                    /*	/// <c> <fb_name> ::= identifier </c>
            case RuleConstants.RULE_FB_NAME_IDENTIFIER:
            {
                break;
            }*/
                    /// <c> <output_declarations> ::= &#39;VAR_OUTPUT&#39; <var_init_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_END_VAR:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove "END_VAR"
                        var Var_declarations =
                            new Var_declarations(VariableClass.Output, Semantics.Verifier, true, true,
                                                 (Var_init_decls) stack.Pop());
                        Var_declarations.retain = true;
                        stack.PopString(out position); // remove "VAR_OUTPUT"
                        Var_declarations.StartPosition = position;
                        Var_declarations.EndPosition = eposition;
                        Var_declarations.ValidatePosition();
                        Var_declarations.StartFromEndPoint();

                        stack.Push(Var_declarations, position);
                        break;
                    }
                    /// <c> <output_declarations> ::= &#39;VAR_OUTPUT&#39; RETAIN <var_init_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_RETAIN_END_VAR:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove "END_VAR"
                        var Var_declarations =
                            new Var_declarations(VariableClass.Output, Semantics.Verifier, true, true,
                                                 (Var_init_decls) stack.Pop());
                        Var_declarations.retain = true;
                        stack.PopString(); // remove "RETAIN"
                        stack.PopString(out position); // remove "VAR_OUTPUT"
                        Var_declarations.StartPosition = position;
                        Var_declarations.EndPosition = eposition;
                        Var_declarations.ValidatePosition();
                        Var_declarations.StartFromEndPoint();

                        stack.Push(Var_declarations, position);
                        break;
                    }
                    /// <c> <output_declarations> ::= &#39;VAR_OUTPUT&#39; &#39;NON_RETAIN&#39; <var_init_decls> &#39;END_VAR&#39; </c>
                    /// 
                case RuleConstantsIL.RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_NON_RETAIN_END_VAR:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove "END_VAR"
                        var Var_declarations =
                            new Var_declarations(VariableClass.Output, Semantics.Verifier, false, false,
                                                 (Var_init_decls) stack.Pop());
                        Var_declarations.retain = false;
                        stack.PopString(); // remove "RETAIN"
                        stack.PopString(out position); // remove "VAR_OUTPUT"
                        Var_declarations.StartPosition = position;
                        Var_declarations.EndPosition = eposition;
                        Var_declarations.ValidatePosition();
                        Var_declarations.StartFromEndPoint();

                        stack.Push(Var_declarations, position);
                        break;
                    }
                    /// <c> <var_init_decls> ::= <var_init_decl> &#39;;&#39; </c>
                case RuleConstantsIL.RULE_VAR_INIT_DECLS_SEMI:
                    {
                        Position position;
                        Position eposition;
                        var var_init_decls = new Var_init_decls(Semantics.Verifier);
                        stack.PopString(out eposition); // remove ";"
                        var_init_decls.Add((Var_init_decl) stack.Pop());
                        position = var_init_decls.StartPosition;
                        var_init_decls.StartPosition = position;
                        var_init_decls.EndPosition = eposition;
                        var_init_decls.ValidatePosition();
                        var_init_decls.StartFromEndPoint();

                        stack.Push(var_init_decls, position);
                        break;
                    }
                    /// <c> <var_init_decls> ::= <var_init_decl> &#39;;&#39; <var_init_decls> </c>
                case RuleConstantsIL.RULE_VAR_INIT_DECLS_SEMI2:
                    {
                        Position position;
                        Position eposition;
                        var var_init_decls = (Var_init_decls) stack.Pop();
                        eposition = var_init_decls.EndPosition;
                        stack.PopString(); // remove ";"
                        var newvar_init_decls = new Var_init_decls(Semantics.Verifier);
                        var var_init_decl = (Var_init_decl) stack.Pop();
                        position = var_init_decl.StartPosition;
                        newvar_init_decls.Add(var_init_decl);

                        newvar_init_decls.Add(var_init_decls);
                        newvar_init_decls.StartPosition = position;
                        newvar_init_decls.EndPosition = eposition;
                        newvar_init_decls.ValidatePosition();
                        newvar_init_decls.StartFromEndPoint();

                        stack.Push(newvar_init_decls, position);
                        break;
                    }
                    /// <c> <input_output_declarations> ::= &#39;VAR_IN_OUT&#39; <var_declarations> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_INPUT_OUTPUT_DECLARATIONS_VAR_IN_OUT_END_VAR:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove "end_var"
                        var var_init_decls = (Var_init_decls) stack.Pop();
                        stack.PopString(out position); // remove "VAR_INPUT"
                        var inputOutputVarDeclarations =
                            new Var_declarations(VariableClass.InOut, Semantics.Verifier, false, false,
                                                 var_init_decls);
                        inputOutputVarDeclarations.Declarations = var_init_decls;
                        inputOutputVarDeclarations.StartPosition = position;
                        inputOutputVarDeclarations.EndPosition = eposition;
                        inputOutputVarDeclarations.ValidatePosition();
                        inputOutputVarDeclarations.StartFromEndPoint();

                        stack.Push(inputOutputVarDeclarations, position);
                        break;
                    }
                    /// <c> <var_declarations> ::= VAR <var_init_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_VAR_DECLARATIONS_VAR_END_VAR:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); //Remove "End_VAR"
                        var var_declarations =
                            new Var_declarations(VariableClass.Local, Semantics.Verifier);
                        ;
                        var_declarations.Declarations = (Var_init_decls) stack.Pop();
                        var_declarations.constant = false;
                        var_declarations.retain = false;
                        stack.PopString(out position); //Remove "VAR"
                        var_declarations.StartPosition = position;
                        var_declarations.EndPosition = eposition;
                        var_declarations.ValidatePosition();
                        var_declarations.StartFromEndPoint();

                        stack.Push(var_declarations, position);
                        break;
                    }
                    /// <c> <var_declarations> ::= VAR CONSTANT <var_init_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_VAR_DECLARATIONS_VAR_CONSTANT_END_VAR:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); //Remove "End_VAR"
                        var var_declarations =
                            new Var_declarations(VariableClass.Local, Semantics.Verifier);
                        var_declarations.Declarations = (Var_init_decls) stack.Pop();
                        var_declarations.constant = true;
                        var_declarations.retain = false;
                        stack.PopString(out position); //Remove "VAR"
                        var_declarations.StartPosition = position;
                        var_declarations.EndPosition = eposition;
                        var_declarations.ValidatePosition();
                        var_declarations.StartFromEndPoint();

                        stack.Push(var_declarations, position);
                        break;
                    }
                    /// <c> <external_var_declarations> ::= &#39;VAR_EXTERNAL&#39; <var_init_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_EXTERNAL_VAR_DECLARATIONS_VAR_EXTERNAL_END_VAR:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); //Remove "End_VAR"
                        var var_init_decls = (Var_init_decls) stack.Pop();
                        var var_declarations =
                            new Var_declarations(VariableClass.Extern, Semantics.Verifier, false, false,
                                                 var_init_decls);
                        var_declarations.constant = false;
                        var_declarations.retain = false;
                        stack.PopString(out position); //Remove "VAR"
                        var_declarations.StartPosition = position;
                        var_declarations.EndPosition = eposition;
                        var_declarations.ValidatePosition();
                        var_declarations.StartFromEndPoint();

                        stack.Push(var_declarations, position);
                        break;
                    }
                    /// <c> <external_var_declarations> ::= &#39;VAR_EXTERNAL&#39; CONSTANT <var_init_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_EXTERNAL_VAR_DECLARATIONS_VAR_EXTERNAL_CONSTANT_END_VAR:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); //Remove "End_VAR"
                        var var_init_decls = (Var_init_decls) stack.Pop();
                        var var_declarations =
                            new Var_declarations(VariableClass.Extern, Semantics.Verifier, false, true,
                                                 var_init_decls);
                        var_declarations.constant = true;
                        var_declarations.retain = false;
                        stack.PopString(out position); //Remove "VAR"
                        var_declarations.StartPosition = position;
                        var_declarations.EndPosition = eposition;
                        var_declarations.ValidatePosition();
                        var_declarations.StartFromEndPoint();

                        stack.Push(var_declarations, position);
                        break;
                    }
                    /// <c> <retentive_var_declarations> ::= VAR RETAIN <var_init_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_RETENTIVE_VAR_DECLARATIONS_VAR_RETAIN_END_VAR:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove "END_VAR"
                        var Declarations = (Var_init_decls) stack.Pop(out position);
                        var var_declarations =
                            new Var_declarations(VariableClass.Local, Semantics.Verifier, true, false,
                                                 Declarations);
                        var_declarations.retain = true;
                        stack.PopString();
                        stack.PopString(out position); // remove "VAR RETAIN"
                        var_declarations.StartPosition = position;
                        var_declarations.EndPosition = eposition;
                        var_declarations.ValidatePosition();
                        var_declarations.StartFromEndPoint();

                        stack.Push(var_declarations, position);
                        break;
                    }
                    /// <c> <located_var_decls> ::= <located_var_decl> &#39;;&#39; </c>
                case RuleConstantsIL.RULE_LOCATED_VAR_DECLS_SEMI:
                    {
                        break;
                    }
                    /// <c> <located_var_decls> ::= <located_var_decl> &#39;;&#39; <located_var_decls> </c>
                case RuleConstantsIL.RULE_LOCATED_VAR_DECLS_SEMI2:
                    {
                        break;
                    }
                    /// <c> <located_var_declarations> ::= VAR CONSTANT <located_var_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_LOCATED_VAR_DECLARATIONS_VAR_CONSTANT_END_VAR:
                    {
                        break;
                    }
                    /// <c> <located_var_declarations> ::= VAR RETAIN <located_var_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_LOCATED_VAR_DECLARATIONS_VAR_RETAIN_END_VAR:
                    {
                        break;
                    }
                    /// <c> <located_var_declarations> ::= VAR &#39;NON_RETAIN&#39; <located_var_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_LOCATED_VAR_DECLARATIONS_VAR_NON_RETAIN_END_VAR:
                    {
                        break;
                    }
                    /// <c> <located_var_decl> ::= <location> &#39;:&#39; <var_specification> </c>
                case RuleConstantsIL.RULE_LOCATED_VAR_DECL_COLON:
                    {
                        break;
                    }
                    /// <c> <located_var_decl> ::= <location> &#39;:&#39; <var_specification> &#39;:=&#39; <var_initialization> </c>
                case RuleConstantsIL.RULE_LOCATED_VAR_DECL_COLON_COLONEQ:
                    {
                        break;
                    }
                    /// <c> <located_var_decl> ::= identifier <location> &#39;:&#39; <var_specification> </c>
                case RuleConstantsIL.RULE_LOCATED_VAR_DECL_IDENTIFIER_COLON:
                    {
                        break;
                    }
                    /// <c> <located_var_decl> ::= identifier <location> &#39;:&#39; <var_specification> &#39;:=&#39; <var_initialization> </c>
                case RuleConstantsIL.RULE_LOCATED_VAR_DECL_IDENTIFIER_COLON_COLONEQ:
                    {
                        break;
                    }
                    /// <c> <location> ::= AT <direct_variable> </c>
                case RuleConstantsIL.RULE_LOCATION_AT:
                    {
                        break;
                    }
                    /// <c> <temp_var_declList> ::= <var_init_decl> &#39;;&#39; </c>
                case RuleConstantsIL.RULE_TEMP_VAR_DECLLIST_SEMI:
                    {
                        break;
                    }
                    /// <c> <temp_var_declList> ::= <var_init_decl> &#39;;&#39; <temp_var_declList> </c>
                case RuleConstantsIL.RULE_TEMP_VAR_DECLLIST_SEMI2:
                    {
                        break;
                    }
                    /// <c> <temp_var_decls> ::= &#39;VAR_TEMP&#39; <temp_var_declList> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_TEMP_VAR_DECLS_VAR_TEMP_END_VAR:
                    {
                        break;
                    }
                    /// <c> <incompl_located_var_decls> ::= <incompl_located_var_decl> &#39;;&#39; </c>
                case RuleConstantsIL.RULE_INCOMPL_LOCATED_VAR_DECLS_SEMI:
                    {
                        break;
                    }
                    /// <c> <incompl_located_var_decls> ::= <incompl_located_var_decl> &#39;;&#39; <incompl_located_var_decls> </c>
                case RuleConstantsIL.RULE_INCOMPL_LOCATED_VAR_DECLS_SEMI2:
                    {
                        break;
                    }
                    /// <c> <incompl_located_var_declarations> ::= VAR <incompl_located_var_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_END_VAR:
                    {
                        break;
                    }
                    /// <c> <incompl_located_var_declarations> ::= VAR RETAIN <incompl_located_var_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_RETAIN_END_VAR:
                    {
                        break;
                    }
                    /// <c> <incompl_located_var_declarations> ::= VAR &#39;NON_RETAIN&#39; <incompl_located_var_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_NON_RETAIN_END_VAR:
                    {
                        break;
                    }
                    /// <c> <incompl_located_var_decl> ::= identifier <incompl_location> &#39;:&#39; <var_specification> </c>
                case RuleConstantsIL.RULE_INCOMPL_LOCATED_VAR_DECL_IDENTIFIER_COLON:
                    {
                        break;
                    }
                    /// <c> <incompl_location> ::= &#39;AT%I*&#39; </c>
                case RuleConstantsIL.RULE_INCOMPL_LOCATION_ATPERCENTITIMES:
                    {
                        break;
                    }
                    /// <c> <incompl_location> ::= &#39;AT%Q*&#39; </c>
                case RuleConstantsIL.RULE_INCOMPL_LOCATION_ATPERCENTQTIMES:
                    {
                        break;
                    }
                    /// <c> <incompl_location> ::= &#39;AT%M*&#39; </c>
                case RuleConstantsIL.RULE_INCOMPL_LOCATION_ATPERCENTMTIMES:
                    {
                        break;
                    }
                    /// <c> <access_name> ::= identifier </c>
                case RuleConstantsIL.RULE_ACCESS_NAME_IDENTIFIER:
                    {
                        break;
                    }
                    /// <c> <direction> ::= &#39;READ_WRITE&#39; </c>
                case RuleConstantsIL.RULE_DIRECTION_READ_WRITE:
                    {
                        break;
                    }
                    /// <c> <direction> ::= &#39;READ_ONLY&#39; </c>
                case RuleConstantsIL.RULE_DIRECTION_READ_ONLY:
                    {
                        break;
                    }
                    /// <c> <program_type_name> ::= identifier </c>
                case RuleConstantsIL.RULE_PROGRAM_TYPE_NAME_IDENTIFIER:
                    {
                        break;
                    }
                    /// <c> <Program_var_declaration> ::= <io_var_declarations> </c>
                case RuleConstantsIL.RULE_PROGRAM_VAR_DECLARATION:
                    {
                        break;
                    }
                    /// <c> <Program_var_declaration> ::= <other_var_declarations> </c>
                case RuleConstantsIL.RULE_PROGRAM_VAR_DECLARATION2:
                    {
                        break;
                    }
                    /// <c> <Program_var_declaration> ::= <located_var_declarations> </c>
                case RuleConstantsIL.RULE_PROGRAM_VAR_DECLARATION3:
                    {
                        break;
                    }
                    /// <c> <Program_var_declaration> ::= <program_access_decls> </c>
                case RuleConstantsIL.RULE_PROGRAM_VAR_DECLARATION4:
                    {
                        break;
                    }
                    /// <c> <Program_var_declarations> ::= <Program_var_declaration> </c>
                case RuleConstantsIL.RULE_PROGRAM_VAR_DECLARATIONS:
                    {
                        Position position;
                        Position eposition;
                        var varDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                        var var_declarations = (Var_declarations) stack.Pop(out position);
                        position = var_declarations.StartPosition;
                        eposition = var_declarations.EndPosition;
                        varDeclarationsList.Add(var_declarations);
                        varDeclarationsList.StartPosition = position;
                        varDeclarationsList.EndPosition = eposition;
                        varDeclarationsList.ValidatePosition();
                        varDeclarationsList.StartFromEndPoint();

                        stack.Push(varDeclarationsList, position);

                        break;
                    }
                    /// <c> <Program_var_declarations> ::= <Program_var_declaration> <Program_var_declarations> </c>
                case RuleConstantsIL.RULE_PROGRAM_VAR_DECLARATIONS2:
                    {
                        Position position;
                        Position eposition;
                        var varDeclarationsList = (VarDeclarationsList) stack.Pop();
                        eposition = varDeclarationsList.EndPosition;
                        var newVarDeclarationsList = new VarDeclarationsList(Semantics.Verifier);
                        var var_declarations = (Var_declarations) stack.Pop();
                        newVarDeclarationsList.Add(var_declarations);
                        position = var_declarations.StartPosition;
                        newVarDeclarationsList.Add(varDeclarationsList);
                        newVarDeclarationsList.StartPosition = position;
                        newVarDeclarationsList.EndPosition = eposition;
                        newVarDeclarationsList.ValidatePosition();
                        newVarDeclarationsList.StartFromEndPoint();

                        stack.Push(newVarDeclarationsList, position);
                        break;
                    }

                    /// <c> <io_var_declarations> ::= <input_declarations> </c>
                case RuleConstantsIL.RULE_IO_VAR_DECLARATIONS:
                    {
                        break;
                    }
                    /// <c> <io_var_declarations> ::= <output_declarations> </c>
                case RuleConstantsIL.RULE_IO_VAR_DECLARATIONS2:
                    {
                        break;
                    }
                    /// <c> <io_var_declarations> ::= <input_output_declarations> </c>
                case RuleConstantsIL.RULE_IO_VAR_DECLARATIONS3:
                    {
                        break;
                    }
                    /// <c> <function_var_decls> ::= VAR <var_init_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_FUNCTION_VAR_DECLS_VAR_END_VAR:
                    {
                        break;
                    }
                    /// <c> <function_var_decls> ::= VAR CONSTANT <var_init_decls> &#39;END_VAR&#39; </c>
                case RuleConstantsIL.RULE_FUNCTION_VAR_DECLS_VAR_CONSTANT_END_VAR:
                    {
                        break;
                    }
                    /// <c> <other_var_declarations> ::= <external_var_declarations> </c>
                case RuleConstantsIL.RULE_OTHER_VAR_DECLARATIONS:
                    {
                        break;
                    }
                    /// <c> <other_var_declarations> ::= <var_declarations> </c>
                case RuleConstantsIL.RULE_OTHER_VAR_DECLARATIONS2:
                    {
                        break;
                    }
                    /// <c> <other_var_declarations> ::= <retentive_var_declarations> </c>
                case RuleConstantsIL.RULE_OTHER_VAR_DECLARATIONS3:
                    {
                        break;
                    }
                    /// <c> <other_var_declarations> ::= &#39;non_retentive_var_declarations&#39; </c>
                case RuleConstantsIL.RULE_OTHER_VAR_DECLARATIONS_NON_RETENTIVE_VAR_DECLARATIONS:
                    {
                        break;
                    }
                    /// <c> <other_var_declarations> ::= <temp_var_decls> </c>
                case RuleConstantsIL.RULE_OTHER_VAR_DECLARATIONS4:
                    {
                        break;
                    }
                    /// <c> <other_var_declarations> ::= <incompl_located_var_declarations> </c>
                case RuleConstantsIL.RULE_OTHER_VAR_DECLARATIONS5:
                    {
                        break;
                    }

                    #region TypeDeclarations

                    /// <c> <type_init_decl> ::= identifier &#39;:&#39; <type_spec_init> </c>
                case RuleConstantsIL.RULE_TYPE_INIT_DECL_IDENTIFIER_COLON:
                    {
                        Position position;
                        Position eposition;
                        var type_init_decl = new Type_init_decl(Semantics.Verifier);
                        type_init_decl.spec_init = (Spec_init) stack.Pop();
                        eposition = type_init_decl.spec_init.EndPosition;
                        stack.PopString(); // remove ":"
                        type_init_decl.TypeName = stack.PopString(out position);

                        type_init_decl.StartPosition = position;
                        type_init_decl.EndPosition = eposition;
                        type_init_decl.ValidatePosition();
                        type_init_decl.StartFromEndPoint();

                        stack.Push(type_init_decl, position);
                        break;
                    }
                    /// <c> <type_declarations> ::= <type_init_decl> &#39;;&#39; </c>
                case RuleConstantsIL.RULE_TYPE_DECLARATIONS_SEMI:
                    {
                        Position position;
                        Position eposition;
                        var type_init_decls = new Type_init_decls(Semantics.Verifier);
                        stack.PopString(out eposition); // remove ";"
                        var type_init_decl = (Type_init_decl) stack.Pop();
                        position = type_init_decl.StartPosition;
                        eposition = type_init_decl.EndPosition;
                        type_init_decls.Add(type_init_decl);
                        type_init_decls.StartPosition = position;
                        type_init_decls.EndPosition = eposition;
                        type_init_decls.ValidatePosition();
                        type_init_decls.StartFromEndPoint();

                        stack.Push(type_init_decls, position);
                        break;
                    }
                    /// <c> <type_declarations> ::= <type_init_decl> &#39;;&#39; <type_declarations> </c>
                case RuleConstantsIL.RULE_TYPE_DECLARATIONS_SEMI2:
                    {
                        Position position;
                        Position eposition;
                        var type_init_decls = (Type_init_decls) stack.Pop();
                        eposition = type_init_decls.EndPosition;
                        stack.PopString(); // remove ";"
                        var newtype_init_decls = new Type_init_decls(Semantics.Verifier);
                        var type_init_decl = (Type_init_decl) stack.Pop();
                        position = type_init_decls.StartPosition;
                        newtype_init_decls.Add(type_init_decl);
                        newtype_init_decls.Add(type_init_decls);
                        newtype_init_decls.StartPosition = position;
                        newtype_init_decls.EndPosition = eposition;
                        newtype_init_decls.ValidatePosition();
                        newtype_init_decls.StartFromEndPoint();

                        stack.Push(newtype_init_decls, position);
                        break;
                    }
                    /// <c> <type_initialization> ::= <constant> </c>
                case RuleConstantsIL.RULE_TYPE_INITIALIZATION:
                    {
                        goto case RuleConstantsIL.RULE_VAR_INITIALIZATION;
                    }
                    /// <c> <type_initialization> ::= <enumerated_value> </c>
                case RuleConstantsIL.RULE_TYPE_INITIALIZATION2:
                    {
                        goto case RuleConstantsIL.RULE_VAR_INITIALIZATION2;
                    }
                    /// <c> <type_initialization> ::= <array_initialization> </c>
                case RuleConstantsIL.RULE_TYPE_INITIALIZATION3:
                    {
                        goto case RuleConstantsIL.RULE_VAR_INITIALIZATION3;
                    }
                    /// <c> <type_initialization> ::= <structure_initialization> </c>
                case RuleConstantsIL.RULE_TYPE_INITIALIZATION4:
                    {
                        goto case RuleConstantsIL.RULE_VAR_INITIALIZATION4;
                    }
                    /// <c> <type_specification> ::= &#39;signed_integer_type_name&#39; </c>
                case RuleConstantsIL.RULE_TYPE_SPECIFICATION_SIGNED_INTEGER_TYPE_NAME:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER;
                    }
                    /// <c> <type_specification> ::= &#39;unsigned_integer_type_name&#39; </c>
                case RuleConstantsIL.RULE_TYPE_SPECIFICATION_UNSIGNED_INTEGER_TYPE_NAME:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER;
                    }
                    /// <c> <type_specification> ::= <real_type_name> </c>
                case RuleConstantsIL.RULE_TYPE_SPECIFICATION_REAL_TYPE_NAME:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER;
                    }
                    /// <c> <type_specification> ::= &#39;date_type_name&#39; </c>
                case RuleConstantsIL.RULE_TYPE_SPECIFICATION_DATE_TYPE_NAME:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER;
                    }
                    /// <c> <type_specification> ::= <bit_string_type_name> </c>
                case RuleConstantsIL.RULE_TYPE_SPECIFICATION:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER;
                    }
                    /// <c> <type_specification> ::= identifier </c>
                case RuleConstantsIL.RULE_TYPE_SPECIFICATION_IDENTIFIER:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER;
                    }
                    /// <c> <type_specification> ::= identifier &#39;(&#39; <subrange> &#39;)&#39; </c>
                case RuleConstantsIL.RULE_TYPE_SPECIFICATION_IDENTIFIER_LPARAN_RPARAN:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_IDENTIFIER_LPARAN_RPARAN;
                    }
                    /// <c> <type_specification> ::= &#39;(&#39; <enumerated_values> &#39;)&#39; </c>
                case RuleConstantsIL.RULE_TYPE_SPECIFICATION_LPARAN_RPARAN:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_LPARAN_RPARAN;
                    }
                    /// <c> <type_specification> ::= ARRAY &#39;[&#39; <subranges> &#39;]&#39; OF <non_generic_type_name> </c>
                case RuleConstantsIL.RULE_TYPE_SPECIFICATION_ARRAY_LBRACKET_RBRACKET:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_ARRAY_LBRACKET_RBRACKET;
                    }
                    /// <c> <type_specification> ::= STRUCT <structure_element_declarations> &#39;END_STRUCT&#39; </c>
                case RuleConstantsIL.RULE_TYPE_SPECIFICATION_STRUCT_END_STRUCT:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPECIFICATION_STRUCT_END_STRUCT;
                    }
                    /// <c> <type_spec_init> ::= <type_specification> </c>
                case RuleConstantsIL.RULE_TYPE_SPEC_INIT:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPEC_INIT;
                    }
                    /// <c> <type_spec_init> ::= <type_specification> &#39;:=&#39; <type_initialization> </c>
                case RuleConstantsIL.RULE_TYPE_SPEC_INIT_COLONEQ:
                    {
                        goto case RuleConstantsIL.RULE_VAR_SPEC_INIT_COLONEQ;
                    }
                    /// <c> <data_type_declaration> ::= TYPE <type_declarations> &#39;END_TYPE&#39; </c>
                case RuleConstantsIL.RULE_DATA_TYPE_DECLARATION_TYPE_END_TYPE:
                    {
                        stack.Pop();
                        stack.Remove(1);
                        break;
                    }

                    #endregion TypeDeclarations

                    #endregion Declarations
            }
        }
    }
}
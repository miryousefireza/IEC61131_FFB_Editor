using System;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.Builder.Parser.ParseElements.Literals;

namespace DXS.PCE.Builder.Parser.Semantic
{
    public static class SemanticsST_DeclarationsLiterals
    {
        public static void Apply(Rule production, SyntaxStack stack)
        {
            switch ((RuleConstantsST) production.Id)
            {
                    /// <c> <constant> ::= <numeric_literal> </c>3
                case RuleConstantsST.RULE_CONSTANT:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <constant> ::= <character_string> </c>4
                case RuleConstantsST.RULE_CONSTANT2:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <constant> ::= <time_literal> </c>5
                case RuleConstantsST.RULE_CONSTANT3:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <constant> ::= <bit_string_literal> </c>
                case RuleConstantsST.RULE_CONSTANT4:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <constant> ::= <boolean_literal> </c>
                case RuleConstantsST.RULE_CONSTANT5:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <numeric_literal> ::= <integer_literal> </c>8
                case RuleConstantsST.RULE_NUMERIC_LITERAL:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <numeric_literal> ::= <real_literal> </c>
                case RuleConstantsST.RULE_NUMERIC_LITERAL2:
                    {
                        //Do nothing
                        break;
                    }

                    /// <c> <signed_integer> ::= &#39;+&#39; integer </c>	10
                case RuleConstantsST.RULE_SIGNED_INTEGER_PLUS_INTEGER:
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
                        ANY_INTLiteral intLiteralVal = Semantics.GetAnyIntValue(s2);
                        //new INTLiteral(short.Parse(s2),Semantics.Verifier);
                        intLiteralVal.StartPosition = position;
                        intLiteralVal.EndPosition = eposition;
                        intLiteralVal.ValidatePosition();
                        intLiteralVal.StartFromEndPoint();

                        stack.Push(intLiteralVal, position);
                        break;
                    }
                    /// <c> <signed_integer> ::= &#39;-&#39; integer </c>	11
                case RuleConstantsST.RULE_SIGNED_INTEGER_MINUS_INTEGER:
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
                        ANY_INTLiteral intLiteralVal = Semantics.GetAnyIntValue("-" + s2);
                        //new INTLiteral(sh,Semantics.Verifier);
                        intLiteralVal.StartPosition = position;
                        intLiteralVal.EndPosition = eposition;
                        intLiteralVal.ValidatePosition();
                        intLiteralVal.StartFromEndPoint();

                        stack.Push(intLiteralVal, position);
                        break;
                    }
                    /// <c> <signed_integer> ::= integer </c>= 13,    
                case RuleConstantsST.RULE_SIGNED_INTEGER_INTEGER:
                    {
                        Position position;
                        string s = stack.PopString(out position);
                        string s2 = "";
                        for (int i = 0; i < s.Length; i++)
                        {
                            if (s[i] != '_')
                                s2 = s2 + s[i];
                        }

                        ANY_INTLiteral Value = Semantics.GetAnyIntValue(s2);
                        //new INTLiteral(short.Parse(s2),Semantics.Verifier);
                        Value.StartPosition = position;
                        Value.EndPosition = position;
                        Value.ValidatePosition();
                        Value.StartFromEndPoint();

                        stack.Push(Value, position);
                        break;
                    }

                    /// <c> <bit_string_literal> ::= &#39;bitstring_prefix&#39; integer </c>
                case RuleConstantsST.RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_INTEGER:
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
                case RuleConstantsST.RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_BINARY_INTEGER:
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
                case RuleConstantsST.RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_OCTAL_INTEGER:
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
                case RuleConstantsST.RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_HEX_INTEGER:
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
                case RuleConstantsST.RULE_BOOLEAN_LITERAL_TRUE:
                    {
                        Position position;
                        stack.PopString(out position); // remove "TRUE"				
                        var boolLiteralLiteral = new BOOLLiteral(true, Semantics.Verifier)
                                                     {
                                                         StartPosition = position,
                                                         EndPosition = position
                                                     };
                        boolLiteralLiteral.ValidatePosition();
                        boolLiteralLiteral.StartFromEndPoint();

                        stack.Push(boolLiteralLiteral, position);
                        break;
                    }
                    /// <c> <boolean_literal> ::= FALSE </c>
                case RuleConstantsST.RULE_BOOLEAN_LITERAL_FALSE:
                    {
                        Position position;
                        stack.PopString(out position); // remove "FALSE"				
                        var boolLiteralLiteral = new BOOLLiteral(false, Semantics.Verifier)
                                                     {
                                                         StartPosition = position,
                                                         EndPosition = position
                                                     };
                        boolLiteralLiteral.ValidatePosition();
                        boolLiteralLiteral.StartFromEndPoint();

                        stack.Push(boolLiteralLiteral, position);
                        break;
                    }
                    /// <c> <boolean_literal> ::= &#39;BOOL#0&#39; </c>
                case RuleConstantsST.RULE_BOOLEAN_LITERAL_BOOLNUM0:
                    {
                        Position position;
                        stack.PopString(out position); // remove "bool#0"				
                        var boolLiteralLiteral = new BOOLLiteral(false, Semantics.Verifier)
                                                     {
                                                         StartPosition = position,
                                                         EndPosition = position
                                                     };
                        boolLiteralLiteral.ValidatePosition();
                        boolLiteralLiteral.StartFromEndPoint();

                        stack.Push(boolLiteralLiteral, position);
                        break;
                    }
                    /// <c> <boolean_literal> ::= &#39;BOOL#1&#39; </c>
                case RuleConstantsST.RULE_BOOLEAN_LITERAL_BOOLNUM1:
                    {
                        Position position;
                        stack.PopString(out position); // remove "bool#1"				
                        var boolLiteralLiteral = new BOOLLiteral(true, Semantics.Verifier)
                                                     {
                                                         StartPosition = position,
                                                         EndPosition = position
                                                     };
                        boolLiteralLiteral.ValidatePosition();
                        boolLiteralLiteral.StartFromEndPoint();

                        stack.Push(boolLiteralLiteral, position);
                        break;
                    }
                    /// <c> <boolean_literal> ::= &#39;BOOL#&#39; TRUE </c>
                case RuleConstantsST.RULE_BOOLEAN_LITERAL_BOOLNUM_TRUE:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove "bool#"				
                        stack.PopString(out position); // remove "true"				
                        var boolLiteralLiteral = new BOOLLiteral(true, Semantics.Verifier)
                                                     {
                                                         StartPosition = position,
                                                         EndPosition = eposition
                                                     };
                        boolLiteralLiteral.ValidatePosition();
                        boolLiteralLiteral.StartFromEndPoint();

                        stack.Push(boolLiteralLiteral, position);
                        break;
                    }
                    /// <c> <boolean_literal> ::= &#39;BOOL#&#39; FALSE </c>
                case RuleConstantsST.RULE_BOOLEAN_LITERAL_BOOLNUM_FALSE:
                    {
                        Position position;
                        Position eposition;
                        stack.PopString(out eposition); // remove "bool#"				
                        stack.PopString(out position); // remove "false"				
                        var boolLiteralLiteral = new BOOLLiteral(false, Semantics.Verifier)
                                                     {
                                                         StartPosition = position,
                                                         EndPosition = eposition
                                                     };
                        boolLiteralLiteral.ValidatePosition();
                        boolLiteralLiteral.StartFromEndPoint();

                        stack.Push(boolLiteralLiteral, position);
                        break;
                    }
                    /// <c> <integer_literal> ::= <signed_integer> </c>		13
                case RuleConstantsST.RULE_INTEGER_LITERAL:
                    {
                        //Do nothing
                        break;
                    }
                    /// <c> <integer_literal> ::= &#39;binary_integer&#39; </c>	14
                case RuleConstantsST.RULE_INTEGER_LITERAL_BINARY_INTEGER:
                    {
                        Position position;
                        string s = stack.PopString(out position);
                        s = TypeDefsGeneral.RemoveUnderLine(s);
                        long Value = TypeDefsGeneral.BinaryIntString2Integer(s.Trim());
                        var lValue = new LINTLiteral(Value, Semantics.Verifier)
                                         {
                                             StartPosition = position,
                                             EndPosition = position
                                         };
                        lValue.ValidatePosition();
                        lValue.StartFromEndPoint();

                        stack.Push(lValue, position);
                        break;
                    }
                    /// <c> <integer_literal> ::= &#39;octal_integer&#39; </c>	15
                case RuleConstantsST.RULE_INTEGER_LITERAL_OCTAL_INTEGER:
                    {
                        Position position;
                        string s = stack.PopString(out position);
                        s = TypeDefsGeneral.RemoveUnderLine(s);
                        long Value = TypeDefsGeneral.OctIntString2Integer(s.Trim());
                        var lVal = new LINTLiteral(Value, Semantics.Verifier)
                                       {
                                           StartPosition = position,
                                           EndPosition = position
                                       };
                        lVal.ValidatePosition();
                        lVal.StartFromEndPoint();

                        stack.Push(lVal, position);
                        break;
                    }
                    /// <c> <integer_literal> ::= &#39;hex_integer&#39; </c>	16
                case RuleConstantsST.RULE_INTEGER_LITERAL_HEX_INTEGER:
                    {
                        Position position;
                        string s = stack.PopString(out position);
                        s = TypeDefsGeneral.RemoveUnderLine(s);
                        long Value = TypeDefsGeneral.HexIntString2Integer(s.Trim());
                        var lVal = new LINTLiteral(Value, Semantics.Verifier)
                                       {
                                           StartPosition = position,
                                           EndPosition = position
                                       };
                        lVal.ValidatePosition();
                        lVal.StartFromEndPoint();

                        stack.Push(lVal, position);
                        break;
                    }
                    /// <c> <integer_literal> ::= &#39;integer_type_namePrefix&#39; <signed_integer> </c>
                case RuleConstantsST.RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX:
                    {
                        Position position;
                        Position eposition;
                        long Value = stack.PopInteger(out eposition);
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

                    /// <c> <integer_literal> ::= &#39;integer_type_namePrefix&#39; &#39;binary_integer&#39; </c>
                case RuleConstantsST.RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_BINARY_INTEGER:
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
                case RuleConstantsST.RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_OCTAL_INTEGER:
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
                case RuleConstantsST.RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_HEX_INTEGER:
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
                case RuleConstantsST.RULE_REAL_LITERAL_FLOAT:
                    {
                        Position position;
                        string str = stack.PopString(out position);
                        var realLiteral =
                            new REALLiteral(float.Parse(TypeDefsGeneral.RemoveUnderLine(str)),
                                            Semantics.Verifier) {StartPosition = position, EndPosition = position};
                        realLiteral.ValidatePosition();
                        realLiteral.StartFromEndPoint();

                        stack.Push(realLiteral, position);
                        break;
                    }
                    /// <c> <real_literal> ::= &#39;+&#39; Float </c>
                case RuleConstantsST.RULE_REAL_LITERAL_PLUS_FLOAT:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out eposition);
                        stack.PopString(out position); //remove "+"
                        var realLiteral =
                            new REALLiteral(float.Parse(TypeDefsGeneral.RemoveUnderLine(str)),
                                            Semantics.Verifier);
                        realLiteral.StartPosition = position;
                        realLiteral.EndPosition = eposition;
                        realLiteral.ValidatePosition();
                        realLiteral.StartFromEndPoint();

                        stack.Push(realLiteral, position);
                        break;
                    }
                    /// <c> <real_literal> ::= &#39;-&#39; Float </c>
                case RuleConstantsST.RULE_REAL_LITERAL_MINUS_FLOAT:
                    {
                        Position position;
                        Position eposition;
                        string str = stack.PopString(out eposition);
                        stack.PopString(out position); //remove "-"
                        var realLiteral =
                            new REALLiteral(-float.Parse(TypeDefsGeneral.RemoveUnderLine(str)),
                                            Semantics.Verifier);
                        realLiteral.StartPosition = position;
                        realLiteral.EndPosition = eposition;
                        realLiteral.ValidatePosition();
                        realLiteral.StartFromEndPoint();

                        stack.Push(realLiteral, position);
                        break;
                    }
                    /// <c> <real_literal> ::= FloatE <signed_integer> </c>
                case RuleConstantsST.RULE_REAL_LITERAL_FLOATE:
                    {
                        Position position;
                        Position eposition;
                        long exponent = stack.PopInteger(out eposition);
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
                case RuleConstantsST.RULE_REAL_LITERAL_PLUS_FLOATE:
                    {
                        Position position;
                        Position eposition;
                        long exponent = stack.PopInteger(out eposition);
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
                case RuleConstantsST.RULE_REAL_LITERAL_MINUS_FLOATE:
                    {
                        Position position;
                        Position eposition;
                        long exponent = stack.PopInteger(out eposition);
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
                case RuleConstantsST.RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_FLOAT:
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
                case RuleConstantsST.RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_PLUS_FLOAT:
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
                case RuleConstantsST.RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_MINUS_FLOAT:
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
                case RuleConstantsST.RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_FLOATE:
                    {
                        Position position;
                        Position eposition;
                        long exponent = stack.PopInteger(out eposition);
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
                case RuleConstantsST.RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_PLUS_FLOATE:
                    {
                        Position position;
                        Position eposition;
                        long exponent = stack.PopInteger(out eposition);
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
                case RuleConstantsST.RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_MINUS_FLOATE:
                    {
                        Position position;
                        Position eposition;
                        long exponent = stack.PopInteger(out eposition);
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
                case RuleConstantsST.RULE_CHARACTER_STRING_SINGLE_BYTE_CHARACTER_STRING:
                    {
                        Position position;
                        string Value = stack.PopString(out position);
                        //								Value = RemoveCoutes(Value.Substring(1,Value.Length-2));
                        var lit =
                            new SINGLE_CHAR_STRING_LITERAL(Value, Semantics.Verifier);
                        lit.StartPosition = position;
                        lit.EndPosition = position;
                        lit.ValidatePosition();
                        lit.StartFromEndPoint();

                        stack.Push(lit, position);
                        break;
                    }
                    /// <c> <character_string> ::= &#39;double_byte_character_string&#39; </c>	22
                case RuleConstantsST.RULE_CHARACTER_STRING_DOUBLE_BYTE_CHARACTER_STRING:
                    {
                        Position position;
                        string Value = stack.PopString(out position);
                        //								Value = Value.Substring(1,Value.Length-2);
                        var lit =
                            new DOUBLE_CHAR_STRING_LITERAL(Value, Semantics.Verifier);
                        lit.StartPosition = position;
                        lit.EndPosition = position;
                        lit.ValidatePosition();
                        lit.StartFromEndPoint();

                        stack.Push(lit, position);
                        break;
                    }
                    /// <c> <time_literal> ::= <duration> </c>	23	
                case RuleConstantsST.RULE_TIME_LITERAL:
                    {
                        break;
                    }
                    /// <c> <time_literal> ::= <time_of_day> </c>	24
                case RuleConstantsST.RULE_TIME_LITERAL2:
                    {
                        break;
                    }
                    /// <c> <time_literal> ::= <date> </c>	25
                case RuleConstantsST.RULE_TIME_LITERAL3:
                    {
                        break;
                    }
                    /// <c> <time_literal> ::= <date_and_time> </c>		26
                case RuleConstantsST.RULE_TIME_LITERAL4:
                    {
                        break;
                    }
                    /// <c> <duration> ::= &#39;T#&#39; <interval> </c>	
                case RuleConstantsST.RULE_DURATION_TNUM:
                    {
                        stack.Remove(1);
                        break;
                    }
                    /// <c> <duration> ::= &#39;T#-&#39; <interval> </c>	
                case RuleConstantsST.RULE_DURATION_TNUMMINUS:
                    {
                        stack.Remove(1);
                        break;
                    }
                    /// <c> <duration> ::= &#39;TIME#&#39; <interval> </c>
                case RuleConstantsST.RULE_DURATION_TIMENUM:
                    {
                        stack.Remove(1);
                        break;
                    }
                    /// <c> <duration> ::= &#39;TIME#-&#39; <interval> </c>
                case RuleConstantsST.RULE_DURATION_TIMENUMMINUS:
                    {
                        stack.Remove(1);
                        break;
                    }
                    /// <c> <interval> ::= <days> </c>	31
                case RuleConstantsST.RULE_INTERVAL:
                    {
                        break;
                    }
                    /// <c> <interval> ::= <hours> </c>		32
                case RuleConstantsST.RULE_INTERVAL2:
                    {
                        break;
                    }
                    /// <c> <interval> ::= <minutes> </c>	33
                case RuleConstantsST.RULE_INTERVAL3:
                    {
                        break;
                    }
                    /// <c> <interval> ::= <seconds> </c>	34
                case RuleConstantsST.RULE_INTERVAL4:
                    {
                        break;
                    }
                    /// <c> <interval> ::= <milliseconds> </c>	35
                case RuleConstantsST.RULE_INTERVAL5:
                    {
                        break;
                    }
                    /// <c> <days> ::= integerd </c>
                case RuleConstantsST.RULE_DAYS_INTEGERD:
                    {
                        Position position;
                        string days = stack.PopString(out position);
                        days = days.Substring(0, days.Length - 1);
                        var dayLiteral = new DayLiteral(int.Parse(days), Semantics.Verifier);
                        dayLiteral.StartPosition = position;
                        dayLiteral.EndPosition = position;
                        dayLiteral.ValidatePosition();
                        dayLiteral.StartFromEndPoint();

                        stack.Push(dayLiteral, position);
                        break;
                    }
                    /// <c> <days> ::= floatd </c>
                case RuleConstantsST.RULE_DAYS_FLOATD:
                    {
                        Position position;
                        string fl = stack.PopString(out position); //integerd 

                        float Value = float.Parse(fl);

                        var duration = new Duration(Value, 0, 0, 0, 0, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = position;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <days> ::= integerdu <hours> </c>
                case RuleConstantsST.RULE_DAYS_INTEGERDU:
                    {
                        Position position;
                        Position eposition;
                        var HD = (Duration) stack.Pop(); // remove "<hours>"
                        eposition = HD.EndPosition;

                        string str = stack.PopString(out position); //integeru 
                        str = str.Substring(0, str.Length - 2);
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
                case RuleConstantsST.RULE_DAYS_INTEGERD2:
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
                case RuleConstantsST.RULE_HOURS_INTEGERH:
                    {
                        Position position;
                        string str = stack.PopString(out position); //integerh
                        str = str.Substring(0, str.Length - 1);
                        int Value = int.Parse(str); // remove "h"
                        var duration = new Duration(Value, 0, 0, 0, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = position;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }

                    /// <c> <hours> ::= floath <minutes> </c>
                case RuleConstantsST.RULE_HOURS_FLOATH:
                    {
                        Position position;
                        Position eposition;
                        var MD = (Duration) stack.Pop(out eposition); // <hours>
                        string str = stack.PopString(out position); //integerh					
                        float Value = float.Parse(str);
                        var duration =
                            new Duration(0,Value, MD.Minutes, MD.Seconds, MD.MilliSeconds, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = eposition;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <hours> ::= integerhu <minutes> </c>
                case RuleConstantsST.RULE_HOURS_INTEGERHU:
                    {
                        Position position;
                        Position eposition;
                        var MD = (Duration) stack.Pop(); // <minutes>			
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
                case RuleConstantsST.RULE_HOURS_INTEGERH2:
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
                case RuleConstantsST.RULE_MINUTES_INTEGERM:
                    {
                        Position position;
                        string str = stack.PopString(out position); //integerm
                        str = str.Substring(0, str.Length - 1); // remove "m"					
                        int MinuteValue = int.Parse(str);
                        var duration = new Duration(MinuteValue, 0, 0, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = position;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <minutes> ::= floatm </c>
                case RuleConstantsST.RULE_MINUTES_FLOATM:
                    {
                        Position position;
                        string str = stack.PopString(out position); //integerm					
                        float MinValue = float.Parse(str);
                        var duration = new Duration(0,0,MinValue,0,0,Semantics.Verifier)
                                           {
                                               StartPosition = position,
                                               EndPosition = position
                                           };
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <minutes> ::= integermu <seconds> </c>
                case RuleConstantsST.RULE_MINUTES_INTEGERMU:
                    {
                        Position position;
                        var Duration = (Duration) stack.Pop(); // remove <Secondes>			
                        Position eposition = Duration.EndPosition;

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
                case RuleConstantsST.RULE_MINUTES_INTEGERM2:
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
                case RuleConstantsST.RULE_SECONDS_INTEGERS:
                    {
                        Position position;
                        string str = stack.PopString(out position); //integers
                        str = str.Substring(0, str.Length - 1); // remove "s"					

                        int SecValue = int.Parse(str);
                        var duration = new Duration(SecValue, 0, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = position;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <seconds> ::= floats </c>
                case RuleConstantsST.RULE_SECONDS_FLOATS:
                    {
                        Position position;
                        string str = stack.PopString(out position); //integers					
                        float SecValue = float.Parse(str);
                        var duration = new Duration(0,0,0,SecValue, 0, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = position;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <seconds> ::= integersu <milliseconds> </c>
                case RuleConstantsST.RULE_SECONDS_INTEGERSU:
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
                case RuleConstantsST.RULE_SECONDS_INTEGERS2:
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
                case RuleConstantsST.RULE_MILLISECONDS_INTEGERMS:
                    {
                        Position position;
                        string str = stack.PopString(out position); //integerms
                        str = str.Substring(0, str.Length - 2); // remove "ms"					
                        int MilliSecValue = int.Parse(str);
                        var duration = new Duration(MilliSecValue, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = position;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <milliseconds> ::= floatms </c>
                case RuleConstantsST.RULE_MILLISECONDS_FLOATMS:
                    {
                        Position position;
                        string str = stack.PopString(out position); //integerms
                        float MilliSecValue = float.Parse(str);
                        var duration = new Duration(0,0,0,0,MilliSecValue, Semantics.Verifier);
                        duration.StartPosition = position;
                        duration.EndPosition = position;
                        duration.ValidatePosition();
                        duration.StartFromEndPoint();

                        stack.Push(duration, position);
                        break;
                    }
                    /// <c> <time_of_day> ::= &#39;TIME_OF_DAY#&#39; <daytime> </c>
                case RuleConstantsST.RULE_TIME_OF_DAY_TIME_OF_DAYNUM:
                    {
                        stack.Remove(1); // remove "TIME_OF_DAY#"
                        break;
                    }
                    /// <c> <time_of_day> ::= &#39;TOD#&#39; <daytime> </c>
                case RuleConstantsST.RULE_TIME_OF_DAY_TODNUM:
                    {
                        stack.Remove(1); // remove "TOD#"
                        break;
                    }
                    /// <c> <daytime> ::= <day_hour> &#39;:&#39; <day_minute> &#39;:&#39; <day_second> </c>	56
                case RuleConstantsST.RULE_DAYTIME_COLON_COLON:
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
                case RuleConstantsST.RULE_DAY_HOUR_INTEGER:
                    {
                        Position position;

                        long intVal = stack.PopInteger(out position);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(position, position,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var dayHourLiteral = new DayHourLiteral((int) intVal, Semantics.Verifier);
                        dayHourLiteral.StartPosition = position;
                        dayHourLiteral.EndPosition = position;
                        dayHourLiteral.ValidatePosition();
                        dayHourLiteral.StartFromEndPoint();

                        stack.Push(dayHourLiteral, position);
                        break;
                    }
                    /// <c> <day_minute> ::= integer </c>	58
                case RuleConstantsST.RULE_DAY_MINUTE_INTEGER:
                    {
                        Position position;
                        long intVal = stack.PopInteger(out position);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(position, position,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var dayMinLiteral = new DayMinLiteral((int) intVal, Semantics.Verifier);
                        dayMinLiteral.StartPosition = position;
                        dayMinLiteral.EndPosition = position;
                        dayMinLiteral.ValidatePosition();
                        dayMinLiteral.StartFromEndPoint();

                        stack.Push(dayMinLiteral, position);
                        break;
                    }
                    /// <c> <day_second> ::= integer </c>	59
                case RuleConstantsST.RULE_DAY_SECOND_INTEGER:
                    {
                        Position position;
                        var daySecLiteral =
                            new DaySecLiteral(stack.PopInteger(out position), Semantics.Verifier);
                        daySecLiteral.StartPosition = position;
                        daySecLiteral.EndPosition = position;
                        daySecLiteral.ValidatePosition();
                        daySecLiteral.StartFromEndPoint();

                        stack.Push(daySecLiteral, position);
                        break;
                    }
                    /// <c> <day_second> ::= Float </c>
                case RuleConstantsST.RULE_DAY_SECOND_FLOAT:
                    {
                        Position position;
                        float DaySecValue = stack.PopFloat(out position);
                        var daySecLiteral = new DaySecLiteral(DaySecValue, Semantics.Verifier);
                        daySecLiteral.StartPosition = position;
                        daySecLiteral.EndPosition = position;
                        daySecLiteral.ValidatePosition();
                        daySecLiteral.StartFromEndPoint();

                        stack.Push(daySecLiteral, position);
                        break;
                    }
                    /// <c> <date> ::= &#39;DATE#&#39; <date_literal> </c>
                case RuleConstantsST.RULE_DATE_DATENUM:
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
                case RuleConstantsST.RULE_DATE_DNUM:
                    {
                        goto case RuleConstantsST.RULE_DATE_DATENUM;
                    }
                    /// <c> <date_literal> ::= <year> &#39;-&#39; <month> &#39;-&#39; <day> </c>	63
                case RuleConstantsST.RULE_DATE_LITERAL_MINUS_MINUS:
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
                case RuleConstantsST.RULE_YEAR_INTEGER:
                    {
                        Position position;
                        long intVal = stack.PopInteger(out position);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(position, position,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var yearLiteral = new YearLiteral((int) intVal, Semantics.Verifier);
                        yearLiteral.StartPosition = position;
                        yearLiteral.EndPosition = position;
                        yearLiteral.ValidatePosition();
                        yearLiteral.StartFromEndPoint();

                        stack.Push(yearLiteral, position);
                        break;
                    }
                    /// <c> <month> ::= integer </c>	65
                case RuleConstantsST.RULE_MONTH_INTEGER:
                    {
                        Position position;

                        long intVal = stack.PopInteger(out position);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(position, position,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var monthLiteral = new MonthLiteral((int) intVal, Semantics.Verifier);
                        monthLiteral.StartPosition = position;
                        monthLiteral.EndPosition = position;
                        monthLiteral.ValidatePosition();
                        monthLiteral.StartFromEndPoint();

                        stack.Push(monthLiteral, position);
                        break;
                    }
                    /// <c> <day> ::= integer </c>	66
                case RuleConstantsST.RULE_DAY_INTEGER:
                    {
                        Position position;
                        long intVal = stack.PopInteger(out position);
                        if ((int) intVal != intVal)
                        {
                            Semantics.Verifier.ShowVerificationError(position, position,
                                                                     intVal +
                                                                     " Is out of range.( Integer expected )");
                        }
                        var dayLiteral = new DayLiteral((int) intVal, Semantics.Verifier);
                        dayLiteral.StartPosition = position;
                        dayLiteral.EndPosition = position;
                        dayLiteral.ValidatePosition();
                        dayLiteral.StartFromEndPoint();

                        stack.Push(dayLiteral, position);
                        break;
                    }
                    /// <c> <date_and_time> ::= &#39;DATE_AND_TIME&#39; &#39;#&#39; <date_literal> &#39;-&#39; <daytime> </c>	67
                case RuleConstantsST.RULE_DATE_AND_TIME_DATE_AND_TIMENUM_MINUS:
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
                case RuleConstantsST.RULE_DATE_AND_TIME_DTNUM_MINUS:
                    {
                        goto case RuleConstantsST.RULE_DATE_AND_TIME_DATE_AND_TIMENUM_MINUS;
                    }
            }
        }
    }
}
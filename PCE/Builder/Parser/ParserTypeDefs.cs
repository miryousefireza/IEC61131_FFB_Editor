using System;
using System.Collections.Generic;
using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.Builder.Parser
{
    public enum ComparisonOp
    {
        LessThan,
        LessThanEqual,
        Equal,
        Greater,
        GreaterThanEqual,
        NotEqual
    }
    public enum Il_call_operatorEnum
    {
        CAL,
        CALC,
        CALCN
    }
    public enum Il_return_operatorEnum
    {
        RET,
        RETC,
        RETCN
    }
    public enum IL_operandType
    {
        constant,
        variable,
        enumerated_value
    }
    public enum IL_ParamType
    {
        in_param, //in_param := ...
        out_param //out_param => ...
    }
    public enum Il_jump_operatorEnum
    {
        JMP,
        JMPC,
        JMPCN
    }
    public enum FunctionBodyType
    {
        //	ladder_diagram			,
        //	function_block_diagram	,
        instruction_list,
        statement_list
    }
    public enum AddOp
    {
        Add,
        Subtract
    }/// An Enumerated witch contains an "Multiply Operator"
    public enum MultiplyOp
    {
        Multiply,
        Divide,
        Mod
    }
    public enum UnaryOp
    {
        Negate,
        Not
    }


    public enum Il_simple_operatorEnum
    {
        LD,
        LDN,
        ST,
        STN,
        NOT,
        S,
        R,
        S1,
        R1,
        CLK,
        CU,
        CD,
        PV,
        IN,
        PT,
        None
    }
    public enum Il_expr_operatorEnum
    {
        AND, // 'AND' 
        ANDSign, // '&' 
        OR, // 'OR' 
        XOR, // 'XOR' 
        ANDN, // 'ANDN' 
        AndSignN, //'&N' 	
        ORN, // 'ORN' 
        XORN, // 'XORN' 
        ADD, // 'ADD' 
        SUB, // 'SUB' 
        MUL, // 'MUL' 
        DIV, // 'DIV' 
        MOD, // 'MOD' 
        GT, // 'GT' 
        GE, // 'GE' 
        EQ, // 'EQ ' 
        LT, // 'LT' 
        LE, // 'LE' 
        NE, // 'NE'
        None
    }
    public enum FunctionBlockBodyType
    {
        instruction_list,
        statement_list
    }
    public enum EdgeType
    {
        R_Edge,
        F_Edge
    }
    public enum Var_initilizationType
    {
        None,
        constant,
        enumerated_value,
        array_initialization,
        structure_initialization
    }
    public enum Array_initializationCellType
    {
        SimpleValue,
        RecursiveArrayInitialization
    }
    public enum LanguageType
    {
        ST,
        IL
    }

    public class Position
    {
        public int ColNo;
        public int Len;
        public int LineNo;

        public Position()
        {
        }

        public Position(int pLineNo, int pColNo)
        {
            LineNo = pLineNo;
            ColNo = pColNo;
        }

        public Position(int pLineNo, int pColNo, int pLen)
        {
            LineNo = pLineNo;
            ColNo = pColNo;
            Len = pLen;
        }

        //		public static Position MergePositions(Position StartPos,Position EndPosition)
        //		{
        //			Position position = new Position();
        //			position.LineNo = StartPos.LineNo;
        //
        //		}
        public void CopyTo(ref Position dest)
        {
            dest.ColNo = ColNo;
            dest.Len = Len;
            dest.LineNo = LineNo;
        }

        public Position Clone()
        {
            Position result = new Position();
            CopyTo(ref result);
            return result;
        }

        public bool IsEqual(Position p)
        {
            return LineNo == p.LineNo &&
                   ColNo == p.ColNo;
        }

        public bool IsAfter(Position p)
        {
            bool res = !((IsBefore(p)) || (IsEqual(p)));
            return res;
        }

        public bool IsBefore(Position p)
        {
            if (LineNo < p.LineNo)
                return true;
            if (LineNo == p.LineNo)
                return ColNo < p.ColNo;

            return false;
        }
    }

    public enum LiteralType
    {
        ANY,
        ANY_NUM,
        ANY_INT,
        ANY_REAL,
        ANY_BIT,
        ANY_DATE,
        DATE_AND_TIME,
        DATE,
        TIME_OF_DAY,
        SINT,
        INT,
        DINT,
        LINT,
        USINT,
        UINT,
        UDINT,
        ULINT,
        REAL,
        LREAL,
        BOOL,
        BYTE,
        WORD,
        DWORD,
        LWORD
    }

    public enum ConstantType
    {
        NumericInteger,
        String,
    }


    //enum RuleConstantsST : int
    //{
    //    /// <c> <Program> ::= <data_type_declaration> <ProgramDecl> </c>
    //    RULE_PROGRAM = 0,
    //    /// <c> <Program> ::= <ProgramDecl> </c>
    //    RULE_PROGRAM2 = 1,
    //    /// <c> <ProgramDecl> ::= &#39;Expression@&#39; <expression> </c>
    //    RULE_PROGRAMDECL_EXPRESSIONAT = 2,
    //    /// <c> <ProgramDecl> ::= <program_declaration> </c>
    //    RULE_PROGRAMDECL = 3,
    //    /// <c> <ProgramDecl> ::= <function_block_declaration> </c>
    //    RULE_PROGRAMDECL2 = 4,
    //    /// <c> <ProgramDecl> ::= <function_declaration> </c>
    //    RULE_PROGRAMDECL3 = 5,
    //    /// <c> <ProgramDecl> ::= <data_type_declaration> </c>
    //    RULE_PROGRAMDECL4 = 6,
    //    /// <c> <ProgramDecl> ::= &#39;VarInitialization@&#39; <var_initialization> </c>
    //    RULE_PROGRAMDECL_VARINITIALIZATIONAT = 7,
    //    /// <c> <ProgramDecl> ::= &#39;Body@&#39; <function_block_body> </c>
    //    RULE_PROGRAMDECL_BODYAT = 8,
    //    /// <c> <constant> ::= <numeric_literal> </c>
    //    RULE_CONSTANT = 9,
    //    /// <c> <constant> ::= <character_string> </c>
    //    RULE_CONSTANT2 = 10,
    //    /// <c> <constant> ::= <time_literal> </c>
    //    RULE_CONSTANT3 = 11,
    //    /// <c> <constant> ::= <bit_string_literal> </c>
    //    RULE_CONSTANT4 = 12,
    //    /// <c> <constant> ::= <boolean_literal> </c>
    //    RULE_CONSTANT5 = 13,
    //    /// <c> <numeric_literal> ::= <integer_literal> </c>
    //    RULE_NUMERIC_LITERAL = 14,
    //    /// <c> <numeric_literal> ::= <real_literal> </c>
    //    RULE_NUMERIC_LITERAL2 = 15,
    //    /// <c> <integer_literal> ::= <signed_integer> </c>
    //    RULE_INTEGER_LITERAL = 16,
    //    /// <c> <integer_literal> ::= &#39;binary_integer&#39; </c>
    //    RULE_INTEGER_LITERAL_BINARY_INTEGER = 17,
    //    /// <c> <integer_literal> ::= &#39;octal_integer&#39; </c>
    //    RULE_INTEGER_LITERAL_OCTAL_INTEGER = 18,
    //    /// <c> <integer_literal> ::= &#39;hex_integer&#39; </c>
    //    RULE_INTEGER_LITERAL_HEX_INTEGER = 19,
    //    /// <c> <integer_literal> ::= &#39;integer_type_namePrefix&#39; <signed_integer> </c>
    //    RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX = 20,
    //    /// <c> <integer_literal> ::= &#39;integer_type_namePrefix&#39; &#39;binary_integer&#39; </c>
    //    RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_BINARY_INTEGER = 21,
    //    /// <c> <integer_literal> ::= &#39;integer_type_namePrefix&#39; &#39;octal_integer&#39; </c>
    //    RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_OCTAL_INTEGER = 22,
    //    /// <c> <integer_literal> ::= &#39;integer_type_namePrefix&#39; &#39;hex_integer&#39; </c>
    //    RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_HEX_INTEGER = 23,
    //    /// <c> <real_literal> ::= Float </c>
    //    RULE_REAL_LITERAL_FLOAT = 24,
    //    /// <c> <real_literal> ::= &#39;+&#39; Float </c>
    //    RULE_REAL_LITERAL_PLUS_FLOAT = 25,
    //    /// <c> <real_literal> ::= &#39;-&#39; Float </c>
    //    RULE_REAL_LITERAL_MINUS_FLOAT = 26,
    //    /// <c> <real_literal> ::= FloatE <signed_integer> </c>
    //    RULE_REAL_LITERAL_FLOATE = 27,
    //    /// <c> <real_literal> ::= &#39;+&#39; FloatE <signed_integer> </c>
    //    RULE_REAL_LITERAL_PLUS_FLOATE = 28,
    //    /// <c> <real_literal> ::= &#39;-&#39; FloatE <signed_integer> </c>
    //    RULE_REAL_LITERAL_MINUS_FLOATE = 29,
    //    /// <c> <real_literal> ::= &#39;real_type_namePrefix&#39; Float </c>
    //    RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_FLOAT = 30,
    //    /// <c> <real_literal> ::= &#39;real_type_namePrefix&#39; &#39;+&#39; Float </c>
    //    RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_PLUS_FLOAT = 31,
    //    /// <c> <real_literal> ::= &#39;real_type_namePrefix&#39; &#39;-&#39; Float </c>
    //    RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_MINUS_FLOAT = 32,
    //    /// <c> <real_literal> ::= &#39;real_type_namePrefix&#39; FloatE <signed_integer> </c>
    //    RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_FLOATE = 33,
    //    /// <c> <real_literal> ::= &#39;real_type_namePrefix&#39; &#39;+&#39; FloatE <signed_integer> </c>
    //    RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_PLUS_FLOATE = 34,
    //    /// <c> <real_literal> ::= &#39;real_type_namePrefix&#39; &#39;-&#39; FloatE <signed_integer> </c>
    //    RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_MINUS_FLOATE = 35,
    //    /// <c> <signed_integer> ::= integer </c>
    //    RULE_SIGNED_INTEGER_INTEGER = 36,
    //    /// <c> <signed_integer> ::= &#39;+&#39; integer </c>
    //    RULE_SIGNED_INTEGER_PLUS_INTEGER = 37,
    //    /// <c> <signed_integer> ::= &#39;-&#39; integer </c>
    //    RULE_SIGNED_INTEGER_MINUS_INTEGER = 38,
    //    /// <c> <bit_string_literal> ::= &#39;bitstring_prefix&#39; integer </c>
    //    RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_INTEGER = 39,
    //    /// <c> <bit_string_literal> ::= &#39;bitstring_prefix&#39; &#39;binary_integer&#39; </c>
    //    RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_BINARY_INTEGER = 40,
    //    /// <c> <bit_string_literal> ::= &#39;bitstring_prefix&#39; &#39;octal_integer&#39; </c>
    //    RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_OCTAL_INTEGER = 41,
    //    /// <c> <bit_string_literal> ::= &#39;bitstring_prefix&#39; &#39;hex_integer&#39; </c>
    //    RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_HEX_INTEGER = 42,
    //    /// <c> <boolean_literal> ::= TRUE </c>
    //    RULE_BOOLEAN_LITERAL_TRUE = 43,
    //    /// <c> <boolean_literal> ::= FALSE </c>
    //    RULE_BOOLEAN_LITERAL_FALSE = 44,
    //    /// <c> <boolean_literal> ::= &#39;BOOL#0&#39; </c>
    //    RULE_BOOLEAN_LITERAL_BOOLNUM0 = 45,
    //    /// <c> <boolean_literal> ::= &#39;BOOL#1&#39; </c>
    //    RULE_BOOLEAN_LITERAL_BOOLNUM1 = 46,
    //    /// <c> <boolean_literal> ::= &#39;BOOL#&#39; TRUE </c>
    //    RULE_BOOLEAN_LITERAL_BOOLNUM_TRUE = 47,
    //    /// <c> <boolean_literal> ::= &#39;BOOL#&#39; FALSE </c>
    //    RULE_BOOLEAN_LITERAL_BOOLNUM_FALSE = 48,
    //    /// <c> <character_string> ::= &#39;single_byte_character_string&#39; </c>
    //    RULE_CHARACTER_STRING_SINGLE_BYTE_CHARACTER_STRING = 49,
    //    /// <c> <character_string> ::= &#39;double_byte_character_string&#39; </c>
    //    RULE_CHARACTER_STRING_DOUBLE_BYTE_CHARACTER_STRING = 50,
    //    /// <c> <time_literal> ::= <duration> </c>
    //    RULE_TIME_LITERAL = 51,
    //    /// <c> <time_literal> ::= <time_of_day> </c>
    //    RULE_TIME_LITERAL2 = 52,
    //    /// <c> <time_literal> ::= <date> </c>
    //    RULE_TIME_LITERAL3 = 53,
    //    /// <c> <time_literal> ::= <date_and_time> </c>
    //    RULE_TIME_LITERAL4 = 54,
    //    /// <c> <duration> ::= &#39;T#&#39; <interval> </c>
    //    RULE_DURATION_TNUM = 55,
    //    /// <c> <duration> ::= &#39;T#-&#39; <interval> </c>
    //    RULE_DURATION_TNUMMINUS = 56,
    //    /// <c> <duration> ::= &#39;TIME#&#39; <interval> </c>
    //    RULE_DURATION_TIMENUM = 57,
    //    /// <c> <duration> ::= &#39;TIME#-&#39; <interval> </c>
    //    RULE_DURATION_TIMENUMMINUS = 58,
    //    /// <c> <interval> ::= <days> </c>
    //    RULE_INTERVAL = 59,
    //    /// <c> <interval> ::= <hours> </c>
    //    RULE_INTERVAL2 = 60,
    //    /// <c> <interval> ::= <minutes> </c>
    //    RULE_INTERVAL3 = 61,
    //    /// <c> <interval> ::= <seconds> </c>
    //    RULE_INTERVAL4 = 62,
    //    /// <c> <interval> ::= <milliseconds> </c>
    //    RULE_INTERVAL5 = 63,
    //    /// <c> <days> ::= integerd </c>
    //    RULE_DAYS_INTEGERD = 64,
    //    /// <c> <days> ::= floatd </c>
    //    RULE_DAYS_FLOATD = 65,
    //    /// <c> <days> ::= integerdu <hours> </c>
    //    RULE_DAYS_INTEGERDU = 66,
    //    /// <c> <days> ::= floatdu <hours> </c>
    //    RULE_DAYS_FLOATDU = 67,
    //    /// <c> <days> ::= integerd <hours> </c>
    //    RULE_DAYS_INTEGERD2 = 68,
    //    /// <c> <days> ::= floatd <hours> </c>
    //    RULE_DAYS_FLOATD2 = 69,
    //    /// <c> <hours> ::= integerh </c>
    //    RULE_HOURS_INTEGERH = 70,
    //    /// <c> <hours> ::= floath </c>
    //    RULE_HOURS_FLOATH = 71,
    //    /// <c> <hours> ::= integerhu <minutes> </c>
    //    RULE_HOURS_INTEGERHU = 72,
    //    /// <c> <hours> ::= floathu <minutes> </c>
    //    RULE_HOURS_FLOATHU = 73,
    //    /// <c> <hours> ::= integerh <minutes> </c>
    //    RULE_HOURS_INTEGERH2 = 74,
    //    /// <c> <hours> ::= floath <minutes> </c>
    //    RULE_HOURS_FLOATH2 = 75,
    //    /// <c> <minutes> ::= integerm </c>
    //    RULE_MINUTES_INTEGERM = 76,
    //    /// <c> <minutes> ::= floatm </c>
    //    RULE_MINUTES_FLOATM = 77,
    //    /// <c> <minutes> ::= integermu <seconds> </c>
    //    RULE_MINUTES_INTEGERMU = 78,
    //    /// <c> <minutes> ::= floatmu <seconds> </c>
    //    RULE_MINUTES_FLOATMU = 79,
    //    /// <c> <minutes> ::= integerm <seconds> </c>
    //    RULE_MINUTES_INTEGERM2 = 80,
    //    /// <c> <minutes> ::= floatm <seconds> </c>
    //    RULE_MINUTES_FLOATM2 = 81,
    //    /// <c> <seconds> ::= integers </c>
    //    RULE_SECONDS_INTEGERS = 82,
    //    /// <c> <seconds> ::= floats </c>
    //    RULE_SECONDS_FLOATS = 83,
    //    /// <c> <seconds> ::= integersu <milliseconds> </c>
    //    RULE_SECONDS_INTEGERSU = 84,
    //    /// <c> <seconds> ::= floatsu <milliseconds> </c>
    //    RULE_SECONDS_FLOATSU = 85,
    //    /// <c> <seconds> ::= integers <milliseconds> </c>
    //    RULE_SECONDS_INTEGERS2 = 86,
    //    /// <c> <seconds> ::= floats <milliseconds> </c>
    //    RULE_SECONDS_FLOATS2 = 87,
    //    /// <c> <milliseconds> ::= integerms </c>
    //    RULE_MILLISECONDS_INTEGERMS = 88,
    //    /// <c> <milliseconds> ::= floatms </c>
    //    RULE_MILLISECONDS_FLOATMS = 89,
    //    /// <c> <time_of_day> ::= &#39;TIME_OF_DAY#&#39; <daytime> </c>
    //    RULE_TIME_OF_DAY_TIME_OF_DAYNUM = 90,
    //    /// <c> <time_of_day> ::= &#39;TOD#&#39; <daytime> </c>
    //    RULE_TIME_OF_DAY_TODNUM = 91,
    //    /// <c> <daytime> ::= <day_hour> &#39;:&#39; <day_minute> &#39;:&#39; <day_second> </c>
    //    RULE_DAYTIME_COLON_COLON = 92,
    //    /// <c> <day_hour> ::= integer </c>
    //    RULE_DAY_HOUR_INTEGER = 93,
    //    /// <c> <day_minute> ::= integer </c>
    //    RULE_DAY_MINUTE_INTEGER = 94,
    //    /// <c> <day_second> ::= integer </c>
    //    RULE_DAY_SECOND_INTEGER = 95,
    //    /// <c> <day_second> ::= Float </c>
    //    RULE_DAY_SECOND_FLOAT = 96,
    //    /// <c> <date> ::= &#39;DATE#&#39; <date_literal> </c>
    //    RULE_DATE_DATENUM = 97,
    //    /// <c> <date> ::= &#39;D#&#39; <date_literal> </c>
    //    RULE_DATE_DNUM = 98,
    //    /// <c> <date_literal> ::= <year> &#39;-&#39; <month> &#39;-&#39; <day> </c>
    //    RULE_DATE_LITERAL_MINUS_MINUS = 99,
    //    /// <c> <year> ::= integer </c>
    //    RULE_YEAR_INTEGER = 100,
    //    /// <c> <month> ::= integer </c>
    //    RULE_MONTH_INTEGER = 101,
    //    /// <c> <day> ::= integer </c>
    //    RULE_DAY_INTEGER = 102,
    //    /// <c> <date_and_time> ::= &#39;DATE_AND_TIME#&#39; <date_literal> &#39;-&#39; <daytime> </c>
    //    RULE_DATE_AND_TIME_DATE_AND_TIMENUM_MINUS = 103,
    //    /// <c> <date_and_time> ::= &#39;DT#&#39; <date_literal> &#39;-&#39; <daytime> </c>
    //    RULE_DATE_AND_TIME_DTNUM_MINUS = 104,
    //    /// <c> <non_generic_type_name> ::= <elementary_type_name> </c>
    //    RULE_NON_GENERIC_TYPE_NAME = 105,
    //    /// <c> <non_generic_type_name> ::= identifier </c>
    //    RULE_NON_GENERIC_TYPE_NAME_IDENTIFIER = 106,
    //    /// <c> <elementary_type_name> ::= <numeric_type_name> </c>
    //    RULE_ELEMENTARY_TYPE_NAME = 107,
    //    /// <c> <elementary_type_name> ::= &#39;date_type_name&#39; </c>
    //    RULE_ELEMENTARY_TYPE_NAME_DATE_TYPE_NAME = 108,
    //    /// <c> <elementary_type_name> ::= <bit_string_type_name> </c>
    //    RULE_ELEMENTARY_TYPE_NAME2 = 109,
    //    /// <c> <elementary_type_name> ::= STRING </c>
    //    RULE_ELEMENTARY_TYPE_NAME_STRING = 110,
    //    /// <c> <elementary_type_name> ::= WSTRING </c>
    //    RULE_ELEMENTARY_TYPE_NAME_WSTRING = 111,
    //    /// <c> <numeric_type_name> ::= <integer_type_name> </c>
    //    RULE_NUMERIC_TYPE_NAME = 112,
    //    /// <c> <numeric_type_name> ::= &#39;real_type_name&#39; </c>
    //    RULE_NUMERIC_TYPE_NAME_REAL_TYPE_NAME = 113,
    //    /// <c> <integer_type_name> ::= &#39;signed_integer_type_name&#39; </c>
    //    RULE_INTEGER_TYPE_NAME_SIGNED_INTEGER_TYPE_NAME = 114,
    //    /// <c> <integer_type_name> ::= &#39;unsigned_integer_type_name&#39; </c>
    //    RULE_INTEGER_TYPE_NAME_UNSIGNED_INTEGER_TYPE_NAME = 115,
    //    /// <c> <bit_string_type_name> ::= BOOL </c>
    //    RULE_BIT_STRING_TYPE_NAME_BOOL = 116,
    //    /// <c> <bit_string_type_name> ::= BYTE </c>
    //    RULE_BIT_STRING_TYPE_NAME_BYTE = 117,
    //    /// <c> <bit_string_type_name> ::= WORD </c>
    //    RULE_BIT_STRING_TYPE_NAME_WORD = 118,
    //    /// <c> <bit_string_type_name> ::= DWORD </c>
    //    RULE_BIT_STRING_TYPE_NAME_DWORD = 119,
    //    /// <c> <bit_string_type_name> ::= LWORD </c>
    //    RULE_BIT_STRING_TYPE_NAME_LWORD = 120,
    //    /// <c> <type_init_decl> ::= identifier &#39;:&#39; <type_spec_init> </c>
    //    RULE_TYPE_INIT_DECL_IDENTIFIER_COLON = 121,
    //    /// <c> <type_declarations> ::= <type_init_decl> &#39;;&#39; </c>
    //    RULE_TYPE_DECLARATIONS_SEMI = 122,
    //    /// <c> <type_declarations> ::= <type_init_decl> &#39;;&#39; <type_declarations> </c>
    //    RULE_TYPE_DECLARATIONS_SEMI2 = 123,
    //    /// <c> <type_initialization> ::= <constant> </c>
    //    RULE_TYPE_INITIALIZATION = 124,
    //    /// <c> <type_initialization> ::= <enumerated_value> </c>
    //    RULE_TYPE_INITIALIZATION2 = 125,
    //    /// <c> <type_initialization> ::= <array_initialization> </c>
    //    RULE_TYPE_INITIALIZATION3 = 126,
    //    /// <c> <type_initialization> ::= <structure_initialization> </c>
    //    RULE_TYPE_INITIALIZATION4 = 127,
    //    /// <c> <type_specification> ::= &#39;signed_integer_type_name&#39; </c>
    //    RULE_TYPE_SPECIFICATION_SIGNED_INTEGER_TYPE_NAME = 128,
    //    /// <c> <type_specification> ::= &#39;unsigned_integer_type_name&#39; </c>
    //    RULE_TYPE_SPECIFICATION_UNSIGNED_INTEGER_TYPE_NAME = 129,
    //    /// <c> <type_specification> ::= &#39;real_type_name&#39; </c>
    //    RULE_TYPE_SPECIFICATION_REAL_TYPE_NAME = 130,
    //    /// <c> <type_specification> ::= &#39;date_type_name&#39; </c>
    //    RULE_TYPE_SPECIFICATION_DATE_TYPE_NAME = 131,
    //    /// <c> <type_specification> ::= <bit_string_type_name> </c>
    //    RULE_TYPE_SPECIFICATION = 132,
    //    /// <c> <type_specification> ::= identifier </c>
    //    RULE_TYPE_SPECIFICATION_IDENTIFIER = 133,
    //    /// <c> <type_specification> ::= identifier &#39;(&#39; <subrange> &#39;)&#39; </c>
    //    RULE_TYPE_SPECIFICATION_IDENTIFIER_LPARAN_RPARAN = 134,
    //    /// <c> <type_specification> ::= &#39;(&#39; <enumerated_values> &#39;)&#39; </c>
    //    RULE_TYPE_SPECIFICATION_LPARAN_RPARAN = 135,
    //    /// <c> <type_specification> ::= ARRAY &#39;[&#39; <subranges> &#39;]&#39; <of> <non_generic_type_name> </c>
    //    RULE_TYPE_SPECIFICATION_ARRAY_LBRACKET_RBRACKET = 136,
    //    /// <c> <type_specification> ::= STRUCT <structure_element_declarations> &#39;END_STRUCT&#39; </c>
    //    RULE_TYPE_SPECIFICATION_STRUCT_END_STRUCT = 137,
    //    /// <c> <type_spec_init> ::= <type_specification> </c>
    //    RULE_TYPE_SPEC_INIT = 138,
    //    /// <c> <type_spec_init> ::= <type_specification> &#39;:=&#39; <type_initialization> </c>
    //    RULE_TYPE_SPEC_INIT_COLONEQ = 139,
    //    /// <c> <data_type_declaration> ::= TYPE <type_declarations> &#39;END_TYPE&#39; </c>
    //    RULE_DATA_TYPE_DECLARATION_TYPE_END_TYPE = 140,
    //    /// <c> <subrange> ::= <signed_integer> &#39;..&#39; <signed_integer> </c>
    //    RULE_SUBRANGE_DOTDOT = 141,
    //    /// <c> <enumerated_values> ::= identifier </c>
    //    RULE_ENUMERATED_VALUES_IDENTIFIER = 142,
    //    /// <c> <enumerated_values> ::= identifier &#39;,&#39; <enumerated_values> </c>
    //    RULE_ENUMERATED_VALUES_IDENTIFIER_COMMA = 143,
    //    /// <c> <enumerated_value> ::= identifierNumSign identifier </c>
    //    RULE_ENUMERATED_VALUE_IDENTIFIERNUMSIGN_IDENTIFIER = 144,
    //    /// <c> <subranges> ::= <subrange> </c>
    //    RULE_SUBRANGES = 145,
    //    /// <c> <subranges> ::= <subrange> &#39;,&#39; <subranges> </c>
    //    RULE_SUBRANGES_COMMA = 146,
    //    /// <c> <array_initialization> ::= &#39;[&#39; <array_initial_elementsList> &#39;]&#39; </c>
    //    RULE_ARRAY_INITIALIZATION_LBRACKET_RBRACKET = 147,
    //    /// <c> <array_initial_elementsList> ::= <array_initial_elements> </c>
    //    RULE_ARRAY_INITIAL_ELEMENTSLIST = 148,
    //    /// <c> <array_initial_elementsList> ::= <array_initial_elements> &#39;,&#39; <array_initial_elementsList> </c>
    //    RULE_ARRAY_INITIAL_ELEMENTSLIST_COMMA = 149,
    //    /// <c> <array_initial_elements> ::= <array_initial_element> </c>
    //    RULE_ARRAY_INITIAL_ELEMENTS = 150,
    //    /// <c> <array_initial_elements> ::= integer &#39;(&#39; &#39;)&#39; </c>
    //    RULE_ARRAY_INITIAL_ELEMENTS_INTEGER_LPARAN_RPARAN = 151,
    //    /// <c> <array_initial_elements> ::= integer &#39;(&#39; <array_initial_element> &#39;)&#39; </c>
    //    RULE_ARRAY_INITIAL_ELEMENTS_INTEGER_LPARAN_RPARAN2 = 152,
    //    /// <c> <array_initial_element> ::= <var_initialization> </c>
    //    RULE_ARRAY_INITIAL_ELEMENT = 153,
    //    /// <c> <structure_initialization> ::= &#39;(&#39; <structure_element_initializations> &#39;)&#39; </c>
    //    RULE_STRUCTURE_INITIALIZATION_LPARAN_RPARAN = 154,
    //    /// <c> <structure_element_initializations> ::= <structure_element_initialization> &#39;,&#39; <structure_element_initializations> </c>
    //    RULE_STRUCTURE_ELEMENT_INITIALIZATIONS_COMMA = 155,
    //    /// <c> <structure_element_initializations> ::= <structure_element_initialization> </c>
    //    RULE_STRUCTURE_ELEMENT_INITIALIZATIONS = 156,
    //    /// <c> <structure_element_declarations> ::= <structure_element_declaration> &#39;;&#39; </c>
    //    RULE_STRUCTURE_ELEMENT_DECLARATIONS_SEMI = 157,
    //    /// <c> <structure_element_declarations> ::= <structure_element_declaration> &#39;;&#39; <structure_element_declarations> </c>
    //    RULE_STRUCTURE_ELEMENT_DECLARATIONS_SEMI2 = 158,
    //    /// <c> <structure_element_name> ::= identifier </c>
    //    RULE_STRUCTURE_ELEMENT_NAME_IDENTIFIER = 159,
    //    /// <c> <structure_element_declaration> ::= <structure_element_name> &#39;:&#39; <var_spec_init> </c>
    //    RULE_STRUCTURE_ELEMENT_DECLARATION_COLON = 160,
    //    /// <c> <structure_element_initialization> ::= <structure_element_name> &#39;:=&#39; <var_spec_init> </c>
    //    RULE_STRUCTURE_ELEMENT_INITIALIZATION_COLONEQ = 161,
    //    /// <c> <variable> ::= <direct_variable> </c>
    //    RULE_VARIABLE = 162,
    //    /// <c> <variable> ::= <symbolic_variable> </c>
    //    RULE_VARIABLE2 = 163,
    //    /// <c> <symbolic_variable> ::= identifier </c>
    //    RULE_SYMBOLIC_VARIABLE_IDENTIFIER = 164,
    //    /// <c> <symbolic_variable> ::= <multi_element_variable> </c>
    //    RULE_SYMBOLIC_VARIABLE = 165,
    //    /// <c> <direct_variable> ::= integerAddress </c>
    //    RULE_DIRECT_VARIABLE_INTEGERADDRESS = 166,
    //    /// <c> <multi_element_variable> ::= <array_variable> </c>
    //    RULE_MULTI_ELEMENT_VARIABLE = 167,
    //    /// <c> <multi_element_variable> ::= <structured_variable> </c>
    //    RULE_MULTI_ELEMENT_VARIABLE2 = 168,
    //    /// <c> <array_variable> ::= <subscripted_variable> <subscript_list> </c>
    //    RULE_ARRAY_VARIABLE = 169,
    //    /// <c> <subscripted_variable> ::= <symbolic_variable> </c>
    //    RULE_SUBSCRIPTED_VARIABLE = 170,
    //    /// <c> <subscripts> ::= <subscript> </c>
    //    RULE_SUBSCRIPTS = 171,
    //    /// <c> <subscripts> ::= <subscript> &#39;,&#39; <subscripts> </c>
    //    RULE_SUBSCRIPTS_COMMA = 172,
    //    /// <c> <subscript_list> ::= &#39;[&#39; <subscripts> &#39;]&#39; </c>
    //    RULE_SUBSCRIPT_LIST_LBRACKET_RBRACKET = 173,
    //    /// <c> <subscript> ::= <expression> </c>
    //    RULE_SUBSCRIPT = 174,
    //    /// <c> <structured_variable> ::= <symbolic_variable> &#39;.&#39; identifier </c>
    //    RULE_STRUCTURED_VARIABLE_DOT_IDENTIFIER = 175,
    //    /// <c> <input_declarationlist> ::= <input_declaration> &#39;;&#39; </c>
    //    RULE_INPUT_DECLARATIONLIST_SEMI = 176,
    //    /// <c> <input_declarationlist> ::= <input_declaration> &#39;;&#39; <input_declarationlist> </c>
    //    RULE_INPUT_DECLARATIONLIST_SEMI2 = 177,
    //    /// <c> <input_declarations> ::= &#39;VAR_INPUT&#39; <input_declarationlist> &#39;END_VAR&#39; </c>
    //    RULE_INPUT_DECLARATIONS_VAR_INPUT_END_VAR = 178,
    //    /// <c> <input_declarations> ::= &#39;VAR_INPUT&#39; RETAIN <input_declarationlist> &#39;END_VAR&#39; </c>
    //    RULE_INPUT_DECLARATIONS_VAR_INPUT_RETAIN_END_VAR = 179,
    //    /// <c> <input_declarations> ::= &#39;VAR_INPUT&#39; &#39;NON_RETAIN&#39; <input_declarationlist> &#39;END_VAR&#39; </c>
    //    RULE_INPUT_DECLARATIONS_VAR_INPUT_NON_RETAIN_END_VAR = 180,
    //    /// <c> <input_declaration> ::= <var_init_decl> </c>
    //    RULE_INPUT_DECLARATION = 181,
    //    /// <c> <input_declaration> ::= <edge_declaration> </c>
    //    RULE_INPUT_DECLARATION2 = 182,
    //    /// <c> <edge_declaration> ::= <var_list> &#39;:&#39; BOOL &#39;R_EDGE&#39; </c>
    //    RULE_EDGE_DECLARATION_COLON_BOOL_R_EDGE = 183,
    //    /// <c> <edge_declaration> ::= <var_list> &#39;:&#39; BOOL &#39;F_EDGE&#39; </c>
    //    RULE_EDGE_DECLARATION_COLON_BOOL_F_EDGE = 184,
    //    /// <c> <var_init_decl> ::= <var_list> &#39;:&#39; <var_spec_init> </c>
    //    RULE_VAR_INIT_DECL_COLON = 185,
    //    /// <c> <var_spec_init> ::= <var_specification> </c>
    //    RULE_VAR_SPEC_INIT = 186,
    //    /// <c> <var_spec_init> ::= <var_specification> &#39;:=&#39; <var_initialization> </c>
    //    RULE_VAR_SPEC_INIT_COLONEQ = 187,
    //    /// <c> <of> ::= of </c>
    //    RULE_OF_OF = 188,
    //    /// <c> <var_specification> ::= &#39;signed_integer_type_name&#39; </c>
    //    RULE_VAR_SPECIFICATION_SIGNED_INTEGER_TYPE_NAME = 189,
    //    /// <c> <var_specification> ::= &#39;unsigned_integer_type_name&#39; </c>
    //    RULE_VAR_SPECIFICATION_UNSIGNED_INTEGER_TYPE_NAME = 190,
    //    /// <c> <var_specification> ::= &#39;real_type_name&#39; </c>
    //    RULE_VAR_SPECIFICATION_REAL_TYPE_NAME = 191,
    //    /// <c> <var_specification> ::= &#39;date_type_name&#39; </c>
    //    RULE_VAR_SPECIFICATION_DATE_TYPE_NAME = 192,
    //    /// <c> <var_specification> ::= <bit_string_type_name> </c>
    //    RULE_VAR_SPECIFICATION = 193,
    //    /// <c> <var_specification> ::= identifier </c>
    //    RULE_VAR_SPECIFICATION_IDENTIFIER = 194,
    //    /// <c> <var_specification> ::= identifier &#39;(&#39; <subrange> &#39;)&#39; </c>
    //    RULE_VAR_SPECIFICATION_IDENTIFIER_LPARAN_RPARAN = 195,
    //    /// <c> <var_specification> ::= &#39;(&#39; <enumerated_values> &#39;)&#39; </c>
    //    RULE_VAR_SPECIFICATION_LPARAN_RPARAN = 196,
    //    /// <c> <var_specification> ::= ARRAY &#39;[&#39; <subranges> &#39;]&#39; <of> <non_generic_type_name> </c>
    //    RULE_VAR_SPECIFICATION_ARRAY_LBRACKET_RBRACKET = 197,
    //    /// <c> <var_specification> ::= STRUCT <structure_element_declarations> &#39;END_STRUCT&#39; </c>
    //    RULE_VAR_SPECIFICATION_STRUCT_END_STRUCT = 198,
    //    /// <c> <var_specification> ::= STRING </c>
    //    RULE_VAR_SPECIFICATION_STRING = 199,
    //    /// <c> <var_specification> ::= STRING &#39;[&#39; integer &#39;]&#39; </c>
    //    RULE_VAR_SPECIFICATION_STRING_LBRACKET_INTEGER_RBRACKET = 200,
    //    /// <c> <var_specification> ::= WSTRING </c>
    //    RULE_VAR_SPECIFICATION_WSTRING = 201,
    //    /// <c> <var_specification> ::= WSTRING &#39;[&#39; integer &#39;]&#39; </c>
    //    RULE_VAR_SPECIFICATION_WSTRING_LBRACKET_INTEGER_RBRACKET = 202,
    //    /// <c> <var_initialization> ::= <constant> </c>
    //    RULE_VAR_INITIALIZATION = 203,
    //    /// <c> <var_initialization> ::= <enumerated_value> </c>
    //    RULE_VAR_INITIALIZATION2 = 204,
    //    /// <c> <var_initialization> ::= <array_initialization> </c>
    //    RULE_VAR_INITIALIZATION3 = 205,
    //    /// <c> <var_initialization> ::= <structure_initialization> </c>
    //    RULE_VAR_INITIALIZATION4 = 206,
    //    /// <c> <var_list> ::= identifier </c>
    //    RULE_VAR_LIST_IDENTIFIER = 207,
    //    /// <c> <var_list> ::= identifier &#39;,&#39; <var_list> </c>
    //    RULE_VAR_LIST_IDENTIFIER_COMMA = 208,
    //    /// <c> <output_declarations> ::= &#39;VAR_OUTPUT&#39; <var_init_decls> &#39;END_VAR&#39; </c>
    //    RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_END_VAR = 209,
    //    /// <c> <output_declarations> ::= &#39;VAR_OUTPUT&#39; RETAIN <var_init_decls> &#39;END_VAR&#39; </c>
    //    RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_RETAIN_END_VAR = 210,
    //    /// <c> <output_declarations> ::= &#39;VAR_OUTPUT&#39; &#39;NON_RETAIN&#39; <var_init_decls> &#39;END_VAR&#39; </c>
    //    RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_NON_RETAIN_END_VAR = 211,
    //    /// <c> <var_init_decls> ::= <var_init_decl> &#39;;&#39; </c>
    //    RULE_VAR_INIT_DECLS_SEMI = 212,
    //    /// <c> <var_init_decls> ::= <var_init_decl> &#39;;&#39; <var_init_decls> </c>
    //    RULE_VAR_INIT_DECLS_SEMI2 = 213,
    //    /// <c> <input_output_declarations> ::= &#39;VAR_IN_OUT&#39; <var_init_decls> &#39;END_VAR&#39; </c>
    //    RULE_INPUT_OUTPUT_DECLARATIONS_VAR_IN_OUT_END_VAR = 214,
    //    /// <c> <var_declarations> ::= VAR <var_init_decls> &#39;END_VAR&#39; </c>
    //    RULE_VAR_DECLARATIONS_VAR_END_VAR = 215,
    //    /// <c> <var_declarations> ::= VAR CONSTANT <var_init_decls> &#39;END_VAR&#39; </c>
    //    RULE_VAR_DECLARATIONS_VAR_CONSTANT_END_VAR = 216,
    //    /// <c> <external_var_declarations> ::= &#39;VAR_EXTERNAL&#39; <var_init_decls> &#39;END_VAR&#39; </c>
    //    RULE_EXTERNAL_VAR_DECLARATIONS_VAR_EXTERNAL_END_VAR = 217,
    //    /// <c> <external_var_declarations> ::= &#39;VAR_EXTERNAL&#39; CONSTANT <var_init_decls> &#39;END_VAR&#39; </c>
    //    RULE_EXTERNAL_VAR_DECLARATIONS_VAR_EXTERNAL_CONSTANT_END_VAR = 218,
    //    /// <c> <retentive_var_declarations> ::= VAR RETAIN <var_init_decls> &#39;END_VAR&#39; </c>
    //    RULE_RETENTIVE_VAR_DECLARATIONS_VAR_RETAIN_END_VAR = 219,
    //    /// <c> <located_var_decls> ::= <located_var_decl> &#39;;&#39; </c>
    //    RULE_LOCATED_VAR_DECLS_SEMI = 220,
    //    /// <c> <located_var_decls> ::= <located_var_decl> &#39;;&#39; <located_var_decls> </c>
    //    RULE_LOCATED_VAR_DECLS_SEMI2 = 221,
    //    /// <c> <located_var_declarations> ::= VAR CONSTANT <located_var_decls> &#39;END_VAR&#39; </c>
    //    RULE_LOCATED_VAR_DECLARATIONS_VAR_CONSTANT_END_VAR = 222,
    //    /// <c> <located_var_declarations> ::= VAR RETAIN <located_var_decls> &#39;END_VAR&#39; </c>
    //    RULE_LOCATED_VAR_DECLARATIONS_VAR_RETAIN_END_VAR = 223,
    //    /// <c> <located_var_declarations> ::= VAR &#39;NON_RETAIN&#39; <located_var_decls> &#39;END_VAR&#39; </c>
    //    RULE_LOCATED_VAR_DECLARATIONS_VAR_NON_RETAIN_END_VAR = 224,
    //    /// <c> <located_var_decl> ::= <location> &#39;:&#39; <var_specification> </c>
    //    RULE_LOCATED_VAR_DECL_COLON = 225,
    //    /// <c> <located_var_decl> ::= <location> &#39;:&#39; <var_specification> &#39;:=&#39; <var_initialization> </c>
    //    RULE_LOCATED_VAR_DECL_COLON_COLONEQ = 226,
    //    /// <c> <located_var_decl> ::= identifier <location> &#39;:&#39; <var_specification> </c>
    //    RULE_LOCATED_VAR_DECL_IDENTIFIER_COLON = 227,
    //    /// <c> <located_var_decl> ::= identifier <location> &#39;:&#39; <var_specification> &#39;:=&#39; <var_initialization> </c>
    //    RULE_LOCATED_VAR_DECL_IDENTIFIER_COLON_COLONEQ = 228,
    //    /// <c> <location> ::= AT <direct_variable> </c>
    //    RULE_LOCATION_AT = 229,
    //    /// <c> <temp_var_declList> ::= <var_init_decl> &#39;;&#39; </c>
    //    RULE_TEMP_VAR_DECLLIST_SEMI = 230,
    //    /// <c> <temp_var_declList> ::= <var_init_decl> &#39;;&#39; <temp_var_declList> </c>
    //    RULE_TEMP_VAR_DECLLIST_SEMI2 = 231,
    //    /// <c> <temp_var_decls> ::= &#39;VAR_TEMP&#39; <temp_var_declList> &#39;END_VAR&#39; </c>
    //    RULE_TEMP_VAR_DECLS_VAR_TEMP_END_VAR = 232,
    //    /// <c> <incompl_located_var_decls> ::= <incompl_located_var_decl> &#39;;&#39; </c>
    //    RULE_INCOMPL_LOCATED_VAR_DECLS_SEMI = 233,
    //    /// <c> <incompl_located_var_decls> ::= <incompl_located_var_decl> &#39;;&#39; <incompl_located_var_decls> </c>
    //    RULE_INCOMPL_LOCATED_VAR_DECLS_SEMI2 = 234,
    //    /// <c> <incompl_located_var_declarations> ::= VAR <incompl_located_var_decls> &#39;END_VAR&#39; </c>
    //    RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_END_VAR = 235,
    //    /// <c> <incompl_located_var_declarations> ::= VAR RETAIN <incompl_located_var_decls> &#39;END_VAR&#39; </c>
    //    RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_RETAIN_END_VAR = 236,
    //    /// <c> <incompl_located_var_declarations> ::= VAR &#39;NON_RETAIN&#39; <incompl_located_var_decls> &#39;END_VAR&#39; </c>
    //    RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_NON_RETAIN_END_VAR = 237,
    //    /// <c> <incompl_located_var_decl> ::= identifier <incompl_location> &#39;:&#39; <var_specification> </c>
    //    RULE_INCOMPL_LOCATED_VAR_DECL_IDENTIFIER_COLON = 238,
    //    /// <c> <incompl_location> ::= &#39;AT%I*&#39; </c>
    //    RULE_INCOMPL_LOCATION_ATPERCENTITIMES = 239,
    //    /// <c> <incompl_location> ::= &#39;AT%Q*&#39; </c>
    //    RULE_INCOMPL_LOCATION_ATPERCENTQTIMES = 240,
    //    /// <c> <incompl_location> ::= &#39;AT%M*&#39; </c>
    //    RULE_INCOMPL_LOCATION_ATPERCENTMTIMES = 241,
    //    /// <c> <access_name> ::= identifier </c>
    //    RULE_ACCESS_NAME_IDENTIFIER = 242,
    //    /// <c> <direction> ::= &#39;READ_WRITE&#39; </c>
    //    RULE_DIRECTION_READ_WRITE = 243,
    //    /// <c> <direction> ::= &#39;READ_ONLY&#39; </c>
    //    RULE_DIRECTION_READ_ONLY = 244,
    //    /// <c> <program_type_name> ::= identifier </c>
    //    RULE_PROGRAM_TYPE_NAME_IDENTIFIER = 245,
    //    /// <c> <Program_var_declaration> ::= <io_var_declarations> </c>
    //    RULE_PROGRAM_VAR_DECLARATION = 246,
    //    /// <c> <Program_var_declaration> ::= <other_var_declarations> </c>
    //    RULE_PROGRAM_VAR_DECLARATION2 = 247,
    //    /// <c> <Program_var_declaration> ::= <located_var_declarations> </c>
    //    RULE_PROGRAM_VAR_DECLARATION3 = 248,
    //    /// <c> <Program_var_declaration> ::= <program_access_decls> </c>
    //    RULE_PROGRAM_VAR_DECLARATION4 = 249,
    //    /// <c> <Program_var_declarations> ::= <Program_var_declaration> </c>
    //    RULE_PROGRAM_VAR_DECLARATIONS = 250,
    //    /// <c> <Program_var_declarations> ::= <Program_var_declaration> <Program_var_declarations> </c>
    //    RULE_PROGRAM_VAR_DECLARATIONS2 = 251,
    //    /// <c> <func_decls> ::= <io_var_declarations> </c>
    //    RULE_FUNC_DECLS = 252,
    //    /// <c> <func_decls> ::= <function_var_decls> </c>
    //    RULE_FUNC_DECLS2 = 253,
    //    /// <c> <func_decls> ::= <io_var_declarations> <func_decls> </c>
    //    RULE_FUNC_DECLS3 = 254,
    //    /// <c> <func_decls> ::= <function_var_decls> <func_decls> </c>
    //    RULE_FUNC_DECLS4 = 255,
    //    /// <c> <function_declaration> ::= FUNCTION identifier &#39;:&#39; <elementary_type_name> <func_decls> <function_body> &#39;END_FUNCTION&#39; </c>
    //    RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION = 256,
    //    /// <c> <function_declaration> ::= FUNCTION identifier &#39;:&#39; identifier <func_decls> <function_body> &#39;END_FUNCTION&#39; </c>
    //    RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_IDENTIFIER_END_FUNCTION = 257,
    //    /// <c> <function_declaration> ::= FUNCTION identifier &#39;:&#39; <elementary_type_name> <function_body> &#39;END_FUNCTION&#39; </c>
    //    RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION2 = 258,
    //    /// <c> <function_declaration> ::= FUNCTION identifier &#39;:&#39; identifier <function_body> &#39;END_FUNCTION&#39; </c>
    //    RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_IDENTIFIER_END_FUNCTION2 = 259,
    //    /// <c> <io_var_declarations> ::= <input_declarations> </c>
    //    RULE_IO_VAR_DECLARATIONS = 260,
    //    /// <c> <io_var_declarations> ::= <output_declarations> </c>
    //    RULE_IO_VAR_DECLARATIONS2 = 261,
    //    /// <c> <io_var_declarations> ::= <input_output_declarations> </c>
    //    RULE_IO_VAR_DECLARATIONS3 = 262,
    //    /// <c> <function_var_decls> ::= VAR <var_init_decls> &#39;END_VAR&#39; </c>
    //    RULE_FUNCTION_VAR_DECLS_VAR_END_VAR = 263,
    //    /// <c> <function_var_decls> ::= VAR CONSTANT <var_init_decls> &#39;END_VAR&#39; </c>
    //    RULE_FUNCTION_VAR_DECLS_VAR_CONSTANT_END_VAR = 264,
    //    /// <c> <function_body> ::= &#39;ladder_diagram&#39; </c>
    //    RULE_FUNCTION_BODY_LADDER_DIAGRAM = 265,
    //    /// <c> <function_body> ::= &#39;function_block_diagram&#39; </c>
    //    RULE_FUNCTION_BODY_FUNCTION_BLOCK_DIAGRAM = 266,
    //    /// <c> <function_body> ::= <statement_list> </c>
    //    RULE_FUNCTION_BODY = 267,
    //    /// <c> <derived_function_block_name> ::= identifier </c>
    //    RULE_DERIVED_FUNCTION_BLOCK_NAME_IDENTIFIER = 268,
    //    /// <c> <function_block_var_declarations> ::= <io_var_declarations> </c>
    //    RULE_FUNCTION_BLOCK_VAR_DECLARATIONS = 269,
    //    /// <c> <function_block_var_declarations> ::= <other_var_declarations> </c>
    //    RULE_FUNCTION_BLOCK_VAR_DECLARATIONS2 = 270,
    //    /// <c> <function_block_var_declarations> ::= <io_var_declarations> <function_block_var_declarations> </c>
    //    RULE_FUNCTION_BLOCK_VAR_DECLARATIONS3 = 271,
    //    /// <c> <function_block_var_declarations> ::= <other_var_declarations> <function_block_var_declarations> </c>
    //    RULE_FUNCTION_BLOCK_VAR_DECLARATIONS4 = 272,
    //    /// <c> <function_block_declaration> ::= &#39;FUNCTION_BLOCK&#39; <derived_function_block_name> <function_block_var_declarations> <function_block_body> &#39;END_FUNCTION_BLOCK&#39; </c>
    //    RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK = 273,
    //    /// <c> <function_block_declaration> ::= &#39;FUNCTION_BLOCK&#39; <derived_function_block_name> <function_block_body> &#39;END_FUNCTION_BLOCK&#39; </c>
    //    RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK2 = 274,
    //    /// <c> <other_var_declarations> ::= <external_var_declarations> </c>
    //    RULE_OTHER_VAR_DECLARATIONS = 275,
    //    /// <c> <other_var_declarations> ::= <var_declarations> </c>
    //    RULE_OTHER_VAR_DECLARATIONS2 = 276,
    //    /// <c> <other_var_declarations> ::= <retentive_var_declarations> </c>
    //    RULE_OTHER_VAR_DECLARATIONS3 = 277,
    //    /// <c> <other_var_declarations> ::= &#39;non_retentive_var_declarations&#39; </c>
    //    RULE_OTHER_VAR_DECLARATIONS_NON_RETENTIVE_VAR_DECLARATIONS = 278,
    //    /// <c> <other_var_declarations> ::= <temp_var_decls> </c>
    //    RULE_OTHER_VAR_DECLARATIONS4 = 279,
    //    /// <c> <other_var_declarations> ::= <incompl_located_var_declarations> </c>
    //    RULE_OTHER_VAR_DECLARATIONS5 = 280,
    //    /// <c> <function_block_body> ::= <statement_list> </c>
    //    RULE_FUNCTION_BLOCK_BODY = 281,
    //    /// <c> <program_declaration> ::= PROGRAM <program_type_name> <function_block_body> &#39;END_PROGRAM&#39; </c>
    //    RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM = 282,
    //    /// <c> <program_declaration> ::= PROGRAM <program_type_name> <Program_var_declarations> <function_block_body> &#39;END_PROGRAM&#39; </c>
    //    RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM2 = 283,
    //    /// <c> <program_access_declClosure> ::= <program_access_decl> &#39;;&#39; </c>
    //    RULE_PROGRAM_ACCESS_DECLCLOSURE_SEMI = 284,
    //    /// <c> <program_access_declClosure> ::= <program_access_decl> &#39;;&#39; <program_access_declClosure> </c>
    //    RULE_PROGRAM_ACCESS_DECLCLOSURE_SEMI2 = 285,
    //    /// <c> <program_access_decls> ::= &#39;VAR_ACCESS&#39; <program_access_declClosure> &#39;END_VAR&#39; </c>
    //    RULE_PROGRAM_ACCESS_DECLS_VAR_ACCESS_END_VAR = 286,
    //    /// <c> <program_access_decl> ::= <access_name> &#39;:&#39; <symbolic_variable> &#39;:&#39; <non_generic_type_name> </c>
    //    RULE_PROGRAM_ACCESS_DECL_COLON_COLON = 287,
    //    /// <c> <program_access_decl> ::= <access_name> &#39;:&#39; <symbolic_variable> &#39;:&#39; <non_generic_type_name> <direction> </c>
    //    RULE_PROGRAM_ACCESS_DECL_COLON_COLON2 = 288,
    //    /// <c> <expression> ::= <xor_expression> </c>
    //    RULE_EXPRESSION = 289,
    //    /// <c> <expression> ::= <xor_expression> OR <expression> </c>
    //    RULE_EXPRESSION_OR = 290,
    //    /// <c> <xor_expression> ::= <and_expressions> </c>
    //    RULE_XOR_EXPRESSION = 291,
    //    /// <c> <and_expressions> ::= <and_expression> </c>
    //    RULE_AND_EXPRESSIONS = 292,
    //    /// <c> <and_expressions> ::= <and_expression> XOR <and_expressions> </c>
    //    RULE_AND_EXPRESSIONS_XOR = 293,
    //    /// <c> <and_expression> ::= <comparisons> </c>
    //    RULE_AND_EXPRESSION = 294,
    //    /// <c> <comparisons> ::= <comparison> </c>
    //    RULE_COMPARISONS = 295,
    //    /// <c> <comparisons> ::= <comparison> &#39;&#38;&#39; <comparisons> </c>
    //    RULE_COMPARISONS_AMP = 296,
    //    /// <c> <comparisons> ::= <comparison> AND <comparisons> </c>
    //    RULE_COMPARISONS_AND = 297,
    //    /// <c> <comparison> ::= <equ_expressions> </c>
    //    RULE_COMPARISON = 298,
    //    /// <c> <equ_expressions> ::= <equ_expression> </c>
    //    RULE_EQU_EXPRESSIONS = 299,
    //    /// <c> <equ_expressions> ::= <equ_expression> &#39;=&#39; <equ_expressions> </c>
    //    RULE_EQU_EXPRESSIONS_EQ = 300,
    //    /// <c> <equ_expressions> ::= <equ_expression> &#39;<>&#39; <equ_expressions> </c>
    //    RULE_EQU_EXPRESSIONS_LTGT = 301,
    //    /// <c> <equ_expression> ::= <add_expressions> </c>
    //    RULE_EQU_EXPRESSION = 302,
    //    /// <c> <add_expressions> ::= <add_expression> </c>
    //    RULE_ADD_EXPRESSIONS = 303,
    //    /// <c> <add_expressions> ::= <add_expression> <comparison_operator> <add_expressions> </c>
    //    RULE_ADD_EXPRESSIONS2 = 304,
    //    /// <c> <comparison_operator> ::= &#39;<&#39; </c>
    //    RULE_COMPARISON_OPERATOR_LT = 305,
    //    /// <c> <comparison_operator> ::= &#39;>&#39; </c>
    //    RULE_COMPARISON_OPERATOR_GT = 306,
    //    /// <c> <comparison_operator> ::= &#39;<=&#39; </c>
    //    RULE_COMPARISON_OPERATOR_LTEQ = 307,
    //    /// <c> <comparison_operator> ::= &#39;>=&#39; </c>
    //    RULE_COMPARISON_OPERATOR_GTEQ = 308,
    //    /// <c> <add_expression> ::= <term> </c>
    //    RULE_ADD_EXPRESSION = 309,
    //    /// <c> <add_expression> ::= <term> &#39;+&#39; <add_expression> </c>
    //    RULE_ADD_EXPRESSION_PLUS = 310,
    //    /// <c> <add_expression> ::= <term> &#39;-&#39; <add_expression> </c>
    //    RULE_ADD_EXPRESSION_MINUS = 311,
    //    /// <c> <term> ::= <power_expression> </c>
    //    RULE_TERM = 312,
    //    /// <c> <term> ::= <power_expression> <multiply_operator> <term> </c>
    //    RULE_TERM2 = 313,
    //    /// <c> <multiply_operator> ::= &#39;*&#39; </c>
    //    RULE_MULTIPLY_OPERATOR_TIMES = 314,
    //    /// <c> <multiply_operator> ::= &#39;/&#39; </c>
    //    RULE_MULTIPLY_OPERATOR_DIV = 315,
    //    /// <c> <multiply_operator> ::= MOD </c>
    //    RULE_MULTIPLY_OPERATOR_MOD = 316,
    //    /// <c> <power_expression> ::= <unary_expression> </c>
    //    RULE_POWER_EXPRESSION = 317,
    //    /// <c> <power_expression> ::= <unary_expression> &#39;**&#39; <power_expression> </c>
    //    RULE_POWER_EXPRESSION_TIMESTIMES = 318,
    //    /// <c> <unary_expression> ::= <primary_expression> </c>
    //    RULE_UNARY_EXPRESSION = 319,
    //    /// <c> <unary_expression> ::= <unary_operator> <primary_expression> </c>
    //    RULE_UNARY_EXPRESSION2 = 320,
    //    /// <c> <unary_operator> ::= NOT </c>
    //    RULE_UNARY_OPERATOR_NOT = 321,
    //    /// <c> <unary_operator> ::= &#39;-&#39; </c>
    //    RULE_UNARY_OPERATOR_MINUS = 322,
    //    /// <c> <param_assignments> ::= <param_assignment> </c>
    //    RULE_PARAM_ASSIGNMENTS = 323,
    //    /// <c> <param_assignments> ::= <param_assignment> &#39;,&#39; <param_assignments> </c>
    //    RULE_PARAM_ASSIGNMENTS_COMMA = 324,
    //    /// <c> <param_assignment> ::= <expression> </c>
    //    RULE_PARAM_ASSIGNMENT = 325,
    //    /// <c> <param_assignment> ::= identifier &#39;:=&#39; <expression> </c>
    //    RULE_PARAM_ASSIGNMENT_IDENTIFIER_COLONEQ = 326,
    //    /// <c> <param_assignment> ::= identifier &#39;=>&#39; <variable> </c>
    //    RULE_PARAM_ASSIGNMENT_IDENTIFIER_EQGT = 327,
    //    /// <c> <param_assignment> ::= NOT identifier &#39;=>&#39; <variable> </c>
    //    RULE_PARAM_ASSIGNMENT_NOT_IDENTIFIER_EQGT = 328,
    //    /// <c> <primary_expression> ::= <constant> </c>
    //    RULE_PRIMARY_EXPRESSION = 329,
    //    /// <c> <primary_expression> ::= <enumerated_value> </c>
    //    RULE_PRIMARY_EXPRESSION2 = 330,
    //    /// <c> <primary_expression> ::= <function_call> </c>
    //    RULE_PRIMARY_EXPRESSION3 = 331,
    //    /// <c> <primary_expression> ::= <variable> </c>
    //    RULE_PRIMARY_EXPRESSION4 = 332,
    //    /// <c> <primary_expression> ::= &#39;(&#39; <expression> &#39;)&#39; </c>
    //    RULE_PRIMARY_EXPRESSION_LPARAN_RPARAN = 333,
    //    /// <c> <primary_expression> ::= &#39;(&#39; cast <expression> as <non_generic_type_name> &#39;)&#39; </c>
    //    RULE_PRIMARY_EXPRESSION_LPARAN_CAST_AS_RPARAN = 334,
    //    /// <c> <primary_expression> ::= &#39;(&#39; cast <expression> as identifier &#39;)&#39; </c>
    //    RULE_PRIMARY_EXPRESSION_LPARAN_CAST_AS_IDENTIFIER_RPARAN = 335,
    //    /// <c> <statement_list> ::= <statement> &#39;;&#39; </c>
    //    RULE_STATEMENT_LIST_SEMI = 336,
    //    /// <c> <statement_list> ::= <statement> &#39;;&#39; <statement_list> </c>
    //    RULE_STATEMENT_LIST_SEMI2 = 337,
    //    /// <c> <statement> ::= <assignment_statement> </c>
    //    RULE_STATEMENT = 338,
    //    /// <c> <statement> ::= <iteration_statement> </c>
    //    RULE_STATEMENT2 = 339,
    //    /// <c> <statement> ::= <subprogram_control_statement> </c>
    //    RULE_STATEMENT3 = 340,
    //    /// <c> <statement> ::= <selection_statement> </c>
    //    RULE_STATEMENT4 = 341,
    //    /// <c> <assignment_statement> ::= <variable> &#39;:=&#39; <expression> </c>
    //    RULE_ASSIGNMENT_STATEMENT_COLONEQ = 342,
    //    /// <c> <subprogram_control_statement> ::= <function_call> </c>
    //    RULE_SUBPROGRAM_CONTROL_STATEMENT = 343,
    //    /// <c> <subprogram_control_statement> ::= RETURN </c>
    //    RULE_SUBPROGRAM_CONTROL_STATEMENT_RETURN = 344,
    //    /// <c> <function_call> ::= identifier &#39;(&#39; &#39;)&#39; </c>
    //    RULE_FUNCTION_CALL_IDENTIFIER_LPARAN_RPARAN = 345,
    //    /// <c> <function_call> ::= identifier &#39;(&#39; <param_assignments> &#39;)&#39; </c>
    //    RULE_FUNCTION_CALL_IDENTIFIER_LPARAN_RPARAN2 = 346,
    //    /// <c> <selection_statement> ::= <if_statement> </c>
    //    RULE_SELECTION_STATEMENT = 347,
    //    /// <c> <selection_statement> ::= <case_statement> </c>
    //    RULE_SELECTION_STATEMENT2 = 348,
    //    /// <c> <elsif> ::= ELSIF <expression> THEN <statement_list> </c>
    //    RULE_ELSIF_ELSIF_THEN = 349,
    //    /// <c> <elsifs> ::= <elsif> </c>
    //    RULE_ELSIFS = 350,
    //    /// <c> <elsifs> ::= <elsif> <elsifs> </c>
    //    RULE_ELSIFS2 = 351,
    //    /// <c> <if_statement> ::= IF <expression> THEN <statement_list> &#39;END_IF&#39; </c>
    //    RULE_IF_STATEMENT_IF_THEN_END_IF = 352,
    //    /// <c> <if_statement> ::= IF <expression> THEN <statement_list> ELSE <statement_list> &#39;END_IF&#39; </c>
    //    RULE_IF_STATEMENT_IF_THEN_ELSE_END_IF = 353,
    //    /// <c> <if_statement> ::= IF <expression> THEN <statement_list> <elsifs> &#39;END_IF&#39; </c>
    //    RULE_IF_STATEMENT_IF_THEN_END_IF2 = 354,
    //    /// <c> <if_statement> ::= IF <expression> THEN <statement_list> <elsifs> ELSE <statement_list> &#39;END_IF&#39; </c>
    //    RULE_IF_STATEMENT_IF_THEN_ELSE_END_IF2 = 355,
    //    /// <c> <case_elements> ::= <case_element> </c>
    //    RULE_CASE_ELEMENTS = 356,
    //    /// <c> <case_elements> ::= <case_element> <case_elements> </c>
    //    RULE_CASE_ELEMENTS2 = 357,
    //    /// <c> <case_statement> ::= CASE <expression> <of> <case_elements> &#39;END_CASE&#39; </c>
    //    RULE_CASE_STATEMENT_CASE_END_CASE = 358,
    //    /// <c> <case_statement> ::= CASE <expression> <of> <case_elements> ELSE <statement_list> &#39;END_CASE&#39; </c>
    //    RULE_CASE_STATEMENT_CASE_ELSE_END_CASE = 359,
    //    /// <c> <case_element> ::= <CaseValues> &#39;:&#39; <statement_list> </c>
    //    RULE_CASE_ELEMENT_COLON = 360,
    //    /// <c> <CaseValues> ::= <CaseValue> </c>
    //    RULE_CASEVALUES = 361,
    //    /// <c> <CaseValues> ::= <CaseValue> &#39;,&#39; <CaseValues> </c>
    //    RULE_CASEVALUES_COMMA = 362,
    //    /// <c> <CaseValue> ::= <subrange> </c>
    //    RULE_CASEVALUE = 363,
    //    /// <c> <CaseValue> ::= <signed_integer> </c>
    //    RULE_CASEVALUE2 = 364,
    //    /// <c> <CaseValue> ::= <enumerated_value> </c>
    //    RULE_CASEVALUE3 = 365,
    //    /// <c> <iteration_statement> ::= <for_statement> </c>
    //    RULE_ITERATION_STATEMENT = 366,
    //    /// <c> <iteration_statement> ::= <while_statement> </c>
    //    RULE_ITERATION_STATEMENT2 = 367,
    //    /// <c> <iteration_statement> ::= <repeat_statement> </c>
    //    RULE_ITERATION_STATEMENT3 = 368,
    //    /// <c> <iteration_statement> ::= <exit_statement> </c>
    //    RULE_ITERATION_STATEMENT4 = 369,
    //    /// <c> <for_statement> ::= FOR <control_variable> &#39;:=&#39; <for_list> DO <statement_list> &#39;END_FOR&#39; </c>
    //    RULE_FOR_STATEMENT_FOR_COLONEQ_DO_END_FOR = 370,
    //    /// <c> <control_variable> ::= identifier </c>
    //    RULE_CONTROL_VARIABLE_IDENTIFIER = 371,
    //    /// <c> <for_list> ::= <expression> TO <expression> </c>
    //    RULE_FOR_LIST_TO = 372,
    //    /// <c> <for_list> ::= <expression> TO <expression> BY <expression> </c>
    //    RULE_FOR_LIST_TO_BY = 373,
    //    /// <c> <while_statement> ::= WHILE <expression> DO <statement_list> &#39;END_WHILE&#39; </c>
    //    RULE_WHILE_STATEMENT_WHILE_DO_END_WHILE = 374,
    //    /// <c> <repeat_statement> ::= REPEAT <statement_list> UNTIL <expression> &#39;END_REPEAT&#39; </c>
    //    RULE_REPEAT_STATEMENT_REPEAT_UNTIL_END_REPEAT = 375,
    //    /// <c> <exit_statement> ::= EXIT </c>
    //    RULE_EXIT_STATEMENT_EXIT = 376
    //};
    enum RuleConstantsST : int
    {
        RULE_PROGRAM = 0, // <Program> ::= <data_type_declaration> <ProgramDecl>
        RULE_PROGRAM2 = 1, // <Program> ::= <ProgramDecl>
        RULE_PROGRAMDECL_EXPRESSIONAT = 2, // <ProgramDecl> ::= 'Expression@' <expression>
        RULE_PROGRAMDECL_ASSEMBLYAT = 3, // <ProgramDecl> ::= 'Assembly@' <assembly_statement>
        RULE_PROGRAMDECL = 4, // <ProgramDecl> ::= <program_declaration>
        RULE_PROGRAMDECL2 = 5, // <ProgramDecl> ::= <function_block_declaration>
        RULE_PROGRAMDECL3 = 6, // <ProgramDecl> ::= <function_declaration>
        RULE_PROGRAMDECL4 = 7, // <ProgramDecl> ::= <data_type_declaration>
        RULE_PROGRAMDECL_VARINITIALIZATIONAT = 8, // <ProgramDecl> ::= 'VarInitialization@' <var_initialization>
        RULE_PROGRAMDECL_BODYAT = 9, // <ProgramDecl> ::= 'Body@' <function_block_body>
        RULE_CONSTANT = 10, // <constant> ::= <numeric_literal>
        RULE_CONSTANT2 = 11, // <constant> ::= <character_string>
        RULE_CONSTANT3 = 12, // <constant> ::= <time_literal>
        RULE_CONSTANT4 = 13, // <constant> ::= <bit_string_literal>
        RULE_CONSTANT5 = 14, // <constant> ::= <boolean_literal>
        RULE_NUMERIC_LITERAL = 15, // <numeric_literal> ::= <integer_literal>
        RULE_NUMERIC_LITERAL2 = 16, // <numeric_literal> ::= <real_literal>
        RULE_INTEGER_LITERAL = 17, // <integer_literal> ::= <signed_integer>
        RULE_INTEGER_LITERAL_BINARY_INTEGER = 18, // <integer_literal> ::= 'binary_integer'
        RULE_INTEGER_LITERAL_OCTAL_INTEGER = 19, // <integer_literal> ::= 'octal_integer'
        RULE_INTEGER_LITERAL_HEX_INTEGER = 20, // <integer_literal> ::= 'hex_integer'
        RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX = 21, // <integer_literal> ::= 'integer_type_namePrefix' <signed_integer>
        RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_BINARY_INTEGER = 22, // <integer_literal> ::= 'integer_type_namePrefix' 'binary_integer'
        RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_OCTAL_INTEGER = 23, // <integer_literal> ::= 'integer_type_namePrefix' 'octal_integer'
        RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_HEX_INTEGER = 24, // <integer_literal> ::= 'integer_type_namePrefix' 'hex_integer'
        RULE_REAL_LITERAL_FLOAT = 25, // <real_literal> ::= Float
        RULE_REAL_LITERAL_PLUS_FLOAT = 26, // <real_literal> ::= '+' Float
        RULE_REAL_LITERAL_MINUS_FLOAT = 27, // <real_literal> ::= '-' Float
        RULE_REAL_LITERAL_FLOATE = 28, // <real_literal> ::= FloatE <signed_integer>
        RULE_REAL_LITERAL_PLUS_FLOATE = 29, // <real_literal> ::= '+' FloatE <signed_integer>
        RULE_REAL_LITERAL_MINUS_FLOATE = 30, // <real_literal> ::= '-' FloatE <signed_integer>
        RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_FLOAT = 31, // <real_literal> ::= 'real_type_namePrefix' Float
        RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_PLUS_FLOAT = 32, // <real_literal> ::= 'real_type_namePrefix' '+' Float
        RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_MINUS_FLOAT = 33, // <real_literal> ::= 'real_type_namePrefix' '-' Float
        RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_FLOATE = 34, // <real_literal> ::= 'real_type_namePrefix' FloatE <signed_integer>
        RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_PLUS_FLOATE = 35, // <real_literal> ::= 'real_type_namePrefix' '+' FloatE <signed_integer>
        RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_MINUS_FLOATE = 36, // <real_literal> ::= 'real_type_namePrefix' '-' FloatE <signed_integer>
        RULE_SIGNED_INTEGER_INTEGER = 37, // <signed_integer> ::= integer
        RULE_SIGNED_INTEGER_PLUS_INTEGER = 38, // <signed_integer> ::= '+' integer
        RULE_SIGNED_INTEGER_MINUS_INTEGER = 39, // <signed_integer> ::= '-' integer
        RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_INTEGER = 40, // <bit_string_literal> ::= 'bitstring_prefix' integer
        RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_BINARY_INTEGER = 41, // <bit_string_literal> ::= 'bitstring_prefix' 'binary_integer'
        RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_OCTAL_INTEGER = 42, // <bit_string_literal> ::= 'bitstring_prefix' 'octal_integer'
        RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_HEX_INTEGER = 43, // <bit_string_literal> ::= 'bitstring_prefix' 'hex_integer'
        RULE_BOOLEAN_LITERAL_TRUE = 44, // <boolean_literal> ::= TRUE
        RULE_BOOLEAN_LITERAL_FALSE = 45, // <boolean_literal> ::= FALSE
        RULE_BOOLEAN_LITERAL_BOOLNUM0 = 46, // <boolean_literal> ::= 'BOOL#0'
        RULE_BOOLEAN_LITERAL_BOOLNUM1 = 47, // <boolean_literal> ::= 'BOOL#1'
        RULE_BOOLEAN_LITERAL_BOOLNUM_TRUE = 48, // <boolean_literal> ::= 'BOOL#' TRUE
        RULE_BOOLEAN_LITERAL_BOOLNUM_FALSE = 49, // <boolean_literal> ::= 'BOOL#' FALSE
        RULE_CHARACTER_STRING_SINGLE_BYTE_CHARACTER_STRING = 50, // <character_string> ::= 'single_byte_character_string'
        RULE_CHARACTER_STRING_DOUBLE_BYTE_CHARACTER_STRING = 51, // <character_string> ::= 'double_byte_character_string'
        RULE_TIME_LITERAL = 52, // <time_literal> ::= <duration>
        RULE_TIME_LITERAL2 = 53, // <time_literal> ::= <time_of_day>
        RULE_TIME_LITERAL3 = 54, // <time_literal> ::= <date>
        RULE_TIME_LITERAL4 = 55, // <time_literal> ::= <date_and_time>
        RULE_DURATION_TNUM = 56, // <duration> ::= 'T#' <interval>
        RULE_DURATION_TNUMMINUS = 57, // <duration> ::= 'T#-' <interval>
        RULE_DURATION_TIMENUM = 58, // <duration> ::= 'TIME#' <interval>
        RULE_DURATION_TIMENUMMINUS = 59, // <duration> ::= 'TIME#-' <interval>
        RULE_INTERVAL = 60, // <interval> ::= <days>
        RULE_INTERVAL2 = 61, // <interval> ::= <hours>
        RULE_INTERVAL3 = 62, // <interval> ::= <minutes>
        RULE_INTERVAL4 = 63, // <interval> ::= <seconds>
        RULE_INTERVAL5 = 64, // <interval> ::= <milliseconds>
        RULE_DAYS_INTEGERD = 65, // <days> ::= integerd
        RULE_DAYS_FLOATD = 66, // <days> ::= floatd
        RULE_DAYS_INTEGERDU = 67, // <days> ::= integerdu <hours>
        RULE_DAYS_FLOATDU = 68, // <days> ::= floatdu <hours>
        RULE_DAYS_INTEGERD2 = 69, // <days> ::= integerd <hours>
        RULE_DAYS_FLOATD2 = 70, // <days> ::= floatd <hours>
        RULE_HOURS_INTEGERH = 71, // <hours> ::= integerh
        RULE_HOURS_FLOATH = 72, // <hours> ::= floath
        RULE_HOURS_INTEGERHU = 73, // <hours> ::= integerhu <minutes>
        RULE_HOURS_FLOATHU = 74, // <hours> ::= floathu <minutes>
        RULE_HOURS_INTEGERH2 = 75, // <hours> ::= integerh <minutes>
        RULE_HOURS_FLOATH2 = 76, // <hours> ::= floath <minutes>
        RULE_MINUTES_INTEGERM = 77, // <minutes> ::= integerm
        RULE_MINUTES_FLOATM = 78, // <minutes> ::= floatm
        RULE_MINUTES_INTEGERMU = 79, // <minutes> ::= integermu <seconds>
        RULE_MINUTES_FLOATMU = 80, // <minutes> ::= floatmu <seconds>
        RULE_MINUTES_INTEGERM2 = 81, // <minutes> ::= integerm <seconds>
        RULE_MINUTES_FLOATM2 = 82, // <minutes> ::= floatm <seconds>
        RULE_SECONDS_INTEGERS = 83, // <seconds> ::= integers
        RULE_SECONDS_FLOATS = 84, // <seconds> ::= floats
        RULE_SECONDS_INTEGERSU = 85, // <seconds> ::= integersu <milliseconds>
        RULE_SECONDS_FLOATSU = 86, // <seconds> ::= floatsu <milliseconds>
        RULE_SECONDS_INTEGERS2 = 87, // <seconds> ::= integers <milliseconds>
        RULE_SECONDS_FLOATS2 = 88, // <seconds> ::= floats <milliseconds>
        RULE_MILLISECONDS_INTEGERMS = 89, // <milliseconds> ::= integerms
        RULE_MILLISECONDS_FLOATMS = 90, // <milliseconds> ::= floatms
        RULE_TIME_OF_DAY_TIME_OF_DAYNUM = 91, // <time_of_day> ::= 'TIME_OF_DAY#' <daytime>
        RULE_TIME_OF_DAY_TODNUM = 92, // <time_of_day> ::= 'TOD#' <daytime>
        RULE_DAYTIME_COLON_COLON = 93, // <daytime> ::= <day_hour> ':' <day_minute> ':' <day_second>
        RULE_DAY_HOUR_INTEGER = 94, // <day_hour> ::= integer
        RULE_DAY_MINUTE_INTEGER = 95, // <day_minute> ::= integer
        RULE_DAY_SECOND_INTEGER = 96, // <day_second> ::= integer
        RULE_DAY_SECOND_FLOAT = 97, // <day_second> ::= Float
        RULE_DATE_DATENUM = 98, // <date> ::= 'DATE#' <date_literal>
        RULE_DATE_DNUM = 99, // <date> ::= 'D#' <date_literal>
        RULE_DATE_LITERAL_MINUS_MINUS = 100, // <date_literal> ::= <year> '-' <month> '-' <day>
        RULE_YEAR_INTEGER = 101, // <year> ::= integer
        RULE_MONTH_INTEGER = 102, // <month> ::= integer
        RULE_DAY_INTEGER = 103, // <day> ::= integer
        RULE_DATE_AND_TIME_DATE_AND_TIMENUM_MINUS = 104, // <date_and_time> ::= 'DATE_AND_TIME#' <date_literal> '-' <daytime>
        RULE_DATE_AND_TIME_DTNUM_MINUS = 105, // <date_and_time> ::= 'DT#' <date_literal> '-' <daytime>
        RULE_NON_GENERIC_TYPE_NAME = 106, // <non_generic_type_name> ::= <elementary_type_name>
        RULE_NON_GENERIC_TYPE_NAME_IDENTIFIER = 107, // <non_generic_type_name> ::= identifier
        RULE_ELEMENTARY_TYPE_NAME = 108, // <elementary_type_name> ::= <numeric_type_name>
        RULE_ELEMENTARY_TYPE_NAME_DATE_TYPE_NAME = 109, // <elementary_type_name> ::= 'date_type_name'
        RULE_ELEMENTARY_TYPE_NAME2 = 110, // <elementary_type_name> ::= <bit_string_type_name>
        RULE_ELEMENTARY_TYPE_NAME_STRING = 111, // <elementary_type_name> ::= STRING
        RULE_ELEMENTARY_TYPE_NAME_WSTRING = 112, // <elementary_type_name> ::= WSTRING
        RULE_NUMERIC_TYPE_NAME = 113, // <numeric_type_name> ::= <integer_type_name>
        RULE_NUMERIC_TYPE_NAME_REAL_TYPE_NAME = 114, // <numeric_type_name> ::= 'real_type_name'
        RULE_INTEGER_TYPE_NAME_SIGNED_INTEGER_TYPE_NAME = 115, // <integer_type_name> ::= 'signed_integer_type_name'
        RULE_INTEGER_TYPE_NAME_UNSIGNED_INTEGER_TYPE_NAME = 116, // <integer_type_name> ::= 'unsigned_integer_type_name'
        RULE_BIT_STRING_TYPE_NAME_BOOL = 117, // <bit_string_type_name> ::= BOOL
        RULE_BIT_STRING_TYPE_NAME_BYTE = 118, // <bit_string_type_name> ::= BYTE
        RULE_BIT_STRING_TYPE_NAME_WORD = 119, // <bit_string_type_name> ::= WORD
        RULE_BIT_STRING_TYPE_NAME_DWORD = 120, // <bit_string_type_name> ::= DWORD
        RULE_BIT_STRING_TYPE_NAME_LWORD = 121, // <bit_string_type_name> ::= LWORD
        RULE_TYPE_INIT_DECL_IDENTIFIER_COLON = 122, // <type_init_decl> ::= identifier ':' <type_spec_init>
        RULE_TYPE_DECLARATIONS_SEMI = 123, // <type_declarations> ::= <type_init_decl> ';'
        RULE_TYPE_DECLARATIONS_SEMI2 = 124, // <type_declarations> ::= <type_init_decl> ';' <type_declarations>
        RULE_TYPE_INITIALIZATION = 125, // <type_initialization> ::= <constant>
        RULE_TYPE_INITIALIZATION2 = 126, // <type_initialization> ::= <enumerated_value>
        RULE_TYPE_INITIALIZATION3 = 127, // <type_initialization> ::= <array_initialization>
        RULE_TYPE_INITIALIZATION4 = 128, // <type_initialization> ::= <structure_initialization>
        RULE_TYPE_SPECIFICATION_SIGNED_INTEGER_TYPE_NAME = 129, // <type_specification> ::= 'signed_integer_type_name'
        RULE_TYPE_SPECIFICATION_UNSIGNED_INTEGER_TYPE_NAME = 130, // <type_specification> ::= 'unsigned_integer_type_name'
        RULE_TYPE_SPECIFICATION_REAL_TYPE_NAME = 131, // <type_specification> ::= 'real_type_name'
        RULE_TYPE_SPECIFICATION_DATE_TYPE_NAME = 132, // <type_specification> ::= 'date_type_name'
        RULE_TYPE_SPECIFICATION = 133, // <type_specification> ::= <bit_string_type_name>
        RULE_TYPE_SPECIFICATION_IDENTIFIER = 134, // <type_specification> ::= identifier
        RULE_TYPE_SPECIFICATION_IDENTIFIER_LPARAN_RPARAN = 135, // <type_specification> ::= identifier '(' <subrange> ')'
        RULE_TYPE_SPECIFICATION_LPARAN_RPARAN = 136, // <type_specification> ::= '(' <enumerated_values> ')'
        RULE_TYPE_SPECIFICATION_ARRAY_LBRACKET_RBRACKET = 137, // <type_specification> ::= ARRAY '[' <subranges> ']' <of> <non_generic_type_name>
        RULE_TYPE_SPECIFICATION_STRUCT_END_STRUCT = 138, // <type_specification> ::= STRUCT <structure_element_declarations> 'END_STRUCT'
        RULE_TYPE_SPEC_INIT = 139, // <type_spec_init> ::= <type_specification>
        RULE_TYPE_SPEC_INIT_COLONEQ = 140, // <type_spec_init> ::= <type_specification> ':=' <type_initialization>
        RULE_DATA_TYPE_DECLARATION_TYPE_END_TYPE = 141, // <data_type_declaration> ::= TYPE <type_declarations> 'END_TYPE'
        RULE_SUBRANGE_DOTDOT = 142, // <subrange> ::= <signed_integer> '..' <signed_integer>
        RULE_ENUMERATED_VALUES_IDENTIFIER = 143, // <enumerated_values> ::= identifier
        RULE_ENUMERATED_VALUES_IDENTIFIER_COMMA = 144, // <enumerated_values> ::= identifier ',' <enumerated_values>
        RULE_ENUMERATED_VALUE_IDENTIFIERNUMSIGN_IDENTIFIER = 145, // <enumerated_value> ::= identifierNumSign identifier
        RULE_SUBRANGES = 146, // <subranges> ::= <subrange>
        RULE_SUBRANGES_COMMA = 147, // <subranges> ::= <subrange> ',' <subranges>
        RULE_ARRAY_INITIALIZATION_LBRACKET_RBRACKET = 148, // <array_initialization> ::= '[' <array_initial_elementsList> ']'
        RULE_ARRAY_INITIAL_ELEMENTSLIST = 149, // <array_initial_elementsList> ::= <array_initial_elements>
        RULE_ARRAY_INITIAL_ELEMENTSLIST_COMMA = 150, // <array_initial_elementsList> ::= <array_initial_elements> ',' <array_initial_elementsList>
        RULE_ARRAY_INITIAL_ELEMENTS = 151, // <array_initial_elements> ::= <array_initial_element>
        RULE_ARRAY_INITIAL_ELEMENTS_INTEGER_LPARAN_RPARAN = 152, // <array_initial_elements> ::= integer '(' ')'
        RULE_ARRAY_INITIAL_ELEMENTS_INTEGER_LPARAN_RPARAN2 = 153, // <array_initial_elements> ::= integer '(' <array_initial_element> ')'
        RULE_ARRAY_INITIAL_ELEMENT = 154, // <array_initial_element> ::= <var_initialization>
        RULE_STRUCTURE_INITIALIZATION_LPARAN_RPARAN = 155, // <structure_initialization> ::= '(' <structure_element_initializations> ')'
        RULE_STRUCTURE_ELEMENT_INITIALIZATIONS_COMMA = 156, // <structure_element_initializations> ::= <structure_element_initialization> ',' <structure_element_initializations>
        RULE_STRUCTURE_ELEMENT_INITIALIZATIONS = 157, // <structure_element_initializations> ::= <structure_element_initialization>
        RULE_STRUCTURE_ELEMENT_DECLARATIONS_SEMI = 158, // <structure_element_declarations> ::= <structure_element_declaration> ';'
        RULE_STRUCTURE_ELEMENT_DECLARATIONS_SEMI2 = 159, // <structure_element_declarations> ::= <structure_element_declaration> ';' <structure_element_declarations>
        RULE_STRUCTURE_ELEMENT_NAME_IDENTIFIER = 160, // <structure_element_name> ::= identifier
        RULE_STRUCTURE_ELEMENT_DECLARATION_COLON = 161, // <structure_element_declaration> ::= <structure_element_name> ':' <var_spec_init>
        RULE_STRUCTURE_ELEMENT_INITIALIZATION_COLONEQ = 162, // <structure_element_initialization> ::= <structure_element_name> ':=' <var_spec_init>
        RULE_VARIABLE = 163, // <variable> ::= <direct_variable>
        RULE_VARIABLE2 = 164, // <variable> ::= <symbolic_variable>
        RULE_SYMBOLIC_VARIABLE_IDENTIFIER = 165, // <symbolic_variable> ::= identifier
        RULE_SYMBOLIC_VARIABLE = 166, // <symbolic_variable> ::= <multi_element_variable>
        RULE_DIRECT_VARIABLE_INTEGERADDRESS = 167, // <direct_variable> ::= integerAddress
        RULE_MULTI_ELEMENT_VARIABLE = 168, // <multi_element_variable> ::= <array_variable>
        RULE_MULTI_ELEMENT_VARIABLE2 = 169, // <multi_element_variable> ::= <structured_variable>
        RULE_ARRAY_VARIABLE = 170, // <array_variable> ::= <subscripted_variable> <subscript_list>
        RULE_SUBSCRIPTED_VARIABLE = 171, // <subscripted_variable> ::= <symbolic_variable>
        RULE_SUBSCRIPTS = 172, // <subscripts> ::= <subscript>
        RULE_SUBSCRIPTS_COMMA = 173, // <subscripts> ::= <subscript> ',' <subscripts>
        RULE_SUBSCRIPT_LIST_LBRACKET_RBRACKET = 174, // <subscript_list> ::= '[' <subscripts> ']'
        RULE_SUBSCRIPT = 175, // <subscript> ::= <expression>
        RULE_STRUCTURED_VARIABLE_DOT_IDENTIFIER = 176, // <structured_variable> ::= <symbolic_variable> '.' identifier
        RULE_INPUT_DECLARATIONLIST_SEMI = 177, // <input_declarationlist> ::= <input_declaration> ';'
        RULE_INPUT_DECLARATIONLIST_SEMI2 = 178, // <input_declarationlist> ::= <input_declaration> ';' <input_declarationlist>
        RULE_INPUT_DECLARATIONS_VAR_INPUT_END_VAR = 179, // <input_declarations> ::= 'VAR_INPUT' <input_declarationlist> 'END_VAR'
        RULE_INPUT_DECLARATIONS_VAR_INPUT_RETAIN_END_VAR = 180, // <input_declarations> ::= 'VAR_INPUT' RETAIN <input_declarationlist> 'END_VAR'
        RULE_INPUT_DECLARATIONS_VAR_INPUT_NON_RETAIN_END_VAR = 181, // <input_declarations> ::= 'VAR_INPUT' 'NON_RETAIN' <input_declarationlist> 'END_VAR'
        RULE_INPUT_DECLARATION = 182, // <input_declaration> ::= <var_init_decl>
        RULE_INPUT_DECLARATION2 = 183, // <input_declaration> ::= <edge_declaration>
        RULE_EDGE_DECLARATION_COLON_BOOL_R_EDGE = 184, // <edge_declaration> ::= <var_list> ':' BOOL 'R_EDGE'
        RULE_EDGE_DECLARATION_COLON_BOOL_F_EDGE = 185, // <edge_declaration> ::= <var_list> ':' BOOL 'F_EDGE'
        RULE_VAR_INIT_DECL_COLON = 186, // <var_init_decl> ::= <var_list> ':' <var_spec_init>
        RULE_VAR_SPEC_INIT = 187, // <var_spec_init> ::= <var_specification>
        RULE_VAR_SPEC_INIT_COLONEQ = 188, // <var_spec_init> ::= <var_specification> ':=' <var_initialization>
        RULE_OF_OF = 189, // <of> ::= of
        RULE_VAR_SPECIFICATION_SIGNED_INTEGER_TYPE_NAME = 190, // <var_specification> ::= 'signed_integer_type_name'
        RULE_VAR_SPECIFICATION_UNSIGNED_INTEGER_TYPE_NAME = 191, // <var_specification> ::= 'unsigned_integer_type_name'
        RULE_VAR_SPECIFICATION_REAL_TYPE_NAME = 192, // <var_specification> ::= 'real_type_name'
        RULE_VAR_SPECIFICATION_DATE_TYPE_NAME = 193, // <var_specification> ::= 'date_type_name'
        RULE_VAR_SPECIFICATION = 194, // <var_specification> ::= <bit_string_type_name>
        RULE_VAR_SPECIFICATION_IDENTIFIER = 195, // <var_specification> ::= identifier
        RULE_VAR_SPECIFICATION_IDENTIFIER_LPARAN_RPARAN = 196, // <var_specification> ::= identifier '(' <subrange> ')'
        RULE_VAR_SPECIFICATION_LPARAN_RPARAN = 197, // <var_specification> ::= '(' <enumerated_values> ')'
        RULE_VAR_SPECIFICATION_ARRAY_LBRACKET_RBRACKET = 198, // <var_specification> ::= ARRAY '[' <subranges> ']' <of> <non_generic_type_name>
        RULE_VAR_SPECIFICATION_STRUCT_END_STRUCT = 199, // <var_specification> ::= STRUCT <structure_element_declarations> 'END_STRUCT'
        RULE_VAR_SPECIFICATION_STRING = 200, // <var_specification> ::= STRING
        RULE_VAR_SPECIFICATION_STRING_LBRACKET_INTEGER_RBRACKET = 201, // <var_specification> ::= STRING '[' integer ']'
        RULE_VAR_SPECIFICATION_WSTRING = 202, // <var_specification> ::= WSTRING
        RULE_VAR_SPECIFICATION_WSTRING_LBRACKET_INTEGER_RBRACKET = 203, // <var_specification> ::= WSTRING '[' integer ']'
        RULE_VAR_INITIALIZATION = 204, // <var_initialization> ::= <constant>
        RULE_VAR_INITIALIZATION2 = 205, // <var_initialization> ::= <enumerated_value>
        RULE_VAR_INITIALIZATION3 = 206, // <var_initialization> ::= <array_initialization>
        RULE_VAR_INITIALIZATION4 = 207, // <var_initialization> ::= <structure_initialization>
        RULE_VAR_LIST_IDENTIFIER = 208, // <var_list> ::= identifier
        RULE_VAR_LIST_IDENTIFIER_COMMA = 209, // <var_list> ::= identifier ',' <var_list>
        RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_END_VAR = 210, // <output_declarations> ::= 'VAR_OUTPUT' <var_init_decls> 'END_VAR'
        RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_RETAIN_END_VAR = 211, // <output_declarations> ::= 'VAR_OUTPUT' RETAIN <var_init_decls> 'END_VAR'
        RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_NON_RETAIN_END_VAR = 212, // <output_declarations> ::= 'VAR_OUTPUT' 'NON_RETAIN' <var_init_decls> 'END_VAR'
        RULE_VAR_INIT_DECLS_SEMI = 213, // <var_init_decls> ::= <var_init_decl> ';'
        RULE_VAR_INIT_DECLS_SEMI2 = 214, // <var_init_decls> ::= <var_init_decl> ';' <var_init_decls>
        RULE_INPUT_OUTPUT_DECLARATIONS_VAR_IN_OUT_END_VAR = 215, // <input_output_declarations> ::= 'VAR_IN_OUT' <var_init_decls> 'END_VAR'
        RULE_VAR_DECLARATIONS_VAR_END_VAR = 216, // <var_declarations> ::= VAR <var_init_decls> 'END_VAR'
        RULE_VAR_DECLARATIONS_VAR_CONSTANT_END_VAR = 217, // <var_declarations> ::= VAR CONSTANT <var_init_decls> 'END_VAR'
        RULE_EXTERNAL_VAR_DECLARATIONS_VAR_EXTERNAL_END_VAR = 218, // <external_var_declarations> ::= 'VAR_EXTERNAL' <var_init_decls> 'END_VAR'
        RULE_EXTERNAL_VAR_DECLARATIONS_VAR_EXTERNAL_CONSTANT_END_VAR = 219, // <external_var_declarations> ::= 'VAR_EXTERNAL' CONSTANT <var_init_decls> 'END_VAR'
        RULE_RETENTIVE_VAR_DECLARATIONS_VAR_RETAIN_END_VAR = 220, // <retentive_var_declarations> ::= VAR RETAIN <var_init_decls> 'END_VAR'
        RULE_LOCATED_VAR_DECLS_SEMI = 221, // <located_var_decls> ::= <located_var_decl> ';'
        RULE_LOCATED_VAR_DECLS_SEMI2 = 222, // <located_var_decls> ::= <located_var_decl> ';' <located_var_decls>
        RULE_LOCATED_VAR_DECLARATIONS_VAR_CONSTANT_END_VAR = 223, // <located_var_declarations> ::= VAR CONSTANT <located_var_decls> 'END_VAR'
        RULE_LOCATED_VAR_DECLARATIONS_VAR_RETAIN_END_VAR = 224, // <located_var_declarations> ::= VAR RETAIN <located_var_decls> 'END_VAR'
        RULE_LOCATED_VAR_DECLARATIONS_VAR_NON_RETAIN_END_VAR = 225, // <located_var_declarations> ::= VAR 'NON_RETAIN' <located_var_decls> 'END_VAR'
        RULE_LOCATED_VAR_DECL_COLON = 226, // <located_var_decl> ::= <location> ':' <var_specification>
        RULE_LOCATED_VAR_DECL_COLON_COLONEQ = 227, // <located_var_decl> ::= <location> ':' <var_specification> ':=' <var_initialization>
        RULE_LOCATED_VAR_DECL_IDENTIFIER_COLON = 228, // <located_var_decl> ::= identifier <location> ':' <var_specification>
        RULE_LOCATED_VAR_DECL_IDENTIFIER_COLON_COLONEQ = 229, // <located_var_decl> ::= identifier <location> ':' <var_specification> ':=' <var_initialization>
        RULE_LOCATION_AT = 230, // <location> ::= AT <direct_variable>
        RULE_TEMP_VAR_DECLLIST_SEMI = 231, // <temp_var_declList> ::= <var_init_decl> ';'
        RULE_TEMP_VAR_DECLLIST_SEMI2 = 232, // <temp_var_declList> ::= <var_init_decl> ';' <temp_var_declList>
        RULE_TEMP_VAR_DECLS_VAR_TEMP_END_VAR = 233, // <temp_var_decls> ::= 'VAR_TEMP' <temp_var_declList> 'END_VAR'
        RULE_INCOMPL_LOCATED_VAR_DECLS_SEMI = 234, // <incompl_located_var_decls> ::= <incompl_located_var_decl> ';'
        RULE_INCOMPL_LOCATED_VAR_DECLS_SEMI2 = 235, // <incompl_located_var_decls> ::= <incompl_located_var_decl> ';' <incompl_located_var_decls>
        RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_END_VAR = 236, // <incompl_located_var_declarations> ::= VAR <incompl_located_var_decls> 'END_VAR'
        RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_RETAIN_END_VAR = 237, // <incompl_located_var_declarations> ::= VAR RETAIN <incompl_located_var_decls> 'END_VAR'
        RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_NON_RETAIN_END_VAR = 238, // <incompl_located_var_declarations> ::= VAR 'NON_RETAIN' <incompl_located_var_decls> 'END_VAR'
        RULE_INCOMPL_LOCATED_VAR_DECL_IDENTIFIER_COLON = 239, // <incompl_located_var_decl> ::= identifier <incompl_location> ':' <var_specification>
        RULE_INCOMPL_LOCATION_ATPERCENTITIMES = 240, // <incompl_location> ::= 'AT%I*'
        RULE_INCOMPL_LOCATION_ATPERCENTQTIMES = 241, // <incompl_location> ::= 'AT%Q*'
        RULE_INCOMPL_LOCATION_ATPERCENTMTIMES = 242, // <incompl_location> ::= 'AT%M*'
        RULE_ACCESS_NAME_IDENTIFIER = 243, // <access_name> ::= identifier
        RULE_DIRECTION_READ_WRITE = 244, // <direction> ::= 'READ_WRITE'
        RULE_DIRECTION_READ_ONLY = 245, // <direction> ::= 'READ_ONLY'
        RULE_PROGRAM_TYPE_NAME_IDENTIFIER = 246, // <program_type_name> ::= identifier
        RULE_PROGRAM_VAR_DECLARATION = 247, // <Program_var_declaration> ::= <io_var_declarations>
        RULE_PROGRAM_VAR_DECLARATION2 = 248, // <Program_var_declaration> ::= <other_var_declarations>
        RULE_PROGRAM_VAR_DECLARATION3 = 249, // <Program_var_declaration> ::= <located_var_declarations>
        RULE_PROGRAM_VAR_DECLARATION4 = 250, // <Program_var_declaration> ::= <program_access_decls>
        RULE_PROGRAM_VAR_DECLARATIONS = 251, // <Program_var_declarations> ::= <Program_var_declaration>
        RULE_PROGRAM_VAR_DECLARATIONS2 = 252, // <Program_var_declarations> ::= <Program_var_declaration> <Program_var_declarations>
        RULE_FUNC_DECLS = 253, // <func_decls> ::= <io_var_declarations>
        RULE_FUNC_DECLS2 = 254, // <func_decls> ::= <function_var_decls>
        RULE_FUNC_DECLS3 = 255, // <func_decls> ::= <io_var_declarations> <func_decls>
        RULE_FUNC_DECLS4 = 256, // <func_decls> ::= <function_var_decls> <func_decls>
        RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION = 257, // <function_declaration> ::= FUNCTION identifier ':' <elementary_type_name> <func_decls> <function_body> 'END_FUNCTION'
        RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_IDENTIFIER_END_FUNCTION = 258, // <function_declaration> ::= FUNCTION identifier ':' identifier <func_decls> <function_body> 'END_FUNCTION'
        RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION2 = 259, // <function_declaration> ::= FUNCTION identifier ':' <elementary_type_name> <function_body> 'END_FUNCTION'
        RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_IDENTIFIER_END_FUNCTION2 = 260, // <function_declaration> ::= FUNCTION identifier ':' identifier <function_body> 'END_FUNCTION'
        RULE_IO_VAR_DECLARATIONS = 261, // <io_var_declarations> ::= <input_declarations>
        RULE_IO_VAR_DECLARATIONS2 = 262, // <io_var_declarations> ::= <output_declarations>
        RULE_IO_VAR_DECLARATIONS3 = 263, // <io_var_declarations> ::= <input_output_declarations>
        RULE_FUNCTION_VAR_DECLS_VAR_END_VAR = 264, // <function_var_decls> ::= VAR <var_init_decls> 'END_VAR'
        RULE_FUNCTION_VAR_DECLS_VAR_CONSTANT_END_VAR = 265, // <function_var_decls> ::= VAR CONSTANT <var_init_decls> 'END_VAR'
        RULE_FUNCTION_BODY_LADDER_DIAGRAM = 266, // <function_body> ::= 'ladder_diagram'
        RULE_FUNCTION_BODY_FUNCTION_BLOCK_DIAGRAM = 267, // <function_body> ::= 'function_block_diagram'
        RULE_FUNCTION_BODY = 268, // <function_body> ::= <statement_list>
        RULE_DERIVED_FUNCTION_BLOCK_NAME_IDENTIFIER = 269, // <derived_function_block_name> ::= identifier
        RULE_FUNCTION_BLOCK_VAR_DECLARATIONS = 270, // <function_block_var_declarations> ::= <io_var_declarations>
        RULE_FUNCTION_BLOCK_VAR_DECLARATIONS2 = 271, // <function_block_var_declarations> ::= <other_var_declarations>
        RULE_FUNCTION_BLOCK_VAR_DECLARATIONS3 = 272, // <function_block_var_declarations> ::= <io_var_declarations> <function_block_var_declarations>
        RULE_FUNCTION_BLOCK_VAR_DECLARATIONS4 = 273, // <function_block_var_declarations> ::= <other_var_declarations> <function_block_var_declarations>
        RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK = 274, // <function_block_declaration> ::= 'FUNCTION_BLOCK' <derived_function_block_name> <function_block_var_declarations> <function_block_body> 'END_FUNCTION_BLOCK'
        RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK2 = 275, // <function_block_declaration> ::= 'FUNCTION_BLOCK' <derived_function_block_name> <function_block_body> 'END_FUNCTION_BLOCK'
        RULE_OTHER_VAR_DECLARATIONS = 276, // <other_var_declarations> ::= <external_var_declarations>
        RULE_OTHER_VAR_DECLARATIONS2 = 277, // <other_var_declarations> ::= <var_declarations>
        RULE_OTHER_VAR_DECLARATIONS3 = 278, // <other_var_declarations> ::= <retentive_var_declarations>
        RULE_OTHER_VAR_DECLARATIONS_NON_RETENTIVE_VAR_DECLARATIONS = 279, // <other_var_declarations> ::= 'non_retentive_var_declarations'
        RULE_OTHER_VAR_DECLARATIONS4 = 280, // <other_var_declarations> ::= <temp_var_decls>
        RULE_OTHER_VAR_DECLARATIONS5 = 281, // <other_var_declarations> ::= <incompl_located_var_declarations>
        RULE_FUNCTION_BLOCK_BODY = 282, // <function_block_body> ::= <statement_list>
        RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM = 283, // <program_declaration> ::= PROGRAM <program_type_name> <function_block_body> 'END_PROGRAM'
        RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM2 = 284, // <program_declaration> ::= PROGRAM <program_type_name> <Program_var_declarations> <function_block_body> 'END_PROGRAM'
        RULE_PROGRAM_ACCESS_DECLCLOSURE_SEMI = 285, // <program_access_declClosure> ::= <program_access_decl> ';'
        RULE_PROGRAM_ACCESS_DECLCLOSURE_SEMI2 = 286, // <program_access_declClosure> ::= <program_access_decl> ';' <program_access_declClosure>
        RULE_PROGRAM_ACCESS_DECLS_VAR_ACCESS_END_VAR = 287, // <program_access_decls> ::= 'VAR_ACCESS' <program_access_declClosure> 'END_VAR'
        RULE_PROGRAM_ACCESS_DECL_COLON_COLON = 288, // <program_access_decl> ::= <access_name> ':' <symbolic_variable> ':' <non_generic_type_name>
        RULE_PROGRAM_ACCESS_DECL_COLON_COLON2 = 289, // <program_access_decl> ::= <access_name> ':' <symbolic_variable> ':' <non_generic_type_name> <direction>
        RULE_EXPRESSION = 290, // <expression> ::= <xor_expression>
        RULE_EXPRESSION_OR = 291, // <expression> ::= <xor_expression> OR <expression>
        RULE_XOR_EXPRESSION = 292, // <xor_expression> ::= <and_expressions>
        RULE_AND_EXPRESSIONS = 293, // <and_expressions> ::= <and_expression>
        RULE_AND_EXPRESSIONS_XOR = 294, // <and_expressions> ::= <and_expression> XOR <and_expressions>
        RULE_AND_EXPRESSION = 295, // <and_expression> ::= <comparisons>
        RULE_COMPARISONS = 296, // <comparisons> ::= <comparison>
        RULE_COMPARISONS_AMP = 297, // <comparisons> ::= <comparison> '&' <comparisons>
        RULE_COMPARISONS_AND = 298, // <comparisons> ::= <comparison> AND <comparisons>
        RULE_COMPARISON = 299, // <comparison> ::= <equ_expressions>
        RULE_EQU_EXPRESSIONS = 300, // <equ_expressions> ::= <equ_expression>
        RULE_EQU_EXPRESSIONS_EQ = 301, // <equ_expressions> ::= <equ_expression> '=' <equ_expressions>
        RULE_EQU_EXPRESSIONS_LTGT = 302, // <equ_expressions> ::= <equ_expression> '<>' <equ_expressions>
        RULE_EQU_EXPRESSION = 303, // <equ_expression> ::= <add_expressions>
        RULE_ADD_EXPRESSIONS = 304, // <add_expressions> ::= <add_expression>
        RULE_ADD_EXPRESSIONS2 = 305, // <add_expressions> ::= <add_expression> <comparison_operator> <add_expressions>
        RULE_COMPARISON_OPERATOR_LT = 306, // <comparison_operator> ::= '<'
        RULE_COMPARISON_OPERATOR_GT = 307, // <comparison_operator> ::= '>'
        RULE_COMPARISON_OPERATOR_LTEQ = 308, // <comparison_operator> ::= '<='
        RULE_COMPARISON_OPERATOR_GTEQ = 309, // <comparison_operator> ::= '>='
        RULE_ADD_EXPRESSION = 310, // <add_expression> ::= <term>
        RULE_ADD_EXPRESSION_PLUS = 311, // <add_expression> ::= <term> '+' <add_expression>
        RULE_ADD_EXPRESSION_MINUS = 312, // <add_expression> ::= <term> '-' <add_expression>
        RULE_TERM = 313, // <term> ::= <power_expression>
        RULE_TERM2 = 314, // <term> ::= <power_expression> <multiply_operator> <term>
        RULE_MULTIPLY_OPERATOR_TIMES = 315, // <multiply_operator> ::= '*'
        RULE_MULTIPLY_OPERATOR_DIV = 316, // <multiply_operator> ::= '/'
        RULE_MULTIPLY_OPERATOR_MOD = 317, // <multiply_operator> ::= MOD
        RULE_POWER_EXPRESSION = 318, // <power_expression> ::= <unary_expression>
        RULE_POWER_EXPRESSION_TIMESTIMES = 319, // <power_expression> ::= <unary_expression> '**' <power_expression>
        RULE_UNARY_EXPRESSION = 320, // <unary_expression> ::= <primary_expression>
        RULE_UNARY_EXPRESSION2 = 321, // <unary_expression> ::= <unary_operator> <primary_expression>
        RULE_UNARY_OPERATOR_NOT = 322, // <unary_operator> ::= NOT
        RULE_UNARY_OPERATOR_MINUS = 323, // <unary_operator> ::= '-'
        RULE_PARAM_ASSIGNMENTS = 324, // <param_assignments> ::= <param_assignment>
        RULE_PARAM_ASSIGNMENTS_COMMA = 325, // <param_assignments> ::= <param_assignment> ',' <param_assignments>
        RULE_PARAM_ASSIGNMENT = 326, // <param_assignment> ::= <expression>
        RULE_PARAM_ASSIGNMENT_IDENTIFIER_COLONEQ = 327, // <param_assignment> ::= identifier ':=' <expression>
        RULE_PARAM_ASSIGNMENT_IDENTIFIER_EQGT = 328, // <param_assignment> ::= identifier '=>' <variable>
        RULE_PARAM_ASSIGNMENT_NOT_IDENTIFIER_EQGT = 329, // <param_assignment> ::= NOT identifier '=>' <variable>
        RULE_PRIMARY_EXPRESSION = 330, // <primary_expression> ::= <constant>
        RULE_PRIMARY_EXPRESSION2 = 331, // <primary_expression> ::= <enumerated_value>
        RULE_PRIMARY_EXPRESSION3 = 332, // <primary_expression> ::= <function_call>
        RULE_PRIMARY_EXPRESSION4 = 333, // <primary_expression> ::= <variable>
        RULE_PRIMARY_EXPRESSION_LPARAN_RPARAN = 334, // <primary_expression> ::= '(' <expression> ')'
        RULE_PRIMARY_EXPRESSION_LPARAN_CAST_AS_RPARAN = 335, // <primary_expression> ::= '(' cast <expression> as <non_generic_type_name> ')'
        RULE_PRIMARY_EXPRESSION_LPARAN_CAST_AS_IDENTIFIER_RPARAN = 336, // <primary_expression> ::= '(' cast <expression> as identifier ')'
        RULE_STATEMENT_LIST_SEMI = 337, // <statement_list> ::= <statement> ';'
        RULE_STATEMENT_LIST_SEMI2 = 338, // <statement_list> ::= <statement> ';' <statement_list>
        RULE_STATEMENT = 339, // <statement> ::= <assignment_statement>
        RULE_STATEMENT2 = 340, // <statement> ::= <iteration_statement>
        RULE_STATEMENT3 = 341, // <statement> ::= <subprogram_control_statement>
        RULE_STATEMENT4 = 342, // <statement> ::= <selection_statement>
        RULE_STATEMENT5 = 343, // <statement> ::= <assembly_statement>
        RULE_ASSEMBLY_STATEMENT_BODY_ASSMEMBLYTEXT = 344, // <assembly_statement_body> ::= AssmemblyText
        RULE_ASSEMBLY_STATEMENT = 345, // <assembly_statement> ::= <assembly_statement_body>
        RULE_ASSIGNMENT_STATEMENT_COLONEQ = 346, // <assignment_statement> ::= <variable> ':=' <expression>
        RULE_SUBPROGRAM_CONTROL_STATEMENT = 347, // <subprogram_control_statement> ::= <function_call>
        RULE_SUBPROGRAM_CONTROL_STATEMENT_RETURN = 348, // <subprogram_control_statement> ::= RETURN
        RULE_FUNCTION_CALL_IDENTIFIER_LPARAN_RPARAN = 349, // <function_call> ::= identifier '(' ')'
        RULE_FUNCTION_CALL_IDENTIFIER_LPARAN_RPARAN2 = 350, // <function_call> ::= identifier '(' <param_assignments> ')'
        RULE_SELECTION_STATEMENT = 351, // <selection_statement> ::= <if_statement>
        RULE_SELECTION_STATEMENT2 = 352, // <selection_statement> ::= <case_statement>
        RULE_ELSIF_ELSIF_THEN = 353, // <elsif> ::= ELSIF <expression> THEN <statement_list>
        RULE_ELSIFS = 354, // <elsifs> ::= <elsif>
        RULE_ELSIFS2 = 355, // <elsifs> ::= <elsif> <elsifs>
        RULE_IF_STATEMENT_IF_THEN_END_IF = 356, // <if_statement> ::= IF <expression> THEN <statement_list> 'END_IF'
        RULE_IF_STATEMENT_IF_THEN_ELSE_END_IF = 357, // <if_statement> ::= IF <expression> THEN <statement_list> ELSE <statement_list> 'END_IF'
        RULE_IF_STATEMENT_IF_THEN_END_IF2 = 358, // <if_statement> ::= IF <expression> THEN <statement_list> <elsifs> 'END_IF'
        RULE_IF_STATEMENT_IF_THEN_ELSE_END_IF2 = 359, // <if_statement> ::= IF <expression> THEN <statement_list> <elsifs> ELSE <statement_list> 'END_IF'
        RULE_CASE_ELEMENTS = 360, // <case_elements> ::= <case_element>
        RULE_CASE_ELEMENTS2 = 361, // <case_elements> ::= <case_element> <case_elements>
        RULE_CASE_STATEMENT_CASE_END_CASE = 362, // <case_statement> ::= CASE <expression> <of> <case_elements> 'END_CASE'
        RULE_CASE_STATEMENT_CASE_ELSE_END_CASE = 363, // <case_statement> ::= CASE <expression> <of> <case_elements> ELSE <statement_list> 'END_CASE'
        RULE_CASE_ELEMENT_COLON = 364, // <case_element> ::= <CaseValues> ':' <statement_list>
        RULE_CASEVALUES = 365, // <CaseValues> ::= <CaseValue>
        RULE_CASEVALUES_COMMA = 366, // <CaseValues> ::= <CaseValue> ',' <CaseValues>
        RULE_CASEVALUE = 367, // <CaseValue> ::= <subrange>
        RULE_CASEVALUE2 = 368, // <CaseValue> ::= <signed_integer>
        RULE_CASEVALUE3 = 369, // <CaseValue> ::= <enumerated_value>
        RULE_ITERATION_STATEMENT = 370, // <iteration_statement> ::= <for_statement>
        RULE_ITERATION_STATEMENT2 = 371, // <iteration_statement> ::= <while_statement>
        RULE_ITERATION_STATEMENT3 = 372, // <iteration_statement> ::= <repeat_statement>
        RULE_ITERATION_STATEMENT4 = 373, // <iteration_statement> ::= <exit_statement>
        RULE_FOR_STATEMENT_FOR_COLONEQ_DO_END_FOR = 374, // <for_statement> ::= FOR <control_variable> ':=' <for_list> DO <statement_list> 'END_FOR'
        RULE_CONTROL_VARIABLE_IDENTIFIER = 375, // <control_variable> ::= identifier
        RULE_FOR_LIST_TO = 376, // <for_list> ::= <expression> TO <expression>
        RULE_FOR_LIST_TO_BY = 377, // <for_list> ::= <expression> TO <expression> BY <expression>
        RULE_WHILE_STATEMENT_WHILE_DO_END_WHILE = 378, // <while_statement> ::= WHILE <expression> DO <statement_list> 'END_WHILE'
        RULE_REPEAT_STATEMENT_REPEAT_UNTIL_END_REPEAT = 379, // <repeat_statement> ::= REPEAT <statement_list> UNTIL <expression> 'END_REPEAT'
        RULE_EXIT_STATEMENT_EXIT = 380  // <exit_statement> ::= EXIT
    };

    internal enum RuleConstantsIL : int
    {
        /// <c> &lt;Program&gt; ::= &lt;data_type_declaration&gt; &lt;ProgramDecl&gt; </c>
        RULE_PROGRAM = 0,
        /// <c> &lt;Program&gt; ::= &lt;ProgramDecl&gt; </c>
        RULE_PROGRAM2 = 1,
        /// <c> &lt;ProgramDecl&gt; ::= &lt;program_declaration&gt; </c>
        RULE_PROGRAMDECL = 2,
        /// <c> &lt;ProgramDecl&gt; ::= &lt;function_block_declaration&gt; </c>
        RULE_PROGRAMDECL2 = 3,
        /// <c> &lt;ProgramDecl&gt; ::= &lt;function_declaration&gt; </c>
        RULE_PROGRAMDECL3 = 4,
        /// <c> &lt;ProgramDecl&gt; ::= Body@ &lt;function_block_body&gt; </c>
        RULE_PROGRAMDECL_BODYAT = 5,
        /// <c> &lt;EOL_Closure&gt; ::= EOL </c>
        RULE_EOL_CLOSURE_EOL = 6,
        /// <c> &lt;EOL_Closure&gt; ::= &lt;EOL_Closure&gt; EOL </c>
        RULE_EOL_CLOSURE_EOL2 = 7,
        /// <c> &lt;constant&gt; ::= &lt;numeric_literal&gt; </c>
        RULE_CONSTANT = 8,
        /// <c> &lt;constant&gt; ::= &lt;character_string&gt; </c>
        RULE_CONSTANT2 = 9,
        /// <c> &lt;constant&gt; ::= &lt;time_literal&gt; </c>
        RULE_CONSTANT3 = 10,
        /// <c> &lt;constant&gt; ::= &lt;bit_string_literal&gt; </c>
        RULE_CONSTANT4 = 11,
        /// <c> &lt;constant&gt; ::= &lt;boolean_literal&gt; </c>
        RULE_CONSTANT5 = 12,
        /// <c> &lt;numeric_literal&gt; ::= &lt;integer_literal&gt; </c>
        RULE_NUMERIC_LITERAL = 13,
        /// <c> &lt;numeric_literal&gt; ::= &lt;real_literal&gt; </c>
        RULE_NUMERIC_LITERAL2 = 14,
        /// <c> &lt;integer_literal&gt; ::= &lt;signed_integer&gt; </c>
        RULE_INTEGER_LITERAL = 15,
        /// <c> &lt;integer_literal&gt; ::= binary_integer </c>
        RULE_INTEGER_LITERAL_BINARY_INTEGER = 16,
        /// <c> &lt;integer_literal&gt; ::= octal_integer </c>
        RULE_INTEGER_LITERAL_OCTAL_INTEGER = 17,
        /// <c> &lt;integer_literal&gt; ::= hex_integer </c>
        RULE_INTEGER_LITERAL_HEX_INTEGER = 18,
        /// <c> &lt;integer_literal&gt; ::= integer_type_namePrefix &lt;signed_integer&gt; </c>
        RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX = 19,
        /// <c> &lt;integer_literal&gt; ::= integer_type_namePrefix binary_integer </c>
        RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_BINARY_INTEGER = 20,
        /// <c> &lt;integer_literal&gt; ::= integer_type_namePrefix octal_integer </c>
        RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_OCTAL_INTEGER = 21,
        /// <c> &lt;integer_literal&gt; ::= integer_type_namePrefix hex_integer </c>
        RULE_INTEGER_LITERAL_INTEGER_TYPE_NAMEPREFIX_HEX_INTEGER = 22,
        /// <c> &lt;real_literal&gt; ::= Float </c>
        RULE_REAL_LITERAL_FLOAT = 23,
        /// <c> &lt;real_literal&gt; ::= + Float </c>
        RULE_REAL_LITERAL_PLUS_FLOAT = 24,
        /// <c> &lt;real_literal&gt; ::= - Float </c>
        RULE_REAL_LITERAL_MINUS_FLOAT = 25,
        /// <c> &lt;real_literal&gt; ::= FloatE &lt;signed_integer&gt; </c>
        RULE_REAL_LITERAL_FLOATE = 26,
        /// <c> &lt;real_literal&gt; ::= + FloatE &lt;signed_integer&gt; </c>
        RULE_REAL_LITERAL_PLUS_FLOATE = 27,
        /// <c> &lt;real_literal&gt; ::= - FloatE &lt;signed_integer&gt; </c>
        RULE_REAL_LITERAL_MINUS_FLOATE = 28,
        /// <c> &lt;real_literal&gt; ::= real_type_namePrefix Float </c>
        RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_FLOAT = 29,
        /// <c> &lt;real_literal&gt; ::= real_type_namePrefix + Float </c>
        RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_PLUS_FLOAT = 30,
        /// <c> &lt;real_literal&gt; ::= real_type_namePrefix - Float </c>
        RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_MINUS_FLOAT = 31,
        /// <c> &lt;real_literal&gt; ::= real_type_namePrefix FloatE &lt;signed_integer&gt; </c>
        RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_FLOATE = 32,
        /// <c> &lt;real_literal&gt; ::= real_type_namePrefix + FloatE &lt;signed_integer&gt; </c>
        RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_PLUS_FLOATE = 33,
        /// <c> &lt;real_literal&gt; ::= real_type_namePrefix - FloatE &lt;signed_integer&gt; </c>
        RULE_REAL_LITERAL_REAL_TYPE_NAMEPREFIX_MINUS_FLOATE = 34,
        /// <c> &lt;signed_integer&gt; ::= integer </c>
        RULE_SIGNED_INTEGER_INTEGER = 35,
        /// <c> &lt;signed_integer&gt; ::= + integer </c>
        RULE_SIGNED_INTEGER_PLUS_INTEGER = 36,
        /// <c> &lt;signed_integer&gt; ::= - integer </c>
        RULE_SIGNED_INTEGER_MINUS_INTEGER = 37,
        /// <c> &lt;bit_string_literal&gt; ::= bitstring_prefix integer </c>
        RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_INTEGER = 38,
        /// <c> &lt;bit_string_literal&gt; ::= bitstring_prefix binary_integer </c>
        RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_BINARY_INTEGER = 39,
        /// <c> &lt;bit_string_literal&gt; ::= bitstring_prefix octal_integer </c>
        RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_OCTAL_INTEGER = 40,
        /// <c> &lt;bit_string_literal&gt; ::= bitstring_prefix hex_integer </c>
        RULE_BIT_STRING_LITERAL_BITSTRING_PREFIX_HEX_INTEGER = 41,
        /// <c> &lt;boolean_literal&gt; ::= TRUE </c>
        RULE_BOOLEAN_LITERAL_TRUE = 42,
        /// <c> &lt;boolean_literal&gt; ::= FALSE </c>
        RULE_BOOLEAN_LITERAL_FALSE = 43,
        /// <c> &lt;boolean_literal&gt; ::= BOOL#0 </c>
        RULE_BOOLEAN_LITERAL_BOOLNUM0 = 44,
        /// <c> &lt;boolean_literal&gt; ::= BOOL#1 </c>
        RULE_BOOLEAN_LITERAL_BOOLNUM1 = 45,
        /// <c> &lt;boolean_literal&gt; ::= BOOL# TRUE </c>
        RULE_BOOLEAN_LITERAL_BOOLNUM_TRUE = 46,
        /// <c> &lt;boolean_literal&gt; ::= BOOL# FALSE </c>
        RULE_BOOLEAN_LITERAL_BOOLNUM_FALSE = 47,
        /// <c> &lt;character_string&gt; ::= single_byte_character_string </c>
        RULE_CHARACTER_STRING_SINGLE_BYTE_CHARACTER_STRING = 48,
        /// <c> &lt;character_string&gt; ::= double_byte_character_string </c>
        RULE_CHARACTER_STRING_DOUBLE_BYTE_CHARACTER_STRING = 49,
        /// <c> &lt;time_literal&gt; ::= &lt;duration&gt; </c>
        RULE_TIME_LITERAL = 50,
        /// <c> &lt;time_literal&gt; ::= &lt;time_of_day&gt; </c>
        RULE_TIME_LITERAL2 = 51,
        /// <c> &lt;time_literal&gt; ::= &lt;date&gt; </c>
        RULE_TIME_LITERAL3 = 52,
        /// <c> &lt;time_literal&gt; ::= &lt;date_and_time&gt; </c>
        RULE_TIME_LITERAL4 = 53,
        /// <c> &lt;duration&gt; ::= T# &lt;interval&gt; </c>
        RULE_DURATION_TNUM = 54,
        /// <c> &lt;duration&gt; ::= T#- &lt;interval&gt; </c>
        RULE_DURATION_TNUMMINUS = 55,
        /// <c> &lt;duration&gt; ::= TIME# &lt;interval&gt; </c>
        RULE_DURATION_TIMENUM = 56,
        /// <c> &lt;duration&gt; ::= TIME#- &lt;interval&gt; </c>
        RULE_DURATION_TIMENUMMINUS = 57,
        /// <c> &lt;interval&gt; ::= &lt;days&gt; </c>
        RULE_INTERVAL = 58,
        /// <c> &lt;interval&gt; ::= &lt;hours&gt; </c>
        RULE_INTERVAL2 = 59,
        /// <c> &lt;interval&gt; ::= &lt;minutes&gt; </c>
        RULE_INTERVAL3 = 60,
        /// <c> &lt;interval&gt; ::= &lt;seconds&gt; </c>
        RULE_INTERVAL4 = 61,
        /// <c> &lt;interval&gt; ::= &lt;milliseconds&gt; </c>
        RULE_INTERVAL5 = 62,
        /// <c> &lt;days&gt; ::= integerd </c>
        RULE_DAYS_INTEGERD = 63,
        /// <c> &lt;days&gt; ::= floatd </c>
        RULE_DAYS_FLOATD = 64,
        /// <c> &lt;days&gt; ::= integerdu &lt;hours&gt; </c>
        RULE_DAYS_INTEGERDU = 65,
        /// <c> &lt;days&gt; ::= floatdu &lt;hours&gt; </c>
        RULE_DAYS_FLOATDU = 66,
        /// <c> &lt;days&gt; ::= integerd &lt;hours&gt; </c>
        RULE_DAYS_INTEGERD2 = 67,
        /// <c> &lt;days&gt; ::= floatd &lt;hours&gt; </c>
        RULE_DAYS_FLOATD2 = 68,
        /// <c> &lt;hours&gt; ::= integerh </c>
        RULE_HOURS_INTEGERH = 69,
        /// <c> &lt;hours&gt; ::= floath </c>
        RULE_HOURS_FLOATH = 70,
        /// <c> &lt;hours&gt; ::= integerhu &lt;minutes&gt; </c>
        RULE_HOURS_INTEGERHU = 71,
        /// <c> &lt;hours&gt; ::= floathu &lt;minutes&gt; </c>
        RULE_HOURS_FLOATHU = 72,
        /// <c> &lt;hours&gt; ::= integerh &lt;minutes&gt; </c>
        RULE_HOURS_INTEGERH2 = 73,
        /// <c> &lt;hours&gt; ::= floath &lt;minutes&gt; </c>
        RULE_HOURS_FLOATH2 = 74,
        /// <c> &lt;minutes&gt; ::= integerm </c>
        RULE_MINUTES_INTEGERM = 75,
        /// <c> &lt;minutes&gt; ::= floatm </c>
        RULE_MINUTES_FLOATM = 76,
        /// <c> &lt;minutes&gt; ::= integermu &lt;seconds&gt; </c>
        RULE_MINUTES_INTEGERMU = 77,
        /// <c> &lt;minutes&gt; ::= floatmu &lt;seconds&gt; </c>
        RULE_MINUTES_FLOATMU = 78,
        /// <c> &lt;minutes&gt; ::= integerm &lt;seconds&gt; </c>
        RULE_MINUTES_INTEGERM2 = 79,
        /// <c> &lt;minutes&gt; ::= floatm &lt;seconds&gt; </c>
        RULE_MINUTES_FLOATM2 = 80,
        /// <c> &lt;seconds&gt; ::= integers </c>
        RULE_SECONDS_INTEGERS = 81,
        /// <c> &lt;seconds&gt; ::= floats </c>
        RULE_SECONDS_FLOATS = 82,
        /// <c> &lt;seconds&gt; ::= integersu &lt;milliseconds&gt; </c>
        RULE_SECONDS_INTEGERSU = 83,
        /// <c> &lt;seconds&gt; ::= floatsu &lt;milliseconds&gt; </c>
        RULE_SECONDS_FLOATSU = 84,
        /// <c> &lt;seconds&gt; ::= integers &lt;milliseconds&gt; </c>
        RULE_SECONDS_INTEGERS2 = 85,
        /// <c> &lt;seconds&gt; ::= floats &lt;milliseconds&gt; </c>
        RULE_SECONDS_FLOATS2 = 86,
        /// <c> &lt;milliseconds&gt; ::= integerms </c>
        RULE_MILLISECONDS_INTEGERMS = 87,
        /// <c> &lt;milliseconds&gt; ::= floatms </c>
        RULE_MILLISECONDS_FLOATMS = 88,
        /// <c> &lt;time_of_day&gt; ::= TIME_OF_DAY# &lt;daytime&gt; </c>
        RULE_TIME_OF_DAY_TIME_OF_DAYNUM = 89,
        /// <c> &lt;time_of_day&gt; ::= TOD# &lt;daytime&gt; </c>
        RULE_TIME_OF_DAY_TODNUM = 90,
        /// <c> &lt;daytime&gt; ::= &lt;day_hour&gt; : &lt;day_minute&gt; : &lt;day_second&gt; </c>
        RULE_DAYTIME_COLON_COLON = 91,
        /// <c> &lt;day_hour&gt; ::= integer </c>
        RULE_DAY_HOUR_INTEGER = 92,
        /// <c> &lt;day_minute&gt; ::= integer </c>
        RULE_DAY_MINUTE_INTEGER = 93,
        /// <c> &lt;day_second&gt; ::= integer </c>
        RULE_DAY_SECOND_INTEGER = 94,
        /// <c> &lt;day_second&gt; ::= Float </c>
        RULE_DAY_SECOND_FLOAT = 95,
        /// <c> &lt;date&gt; ::= DATE# &lt;date_literal&gt; </c>
        RULE_DATE_DATENUM = 96,
        /// <c> &lt;date&gt; ::= D# &lt;date_literal&gt; </c>
        RULE_DATE_DNUM = 97,
        /// <c> &lt;date_literal&gt; ::= &lt;year&gt; - &lt;month&gt; - &lt;day&gt; </c>
        RULE_DATE_LITERAL_MINUS_MINUS = 98,
        /// <c> &lt;year&gt; ::= integer </c>
        RULE_YEAR_INTEGER = 99,
        /// <c> &lt;month&gt; ::= integer </c>
        RULE_MONTH_INTEGER = 100,
        /// <c> &lt;day&gt; ::= integer </c>
        RULE_DAY_INTEGER = 101,
        /// <c> &lt;date_and_time&gt; ::= DATE_AND_TIME# &lt;date_literal&gt; - &lt;daytime&gt; </c>
        RULE_DATE_AND_TIME_DATE_AND_TIMENUM_MINUS = 102,
        /// <c> &lt;date_and_time&gt; ::= DT# &lt;date_literal&gt; - &lt;daytime&gt; </c>
        RULE_DATE_AND_TIME_DTNUM_MINUS = 103,
        /// <c> &lt;non_generic_type_name&gt; ::= &lt;elementary_type_name&gt; </c>
        RULE_NON_GENERIC_TYPE_NAME = 104,
        /// <c> &lt;non_generic_type_name&gt; ::= identifier </c>
        RULE_NON_GENERIC_TYPE_NAME_IDENTIFIER = 105,
        /// <c> &lt;elementary_type_name&gt; ::= &lt;numeric_type_name&gt; </c>
        RULE_ELEMENTARY_TYPE_NAME = 106,
        /// <c> &lt;elementary_type_name&gt; ::= date_type_name </c>
        RULE_ELEMENTARY_TYPE_NAME_DATE_TYPE_NAME = 107,
        /// <c> &lt;elementary_type_name&gt; ::= &lt;bit_string_type_name&gt; </c>
        RULE_ELEMENTARY_TYPE_NAME2 = 108,
        /// <c> &lt;elementary_type_name&gt; ::= STRING </c>
        RULE_ELEMENTARY_TYPE_NAME_STRING = 109,
        /// <c> &lt;elementary_type_name&gt; ::= WSTRING </c>
        RULE_ELEMENTARY_TYPE_NAME_WSTRING = 110,
        /// <c> &lt;elementary_type_name&gt; ::= TIME </c>
        RULE_ELEMENTARY_TYPE_NAME_TIME = 111,
        /// <c> &lt;numeric_type_name&gt; ::= &lt;integer_type_name&gt; </c>
        RULE_NUMERIC_TYPE_NAME = 112,
        /// <c> &lt;numeric_type_name&gt; ::= real_type_name </c>
        RULE_NUMERIC_TYPE_NAME_REAL_TYPE_NAME = 113,
        /// <c> &lt;integer_type_name&gt; ::= signed_integer_type_name </c>
        RULE_INTEGER_TYPE_NAME_SIGNED_INTEGER_TYPE_NAME = 114,
        /// <c> &lt;integer_type_name&gt; ::= unsigned_integer_type_name </c>
        RULE_INTEGER_TYPE_NAME_UNSIGNED_INTEGER_TYPE_NAME = 115,
        /// <c> &lt;bit_string_type_name&gt; ::= BOOL </c>
        RULE_BIT_STRING_TYPE_NAME_BOOL = 116,
        /// <c> &lt;bit_string_type_name&gt; ::= BYTE </c>
        RULE_BIT_STRING_TYPE_NAME_BYTE = 117,
        /// <c> &lt;bit_string_type_name&gt; ::= WORD </c>
        RULE_BIT_STRING_TYPE_NAME_WORD = 118,
        /// <c> &lt;bit_string_type_name&gt; ::= DWORD </c>
        RULE_BIT_STRING_TYPE_NAME_DWORD = 119,
        /// <c> &lt;bit_string_type_name&gt; ::= LWORD </c>
        RULE_BIT_STRING_TYPE_NAME_LWORD = 120,
        /// <c> &lt;type_init_decl&gt; ::= identifier : &lt;type_spec_init&gt; </c>
        RULE_TYPE_INIT_DECL_IDENTIFIER_COLON = 121,
        /// <c> &lt;type_declarations&gt; ::= &lt;type_init_decl&gt; ; </c>
        RULE_TYPE_DECLARATIONS_SEMI = 122,
        /// <c> &lt;type_declarations&gt; ::= &lt;type_init_decl&gt; ; &lt;type_declarations&gt; </c>
        RULE_TYPE_DECLARATIONS_SEMI2 = 123,
        /// <c> &lt;type_initialization&gt; ::= &lt;constant&gt; </c>
        RULE_TYPE_INITIALIZATION = 124,
        /// <c> &lt;type_initialization&gt; ::= &lt;enumerated_value&gt; </c>
        RULE_TYPE_INITIALIZATION2 = 125,
        /// <c> &lt;type_initialization&gt; ::= &lt;array_initialization&gt; </c>
        RULE_TYPE_INITIALIZATION3 = 126,
        /// <c> &lt;type_initialization&gt; ::= &lt;structure_initialization&gt; </c>
        RULE_TYPE_INITIALIZATION4 = 127,
        /// <c> &lt;type_specification&gt; ::= signed_integer_type_name </c>
        RULE_TYPE_SPECIFICATION_SIGNED_INTEGER_TYPE_NAME = 128,
        /// <c> &lt;type_specification&gt; ::= unsigned_integer_type_name </c>
        RULE_TYPE_SPECIFICATION_UNSIGNED_INTEGER_TYPE_NAME = 129,
        /// <c> &lt;type_specification&gt; ::= real_type_name </c>
        RULE_TYPE_SPECIFICATION_REAL_TYPE_NAME = 130,
        /// <c> &lt;type_specification&gt; ::= date_type_name </c>
        RULE_TYPE_SPECIFICATION_DATE_TYPE_NAME = 131,
        /// <c> &lt;type_specification&gt; ::= &lt;bit_string_type_name&gt; </c>
        RULE_TYPE_SPECIFICATION = 132,
        /// <c> &lt;type_specification&gt; ::= identifier </c>
        RULE_TYPE_SPECIFICATION_IDENTIFIER = 133,
        /// <c> &lt;type_specification&gt; ::= identifier ( &lt;subrange&gt; ) </c>
        RULE_TYPE_SPECIFICATION_IDENTIFIER_LPARAN_RPARAN = 134,
        /// <c> &lt;type_specification&gt; ::= ( &lt;enumerated_values&gt; ) </c>
        RULE_TYPE_SPECIFICATION_LPARAN_RPARAN = 135,
        /// <c> &lt;type_specification&gt; ::= ARRAY [ &lt;subranges&gt; ] &lt;of&gt; &lt;non_generic_type_name&gt; </c>
        RULE_TYPE_SPECIFICATION_ARRAY_LBRACKET_RBRACKET = 136,
        /// <c> &lt;type_specification&gt; ::= STRUCT &lt;structure_element_declarations&gt; END_STRUCT </c>
        RULE_TYPE_SPECIFICATION_STRUCT_END_STRUCT = 137,
        /// <c> &lt;type_spec_init&gt; ::= &lt;type_specification&gt; </c>
        RULE_TYPE_SPEC_INIT = 138,
        /// <c> &lt;type_spec_init&gt; ::= &lt;type_specification&gt; := &lt;type_initialization&gt; </c>
        RULE_TYPE_SPEC_INIT_COLONEQ = 139,
        /// <c> &lt;data_type_declaration&gt; ::= TYPE &lt;type_declarations&gt; END_TYPE </c>
        RULE_DATA_TYPE_DECLARATION_TYPE_END_TYPE = 140,
        /// <c> &lt;subrange&gt; ::= &lt;signed_integer&gt; .. &lt;signed_integer&gt; </c>
        RULE_SUBRANGE_DOTDOT = 141,
        /// <c> &lt;enumerated_values&gt; ::= &lt;enumerated_value&gt; </c>
        RULE_ENUMERATED_VALUES = 142,
        /// <c> &lt;enumerated_values&gt; ::= &lt;enumerated_value&gt; , &lt;enumerated_values&gt; </c>
        RULE_ENUMERATED_VALUES_COMMA = 143,
        /// <c> &lt;enumerated_value&gt; ::= identifierNumSign identifier </c>
        RULE_ENUMERATED_VALUE_IDENTIFIERNUMSIGN_IDENTIFIER = 144,
        /// <c> &lt;subranges&gt; ::= &lt;subrange&gt; </c>
        RULE_SUBRANGES = 145,
        /// <c> &lt;subranges&gt; ::= &lt;subrange&gt; , &lt;subranges&gt; </c>
        RULE_SUBRANGES_COMMA = 146,
        /// <c> &lt;array_initialization&gt; ::= [ &lt;array_initial_elementsList&gt; ] </c>
        RULE_ARRAY_INITIALIZATION_LBRACKET_RBRACKET = 147,
        /// <c> &lt;array_initial_elementsList&gt; ::= &lt;array_initial_elements&gt; </c>
        RULE_ARRAY_INITIAL_ELEMENTSLIST = 148,
        /// <c> &lt;array_initial_elementsList&gt; ::= &lt;array_initial_elements&gt; , &lt;array_initial_elementsList&gt; </c>
        RULE_ARRAY_INITIAL_ELEMENTSLIST_COMMA = 149,
        /// <c> &lt;array_initial_elements&gt; ::= &lt;array_initial_element&gt; </c>
        RULE_ARRAY_INITIAL_ELEMENTS = 150,
        /// <c> &lt;array_initial_elements&gt; ::= integer ( ) </c>
        RULE_ARRAY_INITIAL_ELEMENTS_INTEGER_LPARAN_RPARAN = 151,
        /// <c> &lt;array_initial_elements&gt; ::= integer ( &lt;array_initial_element&gt; ) </c>
        RULE_ARRAY_INITIAL_ELEMENTS_INTEGER_LPARAN_RPARAN2 = 152,
        /// <c> &lt;array_initial_element&gt; ::= &lt;var_initialization&gt; </c>
        RULE_ARRAY_INITIAL_ELEMENT = 153,
        /// <c> &lt;structure_initialization&gt; ::= ( &lt;structure_element_initializations&gt; ) </c>
        RULE_STRUCTURE_INITIALIZATION_LPARAN_RPARAN = 154,
        /// <c> &lt;structure_element_initializations&gt; ::= &lt;structure_element_initialization&gt; , &lt;structure_element_initializations&gt; </c>
        RULE_STRUCTURE_ELEMENT_INITIALIZATIONS_COMMA = 155,
        /// <c> &lt;structure_element_initializations&gt; ::= &lt;structure_element_initialization&gt; </c>
        RULE_STRUCTURE_ELEMENT_INITIALIZATIONS = 156,
        /// <c> &lt;structure_element_declarations&gt; ::= &lt;structure_element_declaration&gt; ; </c>
        RULE_STRUCTURE_ELEMENT_DECLARATIONS_SEMI = 157,
        /// <c> &lt;structure_element_declarations&gt; ::= &lt;structure_element_declaration&gt; ; &lt;structure_element_declarations&gt; </c>
        RULE_STRUCTURE_ELEMENT_DECLARATIONS_SEMI2 = 158,
        /// <c> &lt;structure_element_name&gt; ::= identifier </c>
        RULE_STRUCTURE_ELEMENT_NAME_IDENTIFIER = 159,
        /// <c> &lt;structure_element_declaration&gt; ::= &lt;structure_element_name&gt; : &lt;var_spec_init&gt; </c>
        RULE_STRUCTURE_ELEMENT_DECLARATION_COLON = 160,
        /// <c> &lt;structure_element_initialization&gt; ::= &lt;structure_element_name&gt; := &lt;var_initialization&gt; </c>
        RULE_STRUCTURE_ELEMENT_INITIALIZATION_COLONEQ = 161,
        /// <c> &lt;variable&gt; ::= &lt;direct_variable&gt; </c>
        RULE_VARIABLE = 162,
        /// <c> &lt;variable&gt; ::= &lt;symbolic_variable&gt; </c>
        RULE_VARIABLE2 = 163,
        /// <c> &lt;symbolic_variable&gt; ::= identifier </c>
        RULE_SYMBOLIC_VARIABLE_IDENTIFIER = 164,
        /// <c> &lt;symbolic_variable&gt; ::= &lt;multi_element_variable&gt; </c>
        RULE_SYMBOLIC_VARIABLE = 165,
        /// <c> &lt;direct_variable&gt; ::= integerAddress </c>
        RULE_DIRECT_VARIABLE_INTEGERADDRESS = 166,
        /// <c> &lt;multi_element_variable&gt; ::= &lt;array_variable&gt; </c>
        RULE_MULTI_ELEMENT_VARIABLE = 167,
        /// <c> &lt;multi_element_variable&gt; ::= &lt;structured_variable&gt; </c>
        RULE_MULTI_ELEMENT_VARIABLE2 = 168,
        /// <c> &lt;array_variable&gt; ::= &lt;subscripted_variable&gt; &lt;subscript_list&gt; </c>
        RULE_ARRAY_VARIABLE = 169,
        /// <c> &lt;subscripted_variable&gt; ::= &lt;symbolic_variable&gt; </c>
        RULE_SUBSCRIPTED_VARIABLE = 170,
        /// <c> &lt;subscripts&gt; ::= &lt;subscript&gt; </c>
        RULE_SUBSCRIPTS = 171,
        /// <c> &lt;subscripts&gt; ::= &lt;subscript&gt; , &lt;subscripts&gt; </c>
        RULE_SUBSCRIPTS_COMMA = 172,
        /// <c> &lt;subscript_list&gt; ::= [ &lt;subscripts&gt; ] </c>
        RULE_SUBSCRIPT_LIST_LBRACKET_RBRACKET = 173,
        /// <c> &lt;subscript&gt; ::= &lt;constant&gt; </c>
        RULE_SUBSCRIPT = 174,
        /// <c> &lt;structured_variable&gt; ::= &lt;symbolic_variable&gt; . identifier </c>
        RULE_STRUCTURED_VARIABLE_DOT_IDENTIFIER = 175,
        /// <c> &lt;input_declarationlist&gt; ::= &lt;input_declaration&gt; ; </c>
        RULE_INPUT_DECLARATIONLIST_SEMI = 176,
        /// <c> &lt;input_declarationlist&gt; ::= &lt;input_declaration&gt; ; &lt;input_declarationlist&gt; </c>
        RULE_INPUT_DECLARATIONLIST_SEMI2 = 177,
        /// <c> &lt;input_declarations&gt; ::= VAR_INPUT &lt;input_declarationlist&gt; END_VAR </c>
        RULE_INPUT_DECLARATIONS_VAR_INPUT_END_VAR = 178,
        /// <c> &lt;input_declarations&gt; ::= VAR_INPUT RETAIN &lt;input_declarationlist&gt; END_VAR </c>
        RULE_INPUT_DECLARATIONS_VAR_INPUT_RETAIN_END_VAR = 179,
        /// <c> &lt;input_declarations&gt; ::= VAR_INPUT NON_RETAIN &lt;input_declarationlist&gt; END_VAR </c>
        RULE_INPUT_DECLARATIONS_VAR_INPUT_NON_RETAIN_END_VAR = 180,
        /// <c> &lt;input_declaration&gt; ::= &lt;var_init_decl&gt; </c>
        RULE_INPUT_DECLARATION = 181,
        /// <c> &lt;input_declaration&gt; ::= &lt;edge_declaration&gt; </c>
        RULE_INPUT_DECLARATION2 = 182,
        /// <c> &lt;edge_declaration&gt; ::= &lt;var_list&gt; : BOOL R_EDGE </c>
        RULE_EDGE_DECLARATION_COLON_BOOL_R_EDGE = 183,
        /// <c> &lt;edge_declaration&gt; ::= &lt;var_list&gt; : BOOL F_EDGE </c>
        RULE_EDGE_DECLARATION_COLON_BOOL_F_EDGE = 184,
        /// <c> &lt;var_init_decl&gt; ::= &lt;var_list&gt; : &lt;var_spec_init&gt; </c>
        RULE_VAR_INIT_DECL_COLON = 185,
        /// <c> &lt;var_spec_init&gt; ::= &lt;var_specification&gt; </c>
        RULE_VAR_SPEC_INIT = 186,
        /// <c> &lt;var_spec_init&gt; ::= &lt;var_specification&gt; := &lt;var_initialization&gt; </c>
        RULE_VAR_SPEC_INIT_COLONEQ = 187,
        /// <c> &lt;of&gt; ::= of </c>
        RULE_OF_OF = 188,
        /// <c> &lt;var_specification&gt; ::= signed_integer_type_name </c>
        RULE_VAR_SPECIFICATION_SIGNED_INTEGER_TYPE_NAME = 189,
        /// <c> &lt;var_specification&gt; ::= unsigned_integer_type_name </c>
        RULE_VAR_SPECIFICATION_UNSIGNED_INTEGER_TYPE_NAME = 190,
        /// <c> &lt;var_specification&gt; ::= real_type_name </c>
        RULE_VAR_SPECIFICATION_REAL_TYPE_NAME = 191,
        /// <c> &lt;var_specification&gt; ::= date_type_name </c>
        RULE_VAR_SPECIFICATION_DATE_TYPE_NAME = 192,
        /// <c> &lt;var_specification&gt; ::= &lt;bit_string_type_name&gt; </c>
        RULE_VAR_SPECIFICATION = 193,
        /// <c> &lt;var_specification&gt; ::= identifier </c>
        RULE_VAR_SPECIFICATION_IDENTIFIER = 194,
        /// <c> &lt;var_specification&gt; ::= identifier ( &lt;subrange&gt; ) </c>
        RULE_VAR_SPECIFICATION_IDENTIFIER_LPARAN_RPARAN = 195,
        /// <c> &lt;var_specification&gt; ::= ( &lt;enumerated_values&gt; ) </c>
        RULE_VAR_SPECIFICATION_LPARAN_RPARAN = 196,
        /// <c> &lt;var_specification&gt; ::= ARRAY [ &lt;subranges&gt; ] &lt;of&gt; &lt;non_generic_type_name&gt; </c>
        RULE_VAR_SPECIFICATION_ARRAY_LBRACKET_RBRACKET = 197,
        /// <c> &lt;var_specification&gt; ::= STRUCT &lt;structure_element_declarations&gt; END_STRUCT </c>
        RULE_VAR_SPECIFICATION_STRUCT_END_STRUCT = 198,
        /// <c> &lt;var_specification&gt; ::= STRING </c>
        RULE_VAR_SPECIFICATION_STRING = 199,
        /// <c> &lt;var_specification&gt; ::= STRING [ integer ] </c>
        RULE_VAR_SPECIFICATION_STRING_LBRACKET_INTEGER_RBRACKET = 200,
        /// <c> &lt;var_specification&gt; ::= WSTRING </c>
        RULE_VAR_SPECIFICATION_WSTRING = 201,
        /// <c> &lt;var_specification&gt; ::= WSTRING [ integer ] </c>
        RULE_VAR_SPECIFICATION_WSTRING_LBRACKET_INTEGER_RBRACKET = 202,
        /// <c> &lt;var_initialization&gt; ::= &lt;constant&gt; </c>
        RULE_VAR_INITIALIZATION = 203,
        /// <c> &lt;var_initialization&gt; ::= &lt;enumerated_value&gt; </c>
        RULE_VAR_INITIALIZATION2 = 204,
        /// <c> &lt;var_initialization&gt; ::= &lt;array_initialization&gt; </c>
        RULE_VAR_INITIALIZATION3 = 205,
        /// <c> &lt;var_initialization&gt; ::= &lt;structure_initialization&gt; </c>
        RULE_VAR_INITIALIZATION4 = 206,
        /// <c> &lt;var_list&gt; ::= identifier </c>
        RULE_VAR_LIST_IDENTIFIER = 207,
        /// <c> &lt;var_list&gt; ::= identifier , &lt;var_list&gt; </c>
        RULE_VAR_LIST_IDENTIFIER_COMMA = 208,
        /// <c> &lt;output_declarations&gt; ::= VAR_OUTPUT &lt;var_init_decls&gt; END_VAR </c>
        RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_END_VAR = 209,
        /// <c> &lt;output_declarations&gt; ::= VAR_OUTPUT RETAIN &lt;var_init_decls&gt; END_VAR </c>
        RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_RETAIN_END_VAR = 210,
        /// <c> &lt;output_declarations&gt; ::= VAR_OUTPUT NON_RETAIN &lt;var_init_decls&gt; END_VAR </c>
        RULE_OUTPUT_DECLARATIONS_VAR_OUTPUT_NON_RETAIN_END_VAR = 211,
        /// <c> &lt;var_init_decls&gt; ::= &lt;var_init_decl&gt; ; </c>
        RULE_VAR_INIT_DECLS_SEMI = 212,
        /// <c> &lt;var_init_decls&gt; ::= &lt;var_init_decl&gt; ; &lt;var_init_decls&gt; </c>
        RULE_VAR_INIT_DECLS_SEMI2 = 213,
        /// <c> &lt;input_output_declarations&gt; ::= VAR_IN_OUT &lt;var_init_decls&gt; END_VAR </c>
        RULE_INPUT_OUTPUT_DECLARATIONS_VAR_IN_OUT_END_VAR = 214,
        /// <c> &lt;var_declarations&gt; ::= VAR &lt;var_init_decls&gt; END_VAR </c>
        RULE_VAR_DECLARATIONS_VAR_END_VAR = 215,
        /// <c> &lt;var_declarations&gt; ::= VAR CONSTANT &lt;var_init_decls&gt; END_VAR </c>
        RULE_VAR_DECLARATIONS_VAR_CONSTANT_END_VAR = 216,
        /// <c> &lt;external_var_declarations&gt; ::= VAR_EXTERNAL &lt;var_init_decls&gt; END_VAR </c>
        RULE_EXTERNAL_VAR_DECLARATIONS_VAR_EXTERNAL_END_VAR = 217,
        /// <c> &lt;external_var_declarations&gt; ::= VAR_EXTERNAL CONSTANT &lt;var_init_decls&gt; END_VAR </c>
        RULE_EXTERNAL_VAR_DECLARATIONS_VAR_EXTERNAL_CONSTANT_END_VAR = 218,
        /// <c> &lt;retentive_var_declarations&gt; ::= VAR RETAIN &lt;var_init_decls&gt; END_VAR </c>
        RULE_RETENTIVE_VAR_DECLARATIONS_VAR_RETAIN_END_VAR = 219,
        /// <c> &lt;located_var_decls&gt; ::= &lt;located_var_decl&gt; ; </c>
        RULE_LOCATED_VAR_DECLS_SEMI = 220,
        /// <c> &lt;located_var_decls&gt; ::= &lt;located_var_decl&gt; ; &lt;located_var_decls&gt; </c>
        RULE_LOCATED_VAR_DECLS_SEMI2 = 221,
        /// <c> &lt;located_var_declarations&gt; ::= VAR CONSTANT &lt;located_var_decls&gt; END_VAR </c>
        RULE_LOCATED_VAR_DECLARATIONS_VAR_CONSTANT_END_VAR = 222,
        /// <c> &lt;located_var_declarations&gt; ::= VAR RETAIN &lt;located_var_decls&gt; END_VAR </c>
        RULE_LOCATED_VAR_DECLARATIONS_VAR_RETAIN_END_VAR = 223,
        /// <c> &lt;located_var_declarations&gt; ::= VAR NON_RETAIN &lt;located_var_decls&gt; END_VAR </c>
        RULE_LOCATED_VAR_DECLARATIONS_VAR_NON_RETAIN_END_VAR = 224,
        /// <c> &lt;located_var_decl&gt; ::= &lt;location&gt; : &lt;var_specification&gt; </c>
        RULE_LOCATED_VAR_DECL_COLON = 225,
        /// <c> &lt;located_var_decl&gt; ::= &lt;location&gt; : &lt;var_specification&gt; := &lt;var_initialization&gt; </c>
        RULE_LOCATED_VAR_DECL_COLON_COLONEQ = 226,
        /// <c> &lt;located_var_decl&gt; ::= identifier &lt;location&gt; : &lt;var_specification&gt; </c>
        RULE_LOCATED_VAR_DECL_IDENTIFIER_COLON = 227,
        /// <c> &lt;located_var_decl&gt; ::= identifier &lt;location&gt; : &lt;var_specification&gt; := &lt;var_initialization&gt; </c>
        RULE_LOCATED_VAR_DECL_IDENTIFIER_COLON_COLONEQ = 228,
        /// <c> &lt;location&gt; ::= AT &lt;direct_variable&gt; </c>
        RULE_LOCATION_AT = 229,
        /// <c> &lt;temp_var_declList&gt; ::= &lt;var_init_decl&gt; ; </c>
        RULE_TEMP_VAR_DECLLIST_SEMI = 230,
        /// <c> &lt;temp_var_declList&gt; ::= &lt;var_init_decl&gt; ; &lt;temp_var_declList&gt; </c>
        RULE_TEMP_VAR_DECLLIST_SEMI2 = 231,
        /// <c> &lt;temp_var_decls&gt; ::= VAR_TEMP &lt;temp_var_declList&gt; END_VAR </c>
        RULE_TEMP_VAR_DECLS_VAR_TEMP_END_VAR = 232,
        /// <c> &lt;incompl_located_var_decls&gt; ::= &lt;incompl_located_var_decl&gt; ; </c>
        RULE_INCOMPL_LOCATED_VAR_DECLS_SEMI = 233,
        /// <c> &lt;incompl_located_var_decls&gt; ::= &lt;incompl_located_var_decl&gt; ; &lt;incompl_located_var_decls&gt; </c>
        RULE_INCOMPL_LOCATED_VAR_DECLS_SEMI2 = 234,
        /// <c> &lt;incompl_located_var_declarations&gt; ::= VAR &lt;incompl_located_var_decls&gt; END_VAR </c>
        RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_END_VAR = 235,
        /// <c> &lt;incompl_located_var_declarations&gt; ::= VAR RETAIN &lt;incompl_located_var_decls&gt; END_VAR </c>
        RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_RETAIN_END_VAR = 236,
        /// <c> &lt;incompl_located_var_declarations&gt; ::= VAR NON_RETAIN &lt;incompl_located_var_decls&gt; END_VAR </c>
        RULE_INCOMPL_LOCATED_VAR_DECLARATIONS_VAR_NON_RETAIN_END_VAR = 237,
        /// <c> &lt;incompl_located_var_decl&gt; ::= identifier &lt;incompl_location&gt; : &lt;var_specification&gt; </c>
        RULE_INCOMPL_LOCATED_VAR_DECL_IDENTIFIER_COLON = 238,
        /// <c> &lt;incompl_location&gt; ::= AT%I* </c>
        RULE_INCOMPL_LOCATION_ATPERCENTITIMES = 239,
        /// <c> &lt;incompl_location&gt; ::= AT%Q* </c>
        RULE_INCOMPL_LOCATION_ATPERCENTQTIMES = 240,
        /// <c> &lt;incompl_location&gt; ::= AT%M* </c>
        RULE_INCOMPL_LOCATION_ATPERCENTMTIMES = 241,
        /// <c> &lt;access_name&gt; ::= identifier </c>
        RULE_ACCESS_NAME_IDENTIFIER = 242,
        /// <c> &lt;direction&gt; ::= READ_WRITE </c>
        RULE_DIRECTION_READ_WRITE = 243,
        /// <c> &lt;direction&gt; ::= READ_ONLY </c>
        RULE_DIRECTION_READ_ONLY = 244,
        /// <c> &lt;program_type_name&gt; ::= identifier </c>
        RULE_PROGRAM_TYPE_NAME_IDENTIFIER = 245,
        /// <c> &lt;Program_var_declaration&gt; ::= &lt;io_var_declarations&gt; </c>
        RULE_PROGRAM_VAR_DECLARATION = 246,
        /// <c> &lt;Program_var_declaration&gt; ::= &lt;other_var_declarations&gt; </c>
        RULE_PROGRAM_VAR_DECLARATION2 = 247,
        /// <c> &lt;Program_var_declaration&gt; ::= &lt;located_var_declarations&gt; </c>
        RULE_PROGRAM_VAR_DECLARATION3 = 248,
        /// <c> &lt;Program_var_declaration&gt; ::= &lt;program_access_decls&gt; </c>
        RULE_PROGRAM_VAR_DECLARATION4 = 249,
        /// <c> &lt;Program_var_declarations&gt; ::= &lt;Program_var_declaration&gt; </c>
        RULE_PROGRAM_VAR_DECLARATIONS = 250,
        /// <c> &lt;Program_var_declarations&gt; ::= &lt;Program_var_declaration&gt; &lt;Program_var_declarations&gt; </c>
        RULE_PROGRAM_VAR_DECLARATIONS2 = 251,
        /// <c> &lt;func_decls&gt; ::= &lt;io_var_declarations&gt; </c>
        RULE_FUNC_DECLS = 252,
        /// <c> &lt;func_decls&gt; ::= &lt;function_var_decls&gt; </c>
        RULE_FUNC_DECLS2 = 253,
        /// <c> &lt;func_decls&gt; ::= &lt;io_var_declarations&gt; &lt;func_decls&gt; </c>
        RULE_FUNC_DECLS3 = 254,
        /// <c> &lt;func_decls&gt; ::= &lt;function_var_decls&gt; &lt;func_decls&gt; </c>
        RULE_FUNC_DECLS4 = 255,
        /// <c> &lt;function_declaration&gt; ::= FUNCTION identifier : &lt;non_generic_type_name&gt; &lt;EOL_Closure&gt; &lt;function_body&gt; END_FUNCTION </c>
        RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION = 256,
        /// <c> &lt;function_declaration&gt; ::= FUNCTION identifier : &lt;non_generic_type_name&gt; &lt;EOL_Closure&gt; &lt;func_decls&gt; &lt;EOL_Closure&gt; &lt;function_body&gt; END_FUNCTION </c>
        RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION2 = 257,
        /// <c> &lt;function_declaration&gt; ::= FUNCTION identifier : &lt;non_generic_type_name&gt; &lt;EOL_Closure&gt; &lt;function_body&gt; END_FUNCTION &lt;EOL_Closure&gt; </c>
        RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION3 = 258,
        /// <c> &lt;function_declaration&gt; ::= FUNCTION identifier : &lt;non_generic_type_name&gt; &lt;EOL_Closure&gt; &lt;func_decls&gt; &lt;EOL_Closure&gt; &lt;function_body&gt; END_FUNCTION &lt;EOL_Closure&gt; </c>
        RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION4 = 259,
        /// <c> &lt;function_declaration&gt; ::= &lt;EOL_Closure&gt; FUNCTION identifier : &lt;non_generic_type_name&gt; &lt;EOL_Closure&gt; &lt;function_body&gt; END_FUNCTION </c>
        RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION5 = 260,
        /// <c> &lt;function_declaration&gt; ::= &lt;EOL_Closure&gt; FUNCTION identifier : &lt;non_generic_type_name&gt; &lt;EOL_Closure&gt; &lt;func_decls&gt; &lt;EOL_Closure&gt; &lt;function_body&gt; END_FUNCTION </c>
        RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION6 = 261,
        /// <c> &lt;function_declaration&gt; ::= &lt;EOL_Closure&gt; FUNCTION identifier : &lt;non_generic_type_name&gt; &lt;EOL_Closure&gt; &lt;function_body&gt; END_FUNCTION &lt;EOL_Closure&gt; </c>
        RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION7 = 262,
        /// <c> &lt;function_declaration&gt; ::= &lt;EOL_Closure&gt; FUNCTION identifier : &lt;non_generic_type_name&gt; &lt;EOL_Closure&gt; &lt;func_decls&gt; &lt;EOL_Closure&gt; &lt;function_body&gt; END_FUNCTION &lt;EOL_Closure&gt; </c>
        RULE_FUNCTION_DECLARATION_FUNCTION_IDENTIFIER_COLON_END_FUNCTION8 = 263,
        /// <c> &lt;io_var_declarations&gt; ::= &lt;input_declarations&gt; </c>
        RULE_IO_VAR_DECLARATIONS = 264,
        /// <c> &lt;io_var_declarations&gt; ::= &lt;output_declarations&gt; </c>
        RULE_IO_VAR_DECLARATIONS2 = 265,
        /// <c> &lt;io_var_declarations&gt; ::= &lt;input_output_declarations&gt; </c>
        RULE_IO_VAR_DECLARATIONS3 = 266,
        /// <c> &lt;function_var_decls&gt; ::= VAR &lt;var_init_decls&gt; END_VAR </c>
        RULE_FUNCTION_VAR_DECLS_VAR_END_VAR = 267,
        /// <c> &lt;function_var_decls&gt; ::= VAR CONSTANT &lt;var_init_decls&gt; END_VAR </c>
        RULE_FUNCTION_VAR_DECLS_VAR_CONSTANT_END_VAR = 268,
        /// <c> &lt;function_body&gt; ::= &lt;instruction_list&gt; </c>
        RULE_FUNCTION_BODY = 269,
        /// <c> &lt;derived_function_block_name&gt; ::= identifier </c>
        RULE_DERIVED_FUNCTION_BLOCK_NAME_IDENTIFIER = 270,
        /// <c> &lt;function_block_var_declarations&gt; ::= &lt;io_var_declarations&gt; </c>
        RULE_FUNCTION_BLOCK_VAR_DECLARATIONS = 271,
        /// <c> &lt;function_block_var_declarations&gt; ::= &lt;other_var_declarations&gt; </c>
        RULE_FUNCTION_BLOCK_VAR_DECLARATIONS2 = 272,
        /// <c> &lt;function_block_var_declarations&gt; ::= &lt;io_var_declarations&gt; &lt;function_block_var_declarations&gt; </c>
        RULE_FUNCTION_BLOCK_VAR_DECLARATIONS3 = 273,
        /// <c> &lt;function_block_var_declarations&gt; ::= &lt;other_var_declarations&gt; &lt;function_block_var_declarations&gt; </c>
        RULE_FUNCTION_BLOCK_VAR_DECLARATIONS4 = 274,
        /// <c> &lt;function_block_declaration&gt; ::= FUNCTION_BLOCK &lt;derived_function_block_name&gt; &lt;EOL_Closure&gt; &lt;function_block_var_declarations&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_FUNCTION_BLOCK </c>
        RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK = 275,
        /// <c> &lt;function_block_declaration&gt; ::= FUNCTION_BLOCK &lt;derived_function_block_name&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_FUNCTION_BLOCK </c>
        RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK2 = 276,
        /// <c> &lt;function_block_declaration&gt; ::= FUNCTION_BLOCK &lt;derived_function_block_name&gt; &lt;EOL_Closure&gt; &lt;function_block_var_declarations&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_FUNCTION_BLOCK &lt;EOL_Closure&gt; </c>
        RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK3 = 277,
        /// <c> &lt;function_block_declaration&gt; ::= FUNCTION_BLOCK &lt;derived_function_block_name&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_FUNCTION_BLOCK &lt;EOL_Closure&gt; </c>
        RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK4 = 278,
        /// <c> &lt;function_block_declaration&gt; ::= &lt;EOL_Closure&gt; FUNCTION_BLOCK &lt;derived_function_block_name&gt; &lt;EOL_Closure&gt; &lt;function_block_var_declarations&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_FUNCTION_BLOCK </c>
        RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK5 = 279,
        /// <c> &lt;function_block_declaration&gt; ::= &lt;EOL_Closure&gt; FUNCTION_BLOCK &lt;derived_function_block_name&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_FUNCTION_BLOCK </c>
        RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK6 = 280,
        /// <c> &lt;function_block_declaration&gt; ::= &lt;EOL_Closure&gt; FUNCTION_BLOCK &lt;derived_function_block_name&gt; &lt;EOL_Closure&gt; &lt;function_block_var_declarations&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_FUNCTION_BLOCK &lt;EOL_Closure&gt; </c>
        RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK7 = 281,
        /// <c> &lt;function_block_declaration&gt; ::= &lt;EOL_Closure&gt; FUNCTION_BLOCK &lt;derived_function_block_name&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_FUNCTION_BLOCK &lt;EOL_Closure&gt; </c>
        RULE_FUNCTION_BLOCK_DECLARATION_FUNCTION_BLOCK_END_FUNCTION_BLOCK8 = 282,
        /// <c> &lt;other_var_declarations&gt; ::= &lt;external_var_declarations&gt; </c>
        RULE_OTHER_VAR_DECLARATIONS = 283,
        /// <c> &lt;other_var_declarations&gt; ::= &lt;var_declarations&gt; </c>
        RULE_OTHER_VAR_DECLARATIONS2 = 284,
        /// <c> &lt;other_var_declarations&gt; ::= &lt;retentive_var_declarations&gt; </c>
        RULE_OTHER_VAR_DECLARATIONS3 = 285,
        /// <c> &lt;other_var_declarations&gt; ::= non_retentive_var_declarations </c>
        RULE_OTHER_VAR_DECLARATIONS_NON_RETENTIVE_VAR_DECLARATIONS = 286,
        /// <c> &lt;other_var_declarations&gt; ::= &lt;temp_var_decls&gt; </c>
        RULE_OTHER_VAR_DECLARATIONS4 = 287,
        /// <c> &lt;other_var_declarations&gt; ::= &lt;incompl_located_var_declarations&gt; </c>
        RULE_OTHER_VAR_DECLARATIONS5 = 288,
        /// <c> &lt;function_block_body&gt; ::= &lt;instruction_list&gt; </c>
        RULE_FUNCTION_BLOCK_BODY = 289,
        /// <c> &lt;program_declaration&gt; ::=  </c>
        RULE_PROGRAM_DECLARATION = 290,
        /// <c> &lt;program_declaration&gt; ::= PROGRAM &lt;program_type_name&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_PROGRAM </c>
        RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM = 291,
        /// <c> &lt;program_declaration&gt; ::= PROGRAM &lt;program_type_name&gt; &lt;EOL_Closure&gt; &lt;Program_var_declarations&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_PROGRAM </c>
        RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM2 = 292,
        /// <c> &lt;program_declaration&gt; ::= PROGRAM &lt;program_type_name&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_PROGRAM &lt;EOL_Closure&gt; </c>
        RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM3 = 293,
        /// <c> &lt;program_declaration&gt; ::= PROGRAM &lt;program_type_name&gt; &lt;EOL_Closure&gt; &lt;Program_var_declarations&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_PROGRAM &lt;EOL_Closure&gt; </c>
        RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM4 = 294,
        /// <c> &lt;program_declaration&gt; ::= &lt;EOL_Closure&gt; PROGRAM &lt;program_type_name&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_PROGRAM </c>
        RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM5 = 295,
        /// <c> &lt;program_declaration&gt; ::= &lt;EOL_Closure&gt; PROGRAM &lt;program_type_name&gt; &lt;EOL_Closure&gt; &lt;Program_var_declarations&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_PROGRAM </c>
        RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM6 = 296,
        /// <c> &lt;program_declaration&gt; ::= &lt;EOL_Closure&gt; PROGRAM &lt;program_type_name&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_PROGRAM &lt;EOL_Closure&gt; </c>
        RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM7 = 297,
        /// <c> &lt;program_declaration&gt; ::= &lt;EOL_Closure&gt; PROGRAM &lt;program_type_name&gt; &lt;EOL_Closure&gt; &lt;Program_var_declarations&gt; &lt;EOL_Closure&gt; &lt;function_block_body&gt; END_PROGRAM &lt;EOL_Closure&gt; </c>
        RULE_PROGRAM_DECLARATION_PROGRAM_END_PROGRAM8 = 298,
        /// <c> &lt;program_access_declClosure&gt; ::= &lt;program_access_decl&gt; ; </c>
        RULE_PROGRAM_ACCESS_DECLCLOSURE_SEMI = 299,
        /// <c> &lt;program_access_declClosure&gt; ::= &lt;program_access_decl&gt; ; &lt;program_access_declClosure&gt; </c>
        RULE_PROGRAM_ACCESS_DECLCLOSURE_SEMI2 = 300,
        /// <c> &lt;program_access_decls&gt; ::= VAR_ACCESS &lt;program_access_declClosure&gt; END_VAR </c>
        RULE_PROGRAM_ACCESS_DECLS_VAR_ACCESS_END_VAR = 301,
        /// <c> &lt;program_access_decl&gt; ::= &lt;access_name&gt; : &lt;symbolic_variable&gt; : &lt;non_generic_type_name&gt; </c>
        RULE_PROGRAM_ACCESS_DECL_COLON_COLON = 302,
        /// <c> &lt;program_access_decl&gt; ::= &lt;access_name&gt; : &lt;symbolic_variable&gt; : &lt;non_generic_type_name&gt; &lt;direction&gt; </c>
        RULE_PROGRAM_ACCESS_DECL_COLON_COLON2 = 303,
        /// <c> &lt;instruction_list&gt; ::= &lt;il_instruction&gt; </c>
        RULE_INSTRUCTION_LIST = 304,
        /// <c> &lt;instruction_list&gt; ::= &lt;il_instruction&gt; &lt;EOL_Closure&gt; </c>
        RULE_INSTRUCTION_LIST2 = 305,
        /// <c> &lt;instruction_list&gt; ::= &lt;il_instruction&gt; &lt;EOL_Closure&gt; &lt;instruction_list&gt; </c>
        RULE_INSTRUCTION_LIST3 = 306,
        /// <c> &lt;il_instruction&gt; ::= &lt;il_simple_operation&gt; </c>
        RULE_IL_INSTRUCTION = 307,
        /// <c> &lt;il_instruction&gt; ::= &lt;il_expression&gt; </c>
        RULE_IL_INSTRUCTION2 = 308,
        /// <c> &lt;il_instruction&gt; ::= &lt;ILExp_or_fbformalCallNoParam&gt; </c>
        RULE_IL_INSTRUCTION3 = 309,
        /// <c> &lt;il_instruction&gt; ::= &lt;il_jump_operation&gt; </c>
        RULE_IL_INSTRUCTION4 = 310,
        /// <c> &lt;il_instruction&gt; ::= &lt;il_fb_call&gt; </c>
        RULE_IL_INSTRUCTION5 = 311,
        /// <c> &lt;il_instruction&gt; ::= &lt;il_formal_funct_call&gt; </c>
        RULE_IL_INSTRUCTION6 = 312,
        /// <c> &lt;il_instruction&gt; ::= il_return_operator </c>
        RULE_IL_INSTRUCTION_IL_RETURN_OPERATOR = 313,
        /// <c> &lt;il_instruction&gt; ::= &lt;Label&gt; : &lt;il_simple_operation&gt; </c>
        RULE_IL_INSTRUCTION_COLON = 314,
        /// <c> &lt;il_instruction&gt; ::= &lt;Label&gt; : &lt;il_expression&gt; </c>
        RULE_IL_INSTRUCTION_COLON2 = 315,
        /// <c> &lt;il_instruction&gt; ::= &lt;Label&gt; : &lt;il_jump_operation&gt; </c>
        RULE_IL_INSTRUCTION_COLON3 = 316,
        /// <c> &lt;il_instruction&gt; ::= &lt;Label&gt; : &lt;il_fb_call&gt; </c>
        RULE_IL_INSTRUCTION_COLON4 = 317,
        /// <c> &lt;il_instruction&gt; ::= &lt;Label&gt; : &lt;il_formal_funct_call&gt; </c>
        RULE_IL_INSTRUCTION_COLON5 = 318,
        /// <c> &lt;il_instruction&gt; ::= &lt;Label&gt; : il_return_operator </c>
        RULE_IL_INSTRUCTION_COLON_IL_RETURN_OPERATOR = 319,
        /// <c> &lt;Label&gt; ::= identifier </c>
        RULE_LABEL_IDENTIFIER = 320,
        /// <c> &lt;il_simple_operation&gt; ::= identifier </c>
        RULE_IL_SIMPLE_OPERATION_IDENTIFIER = 321,
        /// <c> &lt;il_simple_operation&gt; ::= identifier &lt;il_operand_list&gt; </c>
        RULE_IL_SIMPLE_OPERATION_IDENTIFIER2 = 322,
        /// <c> &lt;ILExp_or_fbformalCallNoParam&gt; ::= identifier ( &lt;EOL_Closure&gt; ) </c>
        RULE_ILEXP_OR_FBFORMALCALLNOPARAM_IDENTIFIER_LPARAN_RPARAN = 323,
        /// <c> &lt;il_expression&gt; ::= identifier ( &lt;il_operand&gt; ) </c>
        RULE_IL_EXPRESSION_IDENTIFIER_LPARAN_RPARAN = 324,
        /// <c> &lt;il_expression&gt; ::= identifier ( &lt;EOL_Closure&gt; &lt;simple_instr_list&gt; ) </c>
        RULE_IL_EXPRESSION_IDENTIFIER_LPARAN_RPARAN2 = 325,
        /// <c> &lt;il_expression&gt; ::= identifier ( &lt;il_operand&gt; &lt;EOL_Closure&gt; ) </c>
        RULE_IL_EXPRESSION_IDENTIFIER_LPARAN_RPARAN3 = 326,
        /// <c> &lt;il_expression&gt; ::= identifier ( &lt;il_operand&gt; &lt;EOL_Closure&gt; &lt;simple_instr_list&gt; ) </c>
        RULE_IL_EXPRESSION_IDENTIFIER_LPARAN_RPARAN4 = 327,
        /// <c> &lt;il_jump_operation&gt; ::= il_jump_operator &lt;Label&gt; </c>
        RULE_IL_JUMP_OPERATION_IL_JUMP_OPERATOR = 328,
        /// <c> &lt;Il_fb_arguments&gt; ::= &lt;EOL_Closure&gt; </c>
        RULE_IL_FB_ARGUMENTS = 329,
        /// <c> &lt;Il_fb_arguments&gt; ::= &lt;EOL_Closure&gt; &lt;il_param_elements&gt; </c>
        RULE_IL_FB_ARGUMENTS2 = 330,
        /// <c> &lt;Il_fb_arguments&gt; ::= &lt;il_operand_list&gt; </c>
        RULE_IL_FB_ARGUMENTS3 = 331,
        /// <c> &lt;il_fb_call&gt; ::= il_call_operator identifier </c>
        RULE_IL_FB_CALL_IL_CALL_OPERATOR_IDENTIFIER = 332,
        /// <c> &lt;il_fb_call&gt; ::= il_call_operator identifier ( ) </c>
        RULE_IL_FB_CALL_IL_CALL_OPERATOR_IDENTIFIER_LPARAN_RPARAN = 333,
        /// <c> &lt;il_fb_call&gt; ::= il_call_operator identifier ( &lt;Il_fb_arguments&gt; ) </c>
        RULE_IL_FB_CALL_IL_CALL_OPERATOR_IDENTIFIER_LPARAN_RPARAN2 = 334,
        /// <c> &lt;il_formal_funct_call&gt; ::= identifier ( ) </c>
        RULE_IL_FORMAL_FUNCT_CALL_IDENTIFIER_LPARAN_RPARAN = 335,
        /// <c> &lt;il_formal_funct_call&gt; ::= identifier ( &lt;il_param_elements&gt; ) </c>
        RULE_IL_FORMAL_FUNCT_CALL_IDENTIFIER_LPARAN_RPARAN2 = 336,
        /// <c> &lt;il_formal_funct_call&gt; ::= identifier ( &lt;EOL_Closure&gt; &lt;il_param_elements&gt; ) </c>
        RULE_IL_FORMAL_FUNCT_CALL_IDENTIFIER_LPARAN_RPARAN3 = 337,
        /// <c> &lt;il_operand&gt; ::= &lt;constant&gt; </c>
        RULE_IL_OPERAND = 338,
        /// <c> &lt;il_operand&gt; ::= &lt;variable&gt; </c>
        RULE_IL_OPERAND2 = 339,
        /// <c> &lt;il_operand&gt; ::= &lt;enumerated_value&gt; </c>
        RULE_IL_OPERAND3 = 340,
        /// <c> &lt;il_operand_list&gt; ::= &lt;il_operand&gt; </c>
        RULE_IL_OPERAND_LIST = 341,
        /// <c> &lt;il_operand_list&gt; ::= &lt;il_operand&gt; , &lt;il_operand_list&gt; </c>
        RULE_IL_OPERAND_LIST_COMMA = 342,
        /// <c> &lt;simple_instr_list&gt; ::= &lt;il_simple_instruction&gt; </c>
        RULE_SIMPLE_INSTR_LIST = 343,
        /// <c> &lt;simple_instr_list&gt; ::= &lt;il_simple_instruction&gt; &lt;simple_instr_list&gt; </c>
        RULE_SIMPLE_INSTR_LIST2 = 344,
        /// <c> &lt;il_simple_instruction&gt; ::= &lt;il_simple_operation&gt; &lt;EOL_Closure&gt; </c>
        RULE_IL_SIMPLE_INSTRUCTION = 345,
        /// <c> &lt;il_simple_instruction&gt; ::= &lt;il_expression&gt; &lt;EOL_Closure&gt; </c>
        RULE_IL_SIMPLE_INSTRUCTION2 = 346,
        /// <c> &lt;il_simple_instruction&gt; ::= &lt;il_formal_funct_call&gt; &lt;EOL_Closure&gt; </c>
        RULE_IL_SIMPLE_INSTRUCTION3 = 347,
        /// <c> &lt;il_param_elements&gt; ::= &lt;il_param_element&gt; </c>
        RULE_IL_PARAM_ELEMENTS = 348,
        /// <c> &lt;il_param_elements&gt; ::= &lt;il_param_element&gt; , &lt;EOL_Closure&gt; &lt;il_param_elements&gt; </c>
        RULE_IL_PARAM_ELEMENTS_COMMA = 349,
        /// <c> &lt;il_param_element&gt; ::= &lt;il_param_assignment&gt; </c>
        RULE_IL_PARAM_ELEMENT = 350,
        /// <c> &lt;il_param_element&gt; ::= &lt;il_param_out_assignment&gt; </c>
        RULE_IL_PARAM_ELEMENT2 = 351,
        /// <c> &lt;il_param_assignment&gt; ::= identifier := &lt;il_operand&gt; </c>
        RULE_IL_PARAM_ASSIGNMENT_IDENTIFIER_COLONEQ = 352,
        /// <c> &lt;il_param_assignment&gt; ::= identifier := ( &lt;EOL_Closure&gt; &lt;simple_instr_list&gt; ) </c>
        RULE_IL_PARAM_ASSIGNMENT_IDENTIFIER_COLONEQ_LPARAN_RPARAN = 353,
        /// <c> &lt;il_param_out_assignment&gt; ::= &lt;il_assign_out_operator&gt; &lt;variable&gt; </c>
        RULE_IL_PARAM_OUT_ASSIGNMENT = 354,
        /// <c> &lt;il_assign_out_operator&gt; ::= identifier =&gt; </c>
        RULE_IL_ASSIGN_OUT_OPERATOR_IDENTIFIER_EQGT = 355,
        /// <c> &lt;il_assign_out_operator&gt; ::= notoperator identifier =&gt; </c>
        RULE_IL_ASSIGN_OUT_OPERATOR_NOTOPERATOR_IDENTIFIER_EQGT = 356
    } ;

    internal enum RuleConstantsCFF : int
    {
        /// <c> <EOL_Closure> ::= EOL </c>
        RULE_EOL_CLOSURE_EOL = 0,
        /// <c> <EOL_Closure> ::= <EOL_Closure> EOL </c>
        RULE_EOL_CLOSURE_EOL2 = 1,
        /// <c> <common_file> ::= <info_section_list> </c>
        RULE_COMMON_FILE = 2,
        /// <c> <info_section_list> ::= <info_section> </c>
        RULE_INFO_SECTION_LIST = 3,
        /// <c> <info_section_list> ::= <info_section> <info_section_list> </c>
        RULE_INFO_SECTION_LIST2 = 4,
        /// <c> <info_section_list> ::= <EOL_Closure> <info_section> </c>
        RULE_INFO_SECTION_LIST3 = 5,
        /// <c> <info_section_list> ::= <EOL_Closure> <info_section> <info_section_list> </c>
        RULE_INFO_SECTION_LIST4 = 6,
        /// <c> <info_section> ::= label <section_expression_list> </c>
        RULE_INFO_SECTION_LABEL = 7,
        /// <c> <section_expression_list> ::= <section_expression> </c>
        RULE_SECTION_EXPRESSION_LIST = 8,
        /// <c> <section_expression_list> ::= <section_expression> <section_expression_list> </c>
        RULE_SECTION_EXPRESSION_LIST2 = 9,
        /// <c> <section_expression> ::= EOL </c>
        RULE_SECTION_EXPRESSION_EOL = 10,
        /// <c> <section_expression> ::= <comment_string> EOL </c>
        RULE_SECTION_EXPRESSION_EOL2 = 11,
        /// <c> <section_expression> ::= <equation> EOL </c>
        RULE_SECTION_EXPRESSION_EOL3 = 12,
        /// <c> <section_expression> ::= <equation> <comment_string> EOL </c>
        RULE_SECTION_EXPRESSION_EOL4 = 13,
        /// <c> <section_expression> ::= <comment_string> </c>
        RULE_SECTION_EXPRESSION = 14,
        /// <c> <section_expression> ::= <equation> </c>
        RULE_SECTION_EXPRESSION2 = 15,
        /// <c> <section_expression> ::= <equation> <comment_string> </c>
        RULE_SECTION_EXPRESSION3 = 16,
        /// <c> <comment_string> ::= &#39;visible_string&#39; </c>
        RULE_COMMENT_STRING_VISIBLE_STRING = 17,
        /// <c> <equation> ::= &#39;visible_string&#39; &#39;=&#39; <value_list> </c>
        RULE_EQUATION_VISIBLE_STRING_EQ = 18,
        /// <c> <equation> ::= &#39;visible_string&#39; &#39;=&#39; </c>
        RULE_EQUATION_VISIBLE_STRING_EQ2 = 19,
        /// <c> <value_list> ::= <value_expression> </c>
        RULE_VALUE_LIST = 20,
        /// <c> <value_list> ::= <value_expression> &#39;,&#39; <value_list> </c>
        RULE_VALUE_LIST_COMMA = 21,
        /// <c> <value_list> ::= <value_list> &#39;,&#39; &#39;\&#39; EOL <value_list> </c>
        RULE_VALUE_LIST_COMMA_BACKSLASH_EOL = 22,
        /// <c> <value_expression> ::= <simple_value_expression> </c>
        RULE_VALUE_EXPRESSION = 23,
        /// <c> <value_expression> ::= <simple_value_expression> &#39;+&#39; <value_expression> </c>
        RULE_VALUE_EXPRESSION_PLUS = 24,
        /// <c> <value_expression> ::= <simple_value_expression> &#39;~&#39; <value_expression> </c>
        RULE_VALUE_EXPRESSION_TILDE = 25,
        /// <c> <value_expression> ::= <simple_value_expression> &#39;,&#39; <value_expression> </c>
        RULE_VALUE_EXPRESSION_COMMA = 26,
        /// <c> <value_expression> ::= <simple_value_expression> &#39;\&#39; EOL &#39;+&#39; <value_expression> </c>
        RULE_VALUE_EXPRESSION_BACKSLASH_EOL_PLUS = 27,
        /// <c> <value_expression> ::= <simple_value_expression> &#39;\&#39; EOL &#39;~&#39; <value_expression> </c>
        RULE_VALUE_EXPRESSION_BACKSLASH_EOL_TILDE = 28,
        /// <c> <value_expression> ::= <simple_value_expression> &#39;\&#39; EOL &#39;,&#39; <value_expression> </c>
        RULE_VALUE_EXPRESSION_BACKSLASH_EOL_COMMA = 29,
        /// <c> <value_expression> ::= <simple_value_expression> &#39;+&#39; &#39;\&#39; EOL <value_expression> </c>
        RULE_VALUE_EXPRESSION_PLUS_BACKSLASH_EOL = 30,
        /// <c> <value_expression> ::= <simple_value_expression> &#39;~&#39; &#39;\&#39; EOL <value_expression> </c>
        RULE_VALUE_EXPRESSION_TILDE_BACKSLASH_EOL = 31,
        /// <c> <value_expression> ::= <simple_value_expression> &#39;,&#39; &#39;\&#39; EOL <value_expression> </c>
        RULE_VALUE_EXPRESSION_COMMA_BACKSLASH_EOL = 32,
        /// <c> <simple_value_expression> ::= &#39;integer_expression&#39; </c>
        RULE_SIMPLE_VALUE_EXPRESSION_INTEGER_EXPRESSION = 33,
        /// <c> <simple_value_expression> ::= &#39;+&#39; &#39;integer_expression&#39; </c>
        RULE_SIMPLE_VALUE_EXPRESSION_PLUS_INTEGER_EXPRESSION = 34,
        /// <c> <simple_value_expression> ::= &#39;-&#39; &#39;integer_expression&#39; </c>
        RULE_SIMPLE_VALUE_EXPRESSION_MINUS_INTEGER_EXPRESSION = 35,
        /// <c> <simple_value_expression> ::= &#39;floating_expression&#39; </c>
        RULE_SIMPLE_VALUE_EXPRESSION_FLOATING_EXPRESSION = 36,
        /// <c> <simple_value_expression> ::= <exponential_expression> </c>
        RULE_SIMPLE_VALUE_EXPRESSION = 37,
        /// <c> <simple_value_expression> ::= <visible_string_expression> </c>
        RULE_SIMPLE_VALUE_EXPRESSION2 = 38,
        /// <c> <simple_value_expression> ::= &#39;+&#39; <visible_string_expression> </c>
        RULE_SIMPLE_VALUE_EXPRESSION_PLUS = 39,
        /// <c> <simple_value_expression> ::= &#39;-&#39; <visible_string_expression> </c>
        RULE_SIMPLE_VALUE_EXPRESSION_MINUS = 40,
        /// <c> <simple_value_expression> ::= &#39;hexadecimal_expression&#39; </c>
        RULE_SIMPLE_VALUE_EXPRESSION_HEXADECIMAL_EXPRESSION = 41,
        /// <c> <simple_value_expression> ::= &#39;Boolean_expression&#39; </c>
        RULE_SIMPLE_VALUE_EXPRESSION_BOOLEAN_EXPRESSION = 42,
        /// <c> <simple_value_expression> ::= &#39;date_expression&#39; </c>
        RULE_SIMPLE_VALUE_EXPRESSION_DATE_EXPRESSION = 43,
        /// <c> <exponential_expression> ::= &#39;integer_expressionE&#39; &#39;integer_expression&#39; </c>
        RULE_EXPONENTIAL_EXPRESSION_INTEGER_EXPRESSIONE_INTEGER_EXPRESSION = 44,
        /// <c> <exponential_expression> ::= &#39;floating_expressionE&#39; &#39;integer_expression&#39; </c>
        RULE_EXPONENTIAL_EXPRESSION_FLOATING_EXPRESSIONE_INTEGER_EXPRESSION = 45,
        /// <c> <exponential_expression> ::= &#39;floating_expressionE&#39; &#39;+&#39; &#39;integer_expression&#39; </c>
        RULE_EXPONENTIAL_EXPRESSION_FLOATING_EXPRESSIONE_PLUS_INTEGER_EXPRESSION = 46,
        /// <c> <exponential_expression> ::= &#39;floating_expressionE&#39; &#39;-&#39; &#39;integer_expression&#39; </c>
        RULE_EXPONENTIAL_EXPRESSION_FLOATING_EXPRESSIONE_MINUS_INTEGER_EXPRESSION = 47,
        /// <c> <exponential_expression> ::= &#39;integer_expressionE&#39; &#39;+&#39; &#39;integer_expression&#39; </c>
        RULE_EXPONENTIAL_EXPRESSION_INTEGER_EXPRESSIONE_PLUS_INTEGER_EXPRESSION = 48,
        /// <c> <exponential_expression> ::= &#39;integer_expressionE&#39; &#39;-&#39; &#39;integer_expression&#39; </c>
        RULE_EXPONENTIAL_EXPRESSION_INTEGER_EXPRESSIONE_MINUS_INTEGER_EXPRESSION = 49,
        /// <c> <visible_string_expression> ::= &#39;visible_string&#39; </c>
        RULE_VISIBLE_STRING_EXPRESSION_VISIBLE_STRING = 50
    } ;

    internal enum SymbolConstants : int
    {
        /// <c> (EOF) </c>
        SYMBOL_EOF = 0,
        /// <c> (Error) </c>
        SYMBOL_ERROR = 1,
        /// <c> (Whitespace) </c>
        SYMBOL_WHITESPACE = 2,
        /// <c> &#39;-&#39; </c>
        SYMBOL_MINUS = 3,
        /// <c> &#39;#&#39; </c>
        SYMBOL_NUM = 4,
        /// <c> &#39;%I&#39; </c>
        SYMBOL_PERCENTI = 5,
        /// <c> &#39;%IB&#39; </c>
        SYMBOL_PERCENTIB = 6,
        /// <c> &#39;%ID&#39; </c>
        SYMBOL_PERCENTID = 7,
        /// <c> &#39;%IL&#39; </c>
        SYMBOL_PERCENTIL = 8,
        /// <c> &#39;%IW&#39; </c>
        SYMBOL_PERCENTIW = 9,
        /// <c> &#39;%IX&#39; </c>
        SYMBOL_PERCENTIX = 10,
        /// <c> &#39;%M&#39; </c>
        SYMBOL_PERCENTM = 11,
        /// <c> &#39;%MB&#39; </c>
        SYMBOL_PERCENTMB = 12,
        /// <c> &#39;%MD&#39; </c>
        SYMBOL_PERCENTMD = 13,
        /// <c> &#39;%ML&#39; </c>
        SYMBOL_PERCENTML = 14,
        /// <c> &#39;%MW&#39; </c>
        SYMBOL_PERCENTMW = 15,
        /// <c> &#39;%MX&#39; </c>
        SYMBOL_PERCENTMX = 16,
        /// <c> &#39;%Q&#39; </c>
        SYMBOL_PERCENTQ = 17,
        /// <c> &#39;%QB&#39; </c>
        SYMBOL_PERCENTQB = 18,
        /// <c> &#39;%QD&#39; </c>
        SYMBOL_PERCENTQD = 19,
        /// <c> &#39;%QL&#39; </c>
        SYMBOL_PERCENTQL = 20,
        /// <c> &#39;%QW&#39; </c>
        SYMBOL_PERCENTQW = 21,
        /// <c> &#39;%QX&#39; </c>
        SYMBOL_PERCENTQX = 22,
        /// <c> &#39;&#38;&#39; </c>
        SYMBOL_AMP = 23,
        /// <c> &#39;&#38;N&#39; </c>
        SYMBOL_AMPN = 24,
        /// <c> &#39;(&#39; </c>
        SYMBOL_LPARAN = 25,
        /// <c> &#39;)&#39; </c>
        SYMBOL_RPARAN = 26,
        /// <c> &#39;,&#39; </c>
        SYMBOL_COMMA = 27,
        /// <c> &#39;.&#39; </c>
        SYMBOL_DOT = 28,
        /// <c> &#39;..&#39; </c>
        SYMBOL_DOTDOT = 29,
        /// <c> &#39;:&#39; </c>
        SYMBOL_COLON = 30,
        /// <c> &#39;:=&#39; </c>
        SYMBOL_COLONEQ = 31,
        /// <c> &#39;;&#39; </c>
        SYMBOL_SEMI = 32,
        /// <c> &#39;[&#39; </c>
        SYMBOL_LBRACKET = 33,
        /// <c> &#39;]&#39; </c>
        SYMBOL_RBRACKET = 34,
        /// <c> &#39;+&#39; </c>
        SYMBOL_PLUS = 35,
        /// <c> &#39;=>&#39; </c>
        SYMBOL_EQGT = 36,
        /// <c> ADD </c>
        SYMBOL_ADD = 37,
        /// <c> AND </c>
        SYMBOL_AND = 38,
        /// <c> ANDN </c>
        SYMBOL_ANDN = 39,
        /// <c> ARRAY </c>
        SYMBOL_ARRAY = 40,
        /// <c> AT </c>
        SYMBOL_AT = 41,
        /// <c> &#39;AT%I*&#39; </c>
        SYMBOL_ATPERCENTITIMES = 42,
        /// <c> &#39;AT%M*&#39; </c>
        SYMBOL_ATPERCENTMTIMES = 43,
        /// <c> &#39;AT%Q*&#39; </c>
        SYMBOL_ATPERCENTQTIMES = 44,
        /// <c> &#39;binary_integer&#39; </c>
        SYMBOL_BINARY_INTEGER = 45,
        /// <c> &#39;bit_string_literal&#39; </c>
        SYMBOL_BIT_STRING_LITERAL = 46,
        /// <c> BOOL </c>
        SYMBOL_BOOL = 47,
        /// <c> &#39;boolean_literal&#39; </c>
        SYMBOL_BOOLEAN_LITERAL = 48,
        /// <c> BYTE </c>
        SYMBOL_BYTE = 49,
        /// <c> CAL </c>
        SYMBOL_CAL = 50,
        /// <c> CALC </c>
        SYMBOL_CALC = 51,
        /// <c> CALCN </c>
        SYMBOL_CALCN = 52,
        /// <c> CD </c>
        SYMBOL_CD = 53,
        /// <c> CLK </c>
        SYMBOL_CLK = 54,
        /// <c> CONSTANT </c>
        SYMBOL_CONSTANT = 55,
        /// <c> CU </c>
        SYMBOL_CU = 56,
        /// <c> &#39;D#&#39; </c>
        SYMBOL_DNUM = 57,
        /// <c> DATE </c>
        SYMBOL_DATE = 58,
        /// <c> &#39;DATE#&#39; </c>
        SYMBOL_DATENUM = 59,
        /// <c> &#39;DATE_AND_TIME&#39; </c>
        SYMBOL_DATE_AND_TIME = 60,
        /// <c> &#39;DATE_AND_TIME#&#39; </c>
        SYMBOL_DATE_AND_TIMENUM = 61,
        /// <c> DINT </c>
        SYMBOL_DINT = 62,
        /// <c> DIV </c>
        SYMBOL_DIV = 63,
        /// <c> dof </c>
        SYMBOL_DOF = 64,
        /// <c> &#39;double_byte_character_string&#39; </c>
        SYMBOL_DOUBLE_BYTE_CHARACTER_STRING = 65,
        /// <c> DT </c>
        SYMBOL_DT = 66,
        /// <c> &#39;DT#&#39; </c>
        SYMBOL_DTNUM = 67,
        /// <c> DWORD </c>
        SYMBOL_DWORD = 68,
        /// <c> e </c>
        SYMBOL_E = 69,
        /// <c> &#39;END_FUNCTION&#39; </c>
        SYMBOL_END_FUNCTION = 70,
        /// <c> &#39;END_FUNCTION_BLOCK&#39; </c>
        SYMBOL_END_FUNCTION_BLOCK = 71,
        /// <c> &#39;END_PROGRAM&#39; </c>
        SYMBOL_END_PROGRAM = 72,
        /// <c> &#39;END_STRUCT&#39; </c>
        SYMBOL_END_STRUCT = 73,
        /// <c> &#39;END_TYPE&#39; </c>
        SYMBOL_END_TYPE = 74,
        /// <c> &#39;END_VAR&#39; </c>
        SYMBOL_END_VAR = 75,
        /// <c> &#39;EOL_Clusure&#39; </c>
        SYMBOL_EOL_CLUSURE = 76,
        /// <c> EQ </c>
        SYMBOL_EQ = 77,
        /// <c> &#39;F_EDGE&#39; </c>
        SYMBOL_F_EDGE = 78,
        /// <c> Float </c>
        SYMBOL_FLOAT = 79,
        /// <c> floatd </c>
        SYMBOL_FLOATD = 80,
        /// <c> floatdu </c>
        SYMBOL_FLOATDU = 81,
        /// <c> floath </c>
        SYMBOL_FLOATH = 82,
        /// <c> floathu </c>
        SYMBOL_FLOATHU = 83,
        /// <c> floatm </c>
        SYMBOL_FLOATM = 84,
        /// <c> floatms </c>
        SYMBOL_FLOATMS = 85,
        /// <c> floatmu </c>
        SYMBOL_FLOATMU = 86,
        /// <c> floats </c>
        SYMBOL_FLOATS = 87,
        /// <c> floatsu </c>
        SYMBOL_FLOATSU = 88,
        /// <c> FUNCTION </c>
        SYMBOL_FUNCTION = 89,
        /// <c> &#39;FUNCTION_BLOCK&#39; </c>
        SYMBOL_FUNCTION_BLOCK = 90,
        /// <c> GE </c>
        SYMBOL_GE = 91,
        /// <c> GT </c>
        SYMBOL_GT = 92,
        /// <c> &#39;hex_integer&#39; </c>
        SYMBOL_HEX_INTEGER = 93,
        /// <c> identifier </c>
        SYMBOL_IDENTIFIER = 94,
        /// <c> identifierNumSign </c>
        SYMBOL_IDENTIFIERNUMSIGN = 95,
        /// <c> IN </c>
        SYMBOL_IN = 96,
        /// <c> INT </c>
        SYMBOL_INT = 97,
        /// <c> integer </c>
        SYMBOL_INTEGER = 98,
        /// <c> integerd </c>
        SYMBOL_INTEGERD = 99,
        /// <c> integerdu </c>
        SYMBOL_INTEGERDU = 100,
        /// <c> integerh </c>
        SYMBOL_INTEGERH = 101,
        /// <c> integerhu </c>
        SYMBOL_INTEGERHU = 102,
        /// <c> integerm </c>
        SYMBOL_INTEGERM = 103,
        /// <c> integerms </c>
        SYMBOL_INTEGERMS = 104,
        /// <c> integermu </c>
        SYMBOL_INTEGERMU = 105,
        /// <c> integers </c>
        SYMBOL_INTEGERS = 106,
        /// <c> integersu </c>
        SYMBOL_INTEGERSU = 107,
        /// <c> JMP </c>
        SYMBOL_JMP = 108,
        /// <c> JMPC </c>
        SYMBOL_JMPC = 109,
        /// <c> JMPCN </c>
        SYMBOL_JMPCN = 110,
        /// <c> LD </c>
        SYMBOL_LD = 111,
        /// <c> LDN </c>
        SYMBOL_LDN = 112,
        /// <c> LE </c>
        SYMBOL_LE = 113,
        /// <c> LINT </c>
        SYMBOL_LINT = 114,
        /// <c> LT </c>
        SYMBOL_LT = 115,
        /// <c> LWORD </c>
        SYMBOL_LWORD = 116,
        /// <c> MOD </c>
        SYMBOL_MOD = 117,
        /// <c> MUL </c>
        SYMBOL_MUL = 118,
        /// <c> NE </c>
        SYMBOL_NE = 119,
        /// <c> &#39;NON_RETAIN&#39; </c>
        SYMBOL_NON_RETAIN = 120,
        /// <c> &#39;non_retentive_var_declarations&#39; </c>
        SYMBOL_NON_RETENTIVE_VAR_DECLARATIONS = 121,
        /// <c> NOT </c>
        SYMBOL_NOT = 122,
        /// <c> &#39;octal_integer&#39; </c>
        SYMBOL_OCTAL_INTEGER = 123,
        /// <c> OR </c>
        SYMBOL_OR = 124,
        /// <c> ORN </c>
        SYMBOL_ORN = 125,
        /// <c> PROGRAM </c>
        SYMBOL_PROGRAM = 126,
        /// <c> PT </c>
        SYMBOL_PT = 127,
        /// <c> PV </c>
        SYMBOL_PV = 128,
        /// <c> R </c>
        SYMBOL_R = 129,
        /// <c> &#39;R_EDGE&#39; </c>
        SYMBOL_R_EDGE = 130,
        /// <c> &#39;R1&#39; </c>
        SYMBOL_R1 = 131,
        /// <c> &#39;READ_ONLY&#39; </c>
        SYMBOL_READ_ONLY = 132,
        /// <c> &#39;READ_WRITE&#39; </c>
        SYMBOL_READ_WRITE = 133,
        /// <c> &#39;real_type_name&#39; </c>
        SYMBOL_REAL_TYPE_NAME = 134,
        /// <c> RET </c>
        SYMBOL_RET = 135,
        /// <c> RETAIN </c>
        SYMBOL_RETAIN = 136,
        /// <c> RETC </c>
        SYMBOL_RETC = 137,
        /// <c> RETCN </c>
        SYMBOL_RETCN = 138,
        /// <c> S </c>
        SYMBOL_S = 139,
        /// <c> &#39;S1&#39; </c>
        SYMBOL_S1 = 140,
        /// <c> &#39;single_byte_character_string&#39; </c>
        SYMBOL_SINGLE_BYTE_CHARACTER_STRING = 141,
        /// <c> SINT </c>
        SYMBOL_SINT = 142,
        /// <c> ST </c>
        SYMBOL_ST = 143,
        /// <c> STN </c>
        SYMBOL_STN = 144,
        /// <c> STRING </c>
        SYMBOL_STRING = 145,
        /// <c> STRUCT </c>
        SYMBOL_STRUCT = 146,
        /// <c> SUB </c>
        SYMBOL_SUB = 147,
        /// <c> &#39;T#&#39; </c>
        SYMBOL_TNUM = 148,
        /// <c> &#39;T#-&#39; </c>
        SYMBOL_TNUMMINUS = 149,
        /// <c> TIME </c>
        SYMBOL_TIME = 150,
        /// <c> &#39;TIME#&#39; </c>
        SYMBOL_TIMENUM = 151,
        /// <c> &#39;TIME#-&#39; </c>
        SYMBOL_TIMENUMMINUS = 152,
        /// <c> &#39;TIME_OF_DAY&#39; </c>
        SYMBOL_TIME_OF_DAY = 153,
        /// <c> &#39;TIME_OF_DAY#&#39; </c>
        SYMBOL_TIME_OF_DAYNUM = 154,
        /// <c> TOD </c>
        SYMBOL_TOD = 155,
        /// <c> &#39;TOD#&#39; </c>
        SYMBOL_TODNUM = 156,
        /// <c> TYPE </c>
        SYMBOL_TYPE = 157,
        /// <c> UDINT </c>
        SYMBOL_UDINT = 158,
        /// <c> UINT </c>
        SYMBOL_UINT = 159,
        /// <c> ULINT </c>
        SYMBOL_ULINT = 160,
        /// <c> USINT </c>
        SYMBOL_USINT = 161,
        /// <c> VAR </c>
        SYMBOL_VAR = 162,
        /// <c> &#39;VAR_ACCESS&#39; </c>
        SYMBOL_VAR_ACCESS = 163,
        /// <c> &#39;VAR_EXTERNAL&#39; </c>
        SYMBOL_VAR_EXTERNAL = 164,
        /// <c> &#39;VAR_IN_OUT&#39; </c>
        SYMBOL_VAR_IN_OUT = 165,
        /// <c> &#39;VAR_INPUT&#39; </c>
        SYMBOL_VAR_INPUT = 166,
        /// <c> &#39;VAR_OUTPUT&#39; </c>
        SYMBOL_VAR_OUTPUT = 167,
        /// <c> &#39;VAR_TEMP&#39; </c>
        SYMBOL_VAR_TEMP = 168,
        /// <c> WORD </c>
        SYMBOL_WORD = 169,
        /// <c> WSTRING </c>
        SYMBOL_WSTRING = 170,
        /// <c> XOR </c>
        SYMBOL_XOR = 171,
        /// <c> XORN </c>
        SYMBOL_XORN = 172,
        /// <c> <access_name> </c>
        SYMBOL_ACCESS_NAME = 173,
        /// <c> <array_initial_element> </c>
        SYMBOL_ARRAY_INITIAL_ELEMENT = 174,
        /// <c> <array_initial_elements> </c>
        SYMBOL_ARRAY_INITIAL_ELEMENTS = 175,
        /// <c> <array_initial_elementsList> </c>
        SYMBOL_ARRAY_INITIAL_ELEMENTSLIST = 176,
        /// <c> <array_initialization> </c>
        SYMBOL_ARRAY_INITIALIZATION = 177,
        /// <c> <array_variable> </c>
        SYMBOL_ARRAY_VARIABLE = 178,
        /// <c> <bit_string_type_name> </c>
        SYMBOL_BIT_STRING_TYPE_NAME = 179,
        /// <c> <character_string> </c>
        SYMBOL_CHARACTER_STRING = 180,
        /// <c> <constant> </c>
        SYMBOL_CONSTANT2 = 181,
        /// <c> <data_type_declaration> </c>
        SYMBOL_DATA_TYPE_DECLARATION = 182,
        /// <c> <date> </c>
        SYMBOL_DATE2 = 183,
        /// <c> <date_and_time> </c>
        SYMBOL_DATE_AND_TIME2 = 184,
        /// <c> <date_literal> </c>
        SYMBOL_DATE_LITERAL = 185,
        /// <c> <date_type_name> </c>
        SYMBOL_DATE_TYPE_NAME = 186,
        /// <c> <day> </c>
        SYMBOL_DAY = 187,
        /// <c> <day_hour> </c>
        SYMBOL_DAY_HOUR = 188,
        /// <c> <day_minute> </c>
        SYMBOL_DAY_MINUTE = 189,
        /// <c> <day_second> </c>
        SYMBOL_DAY_SECOND = 190,
        /// <c> <days> </c>
        SYMBOL_DAYS = 191,
        /// <c> <daytime> </c>
        SYMBOL_DAYTIME = 192,
        /// <c> <derived_function_block_name> </c>
        SYMBOL_DERIVED_FUNCTION_BLOCK_NAME = 193,
        /// <c> <direct_variable> </c>
        SYMBOL_DIRECT_VARIABLE = 194,
        /// <c> <direction> </c>
        SYMBOL_DIRECTION = 195,
        /// <c> <duration> </c>
        SYMBOL_DURATION = 196,
        /// <c> <edge_declaration> </c>
        SYMBOL_EDGE_DECLARATION = 197,
        /// <c> <elementary_type_name> </c>
        SYMBOL_ELEMENTARY_TYPE_NAME = 198,
        /// <c> <enumerated_value> </c>
        SYMBOL_ENUMERATED_VALUE = 199,
        /// <c> <enumerated_values> </c>
        SYMBOL_ENUMERATED_VALUES = 200,
        /// <c> <external_var_declarations> </c>
        SYMBOL_EXTERNAL_VAR_DECLARATIONS = 201,
        /// <c> <func_decls> </c>
        SYMBOL_FUNC_DECLS = 202,
        /// <c> <function_block_body> </c>
        SYMBOL_FUNCTION_BLOCK_BODY = 203,
        /// <c> <function_block_declaration> </c>
        SYMBOL_FUNCTION_BLOCK_DECLARATION = 204,
        /// <c> <function_block_var_declarations> </c>
        SYMBOL_FUNCTION_BLOCK_VAR_DECLARATIONS = 205,
        /// <c> <function_body> </c>
        SYMBOL_FUNCTION_BODY = 206,
        /// <c> <function_declaration> </c>
        SYMBOL_FUNCTION_DECLARATION = 207,
        /// <c> <function_var_decls> </c>
        SYMBOL_FUNCTION_VAR_DECLS = 208,
        /// <c> <hours> </c>
        SYMBOL_HOURS = 209,
        /// <c> <il_assign_operator> </c>
        SYMBOL_IL_ASSIGN_OPERATOR = 210,
        /// <c> <il_assign_out_operator> </c>
        SYMBOL_IL_ASSIGN_OUT_OPERATOR = 211,
        /// <c> <il_call_operator> </c>
        SYMBOL_IL_CALL_OPERATOR = 212,
        /// <c> <il_expr_operator> </c>
        SYMBOL_IL_EXPR_OPERATOR = 213,
        /// <c> <il_expression> </c>
        SYMBOL_IL_EXPRESSION = 214,
        /// <c> <il_fb_call> </c>
        SYMBOL_IL_FB_CALL = 215,
        /// <c> <il_formal_funct_call> </c>
        SYMBOL_IL_FORMAL_FUNCT_CALL = 216,
        /// <c> <Il_instruction> </c>
        SYMBOL_Il_instruction = 217,
        /// <c> <il_jump_operation> </c>
        SYMBOL_IL_JUMP_OPERATION = 218,
        /// <c> <il_jump_operator> </c>
        SYMBOL_IL_JUMP_OPERATOR = 219,
        /// <c> <il_operand> </c>
        SYMBOL_IL_OPERAND = 220,
        /// <c> <il_operand_list> </c>
        SYMBOL_IL_OPERAND_LIST = 221,
        /// <c> <il_param_assignment> </c>
        SYMBOL_IL_PARAM_ASSIGNMENT = 222,
        /// <c> <il_param_instruction> </c>
        SYMBOL_IL_PARAM_INSTRUCTION = 223,
        /// <c> <il_param_instructions> </c>
        SYMBOL_IL_PARAM_INSTRUCTIONS = 224,
        /// <c> <il_param_last_instruction> </c>
        SYMBOL_IL_PARAM_LAST_INSTRUCTION = 225,
        /// <c> <il_param_list> </c>
        SYMBOL_IL_PARAM_LIST = 226,
        /// <c> <il_param_out_assignment> </c>
        SYMBOL_IL_PARAM_OUT_ASSIGNMENT = 227,
        /// <c> <il_return_operator> </c>
        SYMBOL_IL_RETURN_OPERATOR = 228,
        /// <c> <il_simple_instruction> </c>
        SYMBOL_IL_SIMPLE_INSTRUCTION = 229,
        /// <c> <il_simple_operation> </c>
        SYMBOL_IL_SIMPLE_OPERATION = 230,
        /// <c> <il_simple_operator> </c>
        SYMBOL_IL_SIMPLE_OPERATOR = 231,
        /// <c> <incompl_located_var_decl> </c>
        SYMBOL_INCOMPL_LOCATED_VAR_DECL = 232,
        /// <c> <incompl_located_var_declarations> </c>
        SYMBOL_INCOMPL_LOCATED_VAR_DECLARATIONS = 233,
        /// <c> <incompl_located_var_decls> </c>
        SYMBOL_INCOMPL_LOCATED_VAR_DECLS = 234,
        /// <c> <incompl_location> </c>
        SYMBOL_INCOMPL_LOCATION = 235,
        /// <c> <input_declaration> </c>
        SYMBOL_INPUT_DECLARATION = 236,
        /// <c> <input_declarationlist> </c>
        SYMBOL_INPUT_DECLARATIONLIST = 237,
        /// <c> <input_declarations> </c>
        SYMBOL_INPUT_DECLARATIONS = 238,
        /// <c> <input_output_declarations> </c>
        SYMBOL_INPUT_OUTPUT_DECLARATIONS = 239,
        /// <c> <instruction_list> </c>
        SYMBOL_INSTRUCTION_LIST = 240,
        /// <c> <integer_literal> </c>
        SYMBOL_INTEGER_LITERAL = 241,
        /// <c> <integer_type_name> </c>
        SYMBOL_INTEGER_TYPE_NAME = 242,
        /// <c> <integers> </c>
        SYMBOL_INTEGERS2 = 243,
        /// <c> <interval> </c>
        SYMBOL_INTERVAL = 244,
        /// <c> <io_var_declarations> </c>
        SYMBOL_IO_VAR_DECLARATIONS = 245,
        /// <c> <label> </c>
        SYMBOL_LABEL = 246,
        /// <c> <located_var_decl> </c>
        SYMBOL_LOCATED_VAR_DECL = 247,
        /// <c> <located_var_declarations> </c>
        SYMBOL_LOCATED_VAR_DECLARATIONS = 248,
        /// <c> <located_var_decls> </c>
        SYMBOL_LOCATED_VAR_DECLS = 249,
        /// <c> <location> </c>
        SYMBOL_LOCATION = 250,
        /// <c> <location_size_prefix> </c>
        SYMBOL_LOCATION_SIZE_PREFIX = 251,
        /// <c> <milliseconds> </c>
        SYMBOL_MILLISECONDS = 252,
        /// <c> <minutes> </c>
        SYMBOL_MINUTES = 253,
        /// <c> <month> </c>
        SYMBOL_MONTH = 254,
        /// <c> <multi_element_variable> </c>
        SYMBOL_MULTI_ELEMENT_VARIABLE = 255,
        /// <c> <non_generic_type_name> </c>
        SYMBOL_NON_GENERIC_TYPE_NAME = 256,
        /// <c> <numeric_literal> </c>
        SYMBOL_NUMERIC_LITERAL = 257,
        /// <c> <numeric_type_name> </c>
        SYMBOL_NUMERIC_TYPE_NAME = 258,
        /// <c> <of> </c>
        SYMBOL_OF = 259,
        /// <c> <other_var_declarations> </c>
        SYMBOL_OTHER_VAR_DECLARATIONS = 260,
        /// <c> <output_declarations> </c>
        SYMBOL_OUTPUT_DECLARATIONS = 261,
        /// <c> <Program> </c>
        SYMBOL_PROGRAM2 = 262,
        /// <c> <program_access_decl> </c>
        SYMBOL_PROGRAM_ACCESS_DECL = 263,
        /// <c> <program_access_declClosure> </c>
        SYMBOL_PROGRAM_ACCESS_DECLCLOSURE = 264,
        /// <c> <program_access_decls> </c>
        SYMBOL_PROGRAM_ACCESS_DECLS = 265,
        /// <c> <program_declaration> </c>
        SYMBOL_PROGRAM_DECLARATION = 266,
        /// <c> <program_type_name> </c>
        SYMBOL_PROGRAM_TYPE_NAME = 267,
        /// <c> <Program_var_declaration> </c>
        SYMBOL_PROGRAM_VAR_DECLARATION = 268,
        /// <c> <Program_var_declarations> </c>
        SYMBOL_PROGRAM_VAR_DECLARATIONS = 269,
        /// <c> <real_literal> </c>
        SYMBOL_REAL_LITERAL = 270,
        /// <c> <retentive_var_declarations> </c>
        SYMBOL_RETENTIVE_VAR_DECLARATIONS = 271,
        /// <c> <seconds> </c>
        SYMBOL_SECONDS = 272,
        /// <c> <signed_integer> </c>
        SYMBOL_SIGNED_INTEGER = 273,
        /// <c> <signed_integer_type_name> </c>
        SYMBOL_SIGNED_INTEGER_TYPE_NAME = 274,
        /// <c> <simple_instr_list> </c>
        SYMBOL_SIMPLE_INSTR_LIST = 275,
        /// <c> <structure_element_declaration> </c>
        SYMBOL_STRUCTURE_ELEMENT_DECLARATION = 276,
        /// <c> <structure_element_declarations> </c>
        SYMBOL_STRUCTURE_ELEMENT_DECLARATIONS = 277,
        /// <c> <structure_element_initialization> </c>
        SYMBOL_STRUCTURE_ELEMENT_INITIALIZATION = 278,
        /// <c> <structure_element_initializations> </c>
        SYMBOL_STRUCTURE_ELEMENT_INITIALIZATIONS = 279,
        /// <c> <structure_element_name> </c>
        SYMBOL_STRUCTURE_ELEMENT_NAME = 280,
        /// <c> <structure_initialization> </c>
        SYMBOL_STRUCTURE_INITIALIZATION = 281,
        /// <c> <structured_variable> </c>
        SYMBOL_STRUCTURED_VARIABLE = 282,
        /// <c> <subrange> </c>
        SYMBOL_SUBRANGE = 283,
        /// <c> <subranges> </c>
        SYMBOL_SUBRANGES = 284,
        /// <c> <subscript> </c>
        SYMBOL_SUBSCRIPT = 285,
        /// <c> <subscript_list> </c>
        SYMBOL_SUBSCRIPT_LIST = 286,
        /// <c> <subscripted_variable> </c>
        SYMBOL_SUBSCRIPTED_VARIABLE = 287,
        /// <c> <subscripts> </c>
        SYMBOL_SUBSCRIPTS = 288,
        /// <c> <symbolic_variable> </c>
        SYMBOL_SYMBOLIC_VARIABLE = 289,
        /// <c> <temp_var_declList> </c>
        SYMBOL_TEMP_VAR_DECLLIST = 290,
        /// <c> <temp_var_decls> </c>
        SYMBOL_TEMP_VAR_DECLS = 291,
        /// <c> <time_literal> </c>
        SYMBOL_TIME_LITERAL = 292,
        /// <c> <time_of_day> </c>
        SYMBOL_TIME_OF_DAY2 = 293,
        /// <c> <Il_fb_arguments> </c>
        SYMBOL_TMP_IL_FB_CALL = 294,
        /// <c> <type_declarations> </c>
        SYMBOL_TYPE_DECLARATIONS = 295,
        /// <c> <type_init_decl> </c>
        SYMBOL_TYPE_INIT_DECL = 296,
        /// <c> <type_initialization> </c>
        SYMBOL_TYPE_INITIALIZATION = 297,
        /// <c> <type_spec_init> </c>
        SYMBOL_TYPE_SPEC_INIT = 298,
        /// <c> <type_specification> </c>
        SYMBOL_TYPE_SPECIFICATION = 299,
        /// <c> <unsigned_integer_type_name> </c>
        SYMBOL_UNSIGNED_INTEGER_TYPE_NAME = 300,
        /// <c> <var_declarations> </c>
        SYMBOL_VAR_DECLARATIONS = 301,
        /// <c> <var_init_decl> </c>
        SYMBOL_VAR_INIT_DECL = 302,
        /// <c> <var_init_decls> </c>
        SYMBOL_VAR_INIT_DECLS = 303,
        /// <c> <var_initialization> </c>
        SYMBOL_VAR_INITIALIZATION = 304,
        /// <c> <var_list> </c>
        SYMBOL_VAR_LIST = 305,
        /// <c> <var_spec_init> </c>
        SYMBOL_VAR_SPEC_INIT = 306,
        /// <c> <var_specification> </c>
        SYMBOL_VAR_SPECIFICATION = 307,
        /// <c> <variable> </c>
        SYMBOL_VARIABLE = 308,
        /// <c> <year> </c>
        SYMBOL_YEAR = 309
    } ;

    public class TypeDefsGeneral
    {
        public static string GRAMMER_FILE_NAME = "STParser.cgt";
        public static bool IsLanguageST = true;

        public static bool IsSubsetOf(FbdElementCollection superSet, List<FbdElement> subSet)
        {
            foreach (var elem in subSet)
                if (!subSet.Contains(elem))
                    return false;
            return true;
        }
        public static string RemoveUnderLine(string str)
        {
            string res = "";
            for (int i = 0; i <= str.Length - 1; i++)
                if (str[i] != '_')
                    res = res + str[i];
            return res;
        }

        public static long BinaryIntString2Integer(string BinaryIntString)
        {
            string s = BinaryIntString.Substring(2, BinaryIntString.Length - 2);
            return Convert.ToInt64(s, 2);
        }

        public static long HexIntString2Integer(string HexIntString)
        {
            string s = HexIntString.Substring(2, HexIntString.Length - 2);
            return Convert.ToInt64(s, 8);
        }

        public static long OctIntString2Integer(string OctIntString)
        {
            string s = OctIntString.Substring(2, OctIntString.Length - 2);
            return Convert.ToInt64(s, 16);
        }

        public static string GetAnyIntType(string anyIntText)
        {
            // ULINT from                          0 to 18,446,744,073,709,551,615
            // LINT  from -9,223,372,036,854,775,808 to  9,223,372,036,854,775,807
            // UDINT from                          0 to              4,294,967,295
            // DINT  from             -2,147,483,648 to              2,147,483,647
            // UINT  from                          0 to                     65,535
            // INT   from                     -32768 to                     32,767
            // USINT from                          0 to                        255
            // SINT  from                       -128 to                        127

            var tmpValue = Decimal.Parse(anyIntText);
            if ((tmpValue > 18446744073709551615) || (tmpValue < -9223372036854775808))
            {
                return "ANY_INT";
            }
            if ((tmpValue > 9223372036854775807))
            {
                return "ULINT";
            }
            if ((tmpValue > 4294967295) || (tmpValue < -2147483648))
            {
                return "LINT";
            }
            if ((tmpValue > 2147483647))
            {
                return "UDINT";
            }
            if ((tmpValue > 65535) || (tmpValue < -32768))
            {
                return "DINT";
            }
            if ((tmpValue > 32767))
            {
                return "UINT";
            }
            if ((tmpValue > 255) || (tmpValue < -128))
            {
                return "INT";
            }
            if ((tmpValue > 127))
            {
                return "USINT";
            }
            return "SINT";
        }
    }

    public enum PassMethod
    {
        ByValue,
        ByReference
    }

    public enum VariableType
    {
        Primitive,
        PrimitiveArray,
        Structure,
        StructureArray
    }

    public enum PrimitiveType
    {
        Boolean,
        Integer,
        Real,
        Character,
        Void
    }

    public enum BinaryOperatorType
    {
        None,
        And,
        Or,
        Xor
    }

    public enum UnaryOperatorType
    {
        None,
        Positive,
        Negative,
        Not,
        Indexer
    }



    public class Type
    {
        public bool IsRef;


        public string name;


        public PrimitiveType PrimitiveType = PrimitiveType.Void;


        public VariableType VariableType = VariableType.Primitive;


        public Type(PrimitiveType primitiveType)
        {
            VariableType = VariableType.Primitive;
            PrimitiveType = primitiveType;
        }


        public Type(string pName)
        {
            VariableType = VariableType.Structure;
            name = pName;
        }

        private Type()
        {
        }


        public System.Type ToSystemType()
        {
            if (!IsRef)
            {
                if (VariableType == VariableType.Primitive)
                {
                    if (PrimitiveType == PrimitiveType.Integer)
                        return typeof(int);
                    if (PrimitiveType == PrimitiveType.Boolean)
                        return typeof(bool);
                    if (PrimitiveType == PrimitiveType.Character)
                        return typeof(char);
                    if (PrimitiveType == PrimitiveType.Real)
                        return typeof(float);
                    if (PrimitiveType == PrimitiveType.Void)
                        return typeof(void);
                }
                else if (VariableType == VariableType.PrimitiveArray)
                {
                    if (PrimitiveType == PrimitiveType.Integer)
                        return typeof(int[]);
                    if (PrimitiveType == PrimitiveType.Boolean)
                        return typeof(bool[]);
                    if (PrimitiveType == PrimitiveType.Character)
                        return typeof(char[]);
                    if (PrimitiveType == PrimitiveType.Real)
                        return typeof(float[]);
                }
            }
            else
            {
                if (VariableType == VariableType.Primitive)
                {
                    if (PrimitiveType == PrimitiveType.Integer)
                        return System.Type.GetType("System.Int32&");
                    return typeof(void);
                }
                if (VariableType == VariableType.PrimitiveArray)
                {
                    if (PrimitiveType == PrimitiveType.Integer)
                        return System.Type.GetType("System.Int32[]&");
                    return typeof(void);
                }
            }
            return null;
        }

        // Hidden default constructor.


        public static Type CreateArrayFromType(Type type)
        {
            if (type.VariableType == VariableType.Primitive)
                type.VariableType = VariableType.PrimitiveArray;
            else if (type.VariableType == VariableType.Structure)
                type.VariableType = VariableType.StructureArray;
            return type;
        }
    }

    public enum StatementType
    {
        NIL,
        assignment_statement,
        subprogram_control_statement,
        selection_statement,
        iteration_statement
    }

    public enum CaseValueType
    {
        subrange,
        signed_integer,
        enumerated_value
    }

    public enum CaseExpressionType
    {
        Numeric,
        Enumerated
    }

    public enum ElementType
    {
        Collection,
        Expression
    }

    //public enum POUType  
    //{
    //    None,
    //    Program, 
    //    FunctionBlock, 
    //    Function
    //}
    /// <summary>
    /// Describes an argument.
    /// </summary>
    public enum DirectVarLocation
    {
        None,
        I,
        Q,
        M
    }

    public enum DirectVarSize
    {

        None,

        NIL,

        X,

        B,

        W,

        D,

        L
    }


    public enum ExpressionType
    {
        XOrExpression,
        OrExpression,
        AndExpression,
        ComparisionExpression, //Include Equ
        AddExpression,
        MultiplyExpression,
        PowerExpression,
        BinaryExpression,
        UnaryExpression
    }


    public enum Var_specificationType
    {
        None,
        Simple, //type_name 
        Subrange, //type_name_subrange
        Enumerated, //enumerated_values
        ARRAY,
        STRUCT,
        STRING,
        STRING_integer,
        WSTRING,
        WSTRING_integer
    }

    public enum NewCardTypeEnum
    {
            DI530, //  (DI150)";
            DI522, //  (DI240)";
            DO580, //  (DO150)";
            DO571, //  (DO240)";
            AI621, //  (AI430)";
            //AI621, //  (AI440)";
            AI622, //  (AI230)";
            AI623, //  (AI330)";
            AO672, //  (AO230)";
            AO673, //  (AO330)";
            MPU422, //(MPU102)";
            MPU432, //(MPU202)";
    
    }
}
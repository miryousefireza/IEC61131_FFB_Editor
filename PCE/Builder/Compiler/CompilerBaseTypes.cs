using System.Collections;

namespace DXS.PCE.Builder.Compiler
{
    public class TStackElement
    {
        public int Column;
        public int Position;
        public int Row;
    }

    public class TToken
    {
        public ArrayList FElements = null;
        public TKind Kind;
        public string StorageType = null;
        public string Text = null;
        //Constructor  Create()
        public TToken()
        {
            FElements = new ArrayList();
        }

        public ArrayList Elements
        {
            get { return FElements; }
        }

        public void Destroy()
        {
            int i = 0;
            for (i = 0; i <= Elements.Count - 1; i ++)
            {
                // Unsupported property or method: 'Free'
                FElements[i] = null;
            }
            // Unsupported statement: 'Inherited' 
        }

        public TToken getElement(int Index)
        {
            TToken result = null;
            result = (TToken) FElements[Index];
            return result;
        }

        public void addElement(TToken AToken)
        {
            FElements.Add(AToken);
        }

        public void clearElements()
        {
            FElements.Clear();
        }
    }

    public enum TKind
    {
        _UNKNOWN,
        _letter,
        _digit,
        _octal_digit,
        _hex_digit,
        _identifier,
        _constant,
        _numeric_literal,
        _integer_literal,
        _signed_integer,
        _integer,
        _binary_integer,
        _bit,
        _octal_integer,
        _hex_integer,
        _real_literal,
        _exponent,
        _character_string,
        _character_representation,
        _time_literal,
        _duration,
        _interval,
        _days,
        _fixed_point,
        _hours,
        _minutes,
        _seconds,
        _milliseconds,
        _time_of_day,
        _daytime,
        _day_hour,
        _day_minute,
        _day_second,
        _date,
        _date_literal,
        _year,
        _month,
        _day,
        _date_and_time,
        _data_type_name,
        _non_generic_type_name,
        _elementary_type_name,
        _numeric_type_name,
        _integer_type_name,
        _signed_integer_type_name,
        _unsigned_integer_type_name,
        _real_type_name,
        _date_type_name,
        _bit_string_type_name,
        _generic_type_name,
        _derived_type_name,
        _single_element_type_name,
        _simple_type_name,
        _subrange_type_name,
        _enumerated_type_name,
        _array_type_name,
        _structure_type_name,
        _data_type_declaration,
        _type_declaration,
        _single_element_type_declaration,
        _simple_type_declaration,
        _simple_spec_init,
        _simple_specification,
        _subrange_type_declaration,
        _subrange_spec_init,
        _subrange_specification,
        _subrange,
        _enumerated_type_declaration,
        _enumerated_spec_init,
        _enumerated_specification,
        _enumerated_value,
        _array_type_declaration,
        _array_spec_init,
        _array_specification,
        _array_initialization,
        _array_initial_elements,
        _array_initial_element,
        _structure_type_declaration,
        _structure_specification,
        _initialize_structure,
        _structure_declaration,
        _structure_element_declaration,
        _structure_element_name,
        _structure_initialization,
        _structure_element_initialization,
        _variable,
        _symbolic_variable,
        _variable_name,
        _direct_variable,
        _location_prefix,
        _size_prefix,
        _multi_element_variable,
        _array_variable,
        _subscripted_variable,
        _subscript_list,
        _subscript,
        _structured_variable,
        _record_variable,
        _field_selector,
        _function_name,
        _standard_function_name,
        _derived_function_name,
        _expression,
        _xor_expression,
        _and_expression,
        _comparison,
        _comparison_operator,
        _add_expression,
        _add_operator,
        _term,
        _multiply_operator,
        _power_expression,
        _unary_expression,
        _unary_operator,
        _primary_expression,
        _st_function_inputs,
        _st_function_input,
        _boolean_constant,
        LastKind,
    }

    public enum TErrorCode
    {
        NO_ERROR,
        ERROR_EXPRESSION_EXPECTED,
        ERROR_BIT_EXPRESSION_EXPECTED,
        ERROR_TYPE_MISMATCH,
        ERROR_NUMERIC_EXPRESSION_EXPECTED,
        ERROR_NUMERIC_OR_TIME_EXPRESSION_EXPECTED,
        ERROR_FUNCTION_NOT_DEFINED,
        ERROR_CLOSE_PARENTHESIS_EXPECTED,
        ERROR_TOO_MANY_PARAMETERS,
        ERROR_NOT_ENOUGH_PARAMETERS,
        ERROR_INPUT_PARAMETER_NAME_DOES_NOT_MATCH,
        ERROR_INPUT_PARAMETER_TYPE_DOES_NOT_MATCH,
        ERROR_COMMA_WAS_NOT_EXPECTED,
        ERROR_CLOSED_BRACE_EXPECTED,
        ERROR_FIELD_NAME_EXPECTED,
        ERROR_YEAR_OUT_OF_RANGE,
        ERROR_MONTH_OUT_OF_RANGE,
        ERROR_DAY_OUT_OF_RANGE,
        ERROR_HOUR_OUT_OF_RANGE,
        ERROR_MINUTE_OUT_OF_RANGE,
        ERROR_SECOND_OUT_OF_RANGE,
        LastError,
    }

    public class GeneralFunctions
    {
        public static string KindName(TKind AKind)
        {
            string result = null;
            if (AKind == TKind._UNKNOWN)
            {
                result = "UNKNOWN";
            }
            else if (AKind == TKind._letter)
            {
                result = "letter";
            }
            else if (AKind == TKind._digit)
            {
                result = "digit";
            }
            else if (AKind == TKind._octal_digit)
            {
                result = "octal_digit";
            }
            else if (AKind == TKind._hex_digit)
            {
                result = "hex_digit";
            }
            else if (AKind == TKind._identifier)
            {
                result = "identifier";
            }
            else if (AKind == TKind._constant)
            {
                result = "constant";
            }
            else if (AKind == TKind._numeric_literal)
            {
                result = "numeric_literal";
            }
            else if (AKind == TKind._integer_literal)
            {
                result = "integer_literal";
            }
            else if (AKind == TKind._signed_integer)
            {
                result = "signed_integer";
            }
            else if (AKind == TKind._integer)
            {
                result = "integer";
            }
            else if (AKind == TKind._binary_integer)
            {
                result = "binary_integer";
            }
            else if (AKind == TKind._bit)
            {
                result = "bit";
            }
            else if (AKind == TKind._octal_integer)
            {
                result = "octal_integer";
            }
            else if (AKind == TKind._hex_integer)
            {
                result = "hex_integer";
            }
            else if (AKind == TKind._real_literal)
            {
                result = "real_literal";
            }
            else if (AKind == TKind._exponent)
            {
                result = "exponent";
            }
            else if (AKind == TKind._character_string)
            {
                result = "character_string";
            }
            else if (AKind == TKind._character_representation)
            {
                result = "character_representation";
            }
            else if (AKind == TKind._time_literal)
            {
                result = "time_literal";
            }
            else if (AKind == TKind._duration)
            {
                result = "duration";
            }
            else if (AKind == TKind._interval)
            {
                result = "interval";
            }
            else if (AKind == TKind._days)
            {
                result = "days";
            }
            else if (AKind == TKind._fixed_point)
            {
                result = "fixed_point";
            }
            else if (AKind == TKind._hours)
            {
                result = "hours";
            }
            else if (AKind == TKind._minutes)
            {
                result = "minutes";
            }
            else if (AKind == TKind._seconds)
            {
                result = "seconds";
            }
            else if (AKind == TKind._milliseconds)
            {
                result = "milliseconds";
            }
            else if (AKind == TKind._time_of_day)
            {
                result = "time_of_day";
            }
            else if (AKind == TKind._daytime)
            {
                result = "daytime";
            }
            else if (AKind == TKind._day_hour)
            {
                result = "day_hour";
            }
            else if (AKind == TKind._day_minute)
            {
                result = "day_minute";
            }
            else if (AKind == TKind._day_second)
            {
                result = "day_second";
            }
            else if (AKind == TKind._date)
            {
                result = "date";
            }
            else if (AKind == TKind._date_literal)
            {
                result = "date_literal";
            }
            else if (AKind == TKind._year)
            {
                result = "year";
            }
            else if (AKind == TKind._month)
            {
                result = "month";
            }
            else if (AKind == TKind._day)
            {
                result = "day";
            }
            else if (AKind == TKind._date_and_time)
            {
                result = "date_and_time";
            }
            else if (AKind == TKind._data_type_name)
            {
                result = "data_type_name";
            }
            else if (AKind == TKind._non_generic_type_name)
            {
                result = "non_generic_type_name";
            }
            else if (AKind == TKind._elementary_type_name)
            {
                result = "elementary_type_name";
            }
            else if (AKind == TKind._numeric_type_name)
            {
                result = "numeric_type_name";
            }
            else if (AKind == TKind._integer_type_name)
            {
                result = "integer_type_name";
            }
            else if (AKind == TKind._signed_integer_type_name)
            {
                result = "signed_integer_type_name";
            }
            else if (AKind == TKind._unsigned_integer_type_name)
            {
                result = "unsigned_integer_type_name";
            }
            else if (AKind == TKind._real_type_name)
            {
                result = "real_type_name";
            }
            else if (AKind == TKind._date_type_name)
            {
                result = "date_type_name";
            }
            else if (AKind == TKind._bit_string_type_name)
            {
                result = "bit_string_type_name";
            }
            else if (AKind == TKind._generic_type_name)
            {
                result = "generic_type_name";
            }
            else if (AKind == TKind._derived_type_name)
            {
                result = "derived_type_name";
            }
            else if (AKind == TKind._single_element_type_name)
            {
                result = "single_element_type_name";
            }
            else if (AKind == TKind._simple_type_name)
            {
                result = "simple_type_name";
            }
            else if (AKind == TKind._subrange_type_name)
            {
                result = "subrange_type_name";
            }
            else if (AKind == TKind._enumerated_type_name)
            {
                result = "enumerated_type_name";
            }
            else if (AKind == TKind._array_type_name)
            {
                result = "array_type_name";
            }
            else if (AKind == TKind._structure_type_name)
            {
                result = "structure_type_name";
            }
            else if (AKind == TKind._data_type_declaration)
            {
                result = "data_type_declaration";
            }
            else if (AKind == TKind._type_declaration)
            {
                result = "type_declaration";
            }
            else if (AKind == TKind._single_element_type_declaration)
            {
                result = "single_element_type_declaration";
            }
            else if (AKind == TKind._simple_type_declaration)
            {
                result = "simple_type_declaration";
            }
            else if (AKind == TKind._simple_spec_init)
            {
                result = "simple_spec_init";
            }
            else if (AKind == TKind._simple_specification)
            {
                result = "simple_specification";
            }
            else if (AKind == TKind._subrange_type_declaration)
            {
                result = "subrange_type_declaration";
            }
            else if (AKind == TKind._subrange_spec_init)
            {
                result = "subrange_spec_init";
            }
            else if (AKind == TKind._subrange_specification)
            {
                result = "subrange_specification";
            }
            else if (AKind == TKind._subrange)
            {
                result = "subrange";
            }
            else if (AKind == TKind._enumerated_type_declaration)
            {
                result = "enumerated_type_declaration";
            }
            else if (AKind == TKind._enumerated_spec_init)
            {
                result = "enumerated_spec_init";
            }
            else if (AKind == TKind._enumerated_specification)
            {
                result = "enumerated_specification";
            }
            else if (AKind == TKind._enumerated_value)
            {
                result = "enumerated_value";
            }
            else if (AKind == TKind._array_type_declaration)
            {
                result = "array_type_declaration";
            }
            else if (AKind == TKind._array_spec_init)
            {
                result = "array_spec_init";
            }
            else if (AKind == TKind._array_specification)
            {
                result = "array_specification";
            }
            else if (AKind == TKind._array_initialization)
            {
                result = "array_initialization";
            }
            else if (AKind == TKind._array_initial_elements)
            {
                result = "array_initial_elements";
            }
            else if (AKind == TKind._array_initial_element)
            {
                result = "array_initial_element";
            }
            else if (AKind == TKind._structure_type_declaration)
            {
                result = "structure_type_declaration";
            }
            else if (AKind == TKind._structure_specification)
            {
                result = "structure_specification";
            }
            else if (AKind == TKind._initialize_structure)
            {
                result = "initialize_structure";
            }
            else if (AKind == TKind._structure_declaration)
            {
                result = "structure_declaration";
            }
            else if (AKind == TKind._structure_element_declaration)
            {
                result = "structure_element_declaration";
            }
            else if (AKind == TKind._structure_element_name)
            {
                result = "structure_element_name";
            }
            else if (AKind == TKind._structure_initialization)
            {
                result = "structure_initialization";
            }
            else if (AKind == TKind._structure_element_initialization)
            {
                result = "structure_element_initialization";
            }
            else if (AKind == TKind._variable)
            {
                result = "variable";
            }
            else if (AKind == TKind._symbolic_variable)
            {
                result = "symbolic_variable";
            }
            else if (AKind == TKind._variable_name)
            {
                result = "variable_name";
            }
            else if (AKind == TKind._direct_variable)
            {
                result = "direct_variable";
            }
            else if (AKind == TKind._location_prefix)
            {
                result = "location_prefix";
            }
            else if (AKind == TKind._size_prefix)
            {
                result = "size_prefix";
            }
            else if (AKind == TKind._multi_element_variable)
            {
                result = "multi_element_variable";
            }
            else if (AKind == TKind._array_variable)
            {
                result = "array_variable";
            }
            else if (AKind == TKind._function_name)
            {
                result = "function_name";
            }
            else if (AKind == TKind._standard_function_name)
            {
                result = "standard_function_name";
            }
            else if (AKind == TKind._derived_function_name)
            {
                result = "derived_function_name";
            }
            else if (AKind == TKind._expression)
            {
                result = "expression";
            }
            else if (AKind == TKind._xor_expression)
            {
                result = "xor_expression";
            }
            else if (AKind == TKind._and_expression)
            {
                result = "and_expression";
            }
            else if (AKind == TKind._comparison)
            {
                result = "comparison";
            }
            else if (AKind == TKind._comparison_operator)
            {
                result = "comparison_operator";
            }
            else if (AKind == TKind._add_expression)
            {
                result = "add_expression";
            }
            else if (AKind == TKind._add_operator)
            {
                result = "add_operator";
            }
            else if (AKind == TKind._term)
            {
                result = "term";
            }
            else if (AKind == TKind._multiply_operator)
            {
                result = "multiply_operator";
            }
            else if (AKind == TKind._power_expression)
            {
                result = "power_expression";
            }
            else if (AKind == TKind._unary_expression)
            {
                result = "unary_expression";
            }
            else if (AKind == TKind._unary_operator)
            {
                result = "unary_operator";
            }
            else if (AKind == TKind._primary_expression)
            {
                result = "primary_expression";
            }
            else if (AKind == TKind._st_function_inputs)
            {
                result = "st_function_inputs";
            }
            else if (AKind == TKind._st_function_input)
            {
                result = "st_function_input";
            }
            else
            {
                result = "UNDEFINED";
            }
            return result;
        }
    }
}
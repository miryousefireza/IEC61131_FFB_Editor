using System;
using System.Collections.Generic;

namespace DXS.PCE.Language
{
    /// <summary>Token categories shared by the native and legacy ST/IL editor surfaces.</summary>
    public enum Iec61131TokenKind
    {
        Comment,
        String,
        Keyword,
        Number
    }

    /// <summary>A half-open source range [Start, Start + Length).</summary>
    public sealed class Iec61131TokenSpan
    {
        public Iec61131TokenSpan(int start, int length, Iec61131TokenKind kind)
        {
            Start = start;
            Length = length;
            Kind = kind;
        }

        public int Start { get; private set; }
        public int Length { get; private set; }
        public Iec61131TokenKind Kind { get; private set; }
    }

    /// <summary>
    /// Lightweight, editor-independent scanner for the lexical constructs currently
    /// highlighted by the native ST/IL editor. It deliberately does not parse grammar.
    /// </summary>
    public static class Iec61131LexicalScanner
    {
        private static readonly HashSet<string> Keywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "IF", "THEN", "ELSE", "ELSIF", "END_IF", "CASE", "OF", "END_CASE",
            "FOR", "TO", "BY", "DO", "END_FOR", "WHILE", "END_WHILE", "REPEAT",
            "UNTIL", "END_REPEAT", "VAR", "VAR_INPUT", "VAR_OUTPUT", "VAR_IN_OUT",
            "VAR_TEMP", "VAR_GLOBAL", "VAR_EXTERNAL", "VAR_CONSTANT", "END_VAR",
            "FUNCTION", "FUNCTION_BLOCK", "PROGRAM", "END_FUNCTION", "END_FUNCTION_BLOCK",
            "END_PROGRAM", "AND", "OR", "NOT", "XOR", "MOD", "TRUE", "FALSE",
            "EXIT", "RETURN", "CONTINUE", "JMP", "CAL", "LD", "ST", "S", "R",
            "ADD", "SUB", "MUL", "DIV", "GT", "GE", "EQ", "NE", "LE", "LT"
        };

        public static IList<Iec61131TokenSpan> Scan(string source)
        {
            var spans = new List<Iec61131TokenSpan>();
            if (string.IsNullOrEmpty(source)) return spans;

            var index = 0;
            while (index < source.Length)
            {
                var start = index;
                var current = source[index];
                if (current == '(' && index + 1 < source.Length && source[index + 1] == '*')
                {
                    var depth = 1;
                    index += 2;
                    while (index < source.Length && depth > 0)
                    {
                        if (index + 1 < source.Length && source[index] == '(' && source[index + 1] == '*')
                        { depth++; index += 2; }
                        else if (index + 1 < source.Length && source[index] == '*' && source[index + 1] == ')')
                        { depth--; index += 2; }
                        else index++;
                    }
                    spans.Add(new Iec61131TokenSpan(start, index - start, Iec61131TokenKind.Comment));
                    continue;
                }
                if (current == '/' && index + 1 < source.Length && source[index + 1] == '/')
                {
                    index += 2;
                    while (index < source.Length && source[index] != '\r' && source[index] != '\n') index++;
                    spans.Add(new Iec61131TokenSpan(start, index - start, Iec61131TokenKind.Comment));
                    continue;
                }
                if (current == '\'' || current == '"')
                {
                    var quote = current;
                    index++;
                    while (index < source.Length)
                    {
                        if (source[index] == quote)
                        {
                            if (index + 1 < source.Length && source[index + 1] == quote)
                            { index += 2; continue; }
                            index++;
                            break;
                        }
                        if (source[index] == '\\' && index + 1 < source.Length) index += 2;
                        else index++;
                    }
                    spans.Add(new Iec61131TokenSpan(start, index - start, Iec61131TokenKind.String));
                    continue;
                }
                if (IsIdentifierStart(current))
                {
                    index++;
                    while (index < source.Length && IsIdentifierPart(source[index])) index++;
                    if (Keywords.Contains(source.Substring(start, index - start)))
                        spans.Add(new Iec61131TokenSpan(start, index - start, Iec61131TokenKind.Keyword));
                    continue;
                }
                if (char.IsDigit(current))
                {
                    index = ScanNumber(source, index);
                    spans.Add(new Iec61131TokenSpan(start, index - start, Iec61131TokenKind.Number));
                    continue;
                }
                index++;
            }
            return spans;
        }

        /// <summary>
        /// Returns the identifier fragment immediately before a zero-based caret offset.
        /// The offset is clamped to the source range, making this safe for editor selections.
        /// </summary>
        public static string GetIdentifierPrefix(string source, int caretOffset)
        {
            if (string.IsNullOrEmpty(source)) return string.Empty;
            var caret = Math.Max(0, Math.Min(caretOffset, source.Length));
            var start = caret;
            while (start > 0 && IsIdentifierPart(source[start - 1])) start--;
            // A contiguous run of identifier-part characters is not necessarily an
            // identifier: IEC identifiers cannot begin with a digit. In particular,
            // do not offer completions for a numeric literal such as 123 or 16#FF.
            if (start == caret || !IsIdentifierStart(source[start])) return string.Empty;
            return source.Substring(start, caret - start);
        }

        /// <summary>Returns the half-open identifier range containing the supplied offset.</summary>
        public static bool TryGetIdentifierRange(string source, int offset, out int start, out int length)
        {
            start = 0;
            length = 0;
            if (string.IsNullOrEmpty(source) || offset < 0 || offset >= source.Length ||
                !IsIdentifierPart(source[offset])) return false;

            start = offset;
            while (start > 0 && IsIdentifierPart(source[start - 1])) start--;
            if (!IsIdentifierStart(source[start]))
            {
                start = 0;
                return false;
            }
            var end = offset + 1;
            while (end < source.Length && IsIdentifierPart(source[end])) end++;
            length = end - start;
            return true;
        }

        public static bool IsIdentifierStart(char value)
        {
            return value == '_' || char.IsLetter(value);
        }

        public static bool IsIdentifierPart(char value)
        {
            return value == '_' || char.IsLetterOrDigit(value);
        }

        private static int ScanNumber(string source, int start)
        {
            var index = start;
            while (index < source.Length && (char.IsDigit(source[index]) || source[index] == '_')) index++;
            if (index < source.Length && source[index] == '#')
            {
                index++;
                while (index < source.Length && (char.IsLetterOrDigit(source[index]) || source[index] == '_')) index++;
                return index;
            }
            if (index < source.Length && source[index] == '.' && index + 1 < source.Length && char.IsDigit(source[index + 1]))
            {
                index++;
                while (index < source.Length && (char.IsDigit(source[index]) || source[index] == '_')) index++;
            }
            if (index < source.Length && (source[index] == 'e' || source[index] == 'E'))
            {
                var exponent = index + 1;
                if (exponent < source.Length && (source[exponent] == '+' || source[exponent] == '-')) exponent++;
                var digits = exponent;
                while (exponent < source.Length && (char.IsDigit(source[exponent]) || source[exponent] == '_')) exponent++;
                if (exponent > digits) index = exponent;
            }
            return index;
        }
    }
}

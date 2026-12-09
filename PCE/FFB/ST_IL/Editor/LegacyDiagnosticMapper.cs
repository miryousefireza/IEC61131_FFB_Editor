using System;
using System.Collections.Generic;
using DXS.PCE.Completion.Contracts;
using DXS.PCE.DataTypes.ErrorElements;

namespace DXS.PCE.FFB.ST_IL.Editor
{
    /// <summary>
    /// Converts legacy textual parser/compiler errors into the vendor-neutral editor
    /// diagnostic contract. Graphical errors are intentionally excluded.
    /// </summary>
    public static class LegacyDiagnosticMapper
    {
        public static IReadOnlyList<EditorDiagnostic> Map(IEnumerable<ErrorElementBase> errors, string sourceText)
        {
            var result = new List<EditorDiagnostic>();
            if (errors == null)
                return result;

            foreach (var error in errors)
            {
                var textualError = error as TextualErrorElement;
                if (textualError == null || textualError.TextualEditorElement == null)
                    continue;

                var element = textualError.TextualEditorElement;
                // TextualEditorElement stores zero-based coordinates. The modern
                // editor contract deliberately uses one-based line/column positions.
                if (element.StartLineNumber < 0 || element.StartColumnNumber < 0)
                    continue;

                var start = EditorTextCoordinates.GetOffsetFromZeroBasedLineColumn(sourceText,
                    element.StartLineNumber, element.StartColumnNumber);
                var end = start;
                if (element.EndLineNumber >= 0 && element.EndColumnNumber >= 0)
                {
                    end = EditorTextCoordinates.GetOffsetFromZeroBasedLineColumn(sourceText,
                        element.EndLineNumber, element.EndColumnNumber);
                    if (end < start)
                        end = start;
                }

                var severity = error.ErrorWarningType == ErrorWarningTypeEnum.Warning
                    ? EditorDiagnosticSeverity.Warning
                    : EditorDiagnosticSeverity.Error;
                var message = string.IsNullOrWhiteSpace(error.Description)
                    ? (string.IsNullOrWhiteSpace(textualError.TextualerrorType) ? "Legacy textual diagnostic" : textualError.TextualerrorType)
                    : error.Description;
                result.Add(new EditorDiagnostic(start, end - start, message,
                    severity, textualError.TextualerrorType));
            }

            return result.AsReadOnly();
        }
    }
}

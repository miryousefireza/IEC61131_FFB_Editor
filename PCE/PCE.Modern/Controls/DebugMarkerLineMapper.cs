using System;

namespace DXS.PCE.Modern.Controls
{
    /// <summary>Maps one-based debugger line markers across a source-text edit.</summary>
    public static class DebugMarkerLineMapper
    {
        /// <summary>Splits source text while treating CRLF, LF, and CR as line separators.</summary>
        public static string[] SplitLines(string sourceText)
        {
            return (sourceText ?? string.Empty).Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
        }

        /// <summary>
        /// Maps a line when it belongs to an unchanged prefix/suffix, or to a middle
        /// block whose line count did not change. Markers in resized middle blocks are
        /// intentionally discarded because their new source identity is ambiguous.
        /// </summary>
        public static int? RemapLine(string previousText, string currentText, int oneBasedLine)
        {
            return RemapLine(SplitLines(previousText), SplitLines(currentText), oneBasedLine);
        }

        internal static int? RemapLine(string[] oldLines, string[] newLines, int oneBasedLine)
        {
            if (oneBasedLine < 1 || oneBasedLine > oldLines.Length) return null;
            var prefix = 0;
            while (prefix < oldLines.Length && prefix < newLines.Length &&
                   string.Equals(oldLines[prefix], newLines[prefix], StringComparison.Ordinal))
                prefix++;

            var suffix = 0;
            while (suffix < oldLines.Length - prefix && suffix < newLines.Length - prefix &&
                   string.Equals(oldLines[oldLines.Length - suffix - 1], newLines[newLines.Length - suffix - 1], StringComparison.Ordinal))
                suffix++;

            var oldMiddleCount = oldLines.Length - prefix - suffix;
            var newMiddleCount = newLines.Length - prefix - suffix;
            var oldIndex = oneBasedLine - 1;
            int newIndex;
            if (oldIndex < prefix)
                newIndex = oldIndex;
            else if (oldIndex >= oldLines.Length - suffix)
                newIndex = oldIndex + newLines.Length - oldLines.Length;
            else if (oldMiddleCount == newMiddleCount)
                newIndex = oldIndex;
            else
                return null;

            return newIndex >= 0 && newIndex < newLines.Length ? newIndex + 1 : (int?)null;
        }
    }
}

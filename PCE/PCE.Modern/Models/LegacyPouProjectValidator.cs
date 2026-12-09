using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;

namespace DXS.PCE.Modern.Models
{
    internal sealed class LegacyPouValidationIssue
    {
        public string FilePath { get; }
        public string Message { get; }

        public LegacyPouValidationIssue(string filePath, string message)
        {
            FilePath = filePath ?? string.Empty;
            Message = message ?? string.Empty;
        }
    }

    internal sealed class LegacyPouValidationResult
    {
        public int CheckedCount { get; internal set; }
        public int EditableCount { get; internal set; }
        public int CompressedReadOnlyCount { get; internal set; }
        public IReadOnlyList<LegacyPouValidationIssue> Issues { get; internal set; } = Array.Empty<LegacyPouValidationIssue>();
    }

    /// <summary>
    /// Performs bounded per-file validation of POU sources referenced by a legacy
    /// project. It validates the persisted ST/IL document shape only; it does not
    /// claim to run the legacy compiler or hydrate the engineering object model.
    /// </summary>
    internal static class LegacyPouProjectValidator
    {
        public static LegacyPouValidationResult Validate(IEnumerable<string> filePaths)
        {
            var result = new LegacyPouValidationResult();
            var issues = new List<LegacyPouValidationIssue>();
            var uniquePaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var candidate in filePaths ?? Enumerable.Empty<string>())
            {
                if (string.IsNullOrWhiteSpace(candidate))
                    continue;

                string fullPath;
                try
                {
                    fullPath = Path.GetFullPath(candidate);
                }
                catch (Exception exception) when (exception is ArgumentException || exception is NotSupportedException || exception is PathTooLongException)
                {
                    issues.Add(new LegacyPouValidationIssue(candidate, "Invalid POU path: " + exception.Message));
                    continue;
                }

                if (!uniquePaths.Add(fullPath) || !File.Exists(fullPath))
                    continue; // Missing sources are reported by LegacyProjectDescriptor.

                try
                {
                    var document = LegacyPouSourceDocument.Load(fullPath);
                    result.CheckedCount++;
                    if (document.CanEdit)
                        result.EditableCount++;
                    else
                        result.CompressedReadOnlyCount++;
                }
                catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException ||
                    exception is InvalidDataException || exception is XmlException || exception is ArgumentException)
                {
                    issues.Add(new LegacyPouValidationIssue(fullPath, exception.Message));
                }
                catch (Exception exception)
                {
                    // Keep one malformed/unexpected legacy file from aborting the
                    // validation report for every other POU in the project.
                    issues.Add(new LegacyPouValidationIssue(fullPath,
                        "Unexpected validation failure: " + exception.GetType().Name + ": " + exception.Message));
                }
            }

            result.Issues = issues.AsReadOnly();
            return result;
        }
    }
}

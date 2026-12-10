using System.Globalization;
using System.Text;

namespace ManilaTMO.WinForms.Services;

internal static class PersonNameValidation
{
    internal const string Message = "Use letters, spaces, apostrophes, hyphens or periods; numbers and symbols are not allowed.";

    // Required/optional status and SQL UTF-16 length limits belong to each field's validator.
    // Enumerate Unicode scalars so accented/decomposed and non-Latin names remain valid.
    internal static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return true;
        bool hasLetter = false, canCombine = false;
        foreach (var rune in value.Trim().EnumerateRunes())
        {
            if (Rune.IsLetter(rune)) { hasLetter = true; canCombine = true; continue; }
            if (Rune.GetUnicodeCategory(rune) is UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark)
            {
                if (!canCombine) return false;
                continue;
            }
            if (rune.Value is not (' ' or '\'' or '’' or '-' or '‐' or '‑' or '.' or '·')) return false;
            canCombine = false;
        }
        return hasLetter;
    }
}

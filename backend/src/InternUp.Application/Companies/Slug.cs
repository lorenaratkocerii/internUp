using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace InternUp.Application.Companies;

internal static partial class Slug
{
    public static string From(string value, int maxLength)
    {
        var builder = new StringBuilder();
        foreach (var character in value.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark) builder.Append(character);
        }
        var slug = NonAlphanumeric().Replace(builder.ToString().ToLowerInvariant(), "-").Trim('-');
        return slug.Length <= maxLength ? slug : slug[..maxLength].TrimEnd('-');
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumeric();
}

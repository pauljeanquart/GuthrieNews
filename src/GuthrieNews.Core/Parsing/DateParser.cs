using System.Globalization;
using System.Text.RegularExpressions;
using GuthrieNews.Core.Time;

namespace GuthrieNews.Core.Parsing;

public static partial class DateParser
{
    private static readonly string[] LocalFormats =
    [
        "dddd, MMMM d, yyyy",
        "dddd, MMMM dd, yyyy",
        "MMMM d, yyyy",
        "MMMM dd, yyyy",
        "MMM d, yyyy",
        "MMM dd, yyyy",
        "M/d/yyyy",
        "MM/dd/yyyy",
        "yyyy-MM-dd",
        "yyyy-MM-ddTHH:mm:ss",
        "yyyy-MM-ddTHH:mm:ss.fff"
    ];

    public static DateTimeOffset? Parse(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var text = HtmlText.CollapseWhitespace(value)
            .Replace("Posted on", "", StringComparison.OrdinalIgnoreCase)
            .Trim();

        if (HasExplicitOffset(text)
            && DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var withOffset))
        {
            return withOffset.ToUniversalTime();
        }

        if (HasExplicitOffset(text)
            && DateTimeOffset.TryParse(text, CultureInfo.GetCultureInfo("en-US"), DateTimeStyles.AllowWhiteSpaces, out withOffset))
        {
            return withOffset.ToUniversalTime();
        }

        foreach (var format in LocalFormats)
        {
            if (DateTime.TryParseExact(text, format, CultureInfo.GetCultureInfo("en-US"), DateTimeStyles.AllowWhiteSpaces, out var local))
            {
                return CentralTime.ToCentral(local).ToUniversalTime();
            }
        }

        if (DateTime.TryParse(text, CultureInfo.GetCultureInfo("en-US"), DateTimeStyles.AllowWhiteSpaces, out var parsed))
        {
            return CentralTime.ToCentral(DateTime.SpecifyKind(parsed, DateTimeKind.Unspecified)).ToUniversalTime();
        }

        return null;
    }

    private static bool HasExplicitOffset(string text) =>
        OffsetRegex().IsMatch(text);

    [GeneratedRegex(@"(Z|[+-]\d{2}:?\d{2}|GMT|UTC|CST|CDT)\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex OffsetRegex();
}

using System.Net;
using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace GuthrieNews.Core.Parsing;

public static partial class HtmlText
{
    public static string Strip(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return string.Empty;
        }

        var decoded = WebUtility.HtmlDecode(html);
        var withoutTags = TagRegex().Replace(decoded, " ");
        return CollapseWhitespace(WebUtility.HtmlDecode(withoutTags));
    }

    public static string CollapseWhitespace(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        return WhitespaceRegex().Replace(value, " ").Trim();
    }

    public static string? FirstText(HtmlNode? node)
    {
        if (node is null)
        {
            return null;
        }

        var text = CollapseWhitespace(WebUtility.HtmlDecode(node.InnerText));
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    public static string AbsoluteUrl(string baseUrl, string? href)
    {
        if (string.IsNullOrWhiteSpace(href))
        {
            return baseUrl;
        }

        if (Uri.TryCreate(href, UriKind.Absolute, out var absolute)
            && (absolute.Scheme == Uri.UriSchemeHttp || absolute.Scheme == Uri.UriSchemeHttps))
        {
            return absolute.ToString();
        }

        if (Uri.TryCreate(new Uri(baseUrl), href, out var combined))
        {
            return combined.ToString();
        }

        return href;
    }

    public static string Truncate(string? value, int maxLength = 220)
    {
        var text = CollapseWhitespace(value);
        if (text.Length <= maxLength)
        {
            return text;
        }

        return text[..(maxLength - 1)].TrimEnd() + "…";
    }

    [GeneratedRegex("<[^>]+>", RegexOptions.CultureInvariant)]
    private static partial Regex TagRegex();

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant)]
    private static partial Regex WhitespaceRegex();
}

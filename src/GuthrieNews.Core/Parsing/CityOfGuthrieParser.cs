using System.Text.Json;
using System.Text.RegularExpressions;
using GuthrieNews.Core.Models;

namespace GuthrieNews.Core.Parsing;

public static partial class CityOfGuthrieParser
{
    public const string HomeUrl = "https://cityofguthrie.com/";

    public static string? FindNewsModuleUrl(string homepageHtml)
    {
        if (string.IsNullOrWhiteSpace(homepageHtml))
        {
            return null;
        }

        var candidates = MwJsPostRegex().Matches(homepageHtml)
            .Select(match => NormalizeModuleUrl(match.Value))
            .Where(url => url.Contains("pt=N", StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return candidates.FirstOrDefault(url => url.Contains("tn=", StringComparison.OrdinalIgnoreCase))
            ?? candidates.Select(EnsureTenant).FirstOrDefault();
    }

    public static IReadOnlyList<NewsItem> ParsePostsScript(
        string script,
        string sourceId,
        string sourceName,
        int sourcePriority)
    {
        var json = ExtractMemberDataJson(script);
        if (json is null)
        {
            return [];
        }

        using var document = JsonDocument.Parse(json);
        if (!document.RootElement.TryGetProperty("posts", out var posts) || posts.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var items = new List<NewsItem>();
        foreach (var post in posts.EnumerateArray())
        {
            var title = GetString(post, "PostTitle");
            if (string.IsNullOrWhiteSpace(title))
            {
                continue;
            }

            var postUrl = GetString(post, "PostUrl");
            var url = string.IsNullOrWhiteSpace(postUrl) ? HomeUrl : HtmlText.AbsoluteUrl(HomeUrl, postUrl);
            var description = GetString(post, "PostAbstract")
                ?? GetString(post, "PostDescription")
                ?? GetString(post, "PostDescriptionHtml");
            var published = DateParser.Parse(GetString(post, "PostStartDate") ?? GetString(post, "EventStart"));

            items.Add(new NewsItem
            {
                Title = HtmlText.Strip(title),
                SourceId = sourceId,
                SourceName = sourceName,
                Category = NewsCategory.Notice,
                Url = url,
                PublishedUtc = published,
                Snippet = HtmlText.Truncate(HtmlText.Strip(description)),
                SourcePriority = sourcePriority
            });
        }

        return items;
    }

    private static string? ExtractMemberDataJson(string script)
    {
        if (string.IsNullOrWhiteSpace(script))
        {
            return null;
        }

        const string marker = "mwjsMemberData=";
        var start = script.IndexOf(marker, StringComparison.Ordinal);
        if (start < 0)
        {
            return null;
        }

        start += marker.Length;
        var brace = script.IndexOf('{', start);
        if (brace < 0)
        {
            return null;
        }

        var depth = 0;
        var inString = false;
        var escaped = false;
        for (var i = brace; i < script.Length; i++)
        {
            var c = script[i];
            if (inString)
            {
                if (escaped)
                {
                    escaped = false;
                }
                else if (c == '\\')
                {
                    escaped = true;
                }
                else if (c == '"')
                {
                    inString = false;
                }

                continue;
            }

            if (c == '"')
            {
                inString = true;
            }
            else if (c == '{')
            {
                depth++;
            }
            else if (c == '}')
            {
                depth--;
                if (depth == 0)
                {
                    return script[brace..(i + 1)];
                }
            }
        }

        return null;
    }

    private static string? GetString(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static string NormalizeModuleUrl(string raw)
    {
        var url = raw.Replace("&amp;", "&", StringComparison.Ordinal).Trim().TrimEnd(';', '"', '\'');
        if (url.StartsWith("/api/public/mwjsPost", StringComparison.OrdinalIgnoreCase))
        {
            return "https://app.membershipware.com" + url;
        }

        return url;
    }

    private static string EnsureTenant(string url) =>
        url.Contains("tn=", StringComparison.OrdinalIgnoreCase)
            ? url
            : url + (url.Contains('?') ? "&" : "?") + "tn=cityofguthriecom";

    [GeneratedRegex(@"(?:https://app\.membershipware\.com)?/api/public/mwjsPost\?[^""'\s]+", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex MwJsPostRegex();
}

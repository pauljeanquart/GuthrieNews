using System.Text.RegularExpressions;
using GuthrieNews.Core.Models;

namespace GuthrieNews.Core.Filtering;

public static partial class NewsDeduplicator
{
    public static IReadOnlyList<NewsItem> Deduplicate(IEnumerable<NewsItem> items)
    {
        var kept = new List<NewsItem>();
        foreach (var item in items
                     .OrderBy(i => i.SourcePriority)
                     .ThenByDescending(i => i.PublishedUtc ?? DateTimeOffset.MinValue))
        {
            var duplicateIndex = kept.FindIndex(existing => IsDuplicate(existing, item));
            if (duplicateIndex < 0)
            {
                kept.Add(item);
                continue;
            }

            kept[duplicateIndex] = Prefer(kept[duplicateIndex], item);
        }

        return kept
            .OrderByDescending(i => i.PublishedUtc ?? DateTimeOffset.MinValue)
            .ThenBy(i => i.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static bool IsDuplicate(NewsItem left, NewsItem right)
    {
        if (NormalizeUrl(left.Url) == NormalizeUrl(right.Url) && !string.IsNullOrWhiteSpace(left.Url))
        {
            return true;
        }

        var leftTitle = NormalizeTitle(left.Title);
        var rightTitle = NormalizeTitle(right.Title);
        if (leftTitle.Length < 12 || rightTitle.Length < 12)
        {
            return false;
        }

        if (leftTitle == rightTitle)
        {
            return DatesAreClose(left.PublishedUtc, right.PublishedUtc);
        }

        return TitlesAreSimilar(leftTitle, rightTitle) && DatesAreClose(left.PublishedUtc, right.PublishedUtc);
    }

    private static NewsItem Prefer(NewsItem current, NewsItem candidate)
    {
        if (candidate.Category == NewsCategory.Obituary && current.Category != NewsCategory.Obituary)
        {
            return Merge(candidate, current);
        }

        if (candidate.SourcePriority < current.SourcePriority)
        {
            return Merge(candidate, current);
        }

        return Merge(current, candidate);
    }

    private static NewsItem Merge(NewsItem preferred, NewsItem other) =>
        new()
        {
            Title = preferred.Title,
            SourceId = preferred.SourceId,
            SourceName = preferred.SourceName,
            Category = preferred.Category == NewsCategory.Obituary || other.Category == NewsCategory.Obituary
                ? NewsCategory.Obituary
                : preferred.Category,
            Url = preferred.Url,
            PublishedUtc = preferred.PublishedUtc ?? other.PublishedUtc,
            Snippet = string.IsNullOrWhiteSpace(preferred.Snippet) ? other.Snippet : preferred.Snippet,
            RequiresLocalRelevanceFilter = preferred.RequiresLocalRelevanceFilter,
            SourcePriority = preferred.SourcePriority
        };

    public static string NormalizeUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return (url ?? string.Empty).Trim().TrimEnd('/').ToLowerInvariant();
        }

        var builder = new UriBuilder(uri)
        {
            Host = uri.Host.ToLowerInvariant(),
            Fragment = string.Empty
        };
        if (builder.Path.Length > 1)
        {
            builder.Path = builder.Path.TrimEnd('/');
        }

        return builder.Uri.GetLeftPart(UriPartial.Path).TrimEnd('/').ToLowerInvariant();
    }

    public static string NormalizeTitle(string? title)
    {
        var text = HtmlDecodeLower(title);
        text = NonAlphaRegex().Replace(text, " ");
        return HtmlTextCollapse(text);
    }

    private static bool TitlesAreSimilar(string left, string right)
    {
        if (left.Contains(right, StringComparison.Ordinal) || right.Contains(left, StringComparison.Ordinal))
        {
            return Math.Min(left.Length, right.Length) >= 18;
        }

        var leftTokens = left.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToHashSet(StringComparer.Ordinal);
        var rightTokens = right.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToHashSet(StringComparer.Ordinal);
        if (leftTokens.Count == 0 || rightTokens.Count == 0)
        {
            return false;
        }

        var overlap = leftTokens.Intersect(rightTokens, StringComparer.Ordinal).Count();
        var union = leftTokens.Union(rightTokens, StringComparer.Ordinal).Count();
        return union > 0 && (double)overlap / union >= 0.8;
    }

    private static bool DatesAreClose(DateTimeOffset? left, DateTimeOffset? right)
    {
        if (left is null || right is null)
        {
            return true;
        }

        return Math.Abs((left.Value - right.Value).TotalHours) <= 72;
    }

    private static string HtmlDecodeLower(string? title) =>
        System.Net.WebUtility.HtmlDecode(title ?? string.Empty).ToLowerInvariant();

    private static string HtmlTextCollapse(string text) =>
        WhitespaceRegex().Replace(text, " ").Trim();

    [GeneratedRegex(@"[^a-z0-9\s]", RegexOptions.CultureInvariant)]
    private static partial Regex NonAlphaRegex();

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant)]
    private static partial Regex WhitespaceRegex();
}

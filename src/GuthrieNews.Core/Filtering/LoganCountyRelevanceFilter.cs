using System.Text.RegularExpressions;
using GuthrieNews.Core.Models;

namespace GuthrieNews.Core.Filtering;

public static partial class LoganCountyRelevanceFilter
{
    private static readonly string[] Keywords =
    [
        "Guthrie",
        "Logan County",
        "Crescent",
        "Coyle",
        "Langston",
        "Mulhall",
        "Mulhall-Orlando",
        "Orlando, OK",
        "Orlando, Oklahoma",
        "Marshall, OK",
        "Marshall, Oklahoma",
        "Meridian, OK",
        "Meridian, Oklahoma",
        "Cimarron City",
        "Seward",
        "Waterloo",
        "Lovell",
        "Guthrie-Edmond",
        "Langston University"
    ];

    public static bool IsRelevant(NewsItem item)
    {
        if (!item.RequiresLocalRelevanceFilter)
        {
            return true;
        }

        return IsRelevantText($"{item.Title} {item.Snippet} {item.Url}");
    }

    public static bool IsRelevantText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        foreach (var keyword in Keywords)
        {
            if (KeywordRegex(keyword).IsMatch(text))
            {
                return true;
            }
        }

        return false;
    }

    public static IReadOnlyList<NewsItem> Apply(IEnumerable<NewsItem> items) =>
        items.Where(IsRelevant).ToList();

    private static Regex KeywordRegex(string keyword) =>
        new($@"\b{Regex.Escape(keyword)}\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
}

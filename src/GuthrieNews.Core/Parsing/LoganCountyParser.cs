using HtmlAgilityPack;
using GuthrieNews.Core.Models;

namespace GuthrieNews.Core.Parsing;

public static class LoganCountyParser
{
    public const string BaseUrl = "https://www.logancountyok.com/";

    public static IReadOnlyList<NewsItem> ParseNewsFlash(
        string html,
        string sourceId,
        string sourceName,
        int sourcePriority)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return [];
        }

        var document = new HtmlDocument();
        document.LoadHtml(html);
        var links = document.DocumentNode.SelectNodes("//a[contains(@class,'article-title-link')]")
            ?? new HtmlNodeCollection(document.DocumentNode);
        var items = new List<NewsItem>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", string.Empty);
            var title = HtmlText.FirstText(link);
            if (string.IsNullOrWhiteSpace(href) || string.IsNullOrWhiteSpace(title))
            {
                continue;
            }

            var url = HtmlText.AbsoluteUrl(BaseUrl, href);
            if (!seen.Add(url))
            {
                continue;
            }

            var container = link.Ancestors("li").FirstOrDefault() ?? link.ParentNode;
            var preview = HtmlText.FirstText(container?.SelectSingleNode(".//*[contains(@class,'article-preview')]"));
            var posted = HtmlText.FirstText(container?.SelectSingleNode(".//*[contains(@class,'fst-italic')]"))
                ?? HtmlText.FirstText(container);

            items.Add(new NewsItem
            {
                Title = title,
                SourceId = sourceId,
                SourceName = sourceName,
                Category = NewsCategory.Notice,
                Url = url,
                PublishedUtc = DateParser.Parse(ExtractPostedOn(posted)),
                Snippet = HtmlText.Truncate(preview),
                SourcePriority = sourcePriority
            });
        }

        return items;
    }

    private static string? ExtractPostedOn(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var index = text.IndexOf("Posted on", StringComparison.OrdinalIgnoreCase);
        return index >= 0 ? text[index..] : text;
    }
}

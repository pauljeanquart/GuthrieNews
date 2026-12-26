using System.Xml.Linq;
using GuthrieNews.Core.Models;

namespace GuthrieNews.Core.Parsing;

public static class RssFeedParser
{
    public static IReadOnlyList<NewsItem> Parse(
        string xml,
        string sourceId,
        string sourceName,
        NewsCategory defaultCategory,
        int sourcePriority,
        bool requiresLocalRelevanceFilter,
        string? fallbackUrl = null)
    {
        if (string.IsNullOrWhiteSpace(xml))
        {
            return [];
        }

        XDocument document;
        try
        {
            document = XDocument.Parse(xml, LoadOptions.PreserveWhitespace);
        }
        catch (Exception)
        {
            return [];
        }

        var items = new List<NewsItem>();
        foreach (var item in document.Descendants().Where(e => e.Name.LocalName is "item" or "entry"))
        {
            var title = HtmlText.Strip(ChildValue(item, "title"));
            var url = ExtractLink(item) ?? fallbackUrl;
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(url))
            {
                continue;
            }

            var description = ChildValue(item, "description")
                ?? ChildValue(item, "summary")
                ?? ChildValue(item, "content")
                ?? ChildValue(item, "encoded");
            var published = DateParser.Parse(
                ChildValue(item, "pubDate")
                ?? ChildValue(item, "published")
                ?? ChildValue(item, "updated")
                ?? ChildValue(item, "date"));

            var category = InferCategory(item, title, defaultCategory);
            items.Add(new NewsItem
            {
                Title = title,
                SourceId = sourceId,
                SourceName = sourceName,
                Category = category,
                Url = url.Trim(),
                PublishedUtc = published,
                Snippet = HtmlText.Truncate(HtmlText.Strip(description)),
                RequiresLocalRelevanceFilter = requiresLocalRelevanceFilter,
                SourcePriority = sourcePriority
            });
        }

        return items;
    }

    private static NewsCategory InferCategory(XElement item, string title, NewsCategory fallback)
    {
        if (fallback == NewsCategory.Obituary)
        {
            return NewsCategory.Obituary;
        }

        var categories = item.Elements().Where(e => e.Name.LocalName == "category")
            .Select(e => (e.Attribute("term")?.Value ?? e.Value).Trim());
        if (categories.Any(c => c.Contains("obituar", StringComparison.OrdinalIgnoreCase))
            || title.Contains("obituar", StringComparison.OrdinalIgnoreCase))
        {
            return NewsCategory.Obituary;
        }

        return fallback;
    }

    private static string? ExtractLink(XElement item)
    {
        var link = item.Elements().FirstOrDefault(e => e.Name.LocalName == "link");
        if (link is null)
        {
            return ChildValue(item, "guid");
        }

        var href = link.Attribute("href")?.Value;
        if (!string.IsNullOrWhiteSpace(href))
        {
            return href;
        }

        return string.IsNullOrWhiteSpace(link.Value) ? ChildValue(item, "guid") : link.Value.Trim();
    }

    private static string? ChildValue(XElement parent, string localName)
    {
        var child = parent.Elements().FirstOrDefault(e => e.Name.LocalName.Equals(localName, StringComparison.OrdinalIgnoreCase));
        return child is null ? null : child.Value;
    }
}

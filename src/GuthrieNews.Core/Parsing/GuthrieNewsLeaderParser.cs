using HtmlAgilityPack;
using GuthrieNews.Core.Models;

namespace GuthrieNews.Core.Parsing;

public static class GuthrieNewsLeaderParser
{
    public const string BaseUrl = "https://www.guthrienewsleader.net/";

    public static IReadOnlyList<NewsItem> ParseArticles(
        string html,
        string sourceId,
        string sourceName,
        NewsCategory category,
        int sourcePriority)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return [];
        }

        var document = new HtmlDocument();
        document.LoadHtml(html);
        var articles = document.DocumentNode.SelectNodes("//article") ?? new HtmlNodeCollection(document.DocumentNode);
        var items = new List<NewsItem>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var article in articles)
        {
            var linkNode = article.SelectSingleNode(".//h2//a[@href]")
                ?? article.SelectSingleNode(".//a[@rel='bookmark']")
                ?? article.SelectSingleNode(".//a[@href]");
            var href = linkNode?.GetAttributeValue("href", string.Empty);
            var title = HtmlText.FirstText(linkNode) ?? HtmlText.FirstText(article.SelectSingleNode(".//h2"));
            if (string.IsNullOrWhiteSpace(href) || string.IsNullOrWhiteSpace(title))
            {
                continue;
            }

            var url = HtmlText.AbsoluteUrl(BaseUrl, href);
            if (!seen.Add(url))
            {
                continue;
            }

            var dateText = HtmlText.FirstText(article.SelectSingleNode(".//div[contains(@class,'date')]"))
                ?? HtmlText.FirstText(article.SelectSingleNode(".//time"));
            var snippetNode = article.SelectSingleNode(".//div[contains(@class,'content-container')]");
            var snippet = HtmlText.Truncate(HtmlText.FirstText(snippetNode));
            if (!string.IsNullOrWhiteSpace(snippet) && snippet.StartsWith(title, StringComparison.OrdinalIgnoreCase))
            {
                snippet = HtmlText.Truncate(snippet[title.Length..]);
            }

            items.Add(new NewsItem
            {
                Title = title,
                SourceId = sourceId,
                SourceName = sourceName,
                Category = category,
                Url = url,
                PublishedUtc = DateParser.Parse(dateText),
                Snippet = string.IsNullOrWhiteSpace(snippet) ? null : snippet,
                SourcePriority = sourcePriority
            });
        }

        return items;
    }
}

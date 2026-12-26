using GuthrieNews.Core.Models;
using GuthrieNews.Core.Parsing;

namespace GuthrieNews.Core.Fetching;

public static class NewsSourceCatalog
{
    public static IReadOnlyList<NewsSource> CreateDefault() =>
    [
        Rss("gnp-news", "Guthrie News Page", 10, "https://guthrienewspage.com/feed/", NewsCategory.News, false),
        Rss("gnp-obits", "Guthrie News Page Obituaries", 11, "https://guthrienewspage.com/category/obituary/feed/", NewsCategory.Obituary, false),
        new NewsSource
        {
            Id = "gnl-news",
            Name = "Guthrie News Leader",
            Priority = 20,
            FetchAsync = FetchGuthrieNewsLeaderNewsAsync
        },
        new NewsSource
        {
            Id = "gnl-obits",
            Name = "Guthrie News Leader Obituaries",
            Priority = 21,
            FetchAsync = FetchGuthrieNewsLeaderObituariesAsync
        },
        Rss("koco", "KOCO 5", 40, "https://www.koco.com/local-news-rss", NewsCategory.News, true),
        Rss("news9", "News 9", 41, "https://www.news9.com/oklahoma-city-news.rss", NewsCategory.News, true),
        Rss("kfor", "KFOR News 4", 42, "https://kfor.com/news/local/feed/", NewsCategory.News, true),
        Rss("fox25", "KOKH Fox 25", 43, "https://okcfox.com/news/local.rss", NewsCategory.News, true),
        new NewsSource
        {
            Id = "city-guthrie",
            Name = "City of Guthrie",
            Priority = 30,
            FetchAsync = FetchCityOfGuthrieAsync
        },
        new NewsSource
        {
            Id = "logan-county",
            Name = "Logan County",
            Priority = 31,
            FetchAsync = FetchLoganCountyAsync
        }
    ];

    private static NewsSource Rss(
        string id,
        string name,
        int priority,
        string url,
        NewsCategory category,
        bool requiresFilter) =>
        new()
        {
            Id = id,
            Name = name,
            Priority = priority,
            FetchAsync = async (client, ct) =>
            {
                var xml = await client.GetStringAsync(url, ct).ConfigureAwait(false);
                return RssFeedParser.Parse(xml, id, name, category, priority, requiresFilter, url);
            }
        };

    private static async Task<IReadOnlyList<NewsItem>> FetchGuthrieNewsLeaderNewsAsync(IFeedClient client, CancellationToken ct)
    {
        var items = new List<NewsItem>();
        Exception? rssError = null;
        try
        {
            var rss = await client.GetStringAsync("https://www.guthrienewsleader.net/rss.xml", ct).ConfigureAwait(false);
            items.AddRange(RssFeedParser.Parse(rss, "gnl-news", "Guthrie News Leader", NewsCategory.News, 20, false));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            rssError = ex;
        }

        try
        {
            var html = await client.GetStringAsync("https://www.guthrienewsleader.net/", ct).ConfigureAwait(false);
            var htmlItems = GuthrieNewsLeaderParser.ParseArticles(html, "gnl-news", "Guthrie News Leader", NewsCategory.News, 20)
                .Where(i => i.Category != NewsCategory.Obituary && !i.Url.Contains("/obituaries/", StringComparison.OrdinalIgnoreCase));
            items.AddRange(htmlItems);
        }
        catch (Exception) when (items.Count > 0)
        {
            // Homepage is a supplement; RSS already succeeded.
        }

        if (items.Count == 0 && rssError is not null)
        {
            throw rssError;
        }

        return items;
    }

    private static async Task<IReadOnlyList<NewsItem>> FetchGuthrieNewsLeaderObituariesAsync(IFeedClient client, CancellationToken ct)
    {
        var html = await client.GetStringAsync("https://www.guthrienewsleader.net/obituaries", ct).ConfigureAwait(false);
        return GuthrieNewsLeaderParser.ParseArticles(html, "gnl-obits", "Guthrie News Leader", NewsCategory.Obituary, 21);
    }

    private static async Task<IReadOnlyList<NewsItem>> FetchCityOfGuthrieAsync(IFeedClient client, CancellationToken ct)
    {
        var homepage = await client.GetStringAsync("https://cityofguthrie.com/", ct).ConfigureAwait(false);
        var moduleUrl = CityOfGuthrieParser.FindNewsModuleUrl(homepage)
            ?? throw new InvalidOperationException("City of Guthrie news module was not found on the homepage.");
        var script = await client.GetStringAsync(moduleUrl, ct).ConfigureAwait(false);
        return CityOfGuthrieParser.ParsePostsScript(script, "city-guthrie", "City of Guthrie", 30);
    }

    private static async Task<IReadOnlyList<NewsItem>> FetchLoganCountyAsync(IFeedClient client, CancellationToken ct)
    {
        var items = new List<NewsItem>();
        Exception? htmlError = null;
        try
        {
            var html = await client.GetStringAsync("https://www.logancountyok.com/m/newsflash", ct).ConfigureAwait(false);
            items.AddRange(LoganCountyParser.ParseNewsFlash(html, "logan-county", "Logan County", 31));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            htmlError = ex;
        }

        try
        {
            var rss = await client.GetStringAsync("https://www.logancountyok.com/RSSFeed.aspx?ModID=1&CID=All-0", ct).ConfigureAwait(false);
            items.AddRange(RssFeedParser.Parse(rss, "logan-county", "Logan County", NewsCategory.Notice, 31, false));
        }
        catch (Exception) when (items.Count > 0)
        {
            // RSS is optional when News Flash HTML succeeded.
        }

        try
        {
            var alerts = await client.GetStringAsync("https://www.logancountyok.com/RSSFeed.aspx?ModID=63&CID=All-0", ct).ConfigureAwait(false);
            items.AddRange(RssFeedParser.Parse(alerts, "logan-county", "Logan County", NewsCategory.Notice, 31, false));
        }
        catch (Exception) when (items.Count > 0)
        {
            // Alert Center is optional.
        }

        if (items.Count == 0 && htmlError is not null)
        {
            throw htmlError;
        }

        return items;
    }
}

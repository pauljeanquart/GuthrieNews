using GuthrieNews.Core.Filtering;
using GuthrieNews.Core.Models;

namespace GuthrieNews.Core.Tests;

public class RelevanceAndDedupTests
{
    [Theory]
    [InlineData("Crash closes Highway 33 near Guthrie", true)]
    [InlineData("Logan County sheriff investigates barn fire", true)]
    [InlineData("Langston University announces spring enrollment", true)]
    [InlineData("Crescent council reviews water project", true)]
    [InlineData("Oklahoma City Thunder win at home", false)]
    [InlineData("Statewide winter weather advisory for Oklahoma", false)]
    [InlineData("Norman Christmas dinner serves thousands", false)]
    [InlineData("Oklahoma City firefighters battle apartment fire near NW 50th and Meridian", false)]
    [InlineData("Crews respond to a fire in Meridian, Oklahoma", true)]
    public void TvStories_AreFilteredToGuthrieOrLoganCounty(string title, bool expected)
    {
        var item = TvItem(title);
        Assert.Equal(expected, LoganCountyRelevanceFilter.IsRelevant(item));
    }

    [Fact]
    public void LocalSources_AreNotKeywordFiltered()
    {
        var item = new NewsItem
        {
            Title = "Bluejay basketball wins district opener",
            SourceId = "gnp-news",
            SourceName = "Guthrie News Page",
            Category = NewsCategory.News,
            Url = "https://guthrienewspage.com/story",
            RequiresLocalRelevanceFilter = false
        };

        Assert.True(LoganCountyRelevanceFilter.IsRelevant(item));
    }

    [Fact]
    public void Deduplicator_CollapsesSameUrlAndSimilarTitles()
    {
        var published = new DateTimeOffset(2026, 12, 25, 18, 0, 0, TimeSpan.Zero);
        var items = new[]
        {
            new NewsItem
            {
                Title = "Minnesota man identified as pilot killed in Logan County plane crash",
                SourceId = "koco",
                SourceName = "KOCO 5",
                Category = NewsCategory.News,
                Url = "https://www.koco.com/article/logan-county-plane-crash",
                PublishedUtc = published,
                SourcePriority = 40,
                RequiresLocalRelevanceFilter = true
            },
            new NewsItem
            {
                Title = "Minnesota man identified as pilot killed in Logan County plane crash",
                SourceId = "gnp-news",
                SourceName = "Guthrie News Page",
                Category = NewsCategory.News,
                Url = "https://guthrienewspage.com/minnesota-man-identified-as-pilot-killed-in-logan-county-plane-crash/",
                PublishedUtc = published.AddHours(1),
                SourcePriority = 10
            },
            new NewsItem
            {
                Title = "Unrelated Guthrie sports notebook",
                SourceId = "gnl-news",
                SourceName = "Guthrie News Leader",
                Category = NewsCategory.News,
                Url = "https://www.guthrienewsleader.net/news/sports-notebook",
                PublishedUtc = published,
                SourcePriority = 20
            }
        };

        var deduped = NewsDeduplicator.Deduplicate(items);
        Assert.Equal(2, deduped.Count);
        Assert.Contains(deduped, i => i.SourceName == "Guthrie News Page");
        Assert.DoesNotContain(deduped, i => i.SourceName == "KOCO 5");
    }

    [Fact]
    public void Deduplicator_TreatsTrailingSlashUrlsAsSameStory()
    {
        var items = new[]
        {
            Item("https://guthrienewspage.com/story/", "Guthrie News Page", 10),
            Item("https://guthrienewspage.com/story", "Guthrie News Page", 10)
        };

        Assert.Single(NewsDeduplicator.Deduplicate(items));
    }

    private static NewsItem TvItem(string title) =>
        new()
        {
            Title = title,
            SourceId = "koco",
            SourceName = "KOCO 5",
            Category = NewsCategory.News,
            Url = "https://www.koco.com/article/example",
            RequiresLocalRelevanceFilter = true
        };

    private static NewsItem Item(string url, string source, int priority) =>
        new()
        {
            Title = "Shared headline about Guthrie",
            SourceId = source,
            SourceName = source,
            Category = NewsCategory.News,
            Url = url,
            PublishedUtc = DateTimeOffset.UtcNow,
            SourcePriority = priority
        };
}

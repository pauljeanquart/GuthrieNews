using GuthrieNews.Core.Fetching;
using GuthrieNews.Core.Models;
using GuthrieNews.Core.Services;

namespace GuthrieNews.Core.Tests;

public class NewsAggregatorTests
{
    [Fact]
    public async Task Refresh_IsolatesFailingSources_AndKeepsSuccessfulOnes()
    {
        var client = new StubFeedClient();
        var sources = new[]
        {
            new NewsSource
            {
                Id = "good",
                Name = "Good Source",
                Priority = 1,
                FetchAsync = (_, _) => Task.FromResult<IReadOnlyList<NewsItem>>(
                [
                    new NewsItem
                    {
                        Title = "Guthrie library holiday hours",
                        SourceId = "good",
                        SourceName = "Good Source",
                        Category = NewsCategory.News,
                        Url = "https://example.com/library",
                        PublishedUtc = new DateTimeOffset(2026, 12, 26, 15, 0, 0, TimeSpan.Zero)
                    }
                ])
            },
            new NewsSource
            {
                Id = "bad",
                Name = "Bad Source",
                Priority = 2,
                FetchAsync = (_, _) => throw new HttpRequestException("boom")
            },
            new NewsSource
            {
                Id = "slow",
                Name = "Slow Source",
                Priority = 3,
                FetchAsync = async (_, ct) =>
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), ct);
                    return [];
                }
            }
        };

        var aggregator = new NewsAggregator(client, sources, TimeSpan.FromMilliseconds(200));
        var digest = await aggregator.RefreshAsync(
            NewsWindow.LastDay,
            new DateTimeOffset(2026, 12, 26, 18, 0, 0, TimeSpan.Zero));

        Assert.Single(digest.Items);
        Assert.Equal(3, digest.Sources.Count);
        Assert.Contains(digest.Sources, s => s.SourceId == "good" && s.Succeeded);
        Assert.Contains(digest.Sources, s => s.SourceId == "bad" && !s.Succeeded);
        Assert.Contains(digest.Sources, s => s.SourceId == "slow" && !s.Succeeded);
        Assert.Contains("Last day", digest.WindowLabel);
    }

    private sealed class StubFeedClient : IFeedClient
    {
        public Task<string> GetStringAsync(string url, CancellationToken cancellationToken = default) =>
            Task.FromResult(string.Empty);
    }
}

using GuthrieNews.Core.Models;

namespace GuthrieNews.Core.Fetching;

public sealed class NewsSource
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required int Priority { get; init; }
    public required Func<IFeedClient, CancellationToken, Task<IReadOnlyList<NewsItem>>> FetchAsync { get; init; }
}

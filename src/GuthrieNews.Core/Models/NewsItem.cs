namespace GuthrieNews.Core.Models;

public sealed class NewsItem
{
    public required string Title { get; init; }
    public required string SourceName { get; init; }
    public required string SourceId { get; init; }
    public required NewsCategory Category { get; init; }
    public required string Url { get; init; }
    public DateTimeOffset? PublishedUtc { get; init; }
    public string? Snippet { get; init; }
    public bool RequiresLocalRelevanceFilter { get; init; }
    public int SourcePriority { get; init; }
}

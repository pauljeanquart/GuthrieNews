namespace GuthrieNews.Core.Models;

public sealed class SourceCheckResult
{
    public required string SourceId { get; init; }
    public required string SourceName { get; init; }
    public required bool Succeeded { get; init; }
    public required int ItemCount { get; init; }
    public required DateTimeOffset CheckedAtUtc { get; init; }
    public string? ErrorMessage { get; init; }
    public IReadOnlyList<NewsItem> Items { get; init; } = [];
}

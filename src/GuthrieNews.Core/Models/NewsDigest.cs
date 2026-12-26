namespace GuthrieNews.Core.Models;

public sealed class NewsDigest
{
    public required NewsWindow Window { get; init; }
    public required DateTimeOffset GeneratedAtUtc { get; init; }
    public required DateTimeOffset WindowStartCentral { get; init; }
    public required DateTimeOffset WindowEndCentral { get; init; }
    public required string WindowLabel { get; init; }
    public required IReadOnlyList<NewsItem> Items { get; init; }
    public required IReadOnlyList<SourceCheckResult> Sources { get; init; }

    public IReadOnlyList<NewsItem> NewsAndNotices =>
        Items.Where(i => i.Category is NewsCategory.News or NewsCategory.Notice).ToList();

    public IReadOnlyList<NewsItem> Obituaries =>
        Items.Where(i => i.Category == NewsCategory.Obituary).ToList();
}

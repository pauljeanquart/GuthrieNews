using GuthrieNews.Core.Fetching;
using GuthrieNews.Core.Filtering;
using GuthrieNews.Core.Models;
using GuthrieNews.Core.Time;

namespace GuthrieNews.Core.Services;

public sealed class NewsAggregator
{
    private readonly IFeedClient _client;
    private readonly IReadOnlyList<NewsSource> _sources;
    private readonly TimeSpan _sourceTimeout;

    public NewsAggregator(
        IFeedClient client,
        IReadOnlyList<NewsSource>? sources = null,
        TimeSpan? sourceTimeout = null)
    {
        _client = client;
        _sources = sources ?? NewsSourceCatalog.CreateDefault();
        _sourceTimeout = sourceTimeout ?? TimeSpan.FromSeconds(20);
    }

    public async Task<NewsDigest> RefreshAsync(
        NewsWindow window,
        DateTimeOffset? utcNow = null,
        CancellationToken cancellationToken = default)
    {
        var now = utcNow ?? DateTimeOffset.UtcNow;
        var sourceTasks = _sources.Select(source => CheckSourceAsync(source, now, cancellationToken));
        var sourceResults = await Task.WhenAll(sourceTasks).ConfigureAwait(false);

        var combined = sourceResults.SelectMany(result => result.Items);
        var relevant = LoganCountyRelevanceFilter.Apply(combined);
        var inWindow = DateWindowFilter.Apply(relevant, window, now);
        var deduped = NewsDeduplicator.Deduplicate(inWindow);
        var (start, end, label) = CentralTime.GetWindow(window, now);

        return new NewsDigest
        {
            Window = window,
            GeneratedAtUtc = now,
            WindowStartCentral = start,
            WindowEndCentral = end,
            WindowLabel = label,
            Items = deduped,
            Sources = sourceResults
                .Select(result => new SourceCheckResult
                {
                    SourceId = result.SourceId,
                    SourceName = result.SourceName,
                    Succeeded = result.Succeeded,
                    ItemCount = result.ItemCount,
                    CheckedAtUtc = result.CheckedAtUtc,
                    ErrorMessage = result.ErrorMessage,
                    Items = []
                })
                .ToList()
        };
    }

    private async Task<SourceCheckResult> CheckSourceAsync(
        NewsSource source,
        DateTimeOffset checkedAtUtc,
        CancellationToken cancellationToken)
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(_sourceTimeout);

        try
        {
            var items = await source.FetchAsync(_client, timeoutCts.Token).ConfigureAwait(false);
            return new SourceCheckResult
            {
                SourceId = source.Id,
                SourceName = source.Name,
                Succeeded = true,
                ItemCount = items.Count,
                CheckedAtUtc = checkedAtUtc,
                Items = items
            };
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Failure(source, checkedAtUtc, "Timed out while checking this source.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Failure(source, checkedAtUtc, FriendlyError(ex));
        }
    }

    private static SourceCheckResult Failure(NewsSource source, DateTimeOffset checkedAtUtc, string message) =>
        new()
        {
            SourceId = source.Id,
            SourceName = source.Name,
            Succeeded = false,
            ItemCount = 0,
            CheckedAtUtc = checkedAtUtc,
            ErrorMessage = message,
            Items = []
        };

    private static string FriendlyError(Exception ex) =>
        ex switch
        {
            HttpRequestException http when http.StatusCode is not null => $"HTTP {(int)http.StatusCode} {http.StatusCode}",
            HttpRequestException => "Network error while contacting the source.",
            TaskCanceledException => "Timed out while checking this source.",
            _ => string.IsNullOrWhiteSpace(ex.Message) ? ex.GetType().Name : ex.Message
        };
}

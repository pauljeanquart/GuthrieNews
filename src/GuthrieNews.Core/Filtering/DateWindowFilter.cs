using GuthrieNews.Core.Models;
using GuthrieNews.Core.Time;

namespace GuthrieNews.Core.Filtering;

public static class DateWindowFilter
{
    public static bool IsInWindow(NewsItem item, NewsWindow window, DateTimeOffset? utcNow = null)
    {
        if (item.PublishedUtc is null)
        {
            // Keep undated official notices in the 7-day view so they remain discoverable,
            // but hide them from the default last-day report.
            return window == NewsWindow.Last7Days && item.Category == NewsCategory.Notice;
        }

        var (start, end, _) = CentralTime.GetWindow(window, utcNow);
        var published = CentralTime.ToCentral(item.PublishedUtc.Value);
        return published >= start && published <= end;
    }

    public static IReadOnlyList<NewsItem> Apply(
        IEnumerable<NewsItem> items,
        NewsWindow window,
        DateTimeOffset? utcNow = null) =>
        items.Where(item => IsInWindow(item, window, utcNow)).ToList();
}

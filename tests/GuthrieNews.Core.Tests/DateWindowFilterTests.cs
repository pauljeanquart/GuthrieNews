using GuthrieNews.Core.Filtering;
using GuthrieNews.Core.Models;
using GuthrieNews.Core.Time;

namespace GuthrieNews.Core.Tests;

public class DateWindowFilterTests
{
    // Saturday, Dec 26, 2026 18:00 UTC = Saturday, Dec 26, 2026 12:00 CT
    private static readonly DateTimeOffset NowUtc = new(2026, 12, 26, 18, 0, 0, TimeSpan.Zero);

    [Fact]
    public void LastDay_IncludesYesterdayAndTodayInCentralTime()
    {
        var todayMorningCt = CentralTime.ToCentral(new DateTime(2026, 12, 26, 8, 0, 0)).ToUniversalTime();
        var yesterdayEveningCt = CentralTime.ToCentral(new DateTime(2026, 12, 25, 21, 0, 0)).ToUniversalTime();
        var twoDaysAgo = CentralTime.ToCentral(new DateTime(2026, 12, 24, 12, 0, 0)).ToUniversalTime();

        Assert.True(DateWindowFilter.IsInWindow(Item(todayMorningCt), NewsWindow.LastDay, NowUtc));
        Assert.True(DateWindowFilter.IsInWindow(Item(yesterdayEveningCt), NewsWindow.LastDay, NowUtc));
        Assert.False(DateWindowFilter.IsInWindow(Item(twoDaysAgo), NewsWindow.LastDay, NowUtc));
    }

    [Fact]
    public void UtcTimestamp_IsEvaluatedInCentralTime()
    {
        // 2026-12-26 04:30 UTC is still Friday Dec 25 evening in Central Time.
        var utc = new DateTimeOffset(2026, 12, 26, 4, 30, 0, TimeSpan.Zero);
        var central = CentralTime.ToCentral(utc);
        Assert.Equal(25, central.Day);
        Assert.True(DateWindowFilter.IsInWindow(Item(utc), NewsWindow.LastDay, NowUtc));
    }

    [Fact]
    public void Last7Days_IncludesItemsFromThePastWeek()
    {
        var sixDaysAgo = CentralTime.ToCentral(new DateTime(2026, 12, 20, 9, 0, 0)).ToUniversalTime();
        var eightDaysAgo = CentralTime.ToCentral(new DateTime(2026, 12, 18, 9, 0, 0)).ToUniversalTime();

        Assert.True(DateWindowFilter.IsInWindow(Item(sixDaysAgo), NewsWindow.Last7Days, NowUtc));
        Assert.False(DateWindowFilter.IsInWindow(Item(eightDaysAgo), NewsWindow.Last7Days, NowUtc));
        Assert.False(DateWindowFilter.IsInWindow(Item(sixDaysAgo), NewsWindow.LastDay, NowUtc));
    }

    [Fact]
    public void WindowLabel_MentionsCentralTime()
    {
        var (_, _, lastDay) = CentralTime.GetWindow(NewsWindow.LastDay, NowUtc);
        var (_, _, lastWeek) = CentralTime.GetWindow(NewsWindow.Last7Days, NowUtc);
        Assert.Contains("Last day", lastDay);
        Assert.Contains("Central Time", lastDay);
        Assert.Contains("Last 7 days", lastWeek);
    }

    private static NewsItem Item(DateTimeOffset publishedUtc) =>
        new()
        {
            Title = "Sample",
            SourceId = "test",
            SourceName = "Test",
            Category = NewsCategory.News,
            Url = "https://example.com/story",
            PublishedUtc = publishedUtc
        };
}

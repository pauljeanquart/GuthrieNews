using System.Globalization;
using GuthrieNews.Core.Models;

namespace GuthrieNews.Core.Time;

public static class CentralTime
{
    public const string IanaId = "America/Chicago";
    public const string WindowsId = "Central Standard Time";

    public static TimeZoneInfo Zone { get; } = ResolveZone();

    public static DateTimeOffset Now(DateTimeOffset? utcNow = null) =>
        TimeZoneInfo.ConvertTime(utcNow ?? DateTimeOffset.UtcNow, Zone);

    public static DateTimeOffset ToCentral(DateTimeOffset utc) =>
        TimeZoneInfo.ConvertTime(utc, Zone);

    public static DateTimeOffset ToCentral(DateTime unspecifiedLocal)
    {
        var unspecified = DateTime.SpecifyKind(unspecifiedLocal, DateTimeKind.Unspecified);
        var offset = Zone.GetUtcOffset(unspecified);
        return new DateTimeOffset(unspecified, offset);
    }

    public static (DateTimeOffset Start, DateTimeOffset End, string Label) GetWindow(
        NewsWindow window,
        DateTimeOffset? utcNow = null)
    {
        var now = Now(utcNow);
        var today = DateOnly.FromDateTime(now.DateTime);
        var startDate = window == NewsWindow.Last7Days ? today.AddDays(-6) : today.AddDays(-1);
        var start = ToCentral(startDate.ToDateTime(TimeOnly.MinValue));
        var end = ToCentral(today.ToDateTime(TimeOnly.MaxValue));
        var culture = CultureInfo.GetCultureInfo("en-US");
        var label = window == NewsWindow.Last7Days
            ? $"Last 7 days · {startDate.ToString("MMM d", culture)}–{today.ToString("MMM d, yyyy", culture)} (Central Time)"
            : $"Last day · {startDate.ToString("MMM d", culture)}–{today.ToString("MMM d, yyyy", culture)} (Central Time)";
        return (start, end, label);
    }

    public static string Format(DateTimeOffset? utc)
    {
        if (utc is null)
        {
            return "Date not listed";
        }

        var central = ToCentral(utc.Value);
        return central.ToString("ddd, MMM d, yyyy · h:mm tt", CultureInfo.GetCultureInfo("en-US")) + " CT";
    }

    private static TimeZoneInfo ResolveZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(IanaId);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById(WindowsId);
        }
        catch (InvalidTimeZoneException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById(WindowsId);
        }
    }
}

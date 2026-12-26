using System.Collections.ObjectModel;
using GuthrieNews.Core.Models;
using GuthrieNews.Core.Services;
using GuthrieNews.Core.Time;

namespace GuthrieNews.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly NewsAggregator _aggregator;
    private NewsWindow _window = NewsWindow.LastDay;
    private bool _showObituaries;
    private bool _isRefreshing;
    private bool _isBusy;
    private bool _showSourceSheet;
    private string _windowLabel = "Last day (Central Time)";
    private string _statusSummary = "Pull to refresh Guthrie news";
    private string _emptyTitle = "No stories in this window";
    private string _emptyDetail = "Nothing was published in the last day. Try Last 7 Days, or pull to refresh.";
    private NewsDigest? _digest;

    public MainViewModel(NewsAggregator aggregator)
    {
        _aggregator = aggregator;
        var (_, _, label) = CentralTime.GetWindow(NewsWindow.LastDay);
        _windowLabel = label;
    }

    public ObservableCollection<NewsItemViewModel> VisibleItems { get; } = [];
    public ObservableCollection<SourceStatusViewModel> SourceStatuses { get; } = [];

    public NewsWindow Window
    {
        get => _window;
        private set
        {
            if (SetProperty(ref _window, value))
            {
                Raise(nameof(IsLastDay));
                Raise(nameof(IsLast7Days));
            }
        }
    }

    public bool IsLastDay => Window == NewsWindow.LastDay;
    public bool IsLast7Days => Window == NewsWindow.Last7Days;

    public bool ShowObituaries
    {
        get => _showObituaries;
        private set
        {
            if (SetProperty(ref _showObituaries, value))
            {
                Raise(nameof(ShowNewsAndNotices));
            }
        }
    }

    public bool ShowNewsAndNotices => !ShowObituaries;

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public bool ShowSourceSheet
    {
        get => _showSourceSheet;
        set => SetProperty(ref _showSourceSheet, value);
    }

    public string WindowLabel
    {
        get => _windowLabel;
        set => SetProperty(ref _windowLabel, value);
    }

    public string StatusSummary
    {
        get => _statusSummary;
        set => SetProperty(ref _statusSummary, value);
    }

    public string EmptyTitle
    {
        get => _emptyTitle;
        set => SetProperty(ref _emptyTitle, value);
    }

    public string EmptyDetail
    {
        get => _emptyDetail;
        set => SetProperty(ref _emptyDetail, value);
    }

    public bool HasItems => VisibleItems.Count > 0;
    public bool ShowEmptyState => !IsBusy && VisibleItems.Count == 0;
    public Command? RefreshCommand { get; set; }

    public async Task InitializeAsync()
    {
        if (_digest is null)
        {
            await RefreshAsync();
        }
    }

    public async Task RefreshAsync()
    {
        if (IsBusy)
        {
            IsRefreshing = false;
            return;
        }

        IsBusy = true;
        Raise(nameof(ShowEmptyState));
        try
        {
            _digest = await _aggregator.RefreshAsync(Window);
            ApplyDigest();
        }
        catch (Exception ex)
        {
            StatusSummary = "Refresh failed. Check your connection and try again.";
            EmptyTitle = "Could not load the news report";
            EmptyDetail = ex.Message;
        }
        finally
        {
            IsBusy = false;
            IsRefreshing = false;
            Raise(nameof(HasItems));
            Raise(nameof(ShowEmptyState));
        }
    }

    public async Task SetWindowAsync(NewsWindow window)
    {
        if (Window == window && _digest is not null)
        {
            return;
        }

        Window = window;
        await RefreshAsync();
    }

    public void ShowNews()
    {
        ShowObituaries = false;
        ApplyVisibleItems();
    }

    public void ShowObituaryList()
    {
        ShowObituaries = true;
        ApplyVisibleItems();
    }

    public void ToggleSourceSheet() => ShowSourceSheet = !ShowSourceSheet;

    private void ApplyDigest()
    {
        if (_digest is null)
        {
            return;
        }

        WindowLabel = _digest.WindowLabel;
        SourceStatuses.Clear();
        foreach (var source in _digest.Sources)
        {
            SourceStatuses.Add(new SourceStatusViewModel(source));
        }

        var ok = _digest.Sources.Count(s => s.Succeeded);
        var failed = _digest.Sources.Count - ok;
        var refreshed = CentralTime.Format(_digest.GeneratedAtUtc);
        StatusSummary = failed == 0
            ? $"{ok} sources checked · {refreshed}"
            : $"{ok} sources checked, {failed} unavailable · {refreshed}";

        ApplyVisibleItems();
    }

    private void ApplyVisibleItems()
    {
        VisibleItems.Clear();
        if (_digest is null)
        {
            Raise(nameof(HasItems));
            Raise(nameof(ShowEmptyState));
            return;
        }

        var items = ShowObituaries ? _digest.Obituaries : _digest.NewsAndNotices;
        foreach (var item in items)
        {
            VisibleItems.Add(new NewsItemViewModel(item));
        }

        if (ShowObituaries)
        {
            EmptyTitle = Window == NewsWindow.LastDay
                ? "No obituaries in the last day"
                : "No obituaries in the last 7 days";
            EmptyDetail = "Obituaries from Guthrie News Page and the Guthrie News Leader will appear here with links to the original notices.";
        }
        else
        {
            EmptyTitle = Window == NewsWindow.LastDay
                ? "No news or notices in the last day"
                : "No news or notices in the last 7 days";
            EmptyDetail = "Local stories, official city and county updates, and Guthrie/Logan County TV coverage will appear here. Try Last 7 Days on a quiet day.";
        }

        Raise(nameof(HasItems));
        Raise(nameof(ShowEmptyState));
    }
}

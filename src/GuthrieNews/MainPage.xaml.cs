using GuthrieNews.Converters;
using GuthrieNews.Core.Models;
using GuthrieNews.Core.Services;
using GuthrieNews.ViewModels;

namespace GuthrieNews;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(NewsAggregator aggregator)
    {
        Resources.Add("LastDayBackground", new BoolToColorConverter(
            lightTrue: Color.FromArgb("#1B3A4B"),
            darkTrue: Color.FromArgb("#C4A35A"),
            lightFalse: Color.FromArgb("#E7DDD0"),
            darkFalse: Color.FromArgb("#2A3A42")));
        Resources.Add("LastDayText", new BoolToColorConverter(
            lightTrue: Colors.White,
            darkTrue: Color.FromArgb("#1B2428"),
            lightFalse: Color.FromArgb("#1B2428"),
            darkFalse: Color.FromArgb("#F3EEE4")));
        Resources.Add("StatusColor", new BoolToColorConverter(
            lightTrue: Color.FromArgb("#2E7D4F"),
            darkTrue: Color.FromArgb("#7DCEA0"),
            lightFalse: Color.FromArgb("#B23A48"),
            darkFalse: Color.FromArgb("#F0A3AB")));
        InitializeComponent();

        _viewModel = new MainViewModel(aggregator);
        _viewModel.RefreshCommand = new Command(async () => await _viewModel.RefreshAsync());
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }

    private async void OnLastDayClicked(object? sender, EventArgs e) =>
        await _viewModel.SetWindowAsync(NewsWindow.LastDay);

    private async void OnLast7DaysClicked(object? sender, EventArgs e) =>
        await _viewModel.SetWindowAsync(NewsWindow.Last7Days);

    private void OnNewsClicked(object? sender, EventArgs e) => _viewModel.ShowNews();

    private void OnObituariesClicked(object? sender, EventArgs e) => _viewModel.ShowObituaryList();

    private void OnSourcesClicked(object? sender, EventArgs e) => _viewModel.ToggleSourceSheet();

    private async void OnItemTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is NewsItemViewModel item)
        {
            await OpenUrlAsync(item.Url);
        }
    }

    private async void OnOpenSourceClicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: NewsItemViewModel item })
        {
            await OpenUrlAsync(item.Url);
        }
    }

    private static async Task OpenUrlAsync(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return;
        }

        try
        {
            await Browser.Default.OpenAsync(uri, BrowserLaunchMode.External);
        }
        catch (Exception)
        {
            await Launcher.Default.OpenAsync(uri);
        }
    }
}

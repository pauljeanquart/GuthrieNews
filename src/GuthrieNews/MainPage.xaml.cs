using GuthrieNews.Core.Models;
using GuthrieNews.Core.Services;
using GuthrieNews.ViewModels;

namespace GuthrieNews;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(NewsAggregator aggregator)
    {
        // Converters referenced by StaticResource must live in MainPage.xaml.
        // Adding them here before InitializeComponent is discarded when the
        // generated XAML assigns a new page ResourceDictionary.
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

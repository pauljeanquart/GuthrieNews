using Microsoft.Extensions.DependencyInjection;

namespace GuthrieNews;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        // Load App.xaml resources before any page is constructed. MainPage uses
        // StaticResource keys from the application dictionaries, and resolving
        // that page through constructor injection happens before this constructor
        // runs, which crashes immediately with "StaticResource not found".
        InitializeComponent();
        _services = services;
        UserAppTheme = AppTheme.Unspecified;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var mainPage = _services.GetRequiredService<MainPage>();
        return new Window(new AppShell(mainPage));
    }
}

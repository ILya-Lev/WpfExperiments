using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Popup.App;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private readonly ServiceProvider _serviceProvider;

    public App()
    {
        var services = new ServiceCollection();
        RegisterComponents(services);
        _serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions()
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    private static void RegisterComponents(IServiceCollection services)
    {
        services.AddSingleton<MainWindow>();
        services.AddSingleton<INotificationService, NotificationService>();
    }
}
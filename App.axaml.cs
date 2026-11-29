using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HubLink.Services;
using HubLink.ViewModels;
using HubLink.Views;
using Microsoft.Extensions.Configuration;

namespace HubLink;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var baseAddress = config["HubLink:ServiceBaseAddress"] ?? "http://127.0.0.1:5080";
            var branchCode  = config["HubLink:BranchCode"]        ?? "BR-001";
            var timeoutSec  = int.TryParse(config["HubLink:TimeoutSeconds"], out var t) ? t : 8;

            var http = new HttpClient
            {
                BaseAddress = new Uri(baseAddress),
                Timeout     = TimeSpan.FromSeconds(timeoutSec)
            };

            var service = new ShipmentService(http);
            var vm      = new MainWindowViewModel(service, branchCode);

            desktop.MainWindow = new MainWindow(vm);
        }

        base.OnFrameworkInitializationCompleted();
    }
}

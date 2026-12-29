using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MobileServer.ViewModels;
using MobileServer.Views;
using MobileServer.Network;
using System.Threading.Tasks;

namespace MobileServer;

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
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(),
            };
        }
        ServerHost ser = new ServerHost();
        _ = ser.MethodManager();
        base.OnFrameworkInitializationCompleted();

    }
    public async Task RunServerHost()
    {
        
    }

}
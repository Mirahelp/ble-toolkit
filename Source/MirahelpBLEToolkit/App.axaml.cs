using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace MirahelpBLEToolkit
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            AppHost.Start();

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                MainWindow window = new();
                desktop.MainWindow = window;
                if (desktop.Args is ["--check-startup"])
                {
                    window.Opened += (_, _) => Avalonia.Threading.Dispatcher.UIThread.Post(
                        () => desktop.Shutdown(window.Content is not null && window.Bounds.Width > 0 ? 0 : 1),
                        Avalonia.Threading.DispatcherPriority.Background);
                }
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}

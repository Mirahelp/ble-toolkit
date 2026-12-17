using Avalonia;
using System;

namespace MirahelpBLEToolkit
{
    internal class Program
    {
        [STAThread]
        public static Int32 Main(String[] args) => BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);

        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .WithInterFont()
                .LogToTrace();
    }
}

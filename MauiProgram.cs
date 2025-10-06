using Microsoft.Extensions.Logging;

#if ANDROID
using Plugin.LocalNotification;   // el using solo en Android
#endif

namespace Parcial_2
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

#if ANDROID
            // Extensión del plugin SOLO en Android (evita CS1061 en otros TFMs)
            builder.UseLocalNotification();
#endif

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}

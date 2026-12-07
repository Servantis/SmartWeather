using Microsoft.Extensions.Logging;

using SmartWeather.Configuration;
using SmartWeather.Services;
using SmartWeather.ViewModels;

namespace SmartWeather;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder =
            MauiApp.CreateBuilder();


        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont(
                    "OpenSans-Regular.ttf",
                    "OpenSansRegular"
                );

                fonts.AddFont(
                    "OpenSans-Semibold.ttf",
                    "OpenSansSemibold"
                );
            });


        // =============================================
        // HTTP Client
        // =============================================

        var httpClient = new HttpClient
        {
            BaseAddress =
                new Uri(ApiSettings.BaseUrl),

            Timeout =
                TimeSpan.FromSeconds(20)
        };


        builder.Services.AddSingleton(
            httpClient
        );


        // =============================================
        // Services
        // =============================================

        builder.Services.AddSingleton<
            WeatherApiService
        >();


        // =============================================
        // ViewModels
        // =============================================

        builder.Services.AddTransient<
            MainPageViewModel
        >();


        // =============================================
        // Views
        // =============================================

        builder.Services.AddTransient<
            MainPage
        >();


        builder.Services.AddSingleton<
            AppShell
        >();


#if DEBUG
        builder.Logging.AddDebug();
#endif


        return builder.Build();
    }
}
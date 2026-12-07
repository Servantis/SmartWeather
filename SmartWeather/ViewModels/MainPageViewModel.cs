using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using SmartWeather.Models;
using SmartWeather.Services;

namespace SmartWeather.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    private readonly WeatherApiService _weatherApiService;


    public MainPageViewModel(
        WeatherApiService weatherApiService)
    {
        _weatherApiService = weatherApiService;
    }


    // =====================================================
    // API Response
    // =====================================================

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasData))]
    [NotifyPropertyChangedFor(nameof(TemperatureText))]
    [NotifyPropertyChangedFor(nameof(PressureText))]
    [NotifyPropertyChangedFor(nameof(HumidityText))]
    [NotifyPropertyChangedFor(nameof(TrendText))]
    [NotifyPropertyChangedFor(nameof(TrendIcon))]
    [NotifyPropertyChangedFor(nameof(UpperBodyText))]
    [NotifyPropertyChangedFor(nameof(LowerBodyText))]
    [NotifyPropertyChangedFor(nameof(ShoesText))]
    [NotifyPropertyChangedFor(nameof(AdditionalText))]
    [NotifyPropertyChangedFor(nameof(SummaryText))]
    [NotifyPropertyChangedFor(nameof(SourceText))]
    [NotifyPropertyChangedFor(nameof(LastUpdatedText))]
    private WeatherRecommendationResponse? response;


    // =====================================================
    // Status
    // =====================================================

    [ObservableProperty]
    private bool isBusy;


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? errorMessage;


    // =====================================================
    // UI Properties
    // =====================================================

    public bool HasData =>
        Response is not null;


    public bool HasError =>
        !string.IsNullOrWhiteSpace(ErrorMessage);


    public string TemperatureText =>
        Response is null
            ? "-- °C"
            : $"{Response.Weather.Temperature:0.0} °C";


    public string PressureText =>
        Response is null
            ? "-- hPa"
            : $"{Response.Weather.Pressure:0.0} hPa";


    public string HumidityText =>
        Response is null
            ? "-- %"
            : $"{Response.Weather.Humidity:0.0} %";


    public string UpperBodyText =>
        Response?.Recommendation.UpperBody
        ?? "--";


    public string LowerBodyText =>
        Response?.Recommendation.LowerBody
        ?? "--";


    public string ShoesText =>
        Response?.Recommendation.Shoes
        ?? "--";


    public string SummaryText =>
        Response?.Recommendation.Summary
        ?? string.Empty;


    public string AdditionalText
    {
        get
        {
            var additional =
                Response?.Recommendation.Additional;

            if (additional is null ||
                additional.Count == 0)
            {
                return "Keine zusätzlichen Hinweise.";
            }

            return string.Join(
                Environment.NewLine,
                additional.Select(
                    item => $"• {item}"
                )
            );
        }
    }


    public string TrendIcon
    {
        get
        {
            var trend =
                Response?.Weather
                    .PressureTrend.Trend;

            return trend switch
            {
                "strongly_rising" => "↑↑",
                "rising" => "↗",
                "stable" => "→",
                "falling" => "↘",
                "strongly_falling" => "↓↓",
                _ => "–"
            };
        }
    }


    public string TrendText
    {
        get
        {
            var trend =
                Response?.Weather.PressureTrend;

            if (trend is null ||
                trend.Status != "ok")
            {
                return "Noch keine Trenddaten";
            }

            return $"{TrendIcon} {trend.TrendLabel}";
        }
    }


    public string SourceText =>
        Response?.RecommendationSource switch
        {
            "openai" => "KI-Empfehlung",
            "rules" => "Regelbasierter Fallback",
            _ => ""
        };


    public string LastUpdatedText
    {
        get
        {
            if (Response is null)
                return "--";

            var localTime =
                Response.Weather.Timestamp
                    .ToLocalTime();

            return localTime.ToString(
                "dd.MM.yyyy • HH:mm"
            );
        }
    }


    // =====================================================
    // Daten laden
    // =====================================================

    [RelayCommand]
    private async Task LoadWeatherAsync()
    {
        if (IsBusy)
            return;


        try
        {
            IsBusy = true;
            ErrorMessage = null;


            Response =
                await _weatherApiService
                    .GetRecommendationAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"Wetterdaten konnten nicht " +
                $"geladen werden.{Environment.NewLine}" +
                ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
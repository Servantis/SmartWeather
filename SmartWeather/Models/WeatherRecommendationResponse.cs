using System.Text.Json.Serialization;

namespace SmartWeather.Models;

public sealed class WeatherRecommendationResponse
{
    [JsonPropertyName("recommendation")]
    public RecommendationData Recommendation { get; set; } = new();

    [JsonPropertyName("recommendation_source")]
    public string RecommendationSource { get; set; } = string.Empty;

    [JsonPropertyName("weather")]
    public WeatherData Weather { get; set; } = new();
}


public sealed class WeatherData
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTimeOffset Timestamp { get; set; }

    [JsonPropertyName("temperature")]
    public double Temperature { get; set; }

    [JsonPropertyName("pressure")]
    public double Pressure { get; set; }

    [JsonPropertyName("humidity")]
    public double Humidity { get; set; }

    [JsonPropertyName("pressure_trend")]
    public PressureTrendData PressureTrend { get; set; } = new();
}


public sealed class RecommendationData
{
    [JsonPropertyName("upper_body")]
    public string UpperBody { get; set; } = string.Empty;

    [JsonPropertyName("lower_body")]
    public string LowerBody { get; set; } = string.Empty;

    [JsonPropertyName("shoes")]
    public string Shoes { get; set; } = string.Empty;

    [JsonPropertyName("additional")]
    public List<string> Additional { get; set; } = [];

    [JsonPropertyName("summary")]
    public string Summary { get; set; } = string.Empty;
}


public sealed class PressureTrendData
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("trend")]
    public string Trend { get; set; } = string.Empty;

    [JsonPropertyName("trend_label")]
    public string TrendLabel { get; set; } = string.Empty;

    [JsonPropertyName("current_pressure")]
    public double? CurrentPressure { get; set; }

    [JsonPropertyName("reference_pressure")]
    public double? ReferencePressure { get; set; }

    [JsonPropertyName("change_hpa")]
    public double? ChangeHpa { get; set; }

    [JsonPropertyName("normalized_change_3h_hpa")]
    public double? NormalizedChange3hHpa { get; set; }

    [JsonPropertyName("period_hours")]
    public double? PeriodHours { get; set; }

    [JsonPropertyName("reference_timestamp")]
    public DateTimeOffset? ReferenceTimestamp { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
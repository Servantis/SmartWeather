using System.Text.Json;
using SmartWeather.Configuration;
using SmartWeather.Models;

namespace SmartWeather.Services;

public sealed class WeatherApiService
{
    private readonly HttpClient _httpClient;

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };


    public WeatherApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    public async Task<WeatherRecommendationResponse>
        GetRecommendationAsync(
            CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "smartweather/recommendation"
        );

        request.Headers.Add(
            "X-Api-Key",
            Secrets.ApiKey
        );


        using var response =
            await _httpClient.SendAsync(
                request,
                cancellationToken
            );


        var json =
            await response.Content.ReadAsStringAsync(
                cancellationToken
            );


        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"SmartWeather API Fehler " +
                $"{(int)response.StatusCode}: {json}"
            );
        }


        var result =
            JsonSerializer.Deserialize<
                WeatherRecommendationResponse
            >(
                json,
                _jsonOptions
            );


        if (result is null)
        {
            throw new InvalidOperationException(
                "Die SmartWeather API lieferte " +
                "keine gültigen Daten."
            );
        }


        return result;
    }
}
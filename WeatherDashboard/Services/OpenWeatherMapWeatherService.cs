using System.Net;
using System.Text.Json;
using WeatherDashboard.Models;

namespace WeatherDashboard.Services;

public sealed class OpenWeatherMapWeatherService : IWeatherService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public OpenWeatherMapWeatherService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<ClimatologicalQuery> GetCurrentWeatherAsync(string capital, CancellationToken cancellationToken)
    {
        var apiKey = _configuration["OpenWeatherMap:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey.Contains("COLOQUE_SUA_CHAVE_AQUI", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Configure the OpenWeatherMap API key in appsettings.json (OpenWeatherMap:ApiKey).");

        var units = _configuration["OpenWeatherMap:Units"] ?? "metric";
        var language = _configuration["OpenWeatherMap:Language"] ?? "pt_br";

        var url = $"https://api.openweathermap.org/data/2.5/weather?q={Uri.EscapeDataString(capital)},BR&appid={Uri.EscapeDataString(apiKey)}&units={units}&lang={language}";

        var http = _httpClientFactory.CreateClient();

        using var response = await http.GetAsync(url, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            throw new InvalidOperationException("Invalid OpenWeatherMap API key (401). Check the APPID.");

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new InvalidOperationException($"Failed to fetch from OpenWeatherMap ({(int)response.StatusCode}). Body: {body}");
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        var root = json.RootElement;
        var main = root.GetProperty("main");
        var wind = root.GetProperty("wind");
        var weatherArray = root.GetProperty("weather");

        var description = weatherArray.GetArrayLength() > 0
            ? weatherArray[0].GetProperty("description").GetString() ?? string.Empty
            : string.Empty;

        var query = new ClimatologicalQuery
        {
            Capital = capital,
            QueryDateTime = DateTime.UtcNow,
            CurrentTemperatureC = main.GetProperty("temp").GetDecimal(),
            MinTemperatureC = main.GetProperty("temp_min").GetDecimal(),
            MaxTemperatureC = main.GetProperty("temp_max").GetDecimal(),
            HumidityPercent = main.GetProperty("humidity").GetInt32(),
            PressureHpa = main.GetProperty("pressure").GetInt32(),
            WindSpeedMs = wind.TryGetProperty("speed", out var speed) ? speed.GetDecimal() : 0,
            Description = description
        };

        return query;
    }
}
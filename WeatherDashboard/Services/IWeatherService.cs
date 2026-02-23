using WeatherDashboard.Models;

namespace WeatherDashboard.Services;

public interface IWeatherService
{
    Task<ClimatologicalQuery> GetCurrentWeatherAsync(string capital, CancellationToken cancellationToken);
}
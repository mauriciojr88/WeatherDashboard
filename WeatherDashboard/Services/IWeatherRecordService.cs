using WeatherDashboard.Models;

namespace WeatherDashboard.Services;

public interface IWeatherRecordService
{
    Task<string> GetSelectedCapitalAsync(CancellationToken cancellationToken);

    Task SetSelectedCapitalAsync(string capital, CancellationToken cancellationToken);

    Task RecordCurrentWeatherAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<ClimatologicalQuery>> GetQueriesAsync(
        string capital,
        DateTime startDateLocal,
        DateTime endDateLocal,
        CancellationToken cancellationToken);

    Task<DashboardViewModel.DailyStatisticsViewModel> CalculateDailyStatisticsAsync(
        string capital,
        DateTime dayLocal,
        CancellationToken cancellationToken);

    Task<ClimatologicalQuery?> GetLastQueryAsync(string capital, CancellationToken cancellationToken);
}
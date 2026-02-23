using WeatherDashboard.Data;
using WeatherDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace WeatherDashboard.Services;

public sealed class WeatherRecordService : IWeatherRecordService
{
    private readonly ApplicationDbContext _db;
    private readonly IWeatherService _weatherService;

    public WeatherRecordService(ApplicationDbContext db, IWeatherService weatherService)
    {
        _db = db;
        _weatherService = weatherService;
    }

    public async Task<string> GetSelectedCapitalAsync(CancellationToken cancellationToken)
    {
        var config = await _db.Configurations.FirstAsync(cancellationToken);
        return config.SelectedCapital;
    }

    public async Task SetSelectedCapitalAsync(string capital, CancellationToken cancellationToken)
    {
        var config = await _db.Configurations.FirstAsync(cancellationToken);
        config.SelectedCapital = capital;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RecordCurrentWeatherAsync(CancellationToken cancellationToken)
    {
        var capital = await GetSelectedCapitalAsync(cancellationToken);
        var query = await _weatherService.GetCurrentWeatherAsync(capital, cancellationToken);

        _db.ClimatologicalQueries.Add(query);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ClimatologicalQuery>> GetQueriesAsync(
        string capital,
        DateTime startDateLocal,
        DateTime endDateLocal,
        CancellationToken cancellationToken)
    {
        var startUtc = DateTime.SpecifyKind(startDateLocal, DateTimeKind.Local).ToUniversalTime();
        var endUtc = DateTime.SpecifyKind(endDateLocal, DateTimeKind.Local).ToUniversalTime()
            .AddDays(1).AddTicks(-1);

        return await _db.ClimatologicalQueries
            .AsNoTracking()
            .Where(q => q.Capital == capital && q.QueryDateTime >= startUtc && q.QueryDateTime <= endUtc)
            .OrderBy(q => q.QueryDateTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<ClimatologicalQuery?> GetLastQueryAsync(string capital, CancellationToken cancellationToken)
    {
        return await _db.ClimatologicalQueries
            .AsNoTracking()
            .Where(q => q.Capital == capital)
            .OrderByDescending(q => q.QueryDateTime)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<DashboardViewModel.DailyStatisticsViewModel> CalculateDailyStatisticsAsync(
        string capital,
        DateTime dayLocal,
        CancellationToken cancellationToken)
    {
        var queries = await GetQueriesAsync(capital, dayLocal.Date, dayLocal.Date, cancellationToken);

        if (queries.Count == 0)
            return new DashboardViewModel.DailyStatisticsViewModel();

        var minTemp = queries.Min(q => q.MinTemperatureC);
        var maxTemp = queries.Max(q => q.MaxTemperatureC);
        var avgTemp = queries.Average(q => q.CurrentTemperatureC);
        var avgHumidity = (int)Math.Round(queries.Average(q => q.HumidityPercent));
        var avgWind = queries.Average(q => q.WindSpeedMs);

        return new DashboardViewModel.DailyStatisticsViewModel
        {
            MinTemperatureC = minTemp,
            MaxTemperatureC = maxTemp,
            AverageTemperatureC = Math.Round(avgTemp, 1),
            AverageHumidityPercent = avgHumidity,
            AverageWindSpeedMs = Math.Round(avgWind, 1),
            TotalRecordsToday = queries.Count
        };
    }
}
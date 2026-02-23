using WeatherDashboard.Services;

namespace WeatherDashboard.Background;

public sealed class BackgroundWeatherCollector : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<BackgroundWeatherCollector> _logger;
    private readonly IConfiguration _configuration;

    public BackgroundWeatherCollector(
        IServiceProvider serviceProvider,
        ILogger<BackgroundWeatherCollector> logger,
        IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalMinutes = _configuration.GetValue<int>("AutomaticCollection:IntervalInMinutes", 15);
        var interval = TimeSpan.FromMinutes(Math.Max(1, intervalMinutes));

        _logger.LogInformation("Automatic weather collection started. Interval: {Interval}.", interval);

        await CollectOnceAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(interval, stoppingToken);
                await CollectOnceAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _logger.LogInformation("Automatic weather collection stopped.");
    }

    private async Task CollectOnceAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var recorder = scope.ServiceProvider.GetRequiredService<IWeatherRecordService>();

            await recorder.RecordCurrentWeatherAsync(cancellationToken);

            _logger.LogInformation("Weather data recorded successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to record automatic weather data.");
        }
    }
}
namespace WeatherDashboard.Models;

public sealed class DashboardViewModel
{
    public string SelectedCapital { get; set; } = "Curitiba";

    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(-1);

    public DateTime EndDate { get; set; } = DateTime.Today;

    public IReadOnlyList<string> AvailableCapitals { get; set; } = Array.Empty<string>();

    public ClimatologicalQuery? LastQuery { get; set; }

    public DailyStatisticsViewModel DailyStatistics { get; set; } = new();

    public sealed class DailyStatisticsViewModel
    {
        public decimal MinTemperatureC { get; set; }

        public decimal MaxTemperatureC { get; set; }

        public decimal AverageTemperatureC { get; set; }

        public int AverageHumidityPercent { get; set; }

        public decimal AverageWindSpeedMs { get; set; }

        public int TotalRecordsToday { get; set; }
    }
}
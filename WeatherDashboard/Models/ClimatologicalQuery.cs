namespace WeatherDashboard.Models;

public sealed class ClimatologicalQuery
{
    public long Id { get; set; }

    public string Capital { get; set; } = string.Empty;
    
    public DateTime QueryDateTime { get; set; }

    public decimal CurrentTemperatureC { get; set; }

    public decimal MinTemperatureC { get; set; }

    public decimal MaxTemperatureC { get; set; }

    public int HumidityPercent { get; set; }

    public int PressureHpa { get; set; }

    public decimal WindSpeedMs { get; set; }

    public string Description { get; set; } = string.Empty;
}
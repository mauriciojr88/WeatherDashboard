using WeatherDashboard.Data;
using WeatherDashboard.Models;
using WeatherDashboard.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace WeatherDashboard.Tests;

public sealed class WeatherRecordServiceTests
{
    private static ApplicationDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new ApplicationDbContext(options);

        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();

        return db;
    }

    [Fact]
    public async Task CalculateDailyStatisticsAsync_DeveConsiderarApenasA_Capital_Informada()
    {
        using var db = CreateDb();

        db.Configurations.Add(new ApplicationConfiguration { SelectedCapital = "Curitiba" });

        var hojeUtc = DateTime.UtcNow.Date.AddHours(10);

        db.ClimatologicalQueries.AddRange(
            new ClimatologicalQuery
            {
                Capital = "Curitiba",
                QueryDateTime = hojeUtc.AddMinutes(0),
                CurrentTemperatureC = 20,
                MinTemperatureC = 18,
                MaxTemperatureC = 22,
                HumidityPercent = 60,
                WindSpeedMs = 2,
                PressureHpa = 1000,
                Description = "clear sky"
            },
            new ClimatologicalQuery
            {
                Capital = "São Paulo",
                QueryDateTime = hojeUtc.AddMinutes(15),
                CurrentTemperatureC = 24,
                MinTemperatureC = 19,
                MaxTemperatureC = 25,
                HumidityPercent = 70,
                WindSpeedMs = 4,
                PressureHpa = 1002,
                Description = "cloudy"
            }
        );

        await db.SaveChangesAsync();

        var weatherMock = new Mock<IWeatherService>();
        var service = new WeatherRecordService(db, weatherMock.Object);

        var stats = await service.CalculateDailyStatisticsAsync("Curitiba", DateTime.UtcNow.Date, CancellationToken.None);

        stats.TotalRecordsToday.Should().Be(1);
        stats.MinTemperatureC.Should().Be(18);
        stats.MaxTemperatureC.Should().Be(22);
        stats.AverageTemperatureC.Should().Be(20.0m);
        stats.AverageHumidityPercent.Should().Be(60);
        stats.AverageWindSpeedMs.Should().Be(2.0m);
    }
}
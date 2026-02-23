using WeatherDashboard.Models;
using WeatherDashboard.Services;
using Microsoft.AspNetCore.Mvc;

namespace WeatherDashboard.Controllers;

public sealed class HomeController : Controller
{
    private readonly IWeatherRecordService _weatherRecorder;

    public HomeController(IWeatherRecordService weatherRecorder)
    {
        _weatherRecorder = weatherRecorder;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken)
    {
        var capital = await _weatherRecorder.GetSelectedCapitalAsync(cancellationToken);

        var vm = new DashboardViewModel
        {
            SelectedCapital = capital,
            AvailableCapitals = StateCapital.Capitals,
            StartDate = startDate?.Date ?? DateTime.Today.AddDays(-2),
            EndDate = endDate?.Date ?? DateTime.Today
        };

        vm.LastQuery = await _weatherRecorder.GetLastQueryAsync(capital, cancellationToken);
        vm.DailyStatistics = await _weatherRecorder.CalculateDailyStatisticsAsync(capital, DateTime.Today, cancellationToken);

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeCapital(string capital, CancellationToken cancellationToken)
    {
        if (!StateCapital.Capitals.Contains(capital))
            return BadRequest("Invalid capital city.");

        await _weatherRecorder.SetSelectedCapitalAsync(capital, cancellationToken);

        await _weatherRecorder.RecordCurrentWeatherAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Data(string capital, DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        if (!StateCapital.Capitals.Contains(capital))
            return BadRequest("Invalid capital city.");

        if (endDate.Date < startDate.Date)
            return BadRequest("Invalid date range.");

        var queries = await _weatherRecorder.GetQueriesAsync(capital, startDate.Date, endDate.Date, cancellationToken);

        var response = new
        {
            itens = queries.Select(q => new
            {
                dataHora = q.QueryDateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                temp = q.CurrentTemperatureC,
                tempMin = q.MinTemperatureC,
                tempMax = q.MaxTemperatureC,
                umidade = q.HumidityPercent,
                vento = q.WindSpeedMs,
                pressao = q.PressureHpa
            })
        };

        return Json(response);
    }

    public IActionResult Error() => View();
}
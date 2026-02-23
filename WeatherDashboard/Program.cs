using WeatherDashboard.Background;
using WeatherDashboard.Data;
using WeatherDashboard.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseInMemoryDatabase("WeatherDashboardDb");
});

builder.Services.AddHttpClient();

builder.Services.AddScoped<IWeatherService, OpenWeatherMapWeatherService>();
builder.Services.AddScoped<IWeatherRecordService, WeatherRecordService>();

builder.Services.AddHostedService<BackgroundWeatherCollector>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
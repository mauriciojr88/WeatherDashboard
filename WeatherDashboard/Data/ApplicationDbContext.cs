using WeatherDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace WeatherDashboard.Data;

public sealed class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<ClimatologicalQuery> ClimatologicalQueries => Set<ClimatologicalQuery>();
    public DbSet<ApplicationConfiguration> Configurations => Set<ApplicationConfiguration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClimatologicalQuery>()
            .HasIndex(q => new { q.Capital, q.QueryDateTime });

        modelBuilder.Entity<ApplicationConfiguration>().HasData(new ApplicationConfiguration
        {
            Id = 1,
            SelectedCapital = "Curitiba"
        });
    }
}
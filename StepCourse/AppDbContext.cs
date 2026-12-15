using Microsoft.EntityFrameworkCore;

namespace StepCourse;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Simulation> Simulations => Set<Simulation>();
    public DbSet<ReportItem> ReportItems => Set<ReportItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReportItem>().OwnsOne(x => x.WorstLoadingStep);
    }
}
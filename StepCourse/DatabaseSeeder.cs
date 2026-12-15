namespace StepCourse;

public static class DatabaseSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Simulations.Any())
        {
            return;
        }

        var simulation = new Simulation
        {
            Id = Guid.NewGuid(),
            Name = "Summer peak",
            TimeZoneId = "America/New_York"
        };

        db.Simulations.Add(simulation);

        db.ReportItems.AddRange(
            new ReportItem
            {
                SimulationId = simulation.Id,
                DeviceNumber = "TX-100",
                WorstLoadingPercent = 87.5,
                WorstLoadingStep = new SimulationStep
                {
                    Timestamp = new DateTimeOffset(2026, 7, 15, 18, 0, 0, TimeSpan.Zero)
                }
            },
            new ReportItem
            {
                SimulationId = simulation.Id,
                DeviceNumber = "TX-200",
                WorstLoadingPercent = 112.3,
                WorstLoadingStep = new SimulationStep
                {
                    Timestamp = new DateTimeOffset(2026, 1, 15, 18, 0, 0, TimeSpan.Zero)
                }
            },
            new ReportItem
            {
                SimulationId = simulation.Id,
                DeviceNumber = "TX-300",
                WorstLoadingPercent = 0
            });

        db.SaveChanges();
    }
}
using Microsoft.EntityFrameworkCore;

namespace StepCourse;

public class Query
{
    public string? Hello() => "Hello, GraphQL!";

    public async Task<List<Simulation>> GetSimulationsAsync(
        AppDbContext db,
        CancellationToken cancellationToken) =>
        await db.Simulations.ToListAsync(cancellationToken);
    
    public async Task<List<ReportItem>> GetItemsAsync(
        AppDbContext db,
        CancellationToken cancellationToken) =>
        await db.ReportItems.ToListAsync(cancellationToken);
}
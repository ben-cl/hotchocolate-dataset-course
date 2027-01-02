using GreenDonut.Data;
using Microsoft.EntityFrameworkCore;

namespace StepCourse;

public class Query
{
    public string? Hello() => "Hello, GraphQL!";

    public async Task<List<Simulation>> GetSimulationsAsync(
        AppDbContext db,
        CancellationToken cancellationToken) =>
        await db.Simulations.ToListAsync(cancellationToken);
    
    [UseFiltering(typeof(ReportItemFilterType))]
    [UseSorting(typeof(ReportItemSortType))]
    public async Task<List<ReportItem>> GetItemsAsync(
        AppDbContext db,
        QueryContext<ReportItem> query,
        CancellationToken cancellationToken) =>
        await db.ReportItems
            .AsNoTracking()
            .With(query)
            .ToListAsync(cancellationToken);
    
    // Alternative not taken: let HotChocolate apply the projection.
    // Needs .AddProjections() in Program.cs and "using HotChocolate.Data;" here.
    // Fails on worstLoadingStep { hour }: it looks for Hour on the stored SimulationStep,
    // but Hour only exists on SimulationStepProjection, after the resolver has run.
    // [UseProjection]
    // public IQueryable<ReportItem> GetItems(AppDbContext db) => db.ReportItems;
    
    // Alternative not taken: load complete rows.
    // It works, but the SQL always reads every column, even for { items { deviceNumber } }.
    // public async Task<List<ReportItem>> GetItemsAsync(
    //     AppDbContext db,
    //     CancellationToken cancellationToken) =>
    //     await db.ReportItems.ToListAsync(cancellationToken);
}
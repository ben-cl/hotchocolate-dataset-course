using GreenDonut;
using Microsoft.EntityFrameworkCore;

namespace StepCourse;

public sealed class TimeZoneBySimulationIdDataLoader(
    IDbContextFactory<AppDbContext> dbContextFactory,
    IBatchScheduler batchScheduler,
    DataLoaderOptions options)
    : BatchDataLoader<Guid, string>(batchScheduler, options)
{
    protected override async Task<IReadOnlyDictionary<Guid, string>> LoadBatchAsync(
        IReadOnlyList<Guid> keys,
        CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Simulations
            .Where(s => keys.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.TimeZoneId, cancellationToken);
    }
}
using HotChocolate.Types;

namespace StepCourse;

public sealed class ReportItemType : ObjectType<ReportItem>
{
    protected override void Configure(IObjectTypeDescriptor<ReportItem> descriptor)
    {
        descriptor.Field(x => x.WorstLoadingStep)
            .Type<SimulationStepType>()
            .ParentRequires<ReportItem>(x => new { x.SimulationId, x.WorstLoadingStep })
            .Resolve(async context =>
            {
                var item = context.Parent<ReportItem>();

                if (item.WorstLoadingStep is null)
                {
                    return null;
                }

                var timeZoneId = await context
                    .Service<TimeZoneBySimulationIdDataLoader>()
                    .LoadRequiredAsync(item.SimulationId, context.RequestAborted);

                return SimulationStepProjection.Create(item.WorstLoadingStep, timeZoneId);
            });
    }
}
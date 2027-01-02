using HotChocolate.Data.Filters;

namespace StepCourse;

public sealed class ReportItemFilterType : FilterInputType<ReportItem>
{
    protected override void Configure(IFilterInputTypeDescriptor<ReportItem> descriptor)
    {
        descriptor.Field(ReportItemExpressions.WorstLoadingStepHour)
            .Name("worstLoadingStepHour");
    }
}
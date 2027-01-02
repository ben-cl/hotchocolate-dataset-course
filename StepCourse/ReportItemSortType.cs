using HotChocolate.Data.Sorting;

namespace StepCourse;

public sealed class ReportItemSortType : SortInputType<ReportItem>
{
    protected override void Configure(ISortInputTypeDescriptor<ReportItem> descriptor)
    {
        descriptor.Field(ReportItemExpressions.WorstLoadingStepHour)
            .Name("worstLoadingStepHour");
    }
}
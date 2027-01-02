using System.Linq.Expressions;

namespace StepCourse;

public static class ReportItemExpressions
{
    public static readonly Expression<Func<ReportItem, int>> WorstLoadingStepHour = x =>
        TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
            x.WorstLoadingStep!.Timestamp.UtcDateTime,
            x.Simulation!.TimeZoneId).Hour;
}
namespace StepCourse;

public sealed record SimulationStepProjection
{
    public required DateTimeOffset Timestamp { get; init; }
    public required string Formatted { get; init; }
    public int Year { get; init; }
    public int Month { get; init; }
    public int Day { get; init; }
    public int Hour { get; init; }
    public int Minute { get; init; }

    public static SimulationStepProjection Create(SimulationStep step, string timeZoneId)
    {
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        var local = TimeZoneInfo.ConvertTime(step.Timestamp, timeZone);

        return new SimulationStepProjection
        {
            Timestamp = step.Timestamp,
            Formatted = local.ToString("O"),
            Year = local.Year,
            Month = local.Month,
            Day = local.Day,
            Hour = local.Hour,
            Minute = local.Minute
        };
    }
}
namespace StepCourse;

public sealed record SimulationStep
{
    public required DateTimeOffset Timestamp { get; init; }
}
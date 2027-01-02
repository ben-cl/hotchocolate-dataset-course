namespace StepCourse;

public sealed class ReportItem
{
    public int Id { get; init; }
    public Guid SimulationId { get; init; }
    [GraphQLIgnore]
    public Simulation? Simulation { get; init; }
    public required string DeviceNumber { get; init; }
    public double WorstLoadingPercent { get; init; }
    public SimulationStep? WorstLoadingStep { get; init; }
}
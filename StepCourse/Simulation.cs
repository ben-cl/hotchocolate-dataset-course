namespace StepCourse;

public sealed class Simulation
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string TimeZoneId { get; init; }
    
    public string DisplayName => $"{Name} ({TimeZoneId})";
}
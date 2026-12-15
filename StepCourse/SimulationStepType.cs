using HotChocolate.Types;

namespace StepCourse;

public sealed class SimulationStepType : ObjectType<SimulationStepProjection>
{
    protected override void Configure(IObjectTypeDescriptor<SimulationStepProjection> descriptor)
    {
        descriptor.Name("SimulationStep");
    }
}
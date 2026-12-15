using HotChocolate.Types;

namespace StepCourse;

public sealed class SimulationType : ObjectType<Simulation>
{
    protected override void Configure(IObjectTypeDescriptor<Simulation> descriptor)
    {
        descriptor.Description("One run of the power grid simulator.");

        descriptor.Field(x => x.TimeZoneId)
            .Name("timeZone")
            .Description("IANA time zone, e.g. America/New_York.");

        descriptor.Field(x => x.DisplayName).Ignore();

        descriptor.Field("nameLength")
            .Type<NonNullType<IntType>>()
            .Resolve(context => context.Parent<Simulation>().Name.Length);
    }
}
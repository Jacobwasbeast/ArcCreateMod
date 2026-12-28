using ConsolesForever.Blocks.States;

namespace ArcCreate.Fans.Treatments;

public interface IAirCatalyst
{
    AirCatalyst GetCatalyst(BlockState state);
}

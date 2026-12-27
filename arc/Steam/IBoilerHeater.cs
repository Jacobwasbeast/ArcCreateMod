using ConsolesForever.Blocks.States;

namespace ArcCreate.Steam;

public interface IBoilerHeater
{
    int GetBoilerHeat(BlockState state);
}

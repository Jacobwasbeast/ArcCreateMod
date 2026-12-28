using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Steam;

public interface IBoilerPart
{
    bool IsEngine { get; }

    Direction GetTankSide(BlockState state);
}

using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Brackets;

internal interface IBracketable
{
    BracketType BracketType { get; }

    DirectionAxis FindBracketAxis(BlockState state);
}

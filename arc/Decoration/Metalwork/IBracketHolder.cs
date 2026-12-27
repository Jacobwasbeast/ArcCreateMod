using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Decoration.Metalwork;

internal interface IBracketHolder
{
    BracketKind BracketKind { get; }
    DirectionAxis BracketAxis { get; }
    BlockState Bracket { get; set; }
}

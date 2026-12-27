using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Casings;

public sealed class CasingBlock : Block, IWrenchable
{
    public CasingBlock(Material material) : base(material)
    {
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;
}

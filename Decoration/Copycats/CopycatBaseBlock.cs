using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items;
using ConsolesForever.Util.Math;

namespace ArcCreate.Decoration.Copycats;

public sealed class CopycatBaseBlock : Block
{
    public CopycatBaseBlock() : base(Material.Metal)
    {
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Items.Air;
}

using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items;
using ConsolesForever.Util.Math;

namespace ArcCreate.Decoration.Copycats;

public sealed class CopycatBarsBlock : DirectionalBlock
{
    private static readonly BoxSet s_cube = new((0.0, 0.0, 0.0, 16.0, 16.0, 16.0));

    public CopycatBarsBlock() : base(Material.Metal)
    {
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Items.Air;

    protected override BoxSet GetBoxes(BlockState state) => s_cube;
}

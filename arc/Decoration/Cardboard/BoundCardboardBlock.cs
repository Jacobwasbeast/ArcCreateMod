using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Cardboard;

public sealed class BoundCardboardBlock : CardboardBlock
{
    private readonly CardboardBlock _bare;

    public BoundCardboardBlock(CardboardBlock bare)
    {
        _bare = bare;
    }

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        if (level.IsClientSide)
            return;
        if (level.Random.NextFloat() <= chance)
            PopResource(level, pos, new ItemInstance(Items.String));
        if (level.Random.NextFloat() <= chance)
            PopResource(level, pos, new ItemInstance(_bare));
    }
}

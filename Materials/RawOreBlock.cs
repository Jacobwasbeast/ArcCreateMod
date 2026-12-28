using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items;
using ConsolesForever.Util.Math;

namespace ArcCreate.Materials;

public sealed class RawOreBlock : Block
{
    private readonly Item _drop;

    public RawOreBlock(Item drop) : base(ConsolesForever.Blocks.Material.Stone)
    {
        _drop = drop;
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => _drop;

    public override int GetResourceCountForLootBonus(int lootBonus, Random random)
    {
        return lootBonus > 0 ? System.Math.Max(1, random.NextInt(lootBonus + 2)) : 1;
    }
}

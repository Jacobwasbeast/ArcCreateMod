using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;

namespace ArcCreate.Breaking;

internal static class BreakRules
{
    private const float Unbreakable = -1.0f;

    private static readonly Tag<Block> s_nonBreakable =
        TagRegistry.Block(new Identifier(CreateMod.Id, "non_breakable"));

    internal static bool IsBreakable(BlockState state, float hardness)
    {
        Material material = state.GetMaterial();
        return !material.IsLiquid() && material != Material.Air && hardness != Unbreakable &&
               !s_nonBreakable.Contains(state.GetBlock());
    }
}

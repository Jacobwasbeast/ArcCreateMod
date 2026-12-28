using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;

namespace ArcCreate.Steam;

internal static class BoilerHeat
{
    internal const int None = -1;
    internal const int Passive = 0;

    private static readonly Tag<Block> s_passive =
        TagRegistry.Block(new Identifier(CreateMod.Id, "passive_boiler_heaters"));

    internal static int Of(BlockState state)
    {
        Block block = state.GetBlock();
        if (block is IBoilerHeater heater)
            return heater.GetBoilerHeat(state);
        if (!s_passive.Contains(block) || block is CampfireBlock && !state.GetValue(CampfireBlock.Lit))
            return None;
        return Passive;
    }
}

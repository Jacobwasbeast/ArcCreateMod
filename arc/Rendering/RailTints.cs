using Arc.Api.Client.Rendering;
using ArcCreate.Rails;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal static class RailTints
{
    internal static void Register()
    {
        ColorProviderRegistry.Block.Register(
            (state, view, pos, tint) => RedStoneWireBlock.GetColorForData(
                pos == null ? 0 : state.GetValue(ControllerRailBlock.Power)), CreateRails.Controller);
        ColorProviderRegistry.Item.Register((stack, tint) => RedStoneWireBlock.GetColorForData(0),
            Item.ByBlock(CreateRails.Controller));
    }
}

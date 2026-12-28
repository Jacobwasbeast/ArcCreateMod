using Arc.Api.Client.Rendering;
using ArcCreate.Rails;
using ConsolesForever.Blocks.Redstone;

namespace ArcCreate.Rendering;

internal static class RailTints
{
    internal static void Register()
    {
        ColorProviderRegistry.Block.Register(
            (state, view, pos, tint) => RedStoneWireBlock.GetColorForData(
                pos == null ? 0 : state.GetValue(ControllerRailBlock.Power)), CreateRails.Controller);
    }
}

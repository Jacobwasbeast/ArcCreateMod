using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class JoinedSides
{
    private const int Sides = 6;

    internal static bool[] Find(BlockModelContext context)
    {
        var isJoined = new bool[Sides];
        if (BlockEntityRenderData.Get(context.View, context.Pos) is { } controller)
            foreach (Direction side in Direction.Values)
                isJoined[side.Data3D] = controller.Equals(
                    BlockEntityRenderData.Get(context.View, context.Pos.Relative(side)));
        return isJoined;
    }
}

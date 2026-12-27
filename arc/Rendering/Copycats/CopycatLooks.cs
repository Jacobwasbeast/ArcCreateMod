using Arc.Api.Client.Rendering;
using ArcCreate.Decoration.Copycats;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Copycats;

internal static class CopycatLooks
{
    internal static BlockState GetMaterial(LevelSource view, BlockPos pos)
    {
        return BlockEntityRenderData.Get(view, pos) as BlockState ?? CopycatMaterials.Plain;
    }

    internal static BlockState Resolve(LevelSource view, BlockPos pos, Direction face, BlockPos seenFrom)
    {
        BlockState state = view.GetBlockState(pos);
        if (state.GetBlock() is not CopycatBlock copycat ||
            copycat.IsApart(state, view.GetBlockState(seenFrom), pos, seenFrom, face))
            return state;
        return GetMaterial(view, pos);
    }
}

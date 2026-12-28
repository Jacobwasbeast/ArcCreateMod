using ArcCreate.Portable;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcCreate.Rendering;

internal sealed class InterfaceRenderer : BlockEntityRenderer
{
    private readonly PortableParts _parts;

    internal InterfaceRenderer(PortableParts parts)
    {
        _parts = parts;
    }

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not InterfaceBlock)
            return;
        var portable = (InterfaceBlockEntity)blockEntity;
        BindTexture(Textures.BlocksLocation);
        _parts.Draw(TurnableBlock.FacingOf(state), portable.IsConnected, portable.GetReach(a), (float)x, (float)y,
            (float)z);
    }
}

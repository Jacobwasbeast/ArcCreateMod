using ArcCreate.Fluids.Pipes;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;

namespace ArcCreate.Rendering;

internal sealed class SmartPipeRenderer : BlockEntityRenderer
{
    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var pipe = (SmartPipeBlockEntity)blockEntity;
        if (breakProgress >= 0 || pipe.Filter.Item.IsEmpty() || !FilterPainter.IsSeen(x, y, z))
            return;
        BlockState state = pipe.Level.GetBlockState(pipe.Pos);
        if (state.GetBlock() is SmartPipeBlock)
            FilterPainter.Draw(pipe.Filter.Item, SmartPipeSlot.Find(state), (float)x, (float)y, (float)z);
    }
}

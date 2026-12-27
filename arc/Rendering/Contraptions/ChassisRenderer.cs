using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class ChassisRenderer : BlockEntityRenderer
{
    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        if (breakProgress < 0)
            NumberPainter.Draw(Dispatcher, blockEntity, (float)x, (float)y, (float)z);
    }
}

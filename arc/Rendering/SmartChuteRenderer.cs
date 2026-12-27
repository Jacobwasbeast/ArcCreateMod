using ArcCreate.Logistics.Chutes;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;

namespace ArcCreate.Rendering;

internal sealed class SmartChuteRenderer : BlockEntityRenderer
{
    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        if (breakProgress >= 0)
            return;
        var chute = (SmartChuteBlockEntity)blockEntity;
        FilterPainter.DrawSides(chute, (float)x, (float)y, (float)z);
        NumberPainter.Draw(Dispatcher, chute, (float)x, (float)y, (float)z);
        float position = chute.GetPosition(a);
        if (!chute.Item.IsEmpty() && position <= 0.0f)
            ChuteRenderer.DrawItem(chute, position, (float)x, (float)y, (float)z);
    }
}

using ArcCreate.Belts;
using ArcCreate.Fluids.Drains;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class ItemDrainRenderer : BlockEntityRenderer
{
    private const float Wall = 2.0f / 16.0f;
    private const float Floor = 5.0f / 16.0f;
    private const float Depth = 7.0f / 16.0f;
    private const float StreamBottom = 0.25f;
    private const float Visible = 1.0f / 512.0f;
    private const float FullTurn = 360.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var drain = (ItemDrainBlockEntity)blockEntity;
        if (breakProgress >= 0)
            return;
        (float X, float Y, float Z) origin = ((float)x, (float)y, (float)z);
        if (drain.Item is { } item)
            DrawItem(item, origin, a);
        DrawFluids(drain, origin, a);
    }

    private void DrawFluids(ItemDrainBlockEntity drain, (float X, float Y, float Z) origin, float partialTicks)
    {
        bool isPouring = drain.Contents != null && drain.Ticks > 0;
        float depth = drain.Cell.IsEmpty ? 0.0f : drain.GetShown(partialTicks) * Depth;
        if (!isPouring && depth < Visible)
            return;
        BindTexture(Textures.BlocksLocation);
        FluidBox.Begin();
        if (isPouring)
            FluidStream.Draw(drain.Contents.Fluid, drain.Level, drain.Pos, origin,
                FluidStream.GetFlow(drain.Ticks - partialTicks), StreamBottom, 1.0f);
        if (depth >= Visible)
            FluidBox.Draw(drain.Cell.Resource, drain.Level, drain.Pos, origin, (Wall, Floor, Wall),
                (1.0f - Wall, Floor + depth, 1.0f - Wall));
        FluidBox.End();
    }

    private static void DrawItem(BeltItem item, (float X, float Y, float Z) origin, float partialTicks)
    {
        Direction movement = item.InsertedFrom;
        bool alongX = movement.Axis == DirectionAxis.X;
        float position = item.LastPosition + (item.Position - item.LastPosition) * partialTicks;
        float aside = item.LastOffset + (item.Offset - item.LastOffset) * partialTicks;
        float x = origin.X + 0.5f + movement.StepX * (position - 0.5f) + (alongX ? 0.0f : aside);
        float y = origin.Y + BeltItemPainter.Height;
        float z = origin.Z + 0.5f + movement.StepZ * (position - 0.5f) - (alongX ? aside : 0.0f);
        float turn = (movement.StepZ - movement.StepX) * position * FullTurn;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x, y, z);
        GlStateManager.Rotatef(turn, alongX ? 0.0f : 1.0f, 0.0f, alongX ? 1.0f : 0.0f);
        BeltItemPainter.DrawStack(item, x, y, z);
        GlStateManager.PopMatrix();
    }
}

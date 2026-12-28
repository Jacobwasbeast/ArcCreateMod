using System;
using ArcCreate.Kinetics;
using ArcCreate.Machines;
using ArcCreate.Saws;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal sealed class SawRenderer : KineticRenderer
{
    private const int VerticalBlades = 3;
    private const float QuarterTurn = 90.0f;
    private const float ShortestOffset = 0.125f;
    private const float Middle = 0.5f;
    private const float FirstResult = 0.25f;
    private const float BlockHeight = 0.925f;
    private const float FlatHeight = 13.0f / 16.0f;
    private const float ItemScale = 0.5f;
    private const float Layer = 1.0f / 1024.0f;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        var saw = (SawBlockEntity)entity;
        Direction facing = FacingKineticBlock.FacingOf(state);
        DrawBlade(state, saw.Speed, x, y, z);
        DirectionAxis axis = block.GetRotationAxis(state);
        DrawShaft(state, axis, Turned(saw.Speed, partialTicks) + GetOffset(axis, saw.Pos), x, y, z);
        if (facing != Direction.UP)
            return;
        if (!saw.Table.Inventory.IsEmpty())
            DrawItems(saw, !SawBlock.IsAlongFirst(state), x, y, z, partialTicks);
        if (!saw.Filter.Item.IsEmpty() && FilterPainter.IsSeen(x, y, z) &&
            SawFilterSlots.Find(state, Direction.UP) is { } slot)
            FilterPainter.Draw(saw.Filter.Item, slot, x, y, z);
    }

    internal static void DrawBlade(BlockState state, float speed, float x, float y, float z)
    {
        bool isHorizontal = SawBlock.IsHorizontal(state);
        int blade = (isHorizontal ? 0 : VerticalBlades) + (speed == 0.0f ? 0 : speed > 0.0f ? 1 : 2);
        MachineParts.SawBlades[blade].Draw(x, y, z, FacingKineticBlock.FacingOf(state), DirectionAxis.Y,
            !isHorizontal && SawBlock.IsAlongFirst(state) ? QuarterTurn : 0.0f);
    }

    internal static void DrawShaft(BlockState state, DirectionAxis axis, float angle, float x, float y, float z)
    {
        if (SawBlock.IsHorizontal(state))
            SpinningParts.ShaftHalf.Draw(x, y, z, FacingKineticBlock.FacingOf(state).GetOpposite(), axis, angle);
        else
            SpinningParts.Shaft.Draw(x, y, z, AxisMath.Positive(axis), axis, angle);
    }

    private static void DrawItems(SawBlockEntity saw, bool alongZ, float x, float y, float z, float partialTicks)
    {
        ProcessingInventory inventory = saw.Table.Inventory;
        int results = 0;
        for (uint slot = 1; slot < inventory.GetContainerSize(); slot++)
            if (!inventory.GetItem(slot).IsEmpty())
                results++;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x, y, z);
        if (alongZ)
            GlStateManager.Rotatef(QuarterTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef((results <= 1 ? Middle : FirstResult) - (alongZ ? 1.0f : 0.0f), 0.0f,
            GetOffset(saw, alongZ, partialTicks));
        int drawn = 0;
        for (uint slot = 0; slot < inventory.GetContainerSize(); slot++)
        {
            ItemInstance stack = inventory.GetItem(slot);
            if (stack.IsEmpty())
                continue;
            float aside = slot > 0 && results > 1 ? Middle / (results - 1) * drawn : 0.0f;
            float height = BeltItemPainter.IsSolid(stack) ? BlockHeight : FlatHeight;
            GlStateManager.PushMatrix();
            GlStateManager.Translatef(aside, height + drawn * Layer, 0.0f);
            GlStateManager.Scalef(ItemScale, ItemScale, ItemScale);
            GlStateManager.Rotatef(QuarterTurn, 1.0f, 0.0f, 0.0f);
            Minecraft.GetInstance().ItemRenderer.RenderStatic(stack, null, TransformType.Fixed, 1.0f, false, null);
            GlStateManager.PopMatrix();
            drawn++;
        }

        GlStateManager.PopMatrix();
    }

    private static float GetOffset(SawBlockEntity saw, bool alongZ, float partialTicks)
    {
        if (saw.Speed == 0.0f)
            return Middle;
        SawTable table = saw.Table;
        float offset = 0.0f;
        if (table.Duration != 0.0f)
        {
            offset = Math.Clamp((table.Remaining + (Middle - partialTicks) * table.Step) / table.Duration,
                ShortestOffset, 1.0f);
            if (!table.IsApplied)
                offset++;
            offset /= 2.0f;
        }

        return saw.Speed < 0.0f != alongZ ? 1.0f - offset : offset;
    }
}

using System;
using ArcCreate.Crafters;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal sealed class CrafterRenderer : KineticRenderer
{
    private const float QuarterTurn = 90.0f;
    private const float HalfTurn = 180.0f;
    private const float FullTurn = 360.0f;
    private const float FrontDistance = 0.58f;
    private const float ExportDistance = 0.75f;
    private const float ItemScale = 0.5f;
    private const float Spacing = 0.5f;
    private const float SpreadWhileCrafting = 0.25f;
    private const float ShownDepth = -1.0f / 256.0f;
    private const float Layer = 1.0f / 1024.0f;
    private const int LayersPerRow = 3;
    private const int LayersPerCrafter = 9;
    private const float Overshoot = 0.125f;
    private const float BeltSpeed = 1.0f / 128.0f;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        var crafter = (CrafterBlockEntity)entity;
        Direction facing = HorizontalKineticBlock.FacingOf(state);
        CrafterPointing pointing = CrafterBlock.PointingOf(state);
        SpinningParts.CogwheelRim.Draw(x, y, z, AxisMath.Positive(facing.Axis), facing.Axis,
            Turned(crafter.Speed, partialTicks) + GetOffset(facing.Axis, crafter.Pos));
        DrawFront(crafter, facing, pointing, x, y, z, partialTicks);
        DrawItems(crafter, facing, pointing, x, y, z, partialTicks);
    }

    private static void DrawFront(CrafterBlockEntity crafter, Direction facing, CrafterPointing pointing, float x,
        float y, float z, float partialTicks)
    {
        float angle = AxisMath.IsPositive(facing) ? -pointing.Degrees : pointing.Degrees;
        bool isClosed = crafter.IsCovered || crafter.Phase != CrafterPhase.Idle;
        if (isClosed && crafter.Phase is not (CrafterPhase.Crafting or CrafterPhase.Inserting))
            MachineParts.CrafterLid.Draw(x, y, z, facing, facing.Axis, angle);
        if (!PointsAtCrafter(crafter, facing, pointing))
        {
            MachineParts.CrafterArrow.Draw(x, y, z, facing, facing.Axis, angle);
            return;
        }

        int frame = crafter.Phase == CrafterPhase.Exporting
            ? (int)(crafter.Step * BeltSpeed * RotationClock.GetTime(partialTicks)) % MachineParts.CrafterBelts.Length
            : 0;
        MachineParts.CrafterBelts[frame].Draw(x, y, z, facing, facing.Axis, angle);
        MachineParts.CrafterBeltFrame.Draw(x, y, z, facing, facing.Axis, angle);
    }

    private static bool PointsAtCrafter(CrafterBlockEntity crafter, Direction facing, CrafterPointing pointing)
    {
        Direction target = pointing.GetTarget(facing);
        BlockState beside = crafter.Level.GetBlockState(crafter.Pos.Relative(target));
        return beside.GetBlock() is CrafterBlock && HorizontalKineticBlock.FacingOf(beside) == facing &&
               CrafterBlock.TargetOf(beside) != target.GetOpposite();
    }

    private static void DrawItems(CrafterBlockEntity crafter, Direction facing, CrafterPointing pointing, float x,
        float y, float z, float partialTicks)
    {
        float exported = 0.0f;
        if (crafter.Phase == CrafterPhase.Exporting)
            exported = crafter.GetExportProgress(partialTicks) * ExportDistance;
        Direction target = pointing.GetTarget(facing);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f + facing.StepX * FrontDistance + target.StepX * exported,
            y + 0.5f + target.StepY * exported,
            z + 0.5f + facing.StepZ * FrontDistance + target.StepZ * exported);
        GlStateManager.Scalef(ItemScale, ItemScale, ItemScale);
        GlStateManager.Rotatef(-QuarterTurn * facing.Data2D, 0.0f, 1.0f, 0.0f);
        if (crafter.Phase == CrafterPhase.Idle)
            DrawItem(crafter.Item, 0.0f, 0.0f, ShownDepth);
        else if (crafter.Phase == CrafterPhase.Crafting)
            DrawCrafting(crafter, partialTicks);
        else if (crafter.Phase == CrafterPhase.Inserting)
            DrawItem(crafter.Grid.GetMiddleItem(), 0.0f, 0.0f, 0.0f);
        else
            DrawGrid(crafter.Grid, Spacing, crafter.Phase == CrafterPhase.Exporting ? pointing.Layer : 0);
        GlStateManager.PopMatrix();
    }

    private static void DrawCrafting(CrafterBlockEntity crafter, float partialTicks)
    {
        if (!crafter.IsMade)
        {
            float progress = crafter.GetGatherProgress(partialTicks);
            float centred = Math.Clamp(progress * 2.0f, 0.0f, 1.0f) * Spacing;
            float shrunk = 1.0f - Math.Clamp(progress * 2.0f - 1.0f, 0.0f, 1.0f);
            float fromHalf = progress - 0.5f;
            CrafterGrid grid = crafter.GridBefore;
            GlStateManager.PushMatrix();
            GlStateManager.Scalef(shrunk, shrunk, shrunk);
            GlStateManager.Translatef(-grid.MiddleX * centred, -grid.MiddleY * centred, 0.0f);
            DrawGrid(grid, Spacing + (1.0f - 4.0f * fromHalf * fromHalf) * SpreadWhileCrafting, 0);
            GlStateManager.PopMatrix();
            return;
        }

        float made = crafter.GetMakeProgress(partialTicks);
        float grown = Math.Clamp(made * 2.0f, 0.0f, 1.0f);
        float settled = Math.Clamp(made * 2.0f - 1.0f, 0.0f, 1.0f);
        float scale = grown * (1.0f + Overshoot) * (1.0f + (1.0f - settled) * Overshoot);
        GlStateManager.Rotatef(grown * 2.0f * FullTurn, 0.0f, 0.0f, 1.0f);
        GlStateManager.Scalef(scale, scale, scale);
        DrawItem(crafter.Grid.GetMiddleItem(), 0.0f, 0.0f, 0.0f);
    }

    private static void DrawGrid(CrafterGrid grid, float spacing, int layer)
    {
        foreach (GridItem item in grid.Items)
            DrawItem(item.Stack, item.X * spacing, item.Y * spacing,
                -(item.X + item.Y * LayersPerRow + layer * LayersPerCrafter) * Layer);
    }

    private static void DrawItem(ItemInstance stack, float x, float y, float depth)
    {
        if (stack.IsEmpty())
            return;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x, y, depth);
        GlStateManager.Rotatef(HalfTurn, 0.0f, 1.0f, 0.0f);
        Minecraft.GetInstance().ItemRenderer.RenderStatic(stack, null, TransformType.Fixed, 1.0f, false, null);
        GlStateManager.PopMatrix();
    }
}

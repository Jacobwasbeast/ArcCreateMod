using System.Collections.Generic;
using ArcCreate.Decoration.Copycats;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Copycats;

internal static class CropSets
{
    private const float Pixel = 1.0f / 16.0f;
    private const float Quarter = 0.25f;
    private const float Half = 0.5f;
    private const float FrontDepth = Pixel;
    private const float BackDepth = 2.0f * Pixel;
    private const float BackShift = 13.0f * Pixel;

    internal static Dictionary<BlockState, QuadCrop[]> Make()
    {
        var sets = new Dictionary<BlockState, QuadCrop[]>();
        CopycatStepBlock[] steps = { CreateCopycats.Step, CreateCopycats.ClearStep };
        CopycatPanelBlock[] panels = { CreateCopycats.Panel, CreateCopycats.ClearPanel };
        foreach (CopycatStepBlock step in steps)
            foreach (BlockState state in step.StateDefinition.States)
                if (state != null)
                    sets.Add(state, MakeStep(CopycatStepBlock.FacingOf(state), CopycatStepBlock.IsTop(state)));
        foreach (CopycatPanelBlock panel in panels)
            foreach (BlockState state in panel.StateDefinition.States)
                if (state != null)
                    sets.Add(state, MakePanel(CopycatPanelBlock.FacingOf(state)));
        return sets;
    }

    private static QuadCrop[] MakeStep(Direction facing, bool isTop)
    {
        var crops = new QuadCrop[4];
        int index = 0;
        foreach (bool upper in new[] { true, false })
        {
            foreach (bool front in new[] { true, false })
            {
                float[] min = { 0.0f, upper ? 1.0f - Quarter : 0.0f, 0.0f };
                float[] max = { 1.0f, upper ? 1.0f : Quarter, 1.0f };
                Keep(front ? facing.GetOpposite() : facing, Quarter, min, max);
                float rise = upper == isTop ? 0.0f : isTop ? Half : -Half;
                float forward = front ? Half : 0.0f;
                crops[index++] = new QuadCrop(min, max,
                    new[] { facing.StepX * forward, rise, facing.StepZ * forward },
                    front ? facing : facing.GetOpposite(), upper ? Direction.Down : Direction.UP);
            }
        }

        return crops;
    }

    private static QuadCrop[] MakePanel(Direction facing)
    {
        float[] frontMin = { 0.0f, 0.0f, 0.0f };
        float[] frontMax = { 1.0f, 1.0f, 1.0f };
        float[] backMin = { 0.0f, 0.0f, 0.0f };
        float[] backMax = { 1.0f, 1.0f, 1.0f };
        Keep(facing.GetOpposite(), FrontDepth, frontMin, frontMax);
        Keep(facing, BackDepth, backMin, backMax);
        return new[]
        {
            new QuadCrop(frontMin, frontMax, new float[3], facing),
            new QuadCrop(backMin, backMax,
                new[] { facing.StepX * -BackShift, facing.StepY * -BackShift, facing.StepZ * -BackShift },
                facing.GetOpposite())
        };
    }

    private static void Keep(Direction side, float depth, float[] min, float[] max)
    {
        int axis = side.Axis == DirectionAxis.X ? 0 : side.Axis == DirectionAxis.Y ? 1 : 2;
        if (side.AxisDirection == AxisDirection.Positive)
            min[axis] = 1.0f - depth;
        else
            max[axis] = depth;
    }
}

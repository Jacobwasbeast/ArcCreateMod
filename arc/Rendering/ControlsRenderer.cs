using System;
using Arc.Api.Client.Models;
using ArcCreate.Contraptions.Controls;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class ControlsRenderer : BlockEntityRenderer
{
    private const int Stages = 8;
    private const float StageAngle = 45.0f;
    private const float ButtonTravel = 1.0f / 24.0f;
    private const float FilterDepth = 0.07f;
    private const float Slope = 0.325f;

    private static readonly SpinningPart s_button = new("block/contraption_controls/button", Direction.North);
    private static readonly SpinningPart[] s_indicators = MakeIndicators();

    internal static void Load(ModelLoadingContext context)
    {
        s_button.Request(context);
        foreach (SpinningPart indicator in s_indicators)
            indicator.Request(context);
    }

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var controls = (ControlsBlockEntity)blockEntity;
        BlockState state = controls.Level.GetBlockState(controls.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not ControlsBlock)
            return;
        Direction facing = ControlsBlock.FacingOf(state);
        var left = (float)x;
        var bottom = (float)y;
        var front = (float)z;
        float pressed = -ButtonTravel * controls.GetButton(a);
        BindTexture(Textures.BlocksLocation);
        Draw(s_button, facing, left, bottom, front, pressed);
        Draw(s_indicators[FindStage(controls.Indicator)], facing, left, bottom, front, 0.0f);
        if (controls.Filter.Item.IsEmpty() || !FilterPainter.IsSeen(x, y, z))
            return;
        float sunk = pressed - FilterDepth;
        FilterPainter.Draw(controls.Filter.Item, ControlsBlock.GetSlot(state), left + facing.StepX * Slope * sunk,
            bottom + sunk, front + facing.StepZ * Slope * sunk);
    }

    private static void Draw(SpinningPart part, Direction facing, float x, float y, float z, float raised)
    {
        part.Draw(x + facing.StepX * Slope * raised, y + raised, z + facing.StepZ * Slope * raised, facing,
            DirectionAxis.Y, 0.0f);
    }

    private static int FindStage(float angle)
    {
        int stage = (int)MathF.Floor(angle / StageAngle) % Stages;
        return stage < 0 ? stage + Stages : stage;
    }

    private static SpinningPart[] MakeIndicators()
    {
        var parts = new SpinningPart[Stages];
        for (int i = 0; i < Stages; i++)
            parts[i] = new SpinningPart("block/contraption_controls/indicator_" + i, Direction.North);
        return parts;
    }
}

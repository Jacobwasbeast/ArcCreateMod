using System;
using Arc.Api.Client.Models;
using ArcCreate.Decoration.Clocks;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class ClockRenderer : KineticRenderer
{
    private const string Folder = "block/cuckoo_clock/";
    private const float PivotX = 2.0f / 16.0f - 0.5f;
    private const float HandHeight = 6.0f / 16.0f - 0.5f;
    private const float DoorSide = 2.0f / 16.0f;
    private const float DoorSwing = 135.0f;
    private const float FigureRest = 10.0f / 16.0f;
    private const float FigureReach = 0.5f;

    private static readonly SpinningPart s_hourHand = Make("hour_hand");
    private static readonly SpinningPart s_minuteHand = Make("minute_hand");
    private static readonly SpinningPart s_leftDoor = Make("left_door");
    private static readonly SpinningPart s_rightDoor = Make("right_door");
    private static readonly SpinningPart[] s_figures = Array.ConvertAll(ClockShow.All, show => Make(show.Figure));

    internal static void Load(ModelLoadingContext context)
    {
        s_hourHand.Request(context);
        s_minuteHand.Request(context);
        s_leftDoor.Request(context);
        s_rightDoor.Request(context);
        foreach (SpinningPart figure in s_figures)
            figure.Request(context);
    }

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        var clock = (CuckooClockBlockEntity)entity;
        Direction facing = HorizontalKineticBlock.FacingOf(state);
        SpinningParts.ShaftHalf.Draw(x, y, z, facing.GetOpposite(), facing.Axis,
            Turned(entity.Speed, partialTicks) + GetOffset(facing.Axis, entity.Pos));
        ClockShow show = clock.Show;
        float opening = show?.GetOpening(clock.GetShowTime(partialTicks)) ?? 0.0f;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        GlStateManager.Rotatef(-facing.GetCounterClockWise().ToYRot(), 0.0f, 1.0f, 0.0f);
        DrawTurned(s_hourHand, HandHeight, 0.0f, DirectionAxis.X, clock.HourHand.GetAngle(partialTicks));
        DrawTurned(s_minuteHand, HandHeight, 0.0f, DirectionAxis.X, clock.MinuteHand.GetAngle(partialTicks));
        DrawTurned(s_leftDoor, -0.5f, -DoorSide, DirectionAxis.Y, -opening * DoorSwing);
        DrawTurned(s_rightDoor, -0.5f, DoorSide, DirectionAxis.Y, opening * DoorSwing);
        if (show != null)
            s_figures[show.Id].Draw(FigureRest - opening * FigureReach - 0.5f, -0.5f, -0.5f, Direction.South,
                DirectionAxis.Y, 0.0f);
        GlStateManager.PopMatrix();
    }

    private static SpinningPart Make(string model) => new(Folder + model, Direction.South);

    private static void DrawTurned(SpinningPart part, float pivotY, float pivotZ, DirectionAxis axis, float degrees)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(PivotX, pivotY, pivotZ);
        GlStateManager.Rotatef(degrees, axis == DirectionAxis.X ? 1.0f : 0.0f, axis == DirectionAxis.Y ? 1.0f : 0.0f,
            0.0f);
        part.Draw(-PivotX - 0.5f, -pivotY - 0.5f, -pivotZ - 0.5f, Direction.South, DirectionAxis.Y, 0.0f);
        GlStateManager.PopMatrix();
    }
}

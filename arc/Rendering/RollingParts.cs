using Arc.Api.Client.Models;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class RollingParts
{
    private const float QuarterTurn = 90.0f;
    private const float TicksPerSecond = 20.0f;
    private const float BladeDown = 2.0f / 16.0f;
    private const float BladeAhead = 1.0f / 16.0f;
    private const float WheelDown = 0.75f;
    private const float WheelAhead = 9.0f / 16.0f;

    private static readonly SpinningPart s_blade = new("block/mechanical_harvester/blade", Direction.South);
    private static readonly SpinningPart s_wheel = new("block/mechanical_roller/wheel", Direction.South);
    private static readonly SpinningPart s_frame = new("block/mechanical_roller/frame", Direction.North);

    internal static void Request(ModelLoadingContext context)
    {
        s_blade.Request(context);
        s_wheel.Request(context);
        s_frame.Request(context);
    }

    internal static float GetAngle(BlockEntity entity, float partialTicks)
    {
        float speed = ((IRollingBlock)entity).RollSpeed;
        return speed == 0.0f
            ? 0.0f
            : (float)(-speed * RotationClock.GetTime(partialTicks) / TicksPerSecond % RotationClock.FullTurn);
    }

    internal static void DrawBlade(Direction facing, float degrees, float x, float y, float z)
    {
        Begin(facing, x, y, z);
        GlStateManager.Translatef(0.0f, -BladeDown, BladeAhead);
        GlStateManager.Rotatef(degrees, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, BladeDown, -BladeAhead);
        s_blade.DrawHere(Direction.South);
        GlStateManager.PopMatrix();
    }

    internal static void DrawRoller(Direction facing, float degrees, float x, float y, float z)
    {
        Begin(facing, x, y, z);
        GlStateManager.Translatef(-0.5f, -WheelDown, WheelAhead);
        GlStateManager.Rotatef(degrees, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, -0.5f, 0.5f);
        GlStateManager.Rotatef(QuarterTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(0.5f, 0.5f, 0.5f);
        s_wheel.DrawHere(Direction.South);
        GlStateManager.PopMatrix();
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        s_frame.DrawHere(facing);
        GlStateManager.PopMatrix();
    }

    private static void Begin(Direction facing, float x, float y, float z)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        GlStateManager.Rotatef(-QuarterTurn * facing.Data2D, 0.0f, 1.0f, 0.0f);
    }
}

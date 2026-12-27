using System;
using ArcCreate.Steam;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class SteamEngineRenderer : BlockEntityRenderer
{
    private const float Crank = 6.0f / 16.0f;
    private const float Rod = 14.0f / 16.0f;
    private const float PistonRest = 20.0f / 16.0f;
    private const float JointHeight = 4.0f / 16.0f;
    private const float ShaftHeight = 2.0f;
    private const float QuarterTurn = 90.0f;
    private const float DegreesPerRadian = 180.0f / MathF.PI;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var engine = (SteamEngineBlockEntity)blockEntity;
        BlockState state = engine.Level.GetBlockState(engine.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not SteamEngineBlock)
            return;
        BindTexture(Textures.BlocksLocation);
        if (engine.FindShaft(state) is { } shaft && engine.FindAngle(state, shaft, a) is { } angle)
        {
            GlStateManager.PushMatrix();
            GlStateManager.Translatef((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f);
            Orient(SteamEngineBlock.GetUp(state), shaft.Axis);
            DrawRods(angle);
            GlStateManager.PopMatrix();
        }

        NumberPainter.Draw(Dispatcher, engine, (float)x, (float)y, (float)z);
    }

    private static void Orient(Direction up, DirectionAxis axis)
    {
        if (up.Axis != DirectionAxis.Y)
            GlStateManager.Rotatef(-QuarterTurn * up.Data2D, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(QuarterTurn - QuarterTurn * up.StepY, 1.0f, 0.0f, 0.0f);
        if (axis == (up.Axis == DirectionAxis.Y ? DirectionAxis.Z : DirectionAxis.Y))
            GlStateManager.Rotatef(-QuarterTurn, 0.0f, 1.0f, 0.0f);
    }

    private static void DrawRods(float degrees)
    {
        (float sin, float cos) = MathF.SinCos(degrees / DegreesPerRadian);
        float reach = MathF.Sqrt(Rod * Rod - Crank * Crank * cos * cos);
        float piston = Crank * sin - reach + PistonRest;
        float tilt = MathF.Acos(MathF.Min(1.0f, reach / Rod)) * DegreesPerRadian;
        RotationParts.EnginePiston.Draw(-0.5f, piston - 0.5f, -0.5f, Direction.UP, DirectionAxis.Y, 0.0f);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, 1.0f + piston + JointHeight - 0.5f, 0.0f);
        GlStateManager.Rotatef(cos >= 0.0f ? tilt : -tilt, 1.0f, 0.0f, 0.0f);
        RotationParts.EngineLinkage.Draw(-0.5f, -JointHeight, -0.5f, Direction.UP, DirectionAxis.Y, 0.0f);
        GlStateManager.PopMatrix();
        RotationParts.EngineConnector.Draw(-0.5f, ShaftHeight - 0.5f, -0.5f, Direction.UP, DirectionAxis.X,
            -degrees - QuarterTurn);
    }
}

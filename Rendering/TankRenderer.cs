using ArcCreate.Fluids;
using ArcCreate.Fluids.Tanks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class TankRenderer : BlockEntityRenderer
{
    private const float Cap = 1.0f / 4.0f;
    private const float Wall = 1.0f / 16.0f + 1.0f / 128.0f;
    private const float Puddle = 1.0f / 16.0f;
    private const float GaugeInset = 6.0f / 16.0f;
    private const float NeedleHeight = 6.0f / 16.0f;
    private const float NeedleDepth = 8.0f / 16.0f;
    private const float NeedleRange = 145.0f;
    private const float QuarterTurn = 90.0f;
    private const float Visible = 1.0f / 512.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var tank = (TankBlockEntity)blockEntity;
        FluidCell cell = tank.Cell;
        if (breakProgress >= 0 || !tank.IsController)
            return;
        if (tank.Boiler.IsActive)
        {
            BindTexture(Textures.BlocksLocation);
            DrawGauges(tank, (float)x, (float)y, (float)z, a);
            return;
        }

        if (cell.IsEmpty)
            return;
        float room = tank.Height - 2.0f * Cap - Puddle;
        float depth = tank.Shown.Get(a) * room;
        if (depth < Visible)
            return;
        BindTexture(Textures.BlocksLocation);
        FluidBox.Begin();
        FluidBox.Draw(cell.Resource, tank.Level, tank.Pos, ((float)x, (float)y, (float)z), (Wall, Cap, Wall),
            (tank.Width - Wall, Cap + Puddle + depth, tank.Width - Wall));
        FluidBox.End();
    }

    private static void DrawGauges(TankBlockEntity tank, float x, float y, float z, float partialTicks)
    {
        float half = tank.Width / 2.0f;
        float turn = QuarterTurn - NeedleRange * tank.Boiler.Gauges.GetNeedle(partialTicks);
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis == DirectionAxis.Y || tank.Boiler.Gauges.IsHidden(side))
                continue;
            GlStateManager.PushMatrix();
            GlStateManager.Translatef(x + half, y + 0.5f, z + half);
            GlStateManager.Rotatef(-QuarterTurn * side.Data2D - QuarterTurn, 0.0f, 1.0f, 0.0f);
            GlStateManager.Translatef(half - GaugeInset - 0.5f, -0.5f, -0.5f);
            RotationParts.BoilerGauge.Draw(0.0f, 0.0f, 0.0f, Direction.East, DirectionAxis.Y, 0.0f);
            GlStateManager.Translatef(0.0f, NeedleHeight, NeedleDepth);
            GlStateManager.Rotatef(turn, 1.0f, 0.0f, 0.0f);
            RotationParts.BoilerNeedle.Draw(0.0f, -NeedleHeight, -NeedleDepth, Direction.East, DirectionAxis.Y, 0.0f);
            GlStateManager.PopMatrix();
        }
    }
}

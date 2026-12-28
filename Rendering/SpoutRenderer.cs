using System;
using ArcCreate.Fluids.Spouts;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class SpoutRenderer : BlockEntityRenderer
{
    private const float Wall = 2.5f / 16.0f;
    private const float Room = 11.0f / 16.0f;
    private const float LowestLevel = 0.175f;
    private const float StreamLength = 1.2f;
    private const float Retracting = 2.0f;
    private const float Extended = 10.0f;
    private const float Reach = 3.0f / 32.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var spout = (SpoutBlockEntity)blockEntity;
        if (breakProgress >= 0)
            return;
        (float X, float Y, float Z) origin = ((float)x, (float)y, (float)z);
        float ticks = spout.Ticks - a;
        float flow = spout.Ticks < 0 || spout.Cell.IsEmpty ? 0.0f : FluidStream.GetFlow(ticks);
        BindTexture(Textures.BlocksLocation);
        DrawNozzle(origin, GetSqueeze(ticks, flow));
        if (spout.Cell.IsEmpty)
            return;
        float level = Math.Max(spout.GetShown(a), LowestLevel);
        FluidBox.Begin();
        FluidStream.Draw(spout.Cell.Resource, spout.Level, spout.Pos, origin, flow, -StreamLength, 0.0f);
        FluidBox.Draw(spout.Cell.Resource, spout.Level, spout.Pos, origin, (Wall, Wall, Wall),
            (Wall + Room, Wall + Room * level, Wall + Room));
        FluidBox.End();
    }

    private static float GetSqueeze(float ticks, float flow)
    {
        if (ticks < 0.0f)
            return 0.0f;
        return ticks < Retracting ? ticks / Retracting : ticks < Extended ? 1.0f : flow;
    }

    private static void DrawNozzle((float X, float Y, float Z) origin, float squeeze)
    {
        float y = origin.Y;
        foreach (SpinningPart part in SpinningParts.SpoutNozzle)
        {
            part.Draw(origin.X, y, origin.Z, Direction.UP, DirectionAxis.Y, 0.0f);
            y += squeeze * Reach;
        }
    }
}

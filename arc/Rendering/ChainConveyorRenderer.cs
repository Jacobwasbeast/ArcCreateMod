using System;
using ArcCreate.ChainConveyors;
using ArcCreate.Kinetics;
using ArcCreate.Rendering.Packages;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal sealed class ChainConveyorRenderer : KineticRenderer
{
    private const float SpeedPerBlock = 360.0f;
    private const float DegreesToRadians = MathF.PI / 180.0f;
    private const float Texel = 1.0f / 16.0f;
    private const float Radius = 1.5f * Texel;
    private const float StrandWidth = 3.0f * Texel;
    private const double SimpleDistance = 48.0;
    private const float Diagonal = 0.70710678f;

    private static readonly StandaloneTexture s_chain = StandaloneTexture.OfGame("block/chain");

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        var conveyor = (ChainConveyorBlockEntity)entity;
        ChainLink[] links = conveyor.Links;
        RotationParts.ConveyorShaft.Draw(x, y, z, Direction.UP, DirectionAxis.Y,
            Turned(entity.Speed, partialTicks) + GetOffset(DirectionAxis.Y, entity.Pos));
        RotationParts.ConveyorWheel.Draw(x, y, z, Direction.UP, DirectionAxis.Y, 0.0f);
        ChainBoxPainter.Draw(conveyor, x, y, z, partialTicks);
        if (links.Length == 0)
            return;
        foreach (ChainLink link in links)
            RotationParts.ConveyorGuard.Draw(x, y, z, Direction.UP, DirectionAxis.Y, link.Yaw);
        double moved = RotationClock.GetTime(partialTicks) * Math.Abs(entity.Speed) / SpeedPerBlock;
        float scroll = (float)(moved - Math.Floor(moved)) - 0.5f;
        s_chain.Bind();
        GlStateManager.DisableCull();
        BufferBuilder buffer = Tesselator.GetInstance().Builder;
        buffer.Begin();
        buffer.SetNormal(0.0f, 1.0f, 0.0f);
        foreach (ChainLink link in links)
            AddStrand(buffer, conveyor.Level, conveyor.Pos, link, x, y, z, scroll);
        Tesselator.GetInstance().End();
        GlStateManager.EnableCull();
    }

    private void AddStrand(BufferBuilder buffer, Level level, BlockPos pos, ChainLink link, float x, float y, float z,
        float scroll)
    {
        bool isSimple = IsFar(link);
        float radius = (isSimple ? Texel : Radius) * Diagonal;
        (float sinYaw, float cosYaw) = MathF.SinCos(link.Yaw * DegreesToRadians);
        (float sinPitch, float cosPitch) = MathF.SinCos(link.Pitch * DegreesToRadians);
        int near = level.GetLightColor(pos, 0, -1);
        int far = level.GetLightColor(pos + link.Offset, 0, -1);
        float fromX = x + (float)(link.Start.X - pos.X);
        float fromY = y + (float)(link.Start.Y - pos.Y);
        float fromZ = z + (float)(link.Start.Z - pos.Z);
        float toX = x + (float)(link.End.X - pos.X);
        float toY = y + (float)(link.End.Y - pos.Y);
        float toZ = z + (float)(link.End.Z - pos.Z);
        float top = isSimple ? 0.0f : scroll;
        float bottom = isSimple ? Texel : scroll + link.Length;
        for (int blade = 0; blade < 2; blade++)
        {
            float side = blade == 0 ? radius : -radius;
            float acrossX = cosYaw * side - sinYaw * sinPitch * radius;
            float acrossY = cosPitch * radius;
            float acrossZ = -sinYaw * side - cosYaw * sinPitch * radius;
            float left = isSimple ? StrandWidth : blade * StrandWidth;
            float right = left + (isSimple ? Texel : StrandWidth);
            buffer.Tex2(far);
            buffer.VertexUV(toX + acrossX, toY + acrossY, toZ + acrossZ, right, top);
            buffer.Tex2(near);
            buffer.VertexUV(fromX + acrossX, fromY + acrossY, fromZ + acrossZ, right, bottom);
            buffer.VertexUV(fromX - acrossX, fromY - acrossY, fromZ - acrossZ, left, bottom);
            buffer.Tex2(far);
            buffer.VertexUV(toX - acrossX, toY - acrossY, toZ - acrossZ, left, top);
        }
    }

    private bool IsFar(ChainLink link)
    {
        double x = (link.Start.X + link.End.X) / 2.0 - Dispatcher.X;
        double y = (link.Start.Y + link.End.Y) / 2.0 - Dispatcher.Y;
        double z = (link.Start.Z + link.End.Z) / 2.0 - Dispatcher.Z;
        return x * x + y * y + z * z > SimpleDistance * SimpleDistance;
    }
}

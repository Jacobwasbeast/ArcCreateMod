using System;
using Arc.Api.Client.Models;
using ArcCreate.Schematics.Cannon;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Schematics;

internal sealed class SchematicannonRenderer : BlockEntityRenderer
{
    private const float ModelTurn = 90.0f;
    private const float PivotHeight = 15.0f / 16.0f;
    private const float RecoilTicks = 10.0f;
    private const float RecoilDepth = 0.01f;
    private const float FullTurn = 360.0f;
    private const float BlockScale = 0.3f;
    private const float ItemScale = 0.6f;

    private static readonly SpinningPart s_connector = new("block/schematicannon/connector", Direction.North);
    private static readonly SpinningPart s_pipe = new("block/schematicannon/pipe", Direction.North);

    internal static void Load(ModelLoadingContext context)
    {
        s_connector.Request(context);
        s_pipe.Request(context);
        LoneBlocks.Reload();
    }

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        if (breakProgress >= 0)
            return;
        var cannon = (SchematicannonBlockEntity)blockEntity;
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f);
        GlStateManager.Rotatef(cannon.Aim.GetYaw(a) + ModelTurn, 0.0f, 1.0f, 0.0f);
        s_connector.DrawHere(Direction.North);
        GlStateManager.Translatef(0.0f, PivotHeight - 0.5f, 0.0f);
        GlStateManager.Rotatef(cannon.Aim.GetPitch(a), 0.0f, 0.0f, 1.0f);
        GlStateManager.Translatef(0.0f, 0.5f - PivotHeight - GetRecoil(cannon, a) * RecoilDepth, 0.0f);
        s_pipe.DrawHere(Direction.North);
        GlStateManager.PopMatrix();
        for (int i = 0; i < cannon.Flights.Count; i++)
            DrawFlight(cannon, cannon.Flights[i], x, y, z, a);
    }

    private static float GetRecoil(SchematicannonBlockEntity cannon, float partialTicks)
    {
        float recoil = 0.0f;
        for (int i = 0; i < cannon.Flights.Count; i++)
        {
            Flight flight = cannon.Flights[i];
            recoil = MathF.Max(recoil, flight.TicksLeft + 1.0f - partialTicks - flight.TotalTicks + RecoilTicks);
        }

        return recoil;
    }

    private void DrawFlight(SchematicannonBlockEntity cannon, Flight flight, double x, double y, double z,
        float partialTicks)
    {
        if (flight.Shown?.GetBlock() == Blocks.Air)
            return;
        float progress = Math.Clamp(1.0f - (flight.TicksLeft + 1.0f - partialTicks) / flight.TotalTicks, 0.0f, 1.0f);
        Vec3 point = new FlightPath(cannon.Pos, flight.Target).GetPoint(progress);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)(x + point.X - cannon.Pos.X), (float)(y + point.Y - cannon.Pos.Y),
            (float)(z + point.Z - cannon.Pos.Z));
        GlStateManager.Rotatef(FullTurn * progress, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(FullTurn * progress, 1.0f, 0.0f, 0.0f);
        int list = flight.Shown == null ? LoneBlocks.NoList : LoneBlocks.Find(cannon.Level, flight.Shown);
        if (list == LoneBlocks.NoList)
        {
            GlStateManager.Scalef(ItemScale, ItemScale, ItemScale);
            Minecraft.GetInstance().ItemRenderer.RenderStatic(flight.Icon, null, TransformType.Fixed, 1.0f, false,
                null);
        }
        else
        {
            BindTexture(Textures.BlocksLocation);
            GlStateManager.Scalef(BlockScale, BlockScale, BlockScale);
            GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
            GlStateManager.CallList(list);
        }

        GlStateManager.PopMatrix();
    }
}

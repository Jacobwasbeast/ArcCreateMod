using System;
using ArcCreate.Stock.Links;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Stock;

internal sealed class StockLinkRenderer : BlockEntityRenderer
{
    private const double Middle = 8.0;
    private const double Across = 3.0;
    private const double Height = 6.0;

    private static readonly Vec3 s_sideways = Vec3.NewPermanent(Middle + Across, Height, Middle - Across);

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var link = (StockLinkBlockEntity)blockEntity;
        BlockState state = link.Level.GetBlockState(link.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not StockLinkBlock)
            return;
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        LinkBulb.Draw(link, link.Glow, StockLinkBlock.OutwardOf(state), FindBulb(state), a);
        GlStateManager.PopMatrix();
    }

    private static Vec3 FindBulb(BlockState state)
    {
        AttachFace face = StockLinkBlock.FaceOf(state);
        if (face == GrindstoneBlock.Wall)
            return s_sideways;
        float angle = -StockLinkBlock.FacingOf(state).ToYRot() * (MathF.PI / 180.0f);
        (float sin, float cos) = MathF.SinCos(face == GrindstoneBlock.Ceiling ? -angle : angle);
        return Vec3.NewTemp(Middle - Across * cos + Across * sin, Height, Middle + Across * sin + Across * cos);
    }
}

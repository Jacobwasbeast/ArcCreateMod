using ArcCreate.Redstone.DisplayLinks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class DisplayLinkRenderer : BlockEntityRenderer
{
    private static readonly Vec3 s_upright = Vec3.NewPermanent(5.0, 7.0, 11.0);
    private static readonly Vec3 s_sideways = Vec3.NewPermanent(11.0, 7.0, 5.0);

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var link = (DisplayLinkBlockEntity)blockEntity;
        BlockState state = link.Level.GetBlockState(link.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not DisplayLinkBlock)
            return;
        Direction facing = DisplayLinkBlock.FacingOf(state);
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        LinkBulb.Draw(link, link.Glow, facing, facing.Axis == DirectionAxis.Y ? s_upright : s_sideways, a);
        GlStateManager.PopMatrix();
    }
}

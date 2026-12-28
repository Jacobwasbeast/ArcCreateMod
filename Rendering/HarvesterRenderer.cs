using ArcCreate.Contraptions.Actors;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcCreate.Rendering;

internal sealed class HarvesterRenderer : BlockEntityRenderer
{
    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not AttachedActorBlock)
            return;
        BindTexture(Textures.BlocksLocation);
        RollingParts.DrawBlade(AttachedActorBlock.FacingOf(state), RollingParts.GetAngle(blockEntity, a),
            (float)x, (float)y, (float)z);
    }
}

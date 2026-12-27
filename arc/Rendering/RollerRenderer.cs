using ArcCreate.Contraptions.Actors;
using ArcCreate.Rollers;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class RollerRenderer : BlockEntityRenderer
{
    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not RollerBlock)
            return;
        var roller = (RollerBlockEntity)blockEntity;
        BindTexture(Textures.BlocksLocation);
        RollingParts.DrawRoller(AttachedActorBlock.FacingOf(state), RollingParts.GetAngle(roller, a), (float)x,
            (float)y, (float)z);
        if (!roller.Filter.Item.IsEmpty() && FilterPainter.IsSeen(x, y, z) &&
            RollerSlots.FindFilter(state, Direction.UP) is { } slot)
            FilterPainter.Draw(roller.Filter.Item, slot, (float)x, (float)y, (float)z);
        NumberPainter.Draw(Dispatcher, roller, (float)x, (float)y, (float)z);
    }
}

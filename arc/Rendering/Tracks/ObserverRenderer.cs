using ArcCreate.Trains.Observers;
using ArcCreate.Trains.Targets;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Tracks;

internal sealed class ObserverRenderer : BlockEntityRenderer
{
    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        if (breakProgress >= 0)
            return;
        var observer = (TrackObserverBlockEntity)blockEntity;
        BlockLight.Use(observer.Level, observer.GetBlockPos().Relative(Direction.UP));
        if (FilterPainter.IsSeen(x, y, z))
            FilterPainter.DrawSide(observer, Direction.UP, (float)x, (float)y, (float)z);
        TrackPick pick = observer.Target.Pick;
        BlockLight.Use(observer.Level, observer.GetBlockPos());
        BlockPos offset = pick.Pos - observer.GetBlockPos();
        BindTexture(Textures.BlocksLocation);
        TrackMarker.Draw(TrackParts.ObserverMarker, observer.Level, pick, (float)x + offset.X, (float)y + offset.Y,
            (float)z + offset.Z);
    }
}

using ArcCreate.Contraptions.Geometry;
using ArcCreate.Decoration.Metalwork;
using ArcCreate.Logistics;
using ArcCreate.Trains.Curves;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Tracks;

internal static class CurveItems
{
    private const int GirdersPerTrack = 2;
    private const double RailReach = 14.0 / 16.0;
    private const double GirderDrop = 0.5;

    internal static int CountTracks(Curve curve) => (curve.Shape.Segments + 1) / 2;

    internal static int CountGirders(Curve curve) => curve.HasGirder ? CountTracks(curve) * GirdersPerTrack : 0;

    internal static void Give(Curve curve, Player player)
    {
        PlayerSupply.Give(player, CreateTracks.TrackItem, CountTracks(curve));
        PlayerSupply.Give(player, Item.ByBlock(CreateMetalwork.Girder), CountGirders(curve));
    }

    internal static void Drop(Level level, Curve curve)
    {
        CurveShape shape = curve.Shape;
        for (int segment = 0; segment < shape.Segments; segment += 2)
        {
            BlockPos pos = shape.GetPosition(shape.GetSegmentStart(segment)).ToBlockPos();
            Block.PopResource(level, pos, new ItemInstance(CreateTracks.TrackItem));
            if (curve.HasGirder)
                Block.PopResource(level, pos, new ItemInstance(Item.ByBlock(CreateMetalwork.Girder), GirdersPerTrack));
        }
    }

    internal static void ShowBreaking(Level level, Curve curve)
    {
        CurveShape shape = curve.Shape;
        int track = Block.GetStateId(CreateTracks.Track.DefaultBlockState);
        int girder = Block.GetStateId(CreateMetalwork.Girder.DefaultBlockState);
        for (int segment = 0; segment <= shape.Segments; segment++)
        {
            CurvePoint point = shape.GetPoint(shape.GetSegmentStart(segment));
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3d at = point.Position + point.Across * (RailReach * side);
                ShowCrumb(level, at, track);
                if (curve.HasGirder)
                    ShowCrumb(level, at - new Vector3d(0.0, GirderDrop, 0.0), girder);
            }
        }
    }

    private static void ShowCrumb(Level level, Vector3d at, int state)
    {
        level.SendParticles(ParticleType.ParticleBlockCrack, at.X, at.Y, at.Z, 1, 0.0, 0.0, 0.0, 0.0,
            new[] { state });
    }
}

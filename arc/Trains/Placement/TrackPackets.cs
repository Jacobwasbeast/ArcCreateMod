using Arc.Api.Event.Lifecycle;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Settings;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Tracks;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcCreate.Trains.Placement;

internal static class TrackPackets
{
    private const double FarthestEnd = 128.0;
    private const float SoundRange = 16.0f;

    internal static Identifier Stretch { get; } = new(CreateMod.Id, "track_stretch");
    internal static Identifier Break { get; } = new(CreateMod.Id, "track_break");

    internal static void Register()
    {
        ServerLifecycleEvents.ServerStopped.Register(server => StretchedTurns.Clear());
        ServerPlayNetworking.RegisterGlobalReceiver(Stretch, (server, player, handler, buffer, sender) =>
            StretchedTurns.Set(player, buffer.ReadBoolean()));
        ServerPlayNetworking.RegisterGlobalReceiver(Break, (server, player, handler, buffer, sender) =>
            Remove(player, buffer.ReadBlockPos(), buffer.ReadBlockPos(), buffer.ReadBlockPos(), buffer.ReadBoolean()));
    }

    internal static PacketByteBuf WriteStretch(bool isHeld) => PacketByteBufs.Create().WriteBoolean(isHeld);

    internal static PacketByteBuf WriteBreak(Curve curve, BlockPos aimed, bool isWrenched)
    {
        return PacketByteBufs.Create().WriteBlockPos(curve.First.Block).WriteBlockPos(curve.Target)
            .WriteBlockPos(aimed).WriteBoolean(isWrenched);
    }

    private static void Remove(ServerPlayer player, BlockPos pos, BlockPos target, BlockPos aimed, bool isWrenched)
    {
        Level level = player.Level;
        if (!SettingRights.MayChange(player) || pos.DistSqr(player.X, player.Y, player.Z) > FarthestEnd * FarthestEnd ||
            isWrenched && player.GetMainHandItem().GetItem() is not WrenchItem ||
            JointTrackBlockEntity.At(level, pos) is not { } joint || joint.FindCurve(target) is not { } curve)
            return;
        TrackPropagator.Change(level, pos, () =>
        {
            JointTrackBlockEntity.At(level, target)?.Remove(pos);
            joint.Remove(target);
        });
        CurveItems.ShowBreaking(level, curve);
        if (!player.Abilities.Instabuild)
        {
            if (isWrenched)
                CurveItems.Give(curve, player);
            else
                CurveItems.Drop(level, curve);
        }

        if (isWrenched)
        {
            WrenchItem.PlayRemoval(level, aimed);
            return;
        }

        SoundType sounds = CreateTracks.Track.GetSoundType();
        level.PlaySound(null, aimed, sounds.BreakSound, SoundSource.Blocks, (sounds.Volume + 1.0f) / 2.0f,
            sounds.Pitch * 0.8f, SoundRange);
    }
}

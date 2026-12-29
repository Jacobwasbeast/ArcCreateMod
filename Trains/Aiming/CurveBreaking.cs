using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Event.Player;
using Arc.Api.Client.Networking;
using ArcCreate.Screens;
using ArcCreate.Settings;
using ArcCreate.Trains.Placement;
using ArcCreate.Trains.Relocation;
using ArcCreate.Trains.Targets;
using ArcCreate.Trains.Tracks;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Trains.Aiming;

internal sealed class CurveBreaking
{
    private const float BuilderSpeed = 0.125f;
    private const float Slowness = 8.0f;
    private const float Whole = 10.0f;
    private const int SoundInterval = 4;
    private const float HitPitch = 0.5f;
    private const float SoundRange = 16.0f;
    private const double Scatter = 0.25;

    private static readonly CurveBreaking[] s_all = { new(), new(), new(), new() };

    private Level _level;
    private BlockPos? _joint;
    private BlockPos _target;
    private float _progress;
    private int _ticks;
    private bool _isHeld;

    internal static void Register()
    {
        ClientTickEvents.EndClientTick.Register(Tick);
        ClientPreAttackCallback.Event.Register((player, clicked) => !player.HandsBusy && Hold(player));
        ClientPreUseCallback.Event.Register(player =>
            !player.HandsBusy && !RelocationPick.Of(player).IsActive && Use(player));
    }

    internal static void Forget(int pad) => s_all[pad] = new CurveBreaking();

    private static void Tick(Minecraft game)
    {
        if (game.AppPaused)
            return;
        foreach (MultiplayerLocalPlayer player in game.LocalPlayers)
            if (player is { Level: not null, UserIndex: >= 0 })
                s_all[player.UserIndex].Tick(player);
    }

    private static bool Hold(LocalPlayer player)
    {
        if (TrackAim.Of(player).Curve == null)
            return false;
        s_all[player.UserIndex]._isHeld = true;
        return true;
    }

    private static bool Use(LocalPlayer player)
    {
        if (TrackAim.Of(player).Curve is not { } hit)
            return false;
        if (TrackItem.IsHeldBy(player))
            PadMessages.Show(player.UserIndex, TrackItem.Messages + "turn_start");
        else if (player.GetMainHandItem().GetItem() is WrenchItem && player.IsSneaking() &&
                 SettingRights.MayChange(player))
            Send(player, hit, true);
        else if (player.GetMainHandItem().GetItem() is TargetItem)
            ClientPlayNetworking.Send(player.PacketListener, TargetPackets.Pick,
                TargetPackets.Write(TargetAim.Find(hit, TrackBlock.LookOf(player))));
        else
            return false;
        player.Swing(InteractionHand.MainHand);
        return true;
    }

    private static void Send(LocalPlayer player, CurveHit hit, bool isWrenched)
    {
        ClientPlayNetworking.Send(player.PacketListener, TrackPackets.Break,
            TrackPackets.WriteBreak(hit.Curve, hit.Location.ToBlockPos(), isWrenched));
    }

    private void Tick(MultiplayerLocalPlayer player)
    {
        bool isHeld = _isHeld;
        _isHeld = false;
        CurveHit hit = TrackAim.Of(player).Curve;
        if (!isHeld || hit == null || !SettingRights.MayChange(player))
        {
            Reset(player);
            return;
        }

        if (_level != player.Level || !hit.Joint.Pos.Equals(_joint) || !_target.Equals(hit.Curve.Target))
            Reset(player);
        _level = player.Level;
        _joint = hit.Joint.Pos;
        _target = hit.Curve.Target;
        BlockState state = hit.Joint.State;
        if (!TrackBlock.Is(state))
            return;
        if (_ticks++ % SoundInterval == 0)
            PlayHit(hit);
        _progress += player.Abilities.Instabuild
            ? BuilderSpeed
            : state.GetBlock().GetDestroyProgress(state, player, _level, hit.Joint.Pos) / Slowness;
        ShowCrumb(hit);
        _level.DestroyBlockProgress(player.Id, hit.Joint.Pos, (int)(_progress * Whole) - 1);
        player.Swing(InteractionHand.MainHand);
        if (_progress < 1.0f)
            return;
        Send(player, hit, false);
        Reset(player);
    }

    private void Reset(LocalPlayer player)
    {
        if (_joint is { } joint && _level == player.Level)
            _level.DestroyBlockProgress(player.Id, joint, -1);
        _joint = null;
        _progress = 0.0f;
        _ticks = 0;
    }

    private void PlayHit(CurveHit hit)
    {
        SoundType sounds = CreateTracks.Track.GetSoundType();
        _level.PlayLocalSound(hit.Location.X, hit.Location.Y, hit.Location.Z, sounds.HitSound, SoundSource.Blocks,
            (sounds.Volume + 1.0f) / Slowness, sounds.Pitch * HitPitch, false, SoundRange);
    }

    private void ShowCrumb(CurveHit hit)
    {
        _level.AddParticle(ParticleType.ParticleBlockCrack, hit.Location.X + Wander(), hit.Location.Y + Wander(),
            hit.Location.Z + Wander(), 0.0, 0.0, 0.0,
            new[] { (int)Block.GetStateId(CreateTracks.Track.DefaultBlockState) });
    }

    private double Wander() => (_level.Random.NextDouble() - 0.5) * 2.0 * Scatter;
}

using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Event.Player;
using Arc.Api.Client.Networking;
using ArcCreate.Screens;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Targets;
using ArcCreate.Wrenches;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.Trains.Relocation;

internal sealed class RelocationPick
{
    private const int CheckInterval = 10;
    private const double Stillness = 1.0 / 1024.0;

    private static readonly RelocationPick[] s_all = { new(), new(), new(), new() };

    private CarriageEntity _body;
    private TrackPick? _pick;
    private int _age;

    internal TrainSpot Spot { get; private set; }
    internal bool IsActive => _body != null;

    internal static RelocationPick Of(LocalPlayer player) => s_all[player.UserIndex];

    internal static void Register()
    {
        RelocationInteraction.Start = (player, body) =>
        {
            if (player is LocalPlayer { UserIndex: >= 0 } local && !local.IsPassenger())
                Of(local).Start(local, body);
        };
        ClientTickEvents.EndClientTick.Register(Tick);
        ClientPreUseCallback.Event.Register(player => !player.HandsBusy && Of(player).Use(player));
    }

    private static void Tick(Minecraft game)
    {
        if (game.AppPaused)
            return;
        foreach (MultiplayerLocalPlayer player in game.LocalPlayers)
            if (player is { UserIndex: >= 0 } && Of(player).IsActive)
                Of(player).Tick(player);
    }

    private bool Use(LocalPlayer player)
    {
        if (!IsActive)
            return false;
        if (player.IsSneaking())
        {
            Stop(player, RelocationKeys.Abort);
            return true;
        }

        if (FindPick(player) is not { } pick)
            return false;
        if (TrainSpot.Find(_body.Carriage.Train, player.Level, pick) is not { IsFree: true })
        {
            PadMessages.Show(player.UserIndex, RelocationKeys.Invalid);
            return true;
        }

        SpareAll(_body.Carriage.Train);
        ClientPlayNetworking.Send(player.PacketListener, RelocationPackets.Move,
            RelocationPackets.Write(_body, pick));
        player.Swing(InteractionHand.MainHand);
        Clear();
        return true;
    }

    private void Start(LocalPlayer player, CarriageEntity body)
    {
        if (body.Carriage == null)
            return;
        _body = body;
        PadMessages.Show(player.UserIndex, RelocationKeys.Start, body.Carriage.Train.ShownName);
    }

    private void Tick(LocalPlayer player)
    {
        if (_body.Removed || _body.Carriage == null || player.Level != _body.Level || player.IsPassenger())
            Clear();
        else if (_body.Moved.LengthSquared > Stillness)
            Stop(player, RelocationKeys.Moving);
        else if (player.GetMainHandItem().GetItem() is not WrenchItem)
            Stop(player, RelocationKeys.Abort);
        else if (player.DistanceToSqr(_body) > RelocationPackets.Range * RelocationPackets.Range)
            Stop(player, RelocationKeys.TooFar);
        else
            Look(player);
    }

    private void Look(LocalPlayer player)
    {
        TrackPick? pick = FindPick(player);
        if (pick == _pick && ++_age % CheckInterval != 0)
            return;
        _pick = pick;
        Spot = pick is { } found ? TrainSpot.Find(_body.Carriage.Train, player.Level, found) : null;
    }

    private void Stop(LocalPlayer player, string reason)
    {
        PadMessages.Show(player.UserIndex, reason);
        Clear();
    }

    private void Clear()
    {
        _body = null;
        _pick = null;
        Spot = null;
    }

    private static TrackPick? FindPick(LocalPlayer player) => TargetPreview.FindAimed(player);

    private static void SpareAll(Train train)
    {
        foreach (Carriage carriage in train.Carriages)
            carriage.Body?.SpareNearby();
    }
}

using ArcCreate.Trains.Aiming;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Trains.Targets;

internal sealed class TargetPreview
{
    private const int CheckInterval = 10;

    private static readonly TargetPreview[] s_all = { new(), new(), new(), new() };

    private TrackPick? _pick;
    private bool _isValid;
    private int _age;

    internal EdgePointKind Kind { get; private set; }
    internal TrackPick? Shown => _isValid ? _pick : null;

    internal static TargetPreview Of(LocalPlayer player) => s_all[player.UserIndex];

    internal static void Tick(Minecraft game)
    {
        if (game.AppPaused)
            return;
        foreach (MultiplayerLocalPlayer player in game.LocalPlayers)
            if (player is { Level: not null, UserIndex: >= 0 })
                Of(player).Tick(player);
    }

    internal static TrackPick? FindAimed(LocalPlayer player)
    {
        TrackAim aim = TrackAim.Of(player);
        if (aim.Curve is { } curve)
            return TargetAim.Find(curve, TrackBlock.LookOf(player));
        return aim.Hit is { Type: HitResultType.Block } hit && TrackBlock.Is(player.Level.GetBlockState(hit.AsBlockPos))
            ? TargetAim.Find(player.Level, hit.AsBlockPos, TrackBlock.LookOf(player))
            : null;
    }

    private void Tick(LocalPlayer player)
    {
        ItemInstance held = player.GetMainHandItem();
        if (held.GetItem() is not TargetItem item || FindPick(player, held) is not { } pick)
        {
            _pick = null;
            _isValid = false;
            return;
        }

        if (pick == _pick && Kind == item.Kind && ++_age % CheckInterval != 0)
            return;
        _pick = pick;
        Kind = item.Kind;
        _isValid = TargetAim.FindProblem(player.Level, pick, item.Kind) == null;
    }

    private static TrackPick? FindPick(LocalPlayer player, ItemInstance held)
    {
        return TrackPick.Read(held) ?? FindAimed(player);
    }
}

using System.Collections.Generic;
using Arc.Api.Client.Networking;
using ArcCreate.Inputs;
using ArcCreate.Trains.Aiming;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Placement;

internal sealed class TrackPreview
{
    private const float Follow = 0.25f;
    private const int HintReach = 2;
    private const float HintAngle = 8.0f;

    private static readonly TrackPreview[] s_all = { new(0), new(1), new(2), new(3) };

    private readonly PressedButton _attack;

    private bool _isStretching;
    private BlockPos? _hintPos;
    private int _hintAngle;

    private TrackPreview(int pad)
    {
        _attack = new PressedButton(pad, ControllerActionId.Action);
    }

    internal TrackPlan Plan { get; private set; }
    internal bool IsTurning => Plan is { IsValid: true, Curve: not null };
    internal bool IsWide { get; private set; }
    internal float Fit { get; private set; }
    internal HashSet<BlockPos> Fitting { get; private set; }
    internal HashSet<BlockPos> Failing { get; private set; }

    internal static TrackPreview Of(LocalPlayer player) => s_all[player.UserIndex];

    internal static void Tick(Minecraft game)
    {
        if (game.AppPaused)
            return;
        foreach (MultiplayerLocalPlayer player in game.LocalPlayers)
            if (player is { Level: not null, UserIndex: >= 0 })
                Of(player).Tick(player);
    }

    private void Tick(MultiplayerLocalPlayer player)
    {
        ItemInstance held = player.GetMainHandItem();
        bool isPlacing = TrackItem.IsHeldBy(player) && TrackStart.Exists(held);
        _attack.Tick();
        if (!isPlacing)
            IsWide = false;
        else if (IsTurning && _attack.IsPressed)
            IsWide = !IsWide;
        bool isStretching = isPlacing && (IsWide || player.Input.SprintHeld);
        if (isStretching != _isStretching)
        {
            _isStretching = isStretching;
            ClientPlayNetworking.Send(player.PacketListener, TrackPackets.Stretch,
                TrackPackets.WriteStretch(isStretching));
        }

        HitResult hit = TrackAim.Of(player).Hit;
        if (!isPlacing || hit is not { Type: HitResultType.Block } ||
            TrackProposal.FindTarget(player, player.Level, hit) is not { } target)
        {
            Clear();
            return;
        }

        TrackStart start = TrackStart.Read(held).Value;
        Plan = TrackProposal.Make(player, player.Level, start, target.Pos, target.State, isStretching);
        Fit += ((Plan.IsValid ? 1.0f : 0.0f) - Fit) * Follow;
        if (hit.Direction == Direction.UP)
            FindHints(player, start, target.Pos, target.State);
        else
            ClearHints();
    }

    private void FindHints(LocalPlayer player, TrackStart start, BlockPos pos, BlockState state)
    {
        int angle = (int)(player.YRot / HintAngle);
        if (pos.Equals(_hintPos) && angle == _hintAngle)
            return;
        _hintPos = pos;
        _hintAngle = angle;
        Fitting = new HashSet<BlockPos>();
        Failing = new HashSet<BlockPos>();
        for (int x = -HintReach; x <= HintReach; x++)
        for (int z = -HintReach; z <= HintReach; z++)
        {
            BlockPos beside = pos.Offset(x, 0, z);
            TrackPlan plan = TrackProposal.Make(player, player.Level, start, beside, state, _isStretching);
            (plan.IsValid ? Fitting : Failing).Add(beside.Below());
        }
    }

    private void Clear()
    {
        Plan = null;
        Fit = 0.0f;
        ClearHints();
    }

    private void ClearHints()
    {
        _hintPos = null;
        Fitting = null;
        Failing = null;
    }
}

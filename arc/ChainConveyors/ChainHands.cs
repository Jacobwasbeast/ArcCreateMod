using Arc.Api.Client.Hints;
using Arc.Api.Client.Networking;
using ArcCreate.Settings;
using ArcCreate.Wrenches;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.ChainConveyors;

internal sealed class ChainHands
{
    private const string RideKey = "tooltip.arccreate.ride";
    private const string TakeKey = "tooltip.arccreate.take_chain";
    private const string SelectKey = "tooltip.arccreate.select";
    private const string ConnectKey = "tooltip.arccreate.connect";

    private static readonly ChainHands[] s_hands = { new(), new(), new(), new() };

    private readonly ChainRide _ride = new();

    internal ChainAim Aim { get; } = new();
    internal ChainSelection Selection { get; } = new();

    internal static ChainHands Of(MultiplayerLocalPlayer player) => s_hands[player.UserIndex];

    internal static void Tick(Minecraft game)
    {
        if (game.AppPaused)
            return;
        foreach (MultiplayerLocalPlayer player in game.LocalPlayers)
            if (player is { Level: not null, UserIndex: >= 0 })
                Of(player).Tick(player);
    }

    internal bool Use(MultiplayerLocalPlayer player, InteractionHand hand, BlockPos? clicked)
    {
        if (FindHand(player, IsWrench) is { } wrenchHand)
        {
            if (Aim.Conveyor == null)
                return false;
            if (hand == wrenchHand)
                UseWrench(player);
            return true;
        }

        if (!ChainSupply.IsChain(player.GetItemInHand(hand)) || !SettingRights.MayChange(player))
            return false;
        ChainConveyorBlockEntity conveyor = FindConveyor(player.Level, clicked);
        if (Selection.First != null && (player.IsSneaking() || conveyor == null && clicked != null))
            Selection.Clear(player);
        else if (conveyor != null)
            Selection.Click(player, conveyor);
        else
            return false;
        player.Swing(hand);
        return true;
    }

    internal void ShowPrompt(MultiplayerLocalPlayer player, ButtonPrompts prompts)
    {
        if (Aim.Conveyor == null)
            return;
        if (FindHand(player, IsWrench) != null)
            prompts.SetUse(player.IsSneaking() ? TakeKey : RideKey);
        else if (Selection.First == null)
            prompts.SetUse(SelectKey);
        else if (Selection.Fits)
            prompts.SetUse(ConnectKey);
        else
            prompts.ClearUse();
    }

    private void Tick(MultiplayerLocalPlayer player)
    {
        bool hasWrench = FindHand(player, IsWrench) != null;
        bool hasChain = !hasWrench && FindHand(player, ChainSupply.IsChain) != null;
        if (hasWrench || hasChain)
            Aim.Update(player, hasWrench, hasChain || !player.IsSneaking(), _ride.Travel);
        else
            Aim.Clear();
        Selection.Update(player, hasChain ? Aim.Conveyor?.Pos : null);
        _ride.Tick(player, hasWrench);
    }

    private void UseWrench(MultiplayerLocalPlayer player)
    {
        player.Swing(FindHand(player, IsWrench).Value);
        if (!player.IsSneaking())
            _ride.Start(player, Aim);
        else if (Aim.Link != null)
            ClientPlayNetworking.Send(player.PacketListener, ChainPackets.Link,
                ChainPackets.WriteLink(Aim.Conveyor.Pos, Aim.Conveyor.Pos + Aim.Link.Offset, false));
    }

    private ChainConveyorBlockEntity FindConveyor(Level level, BlockPos? clicked)
    {
        return Aim.Conveyor ??
               (clicked is { } pos ? level.GetBlockEntity(pos) as ChainConveyorBlockEntity : null);
    }

    private static bool IsWrench(ItemInstance stack) => stack.GetItem() is WrenchItem;

    private static InteractionHand? FindHand(Player player, System.Predicate<ItemInstance> fits)
    {
        if (fits(player.GetMainHandItem()))
            return InteractionHand.MainHand;
        return fits(player.GetOffhandItem()) ? InteractionHand.OffHand : null;
    }
}

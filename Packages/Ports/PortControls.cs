using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Hints;
using Arc.Api.Client.Networking;
using Arc.Api.Event.Player;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Screens.Stock;
using ArcCreate.Trains.Stations;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.Packages.Ports;

internal static class PortControls
{
    private const string SelectKey = "tooltip.arccreate.select";
    private const string NothingKey = "create.gui.package_port.not_targeting_anything";

    internal static void Register()
    {
        StockScreens.Listen(PortPackets.Ask, (player, pos, buffer) => Answer(player, pos));
        ClientTickEvents.EndClientTick.Register(Tick);
        ButtonPromptCallback.Event.Register(ShowPrompt);
        UseBlockCallback.Event.Register((player, level, hand, hit) =>
            player is LocalPlayer { UserIndex: >= 0 } local && hand == InteractionHand.MainHand &&
            !player.IsSpectator() && ChooseStation(local, hit.AsBlockPos)
                ? InteractionResult.Fail
                : InteractionResult.Pass);
    }

    private static void Tick(Minecraft game)
    {
        if (game.AppPaused)
            return;
        foreach (MultiplayerLocalPlayer player in game.LocalPlayers)
            if (player is { Level: not null, UserIndex: >= 0 })
                PortSelection.Of(player).Update(player);
    }

    private static void Answer(LocalPlayer player, BlockPos port)
    {
        PortSelection selection = PortSelection.Of(player);
        PortChoice choice = selection.Choice;
        selection.Clear();
        if (choice == null)
            player.DisplayClientMessage(NothingKey, true);
        else if (PortRules.FindProblem(choice, port) == null)
            ClientPlayNetworking.Send(player.PacketListener, PortPackets.Target,
                PortPackets.WriteTarget(port, choice.MakeTarget(port)));
    }

    private static bool ChooseStation(LocalPlayer player, BlockPos station)
    {
        if (!IsStation(player, station))
            return false;
        player.Swing(InteractionHand.MainHand);
        PortSelection.Of(player).Choice = new PortChoice(Vector3d.CentreOf(station), true,
            port => new StationTarget(station - port));
        return true;
    }

    private static bool IsStation(LocalPlayer player, BlockPos pos)
    {
        return PortHands.IsPostbox(player.GetMainHandItem()) &&
               player.Level.GetBlockEntity(pos) is StationBlockEntity station &&
               TrackBlock.Is(player.Level.GetBlockState(station.Target.Pick.Pos));
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer() is LocalPlayer { UserIndex: >= 0 } player && prompts.GetTargetBlock() != null &&
            IsStation(player, Minecraft.GetInstance().HitResult.AsBlockPos))
            prompts.SetUse(SelectKey);
    }
}

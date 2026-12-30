using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using ArcCreate.Equipment.Toolboxes;
using ArcCreate.Rendering;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components.Touch;
using ConsolesForever.Client.Players;
using ConsolesForever.Platform;

namespace ArcCreate.Screens;

internal static class ToolbeltButton
{
    private const int CheckInterval = 10;

    private static readonly HudButton s_button = new(GuiSheet.GetIcon(11, 3), ToolbeltKey.Open)
    {
        NameId = "arccreate.touch.toolbelt"
    };

    private static readonly List<ToolboxBlockEntity> s_found = new();

    private static int s_ticks;

    internal static void Register()
    {
        TouchControls.Register(CreateMod.Id + ":toolbelt", s_button);
        ClientTickEvents.EndClientTick.Register(Check);
    }

    private static void Check(Minecraft game)
    {
        if (++s_ticks % CheckInterval != 0)
            return;
        s_button.Player = null;
        foreach (LocalPlayer player in game.LocalPlayers)
            if (player is { UserIndex: >= 0 } && C4JInput.Instance.UsesTouch(player.UserIndex) && IsWanted(player))
                s_button.Player = player;
    }

    private static bool IsWanted(LocalPlayer player)
    {
        if (player.IsSpectator())
            return false;
        if (Toolbelts.FindLink(player, player.Inventory.Selected) != null)
            return true;
        Toolbelts.FindNearby(player, s_found, 1);
        bool hasToolbox = s_found.Count > 0;
        s_found.Clear();
        return hasToolbox;
    }
}

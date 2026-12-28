using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Event.Player;
using Arc.Api.Client.KeyBindings;
using Arc.Api.Client.Networking;
using ArcCreate.Equipment.Toolboxes;
using ArcCreate.Inputs;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Screens;

internal static class ToolbeltKey
{
    private const int ScancodeLeftAlt = 226;
    private const int DPadDown = 8;
    private const int MostToolboxes = 8;

    private static KeyBinding s_binding;

    internal static void Register()
    {
        s_binding = KeyBindingHelper.RegisterKeyBinding(new KeyBinding("create.keyinfo.toolbelt", ScancodeLeftAlt,
            DPadDown, "category.arccreate"));
        ClientTickEvents.EndClientTick.Register(Tick);
        ClientPickBlockEvents.Apply.Register(Pick);
    }

    internal static bool IsHeld(int pad) => s_binding.IsPressed(pad);

    internal static void Open(LocalPlayer player)
    {
        if (player.IsSpectator())
            return;
        ToolbeltLink link = Toolbelts.FindLink(player, player.Inventory.Selected);
        ToolboxBlockEntity linked = link != null && Toolbelts.IsNear(player, link.Pos)
            ? player.Level.GetBlockEntity(link.Pos) as ToolboxBlockEntity
            : null;
        List<ToolboxBlockEntity> toolboxes = FindToolboxes(player);
        toolboxes.Sort((first, second) => Compare(first.Pos, second.Pos));
        if (link != null || toolboxes.Count > 0)
            CreateScreens.OpenToolbelt(player.UserIndex,
                new ToolbeltRequest(toolboxes, linked, link != null && linked == null));
    }

    private static void Tick(Minecraft game)
    {
        for (int pad = 0; pad < game.LocalPlayers.Length; pad++)
        {
            bool isPressed = false;
            while (s_binding.WasPressed(pad))
                isPressed = true;
            if (isPressed && game.Screen == null && game.LocalPlayers[pad] is { } player && player.IsAlive() &&
                !FlightButtons.AreUsedBy(player) && !ConsoleUIController.Instance.GetMenuDisplayed(pad))
                Open(player);
        }
    }

    private static ItemInstance Pick(LocalPlayer player, HitResult hit, ItemInstance stack)
    {
        if (player.IsCreative())
            return stack;
        foreach (ToolboxBlockEntity toolbox in FindToolboxes(player))
        {
            int compartment = toolbox.Inventory.FindCompartment(stack);
            if (compartment < 0)
                continue;
            ClientPlayNetworking.Send(player.PacketListener, ToolboxChannel.Equip,
                ToolboxChannel.WriteEquip(toolbox.Pos, compartment, player.Inventory.Selected));
            return ItemInstance.Empty;
        }

        return stack;
    }

    private static List<ToolboxBlockEntity> FindToolboxes(LocalPlayer player)
    {
        var toolboxes = new List<ToolboxBlockEntity>();
        Toolbelts.FindNearby(player, toolboxes, MostToolboxes);
        return toolboxes;
    }

    private static int Compare(BlockPos first, BlockPos second)
    {
        int order = first.X.CompareTo(second.X);
        if (order == 0)
            order = first.Z.CompareTo(second.Z);
        return order == 0 ? first.Y.CompareTo(second.Y) : order;
    }
}

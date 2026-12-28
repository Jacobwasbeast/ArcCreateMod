using System;
using Arc.Api.Client.Hints;
using Arc.Api.Client.Networking;
using ArcCreate.Screens;
using ArcCreate.Wrenches;
using ConsolesForever.Client;
using ConsolesForever.Client.Network;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcCreate.Contraptions.Controls;

internal static class ClientControls
{
    private const string FilterPrompt = "tooltip.arccreate.set_filter";
    private const string AllKey = "create.contraption.controls.all_actor_toggle";
    private const string OneKey = "create.contraption.controls.specific_actor_toggle";
    private const string OnKey = "create.contraption.controls.actor_toggle.on";
    private const string OffKey = "create.contraption.controls.actor_toggle.off";
    private const string OnColour = "\u00a7a";
    private const string OffColour = "\u00a76";

    internal static void Register()
    {
        ButtonPromptCallback.Event.Register(ShowPrompt);
        ClientPlayNetworking.RegisterGlobalReceiver(ControlsStatus.Channel, (client, handler, buf, sender) =>
        {
            ItemInstance filter = buf.ReadItemStack();
            Show(client, handler, Describe(filter, buf.ReadBoolean()));
        });
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetTargetBlock() is not { } state || state.GetBlock() is not ControlsBlock ||
            prompts.GetPlayer().IsSneaking())
            return;
        (float x, float y, float z) = RedstonePrompts.FindHit(out _);
        if (prompts.GetHeldItem().GetItem() is not WrenchItem && ControlsBlock.GetSlot(state).Contains(x, y, z))
            prompts.SetUse(FilterPrompt);
        else if (prompts.GetPlayer().Level.GetBlockEntity(Minecraft.GetInstance().HitResult.AsBlockPos) is
                 ControlsBlockEntity controls)
            prompts.SetUse(controls.IsSwitchedOff ? ActorSwitchTask.TurnOnPrompt : ActorSwitchTask.TurnOffPrompt);
    }

    private static string Describe(ItemInstance filter, bool isOn)
    {
        string state = isOn ? OnColour + L10N.GetString(OnKey) : OffColour + L10N.GetString(OffKey);
        return filter.IsEmpty()
            ? L10N.GetString(AllKey).Replace("%1$s", state, StringComparison.Ordinal)
            : L10N.GetString(OneKey).Replace("%2$s", state, StringComparison.Ordinal)
                .Replace("%1$s", filter.GetHoverName(), StringComparison.Ordinal);
    }

    private static void Show(Minecraft client, ClientPacketListener handler, string text)
    {
        foreach (MultiplayerLocalPlayer player in client.LocalPlayers)
            if (player != null && player.PacketListener == handler)
                client.Gui.AddMessage(text, player.UserIndex, false, false, false, true);
    }
}

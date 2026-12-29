using Arc.Api.Client.Event.Player;
using Arc.Api.Client.Hints;
using Arc.Api.Client.Networking;
using Arc.Api.Event;
using Arc.Api.Event.Player;
using Arc.Api.Util;
using ArcCreate.Redstone.Links;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Redstone.Controllers;

internal static class ControllerControls
{
    private const string StartKey = "tooltip.arccreate.controller_start";
    private const string StopKey = "tooltip.arccreate.controller_stop";
    private const string BindKey = "tooltip.arccreate.controller_bind";
    private const string PlaceKey = "tooltip.arccreate.controller_place";
    private const string SwapKey = "tooltip.arccreate.controller_swap";
    private const string TakeKey = "tooltip.arccreate.controller_take";
    private const string SettingsKey = "tooltip.arccreate.controller_settings";

    internal static void Register()
    {
        ButtonPromptCallback.Event.Register(ShowPrompt);
        ClientPlayConnectionEvents.Disconnect.Register((handler, client) => ControllerSession.StopAll());
        MovementInputCallback.Event.Register((player, input) => ControllerSession.Of(player).Tick(player, input));
        LecternControllerBlockEntity.UserChanged += FollowLectern;
        var phase = new Identifier(CreateMod.Id, "controllers");
        UseBlockCallback.Event.AddPhaseOrdering(phase, Event.DefaultPhase);
        UseBlockCallback.Event.Register(phase, (player, level, hand, hit) =>
            UseBlock(player, hand, hit.AsBlockPos) ? InteractionResult.Fail : InteractionResult.Pass);
        UseItemCallback.Event.AddPhaseOrdering(phase, Event.DefaultPhase);
        UseItemCallback.Event.Register(phase, (player, level, hand) => UseItem(player, hand)
            ? new InteractionResultHolder(InteractionResult.Fail, player.GetItemInHand(hand))
            : null);
    }

    private static bool UseBlock(Player player, InteractionHand hand, BlockPos pos)
    {
        if (player is not LocalPlayer local || player.IsSpectator())
            return false;
        ControllerSession session = ControllerSession.Of(local);
        if (session.Mode != ControllerMode.Idle)
            return StopOnUse(local, session);
        if (player.GetItemInHand(hand).GetItem() is not LinkedControllerItem || player.IsSneaking() ||
            !player.Abilities.MayBuild || player.Level.GetBlockState(pos).GetBlock() is not RedstoneLinkBlock)
            return false;
        if (session.IsNewUse())
            session.StartBinding(pos);
        return true;
    }

    private static bool UseItem(Player player, InteractionHand hand)
    {
        if (player is not LocalPlayer local || player.IsSpectator())
            return false;
        ControllerSession session = ControllerSession.Of(local);
        if (session.Mode != ControllerMode.Idle)
            return StopOnUse(local, session);
        if (player.GetItemInHand(hand).GetItem() is not LinkedControllerItem || player.IsSneaking())
            return false;
        if (session.IsNewUse())
            session.Start(null);
        return true;
    }

    private static bool StopOnUse(LocalPlayer player, ControllerSession session)
    {
        if (session.IsNewUse())
            session.Stop(player);
        return true;
    }

    private static void FollowLectern(LecternControllerBlockEntity lectern)
    {
        foreach (MultiplayerLocalPlayer player in Minecraft.GetInstance().LocalPlayers)
        {
            if (player is not { UserIndex: >= 0 })
                continue;
            ControllerSession session = ControllerSession.Of(player);
            if (lectern.IsUsedBy(player))
                session.Start(lectern.Pos);
            else if (session.Lectern == lectern.Pos)
                session.Stop(player);
        }
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer() is LocalPlayer player && FindPrompt(player, prompts) is { } prompt)
            prompts.SetUse(prompt);
    }

    private static string FindPrompt(LocalPlayer player, ButtonPrompts prompts)
    {
        if (ControllerSession.Of(player).Mode != ControllerMode.Idle)
            return StopKey;
        BlockState target = prompts.GetTargetBlock();
        bool isHeld = prompts.GetHeldItem().GetItem() is LinkedControllerItem;
        if (target?.GetBlock() is LecternControllerBlock)
        {
            if (player.IsSneaking())
                return isHeld ? SwapKey : prompts.GetHeldItem().IsEmpty() ? TakeKey : null;
            return LecternControllerBlockEntity.IsInRange(player, Minecraft.GetInstance().HitResult.AsBlockPos)
                ? StartKey
                : null;
        }

        if (!isHeld)
            return null;
        if (player.IsSneaking())
            return SettingsKey;
        if (target?.GetBlock() is RedstoneLinkBlock)
            return BindKey;
        return target?.GetBlock() == Blocks.Lectern && !target.GetValue(LecternBlock.HasBook) ? PlaceKey : StartKey;
    }
}

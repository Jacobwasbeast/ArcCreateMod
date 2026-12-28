using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Hints;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Rendering;
using Arc.Api.Event;
using Arc.Api.Event.Player;
using Arc.Api.Util;
using ArcCreate.Schematics.Blueprints;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Rendering.Schematics;

internal static class QuillControls
{
    private const string Prompt = "tooltip.arccreate.quill_";

    private static readonly QuillSession[] s_all = { new(0), new(1), new(2), new(3) };

    internal static QuillSession Of(LocalPlayer player) => s_all[player.UserIndex];

    internal static void Register()
    {
        var phase = new Identifier(CreateMod.Id, "schematic_quill");
        UseBlockCallback.Event.AddPhaseOrdering(phase, Event.DefaultPhase);
        UseBlockCallback.Event.Register(phase, (player, level, hand, hit) =>
            level.GetBlockState(hit.AsBlockPos).GetBlock() is not ITakesBlueprints && Use(player, hand)
                ? InteractionResult.Fail
                : InteractionResult.Pass);
        UseItemCallback.Event.AddPhaseOrdering(phase, Event.DefaultPhase);
        UseItemCallback.Event.Register(phase, (player, level, hand) => Use(player, hand)
            ? new InteractionResultHolder(InteractionResult.Fail, player.GetItemInHand(hand))
            : null);
        AttackBlockCallback.Event.Register((player, level, hand, pos, side) =>
            player is LocalPlayer local && FindHeld(local) is { IsSelected: true }
                ? InteractionResult.Fail
                : InteractionResult.Pass);
        ClientTickEvents.EndClientTick.Register(Tick);
        ClientPlayConnectionEvents.Disconnect.Register((handler, client) =>
        {
            foreach (QuillSession session in s_all)
                session.Clear();
        });
        WorldRenderEvents.AfterEntities.Register(context =>
        {
            if (context.CameraEntity is LocalPlayer player && FindHeld(player) is { } session)
                AreaOutline.Draw(context, AreaOutline.GetBox(session.Area), session.Side);
        });
        ButtonPromptCallback.Event.Register(ShowPrompt);
    }

    private static QuillSession FindHeld(LocalPlayer player)
    {
        return player.UserIndex >= 0 && QuillItem.IsHeldBy(player) && Of(player) is { IsHeld: true } session
            ? session
            : null;
    }

    private static bool Use(Player player, InteractionHand hand)
    {
        if (player is not LocalPlayer local || FindHeld(local) is not { } session)
            return false;
        if (hand != InteractionHand.MainHand || !session.Use.Take())
            return true;
        if (player.IsSneaking())
            session.Discard();
        else
            session.Select();
        return true;
    }

    private static void Tick(Minecraft game)
    {
        if (game.AppPaused)
            return;
        foreach (MultiplayerLocalPlayer player in game.LocalPlayers)
        {
            if (player is not { Level: not null, UserIndex: >= 0 })
                continue;
            QuillSession session = Of(player);
            session.Tick(player);
            if (session.IsHeld && session.IsSelected && (session.Attack.IsPressed || session.Attack.IsRepeated))
                session.Resize(player.IsSneaking() ? -1 : 1);
        }
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer() is not LocalPlayer player || FindHeld(player) is not { } session)
            return;
        bool isSneaking = player.IsSneaking();
        if (isSneaking && session.First != null)
            prompts.SetUse(Prompt + "discard");
        else if (prompts.GetTargetBlock()?.GetBlock() is not ITakesBlueprints)
            prompts.SetUse(Prompt + (session.First == null ? "first" : session.IsSelected ? "save" : "second"));
        if (session.Side != null)
            prompts.SetAttack(Prompt + (isSneaking ? "shrink" : "grow"));
    }
}

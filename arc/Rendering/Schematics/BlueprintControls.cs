using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Hints;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Rendering;
using Arc.Api.Event;
using Arc.Api.Event.Player;
using Arc.Api.Util;
using ArcCreate.Rendering.Outlines;
using ArcCreate.Schematics.Blueprints;
using ArcCreate.Screens.Schematics;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Sounds;

namespace ArcCreate.Rendering.Schematics;

internal static class BlueprintControls
{
    private const string MenuKey = "tooltip.arccreate.schematic_tools";
    private const float ClickVolume = 0.5f;
    private const float ClickPitch = 1.0f;
    private const float ClickRange = 16.0f;

    private static readonly BlueprintSession[] s_all = { new(0), new(1), new(2), new(3) };

    internal static BlueprintSession Of(LocalPlayer player) => s_all[player.UserIndex];

    internal static void Register()
    {
        var phase = new Identifier(CreateMod.Id, "schematics");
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
            player is LocalPlayer local && FindHeld(local) is { Tool.HasBack: true }
                ? InteractionResult.Fail
                : InteractionResult.Pass);
        ClientTickEvents.EndClientTick.Register(Tick);
        ClientPlayConnectionEvents.Disconnect.Register((handler, client) =>
        {
            foreach (BlueprintSession session in s_all)
                session.Clear();
        });
        WorldRenderEvents.AfterEntities.Register(context => Draw(context, false));
        WorldRenderEvents.AfterTranslucent.Register(context => Draw(context, true));
        ButtonPromptCallback.Event.Register(ShowPrompt);
    }

    private static BlueprintSession FindHeld(LocalPlayer player)
    {
        return player.UserIndex >= 0 && Of(player) is { IsHeld: true } session &&
               player.GetMainHandItem().GetItem() is SchematicItem
            ? session
            : null;
    }

    private static bool Use(Player player, InteractionHand hand)
    {
        if (player is not LocalPlayer local || FindHeld(local) is not { } session)
            return false;
        if (hand != InteractionHand.MainHand)
            return true;
        bool isNew = session.Use.Take();
        if (player.IsSneaking())
        {
            if (isNew)
                SchematicScreens.OpenTools(local.UserIndex);
        }
        else if (isNew || session.Tool.HasBack)
            Act(local, session, false);

        return true;
    }

    private static void Act(LocalPlayer player, BlueprintSession session, bool isBack)
    {
        if (!session.CanUse(session.Tool, player))
            return;
        session.Tool.Use(session, player, isBack);
        player.Level.PlayLocalSound(player.X, player.Y, player.Z, SoundEvents.UIPress, SoundSource.Players,
            ClickVolume, ClickPitch, false, ClickRange);
    }

    private static void Tick(Minecraft game)
    {
        if (game.AppPaused)
            return;
        foreach (MultiplayerLocalPlayer player in game.LocalPlayers)
        {
            if (player is not { Level: not null, UserIndex: >= 0 })
                continue;
            BlueprintSession session = Of(player);
            session.Tick(player);
            if (session.IsHeld && session.Tool.HasBack && (session.Attack.IsPressed || session.Attack.IsRepeated))
                Act(player, session, true);
        }
    }

    private static void Draw(WorldRenderContext context, bool isTranslucent)
    {
        if (context.CameraEntity is not LocalPlayer { UserIndex: >= 0 } player || Of(player) is not
            { IsShown: true } session)
            return;
        if (!isTranslucent)
            session.Ghost?.Build();
        float partialTicks = context.TickDelta();
        Vec3 centre = session.GetCentre(partialTicks);
        if (session.Ghost is { } ghost)
            DrawGhost(context, session, ghost, centre, isTranslucent);
        if (isTranslucent || !session.IsHeld)
            return;
        BoundingBox bounds = session.Shown.GetBounds(session.Size);
        AreaOutline.Draw(context, AABB.NewTemp(centre.X - bounds.GetXSpan() / 2.0, centre.Y,
            centre.Z - bounds.GetZSpan() / 2.0, centre.X + bounds.GetXSpan() / 2.0, centre.Y + bounds.GetYSpan(),
            centre.Z + bounds.GetZSpan() / 2.0), null);
    }

    private static void DrawGhost(WorldRenderContext context, BlueprintSession session, SchematicGhost ghost,
        Vec3 centre, bool isTranslucent)
    {
        using var scope = new OutlineScope(context, centre.X, centre.Y, centre.Z);
        GlStateManager.EnableLighting();
        GlStateManager.DisableBlend();
        GlStateManager.Rotatef(session.GetAngle(context.TickDelta()), 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef((float)-ghost.Centre.X, 0.0f, (float)-ghost.Centre.Z);
        ghost.Draw(context.TickDelta(), isTranslucent);
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer() is not LocalPlayer player || FindHeld(player) is not { } session)
            return;
        if (player.IsSneaking())
            prompts.SetUse(MenuKey);
        else if (prompts.GetTargetBlock()?.GetBlock() is not ITakesBlueprints)
            prompts.SetUse(session.Tool.UsePrompt);
        if (session.Tool.BackPrompt is { } back)
            prompts.SetAttack(back);
        else
            prompts.ClearAttack();
    }
}

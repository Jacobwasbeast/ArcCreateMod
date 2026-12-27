using System;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Hints;
using Arc.Api.Client.Models;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Rendering;
using Arc.Api.Networking;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Equipment.Symmetry;
using ArcCreate.Kinetics;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Equipment;

internal static class SymmetryMirrors
{
    private const string Prompt = "tooltip.arccreate.";
    private const float BobPace = 1.0f / 16.0f;
    private const float BobHeight = 0.2f;
    private const int SparkInterval = 10;
    private const double SparkSpread = 0.3;
    private const double SparkHeight = 0.25;
    private const double SparkSpeed = 1.0 / 8.0;
    private const double TrailStep = 0.8;
    private const int TrailStart = 3;
    private const double TrailSparkSpeed = 1.0 / 32.0;

    private static readonly SpinningPart[] s_models =
    {
        Model("plane"), Model("crossplane"), Model("tripleplane")
    };

    private static int s_ticks;

    internal static void Register()
    {
        ModelLoadingRegistry.Register(Request);
        WorldRenderEvents.AfterEntities.Register(Draw);
        ClientTickEvents.EndClientTick.Register(Tick);
        ButtonPromptCallback.Event.Register(ShowPrompt);
        ClientPlayNetworking.RegisterGlobalReceiver(SymmetryChannel.Effect,
            (client, handler, buffer, sender) => ShowEffect(handler.Level, buffer));
    }

    internal static void DrawModel(MirrorKind kind, MirrorAlignment alignment)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Rotatef(alignment.Degrees, 0.0f, 1.0f, 0.0f);
        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        s_models[Array.IndexOf(MirrorKind.All, kind)].DrawHere(Direction.UP);
        GlStateManager.PopMatrix();
    }

    private static SpinningPart Model(string name) => new("block/symmetry_effect/" + name, Direction.UP);

    private static void Request(ModelLoadingContext context)
    {
        foreach (SpinningPart model in s_models)
            model.Request(context);
    }

    private static PlacedMirror? Find(Player player, uint slot)
    {
        ItemInstance stack = player.Inventory.GetItem(slot);
        return !stack.IsEmpty() && stack.GetItem() == SymmetryWandItem.Wand &&
               PlacedMirror.Of(stack) is { IsEnabled: true } mirror
            ? mirror
            : null;
    }

    private static void Draw(WorldRenderContext context)
    {
        if (context.CameraEntity is not LocalPlayer player)
            return;
        for (uint slot = 0; slot < Inventory.GetSelectionSize(); slot++)
            if (Find(player, slot) is { } mirror)
                Draw(context, player, mirror);
    }

    private static void Draw(WorldRenderContext context, LocalPlayer camera, PlacedMirror mirror)
    {
        float partialTicks = context.TickDelta();
        float bob = (float)Math.Sin(RotationClock.GetTime(partialTicks) * BobPace) * BobHeight + BobHeight;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)(mirror.Pos.X + 0.5 - Between(camera.XOld, camera.X, partialTicks)),
            (float)(mirror.Pos.Y + 0.5 + bob - Between(camera.YOld, camera.Y, partialTicks)),
            (float)(mirror.Pos.Z + 0.5 - Between(camera.ZOld, camera.Z, partialTicks)));
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        BlockLight.Use(camera.Level, mirror.Pos);
        DrawModel(mirror.Kind, mirror.Alignment);
        GlStateManager.PopMatrix();
    }

    private static double Between(double old, double now, float share) => old + (now - old) * share;

    private static void Tick(Minecraft game)
    {
        if (game.Level == null || game.AppPaused || ++s_ticks % SparkInterval != 0)
            return;
        foreach (MultiplayerLocalPlayer player in game.LocalPlayers)
            if (player?.Level != null)
                for (uint slot = 0; slot < Inventory.GetSelectionSize(); slot++)
                    if (Find(player, slot) is { } mirror)
                        Sparkle(player.Level, mirror.Pos);
    }

    private static void Sparkle(Level level, BlockPos pos)
    {
        level.AddParticle(ParticleType.ParticleEndRod, pos.X + 0.5 + (level.Random.NextDouble() - 0.5) * SparkSpread,
            pos.Y + SparkHeight, pos.Z + 0.5 + (level.Random.NextDouble() - 0.5) * SparkSpread, 0.0,
            level.Random.NextDouble() * SparkSpeed, 0.0, Array.Empty<int>());
    }

    private static void ShowEffect(Level level, PacketByteBuf buffer)
    {
        BlockPos mirror = buffer.ReadBlockPos();
        for (int left = buffer.ReadVarInt(); left > 0; left--)
            DrawTrail(level, Vector3d.CentreOf(mirror), Vector3d.CentreOf(buffer.ReadBlockPos()));
    }

    private static void DrawTrail(Level level, Vector3d from, Vector3d to)
    {
        Vector3d path = to - from;
        Vector3d step = path.Normalize() * TrailStep;
        int steps = (int)(path.Length / TrailStep);
        for (int i = TrailStart; i < steps - 1; i++)
        {
            Vector3d dust = from + step * i;
            level.AddParticle(ParticleType.ParticleRedDust, dust.X, dust.Y, dust.Z, 1.0, 1.0, 1.0,
                Array.Empty<int>());
        }

        AddSpark(level, from + step * (TrailStart - 1));
        AddSpark(level, from + step * steps);
    }

    private static void AddSpark(Level level, Vector3d at)
    {
        level.AddParticle(ParticleType.ParticleEndRod, at.X, at.Y, at.Z, 0.0,
            level.Random.NextDouble() * TrailSparkSpeed, 0.0, Array.Empty<int>());
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        ItemInstance wand = prompts.GetHeldItem();
        if (wand == null || wand.IsEmpty() || wand.GetItem() != SymmetryWandItem.Wand)
            return;
        if (prompts.GetPlayer().IsSneaking())
            prompts.SetUse(Prompt + "configure");
        else if (prompts.GetTargetBlock() != null)
            prompts.SetUse(Prompt + "place_mirror");
        else if (PlacedMirror.Of(wand) is { IsEnabled: true })
            prompts.SetUse(Prompt + "remove_mirror");
        else
            prompts.ClearUse();
    }
}

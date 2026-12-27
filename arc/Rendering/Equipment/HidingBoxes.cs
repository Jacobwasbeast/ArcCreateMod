using System;
using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Models;
using ArcCreate.Equipment.Cardboard;
using ArcCreate.Kinetics;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Math;

namespace ArcCreate.Rendering.Equipment;

internal static class HidingBoxes
{
    private const int KeptTicks = 20;
    private const float BobHeight = 0.125f;
    private const float BobShare = 5.0f;
    private const float BobPeriod = 256.0f;
    private const float QuarterTurn = 90.0f;

    private static readonly SpinningPart[] s_boxes =
    {
        Box("12x12"), Box("10x12"), Box("10x8"), Box("12x10")
    };

    private static readonly Dictionary<int, HidingBox> s_worn = new();

    internal static void Register()
    {
        ModelLoadingRegistry.Register(Request);
        ClientTickEvents.EndClientTick.Register(Tick);
    }

    internal static void Draw(PlayerRenderer renderer, Player player, double x, double y, double z, float partialTick)
    {
        if (!s_worn.TryGetValue(player.Id, out HidingBox box))
            box = Pick(player);
        float yaw = Mth.Lerp(player.YRotO, player.YRot, partialTick);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y + 0.5f + GetBob(player, partialTick), (float)z);
        GlStateManager.Rotatef(-(yaw + QuarterTurn), 0.0f, 1.0f, 0.0f);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        renderer.BindTexture(Textures.BlocksLocation);
        s_boxes[box.Style].DrawHere(Direction.North);
        GlStateManager.PopMatrix();
    }

    private static SpinningPart Box(string size) => new("item/cardboard_package_" + size, Direction.North);

    private static void Request(ModelLoadingContext context)
    {
        foreach (SpinningPart box in s_boxes)
            box.Request(context);
    }

    private static float GetBob(Player player, float partialTick)
    {
        if (!player.OnGround)
            return 0.0f;
        double x = player.X - player.Xo;
        double y = player.Y - player.Yo;
        double z = player.Z - player.Zo;
        float moved = MathF.Sqrt((float)(x * x + y * y + z * z));
        float swing = MathF.Abs(MathF.Cos((float)(RotationClock.GetTime(partialTick) % BobPeriod) / 2.0f));
        return MathF.Min(swing * BobHeight, moved * BobShare);
    }

    private static HidingBox Pick(Player player)
    {
        var box = new HidingBox(player.Level.Random.NextInt(s_boxes.Length));
        s_worn[player.Id] = box;
        return box;
    }

    private static void Tick(Minecraft game)
    {
        if (game.Level == null)
        {
            s_worn.Clear();
            return;
        }

        foreach (KeyValuePair<int, HidingBox> worn in s_worn)
        {
            if (CardboardDisguise.IsHiding(game.Level.GetEntity(worn.Key)))
                worn.Value.UnusedTicks = 0;
            else if (++worn.Value.UnusedTicks > KeptTicks)
                s_worn.Remove(worn.Key);
        }
    }
}

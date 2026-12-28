using System;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Hints;
using Arc.Api.Client.Networking;
using Arc.Api.Event.Player;
using ArcCreate.Carts.Couplings;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Wrenches;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Carts;

internal static class CouplingSelection
{
    private const string SelectPrompt = "tooltip.arccreate.coupling_select";
    private const string JoinPrompt = "tooltip.arccreate.coupling_join";
    private const string SeparatePrompt = "tooltip.arccreate.coupling_separate";
    private const int Players = 4;
    private const int Glitter = 2;
    private const int Burst = 100;
    private const float Flatness = 8.0f;

    private static readonly Minecart[] s_selected = new Minecart[Players];

    internal static void Register()
    {
        UseEntityCallback.Event.Register(Select);
        ButtonPromptCallback.Event.Register(ShowPrompt);
        ClientTickEvents.EndClientTick.Register(Tick);
        ClientPlayConnectionEvents.Disconnect.Register((handler, client) => Array.Clear(s_selected));
    }

    private static InteractionResult Select(Player player, Level level, InteractionHand hand, Entity entity,
        HitResult hit)
    {
        if (player is not LocalPlayer local || entity is not Minecart cart ||
            player.GetItemInHand(hand).GetItem() != CreateCouplings.Coupling)
            return InteractionResult.Pass;
        Minecart first = s_selected[local.UserIndex];
        Surround(cart, ParticleType.ParticleEndRod, 0.0, Burst);
        if (first == null || first == cart)
        {
            s_selected[local.UserIndex] = cart;
            return InteractionResult.Success;
        }

        s_selected[local.UserIndex] = null;
        local.PacketListener.Send(ClientPlayNetworking.CreateC2SPacket(CreateCouplings.Channel,
            CreateCouplings.Write(first, cart)));
        return InteractionResult.Success;
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer() is not LocalPlayer player ||
            Minecraft.GetInstance().HitResult is not { Type: HitResultType.Entity, Entity: Minecart cart })
            return;
        if (player.GetMainHandItem().GetItem() is WrenchItem && CouplingPainter.IsCoupled(cart))
            prompts.SetUse(SeparatePrompt);
        if (!CreateCouplings.IsHeldBy(player))
            return;
        Minecart first = s_selected[player.UserIndex];
        prompts.SetUse(first == null || first == cart ? SelectPrompt : JoinPrompt);
    }

    private static void Tick(Minecraft game)
    {
        if (game.AppPaused)
            return;
        foreach (MultiplayerLocalPlayer player in game.LocalPlayers)
        {
            if (player is not { Level: not null, UserIndex: >= 0 } || s_selected[player.UserIndex] is not { } cart)
                continue;
            if (cart.Removed || cart.Level != player.Level || !CreateCouplings.IsHeldBy(player))
                s_selected[player.UserIndex] = null;
            else
                Surround(cart, ParticleType.ParticleRedDust, 1.0, Glitter);
        }
    }

    private static void Surround(Minecart cart, ParticleType particle, double colour, int amount)
    {
        Level level = cart.Level;
        for (int i = 0; i < amount; i++)
        {
            Vector3d around = new Vector3d(Scatter(level), 0.0, Scatter(level)).Normalize();
            level.AddParticle(particle, cart.X + around.X, cart.Y + cart.BbHeight / 2.0f + Scatter(level) / Flatness,
                cart.Z + around.Z, colour, colour, colour, Array.Empty<int>());
        }
    }

    private static double Scatter(Level level) => level.Random.NextFloat() * 2.0 - 1.0;
}

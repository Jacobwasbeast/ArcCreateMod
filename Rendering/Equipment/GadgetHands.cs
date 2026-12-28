using System;
using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Networking;
using ArcCreate.Equipment.Gadgets;
using ConsolesForever.Client;
using ConsolesForever.Client.Network;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal static class GadgetHands
{
    private static readonly Dictionary<Item, IGadgetPose> s_poses = new();

    internal static void Register()
    {
        ClientTickEvents.EndClientTick.Register(game => GadgetRecoil.TickAll());
        ClientPlayNetworking.RegisterGlobalReceiver(GadgetUse.Recoil,
            (client, handler, buffer, sender) => Kick(client, handler, (InteractionHand)buffer.ReadVarInt()));
        GadgetUse.Fired += Fire;
    }

    internal static void Add(Item gadget, IGadgetPose pose) => s_poses.Add(gadget, pose);

    internal static bool Draw(ItemInHandRenderer hands, LocalPlayer player, float partialTicks, InteractionHand hand,
        float swing, ItemInstance held, float equip)
    {
        if (held.IsEmpty() || !s_poses.TryGetValue(held.GetItem(), out IGadgetPose pose))
            return false;
        bool isRight = hand == InteractionHand.MainHand == (player.GetMainArm() == HumanoidArm.Right);
        float side = isRight ? 1.0f : -1.0f;
        GadgetRecoil recoil = GadgetRecoil.Of(player.UserIndex, hand);
        float kick = recoil.Get(partialTicks);
        float drop = recoil.HoldsStill ? 0.0f : equip;
        float root = MathF.Sqrt(swing);
        float x = side * (-0.3f * MathF.Sin(root * MathF.PI) + 0.54f);
        float y = 0.4f * MathF.Sin(root * MathF.Tau) - 0.4f - drop * 0.6f;
        float z = -0.4f * MathF.Sin(swing * MathF.PI) - 0.72f + kick;
        float yaw = side * MathF.Sin(root * MathF.PI) * 70.0f;
        float roll = side * MathF.Sin(swing * swing * MathF.PI) * -20.0f;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x, y, z + 0.3f);
        GlStateManager.Rotatef(side * 75.0f, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(roll, 0.0f, 0.0f, 1.0f);
        PlayerArm.TurnToGrip(side);
        pose.MoveArm(side);
        PlayerArm.Draw(hands, player, isRight);
        GlStateManager.PopMatrix();
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x, y, z - 0.1f);
        GlStateManager.Rotatef(yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(roll, 0.0f, 0.0f, 1.0f);
        pose.MoveTool(side, kick);
        hands.RenderItem(player, held,
            isRight ? TransformType.FirstPersonRightHand : TransformType.FirstPersonLeftHand, !isRight, 0, true);
        GlStateManager.PopMatrix();
        return true;
    }

    private static void Fire(Player player, InteractionHand hand)
    {
        if (player is LocalPlayer local)
            GadgetRecoil.Of(local.UserIndex, hand).Fire();
    }

    private static void Kick(Minecraft client, ClientPacketListener handler, InteractionHand hand)
    {
        foreach (MultiplayerLocalPlayer player in client.LocalPlayers)
            if (player != null && player.PacketListener == handler)
                GadgetRecoil.Of(player.UserIndex, hand).Kick();
    }
}

using System;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;

namespace ArcCreate.Equipment.Gadgets;

internal static class GadgetUse
{
    private const string SwapTag = "ShaperSwap";
    private const int PairedNumerator = 2;
    private const int PairedDenominator = 3;

    internal static Identifier Recoil { get; } = new(CreateMod.Id, "gadget_recoil");

    internal static Action<Player, InteractionHand> Fired { get; set; }

    internal static Vector3d GetEye(Player player) => new(player.X, player.Y + player.GetEyeHeight(), player.Z);

    internal static Vector3d GetLook(Player player)
    {
        Vec3 look = player.GetLookAngle();
        return new Vector3d(look.X, look.Y, look.Z);
    }

    internal static Vector3d GetBarrel(Player player, InteractionHand hand, Vector3d forward)
    {
        bool isRight = hand == InteractionHand.MainHand == (player.GetMainArm() == HumanoidArm.Right);
        return GetEye(player) + (forward with { X = isRight ? -forward.X : forward.X })
            .Rotate(player.XRot, DirectionAxis.X).Rotate(-player.YRot, DirectionAxis.Y);
    }

    internal static bool IsYielding(ItemInstance held) => held.Tag != null && held.Tag.GetBoolean(SwapTag);

    internal static bool ShouldYield(Player player, ItemInstance held, InteractionHand hand)
    {
        bool isMain = hand == InteractionHand.MainHand;
        ItemInstance other = player.GetItemInHand(GetOther(hand));
        bool isPaired = other.GetItem() == held.GetItem();
        bool swaps = IsYielding(held);
        if (isMain && swaps && isPaired)
            return true;
        if (isMain && !swaps && isPaired)
            GetTag(held).PutBoolean(SwapTag, true);
        if (!isMain && swaps)
            held.Tag.Remove(SwapTag);
        if (!isMain && isPaired)
            other.Tag?.Remove(SwapTag);
        return false;
    }

    internal static void Cool(Player player, ItemInstance held, InteractionHand hand, int ticks)
    {
        if (ticks <= 0)
            return;
        bool isPaired = player.GetItemInHand(GetOther(hand)).GetItem() == held.GetItem();
        player.Field0x738.AddCooldown(held.GetItem(), isPaired ? ticks * PairedNumerator / PairedDenominator : ticks);
    }

    internal static void Kick(Player player, InteractionHand hand)
    {
        if (player is ServerPlayer { Connection: not null } shooter)
            ServerPlayNetworking.Send(shooter, Recoil, PacketByteBufs.Create().WriteVarInt((int)hand));
    }

    private static InteractionHand GetOther(InteractionHand hand)
    {
        return hand == InteractionHand.MainHand ? InteractionHand.OffHand : InteractionHand.MainHand;
    }

    private static CompoundTag GetTag(ItemInstance stack)
    {
        if (stack.Tag == null)
            stack.SetTag(new CompoundTag());
        return stack.Tag;
    }
}

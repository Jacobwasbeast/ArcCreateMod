using Arc.Api.Event.Player;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Settings;
using ArcCreate.Settings.Server;
using ArcCreate.Wrenches;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;

namespace ArcCreate.Carts.Couplings;

internal static class CreateCouplings
{
    internal static Identifier Channel { get; } = new(CreateMod.Id, "couple_carts");

    internal static Item Coupling { get; private set; }

    internal static void Register()
    {
        CoupledCarts.Register();
        CartPartner.Register();
        Coupling = CreateRegistry.AddItem("minecart_coupling", new Item());
        UseEntityCallback.Event.Register(Use);
        ServerPlayNetworking.RegisterGlobalReceiver(Channel, (server, player, handler, buffer, sender) =>
            Couple(player, buffer.ReadVarInt(), buffer.ReadVarInt()));
    }

    internal static PacketByteBuf Write(Minecart first, Minecart second)
    {
        return PacketByteBufs.Create().WriteVarInt(first.Id).WriteVarInt(second.Id);
    }

    internal static bool IsHeldBy(Player player)
    {
        return player.GetMainHandItem().GetItem() == Coupling || player.GetOffhandItem().GetItem() == Coupling;
    }

    private static InteractionResult Use(Player player, Level level, InteractionHand hand, Entity entity,
        HitResult hit)
    {
        if (level.IsClientSide || entity is not Minecart cart || !SettingRights.MayChange(player))
            return InteractionResult.Pass;
        Item held = player.GetItemInHand(hand).GetItem();
        if (held == Coupling)
        {
            if (CoupledCarts.FindLinks(cart) is { IsFull: true })
                CartCoupler.Tell(player, "two_couplings_max");
            return InteractionResult.Success;
        }

        if (held is not WrenchItem || CoupledCarts.FindLinks(cart) == null)
            return InteractionResult.Pass;
        int removed = CartCoupler.Decouple(cart);
        CartCoupler.Tell(player, "removed");
        if (removed > 0 && !player.Abilities.Instabuild)
            player.Inventory.PlaceItemBackInInventory(level, new ItemInstance(Coupling, removed));
        return InteractionResult.Success;
    }

    private static void Couple(ServerPlayer player, int firstId, int secondId)
    {
        if (!SettingRights.MayChange(player) || !IsHeldBy(player) || FindNear(player, firstId) is not { } first ||
            FindNear(player, secondId) is not { } second || first == second ||
            !CartCoupler.Couple(player, first, second, false) || player.Abilities.Instabuild)
            return;
        InteractionHand hand = player.GetMainHandItem().GetItem() == Coupling
            ? InteractionHand.MainHand
            : InteractionHand.OffHand;
        player.GetItemInHand(hand).Shrink(1);
    }

    private static Minecart FindNear(Player player, int id)
    {
        double reach = 2.0 * ContraptionSettings.LongestCoupling.Value;
        return player.Level.GetEntity(id) is Minecart { Removed: false } cart &&
               cart.DistanceToSqr(player) <= reach * reach
            ? cart
            : null;
    }
}

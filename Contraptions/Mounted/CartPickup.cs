using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Deployers;
using ArcCreate.Notices;
using ArcCreate.Settings.Server;
using ArcCreate.Wrenches;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Mounted;

internal sealed class CartPickup : MovedInteraction
{
    private const string Prompt = "tooltip.arccreate.pick_up_cart";
    private const string BoundKey = "create.contraption.minecart_contraption_illegal_pickup";
    private const string TooBigKey = "create.contraption.minecart_contraption_too_big";

    private const int ManyBlocks = 200;

    private static readonly Dictionary<MinecartType, Item> s_items = new();
    private static readonly CartPickup s_instance = new();

    private CartPickup()
    {
    }

    internal static void Add(MinecartType type, Item item) => s_items.Add(type, item);

    internal static CartPickup Find(ContraptionEntity entity, Player player)
    {
        return player.GetMainHandItem().GetItem() is WrenchItem && player.Abilities.MayBuild &&
               player is not DeployerPlayer && entity.GetVehicle() is Minecart { Removed: false } cart &&
               s_items.ContainsKey(cart.GetMinecartType())
            ? s_instance
            : null;
    }

    internal static CartPickup Find(Minecart cart, Player player)
    {
        return CartContraptionEntity.FindOn(cart) is { } entity ? Find(entity, player) : null;
    }

    internal static InteractionResult UseCart(Player player, Level level, InteractionHand hand, Entity target,
        HitResult hit)
    {
        if (hand != InteractionHand.MainHand || target is not Minecart cart ||
            Find(cart, player) == null)
            return InteractionResult.Pass;
        if (!level.IsClientSide)
            Take(CartContraptionEntity.FindOn(cart), player);
        return InteractionResult.Success;
    }

    public override string GetPrompt(ContraptionEntity entity, MovedBlock block, Player player) => Prompt;

    public override bool Use(ContraptionEntity entity, MovedBlock block, Player player, InteractionHand hand)
    {
        if (!entity.Level.IsClientSide)
            Take((CartContraptionEntity)entity, player);
        return true;
    }

    private static void Take(CartContraptionEntity entity, Player player)
    {
        if (!player.IsCreative() && !WorldRules.IsOn(entity.Level, WorldRules.CartPickup))
            return;
        var cart = (Minecart)entity.GetVehicle();
        foreach (MovedBlock block in entity.Contraption.Blocks.Values)
        {
            if (BlockMovement.Of(block.State).AllowsPickup(entity.Level, block.State))
                continue;
            PlayerNotice.Tell(player, BoundKey);
            return;
        }

        entity.Contraption.StopActors();
        var item = new ItemInstance(s_items[cart.GetMinecartType()]);
        if (!PackedStructure.Pack(entity, item))
        {
            entity.Contraption.StartActors(entity.Level);
            PlayerNotice.Tell(player, TooBigKey);
            return;
        }

        if (cart.HasCustomName())
            item.SetHoverName(cart.GetCustomName());
        if (entity.Contraption.Blocks.Count > ManyBlocks)
            AndesiteAdvancements.CartPickup.AwardTo(player);
        entity.Remove();
        cart.Remove();
        player.Inventory.PlaceItemBackInInventory(player.Level, item);
    }
}

using Arc.Api.GameRules;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Server;
using ConsolesForever.Util.Text;

namespace ArcCreate.Contraptions.Mounted;

public sealed class CartStructureItem : Item
{
    private const string Description = "item.create.minecart_contraption";
    private const int MostCarts = 250;
    private const double Lift = 1.0 / 16.0;
    private const double SlopeLift = 0.5;

    private readonly MinecartType _type;

    public CartStructureItem(MinecartType type)
    {
        _type = type;
        MaxStackSize = 1;
        DispenserBlock.DispenserRegistry.Add(this, new CartStructureDispenseBehavior());
    }

    public override GroupType CraftingGroup => GroupType.Vehicles;

    public override bool CanFitInsideContainerItems()
    {
        return MinecraftServer.Instance is { } server &&
               ModGameRules.Of(server).GetBoolean(WorldRules.CartsInContainers);
    }

    public override string GetDescriptionId(int auxValue) => Description;

    public override string GetDescriptionId(ItemInstance itemInstance) => Description;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockState state = level.GetBlockState(pos);
        if (!BaseRailBlock.IsRail(state))
            return InteractionResult.Fail;
        if (simulate)
            return InteractionResult.Success;
        if (!HasRoom(level))
        {
            if (!level.IsClientSide)
                player.DisplayClientMessage(StringId.MaxMinecarts, true);
            return InteractionResult.Fail;
        }

        ItemInstance item = player.GetItemInHand(hand);
        if (!level.IsClientSide)
            Place(level, new Vec3(pos.X + 0.5, pos.Y + Lift + (IsSlope(state) ? SlopeLift : 0.0), pos.Z + 0.5), item,
                player.GetDirection());
        item.Shrink(1);
        return InteractionResult.Success;
    }

    internal static bool HasRoom(Level level)
    {
        return level.CountInstanceOf(EntityType.Minecart, false, null, null) < MostCarts;
    }

    internal static bool IsSlope(BlockState state)
    {
        return state.GetBlock() is BaseRailBlock rail && state.GetValue(rail.GetShapeProperty()).IsAscending();
    }

    internal void Place(Level level, Vec3 at, ItemInstance item, Direction facing)
    {
        Minecart cart = Minecart.CreateMinecart(level, at.X, at.Y, at.Z, _type);
        if (item.HasCustomHoverName())
            cart.SetCustomName(item.GetHoverName(), item.GetOwnerUUID(), item.WasCreatedByRestrictedPlayer());
        level.AddEntity(cart);
        if (PackedStructure.Unpack(item, out Direction initial) is not { } contraption)
            return;
        var entity = new CartContraptionEntity(level, contraption, initial);
        entity.Face(facing.ToYRot());
        entity.SetPos(cart.X, cart.Y, cart.Z);
        level.AddEntity(entity);
        entity.StartRiding(cart, true);
    }
}

using ArcCreate.Belts;
using ArcCreate.ChainConveyors;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Elevators;
using ArcCreate.Contraptions.Mounted;
using ArcCreate.Decoration.Copycats;
using ArcCreate.Decoration.Displays;
using ArcCreate.Decoration.Metalwork;
using ArcCreate.Equipment.Backtanks;
using ArcCreate.Redstone;
using ArcCreate.Redstone.Controllers;
using ArcCreate.Relays;
using ArcCreate.Schematics.Templates;
using ArcCreate.Steam;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Schematics.Requirements;

internal static class CreateBlockCosts
{
    private const int ConveyorsPerChain = 2;

    internal static void Register()
    {
        BlockCosts.Register(CreateMod.Belt, GetBeltCost);
        BlockCosts.Register(CreateTracks.Joint, GetTrackCost);
        BlockCosts.Register(CreateMetalwork.GirderShaft, (level, pos, state) =>
            ItemRequirement.Of(CreateMod.Shaft).And(ItemRequirement.Of(CreateMetalwork.Girder)));
        BlockCosts.Register(CreateControllers.Lectern, (level, pos, state) =>
            ItemRequirement.Of(Blocks.Lectern).And(ItemRequirement.Of(CreateControllers.Controller)));
        BlockCosts.Register(CreateElevators.Contact, (level, pos, state) =>
            ItemRequirement.Of(CreateRedstone.Contact));
        foreach (Block block in new Block[]
                 {
                     CreateTracks.FakeTrack, CreateMod.Crusher, CreateRotation.WheelStructure, CreateContraptions.Rope,
                     CreateContraptions.PulleyMagnet, CreateContraptions.PistonHead, CreateMounted.Anchor,
                     CreateSteam.WhistleExtension
                 })
            BlockCosts.Register(block, (level, pos, state) => ItemRequirement.Invalid);
        foreach (Block block in Block.BlockRegistry.InverseRegistry.Keys)
            if (Find(block) is { } cost)
                BlockCosts.Register(block, cost);
    }

    private static BlockCosts.Cost Find(Block block)
    {
        return block switch
        {
            ChainConveyorBlock => GetConveyorCost,
            CopycatBlock => GetCopycatCost,
            PlacardBlock => GetPlacardCost,
            CartAssemblerBlock => (level, pos, state) => ItemRequirement.Of(CartAssemblerBlock.GetRailItem(state))
                .And(ItemRequirement.Of(block)),
            BacktankBlock tank => (level, pos, state) => ItemRequirement.Of(tank.Worn),
            _ => null
        };
    }

    private static ItemRequirement GetBeltCost(SchematicLevel level, BlockPos pos, BlockState state)
    {
        BeltPart part = BeltBlock.PartOf(state);
        if (part == BeltPart.Middle)
            return ItemRequirement.None;
        ItemRequirement shaft = ItemRequirement.Of(CreateMod.Shaft);
        return part == BeltPart.Start ? shaft.And(ItemRequirement.Of(CreateMod.BeltConnector)) : shaft;
    }

    private static ItemRequirement GetTrackCost(SchematicLevel level, BlockPos pos, BlockState state)
    {
        int tracks = 1;
        int girders = 0;
        if (level.GetBlockEntity(pos) is JointTrackBlockEntity joint)
            foreach (Curve curve in joint.Curves)
            {
                if (!curve.IsPrimary)
                    continue;
                tracks += CurveItems.CountTracks(curve);
                girders += CurveItems.CountGirders(curve);
            }

        ItemRequirement cost = Stack(CreateTracks.TrackItem, tracks);
        return girders == 0 ? cost : cost.And(Stack(Item.ByBlock(CreateMetalwork.Girder), girders));
    }

    private static ItemRequirement GetConveyorCost(SchematicLevel level, BlockPos pos, BlockState state)
    {
        ItemRequirement cost = ItemRequirement.Of(state.GetBlock());
        int chains = level.GetBlockEntity(pos) is ChainConveyorBlockEntity conveyor ? conveyor.CountChains() : 0;
        return chains == 0
            ? cost
            : cost.And(Stack(Item.ByBlock(Blocks.Chain), (chains + ConveyorsPerChain - 1) / ConveyorsPerChain));
    }

    private static ItemRequirement GetCopycatCost(SchematicLevel level, BlockPos pos, BlockState state)
    {
        ItemRequirement cost = ItemRequirement.Of(state.GetBlock().GetResource(state, level.Random, 0));
        return level.GetBlockEntity(pos) is CopycatBlockEntity copycat && !copycat.Consumed.IsEmpty()
            ? cost.And(ItemRequirement.Of(copycat.Consumed))
            : cost;
    }

    private static ItemRequirement GetPlacardCost(SchematicLevel level, BlockPos pos, BlockState state)
    {
        ItemRequirement cost = ItemRequirement.Of(state.GetBlock());
        return level.GetBlockEntity(pos) is PlacardBlockEntity placard
            ? cost.And(ItemRequirement.Exactly(placard.Item))
            : cost;
    }

    private static ItemRequirement Stack(Item item, int count)
    {
        ItemRequirement cost = ItemRequirement.None;
        int most = item.GetMaxStackSize();
        for (; count > 0; count -= most)
            cost = cost.And(ItemRequirement.Of(item, System.Math.Min(count, most)));
        return cost;
    }
}

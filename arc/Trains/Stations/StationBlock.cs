using ArcCreate.Decoration;
using ArcCreate.Logistics.Depots;
using ArcCreate.Settings;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Trains.Stations;

public sealed class StationBlock : BoxedBlock, IWrenchable, IEntityBlock, IWorldlyContainerHolder
{
    private const int FullSignal = 15;

    private static readonly BoxSet s_boxes = new((0.0, 0.0, 0.0, 16.0, 2.0, 16.0),
        (1.0, 0.0, 1.0, 15.0, 13.0, 15.0));

    public StationBlock() : base(Material.Metal, Assembling)
    {
        BlockEntity = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Assembling, false));
    }

    private static AbstractProperty<bool> Assembling { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("assembling");

    internal static bool IsAssembling(BlockState state)
    {
        return state.GetBlock() is StationBlock && state.GetValue(Assembling);
    }

    internal static BlockState SetAssembling(BlockState state, bool isAssembling)
    {
        return state.SetValue(Assembling, isAssembling);
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateStations.StationType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool CanContainLiquid(BlockState state) => true;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override bool TestUse() => true;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.IsSneaking() || player.GetItemInHand(hand).GetItem() is WrenchItem ||
            !SettingRights.MayChange(player))
            return false;
        if (level.IsClientSide)
            return true;
        if (StationMaps.IsMap(player.GetItemInHand(hand)))
        {
            if (level.GetBlockEntity(pos) is StationBlockEntity { Station: { } station })
                StationMaps.Toggle(player, player.GetItemInHand(hand), station);
            return true;
        }

        if (level.GetBlockEntity(pos) is IDepot { Items.IsEmpty: false } shelf)
            shelf.Items.Use(player, hand);
        else if (level.GetBlockEntity(pos) is StationBlockEntity { Station: not null })
            StationPackets.Open(player, pos);
        return true;
    }

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return DepotHands.FindContainer(level, pos);
    }

    public override void UpdateEntityAfterFallOn(Level level, Entity entity)
    {
        base.UpdateEntityAfterFallOn(level, entity);
        DepotHands.Catch(level, entity);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (level.GetBlockEntity(pos) is StationBlockEntity station)
            station.Target.Release();
        DepotHands.DropItems(level, pos);
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is StationBlockEntity { Status.IsPresent: true } ? FullSignal : 0;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    protected override BoxSet GetBoxes(BlockState state) => s_boxes;
}

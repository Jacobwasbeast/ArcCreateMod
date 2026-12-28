using ArcCreate.Decoration;
using ArcCreate.Settings;
using ArcCreate.Stock.Links;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Portals;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Stock.Requesters;

public sealed class RequesterBlock : PropertyBlock, IEntityBlock, IWrenchable
{
    private const int FullSignal = 15;

    public RequesterBlock() : base(Material.Stone, Axis, Powered)
    {
        BlockEntity = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Axis, DirectionAxis.X).SetValue(Powered, false));
    }

    private static EnumProperty<DirectionAxis> Axis => PortalBlock.Axis;

    private static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    public BlockEntity NewBlockEntity(Level level, int data) => CreateStock.RequesterType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Axis, placer.GetDirection().Axis)
            .SetValue(Powered, level.HasNeighborSignal(pos));
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (!level.IsClientSide && placer is Player player && ProgrammedOrder.Read(itemInstance) is { } programmed &&
            level.GetBlockEntity(pos) is RequesterBlockEntity requester)
            requester.Configure(programmed.Place(requester, player));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        bool isPowered = level.HasNeighborSignal(pos);
        if (state.GetValue(Powered) != isPowered)
            level.SetBlock(pos, state.SetValue(Powered, isPowered), UpdateClients, false);
        (level.GetBlockEntity(pos) as RequesterBlockEntity)?.TakeSignal(isPowered);
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is RequesterBlockEntity { HasSucceeded: true } ? FullSignal : 0;
    }

    public override bool TestUse() => true;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.GetItemInHand(hand).GetItem() is LinkedItem or WrenchItem || player.IsSneaking() ||
            !SettingRights.MayChange(player))
            return false;
        if (!level.IsClientSide && level.GetBlockEntity(pos) is RequesterBlockEntity requester)
            RequesterPackets.Open(player, requester);
        return true;
    }

    public override bool TriggerEvent(BlockState state, Level level, BlockPos pos, int eventId, int eventParam)
    {
        base.TriggerEvent(state, level, pos, eventId, eventParam);
        return level.GetBlockEntity(pos)?.TriggerEvent(eventId, eventParam) == true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return rotation == Rotation.Clockwise90 || rotation == Rotation.Counterclockwise90 ? Turn(state) : state;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        return face.Axis == DirectionAxis.Y && level.SetBlock(pos, Turn(state), UpdateAll, false);
    }

    private static BlockState Turn(BlockState state)
    {
        return state.SetValue(Axis,
            state.GetValue(Axis) == DirectionAxis.X ? DirectionAxis.Z : DirectionAxis.X);
    }
}

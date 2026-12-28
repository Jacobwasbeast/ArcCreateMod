using ArcCreate.Redstone;
using ArcCreate.Redstone.Contacts;
using ArcCreate.Settings;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Contraptions.Elevators;

public sealed class ElevatorContactBlock : TurnableBlock, IEntityBlock, IDustFixture
{
    private const int FullSignal = 15;
    private const int ReachedLight = 10;
    private const int QuietUpdate = (int)(UpdateFlag.Clients | UpdateFlag.NoObservers);

    public ElevatorContactBlock() : base(Material.Metal)
    {
        BlockEntity = true;
        StoresAllStates = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Calling, false).SetValue(Powering, false)
            .SetValue(Powered, false));
    }

    private static AbstractProperty<bool> Calling { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("calling");

    private static AbstractProperty<bool> Powering { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powering");

    private static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    internal static BlockState Replace(BlockState contact)
    {
        return CreateElevators.Contact.DefaultBlockState.SetValue(Facing, FacingOf(contact))
            .SetValue(Powered, ContactBlock.IsPowered(contact));
    }

    internal static bool IsColumn(Level level, BlockPos pos, Direction side)
    {
        return !level.IsClientSide && side.Axis != DirectionAxis.Y &&
               ElevatorColumns.Find(level, new ColumnCoords(pos.X, pos.Z, side)) != null;
    }

    internal static void Reach(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not ElevatorContactBlock contact || state.GetValue(Powering))
            return;
        (level.GetBlockEntity(pos) as ElevatorContactBlockEntity)?.MarkReached();
        level.AddToTickNextTick(pos, contact, 1);
    }

    internal void Call(ElevatorColumn column, Level level, BlockPos pos)
    {
        foreach (int y in column.Heights)
        {
            BlockPos other = column.Coords.At(y);
            BlockState state = level.GetBlockState(other);
            if (other == pos || state.GetBlock() != this)
                continue;
            level.SetBlock(other, state.SetValue(Calling, false), QuietUpdate, false);
            level.AddToTickNextTick(other, this, 1);
        }

        level.SetBlock(pos, level.GetBlockState(pos).SetValue(Calling, true), UpdateClients, false);
        level.UpdateNeighborsAt(pos, this, false);
        column.SetTarget(pos.Y);
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateElevators.ContactType.Instantiate();

    public override bool IsCubeShaped(BlockState state) => true;

    public override bool IsSolidRender(BlockState state) => true;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Solid;

    public override int GetLightEmission(BlockState state) => state.GetValue(Powering) ? ReachedLight : 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, Calling, Powering, Powered }, 4);
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override Item GetResource(BlockState state, Random random, int lootBonus)
    {
        return Item.ByBlock(CreateRedstone.Contact);
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (!base.Turn(level, pos, state, face, player))
            return false;
        BlockState turned = level.GetBlockState(pos);
        if (!level.IsClientSide && !IsColumn(level, pos, FacingOf(turned)))
            level.SetBlockAndUpdate(pos, ContactBlock.SetPowered(
                CreateRedstone.Contact.DefaultBlockState.SetValue(Facing, FacingOf(turned)),
                turned.GetValue(Powered)));
        return true;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.GetItemInHand(hand).GetItem() is WrenchItem || !SettingRights.MayChange(player))
            return false;
        if (level.IsClientSide)
            ElevatorPackets.Open(player, pos);
        return true;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        Direction facing = FacingOf(state);
        if (fromPos == pos.Relative(facing) &&
            state.GetValue(Powering) != ContactBlock.IsTouched(level, pos, facing))
            level.AddToTickNextTick(pos, this, 1);
        bool wasPowered = state.GetValue(Powered);
        if (wasPowered == level.HasNeighborSignal(pos))
            return;
        level.SetBlock(pos, state.SetValue(Powered, !wasPowered), UpdateClients, false);
        if (!wasPowered && !state.GetValue(Calling))
            Call(ElevatorColumns.GetOrCreate(level, new ColumnCoords(pos.X, pos.Z, facing)), level, pos);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        bool isReached = level.GetBlockEntity(pos) is ElevatorContactBlockEntity contact && contact.TakeReached();
        bool powers = isReached | ContactBlock.IsTouched(level, pos, FacingOf(state));
        if (powers != state.GetValue(Powering))
            level.SetBlock(pos, state.SetValue(Powering, powers), QuietUpdate, false);
        level.UpdateNeighborsAt(pos, this, false);
    }

    public override bool IsSignalSource(BlockState state) => state.GetValue(Powering);

    public override int GetSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return state.GetValue(Powering) &&
               levelSource.GetBlockState(pos.Relative(direction.GetOpposite())).GetBlock() != this
            ? FullSignal
            : 0;
    }

    public bool ConnectsToDust(BlockState state, Direction direction) => direction != FacingOf(state).GetOpposite();
}

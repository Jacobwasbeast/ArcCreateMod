using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Machines;
using ArcCreate.Schematics.Blueprints;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Deployers;

public sealed class DeployerBlock : SidewaysKineticBlock, IWorldlyContainerHolder, IWrenchedPart,
    ITakesBlueprints
{
    private const double Depth = 12.0;
    private const float HandStart = 0.75f;
    private const int WorkDistance = 2;
    private static readonly FacingBoxes s_casing = new(Depth);
    private static readonly AABB[] s_poles = MakePoles();

    public DeployerBlock() : base(Material.Stone)
    {
        StoresAllStates = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(AlongFirst, false));
    }

    internal static bool IsAlongFirst(BlockState state) => state.GetValue(AlongFirst);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMachines.DeployerType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_casing.Get(FacingOf(state));
    }

    internal FilterSlot? FindFilterSlot(BlockState state, Direction side)
    {
        return FacingSlots.Find(side, FacingOf(state), GetRotationAxis(state));
    }

    public override HitResult Clip(BlockState state, Level level, BlockPos pos, Vec3 from, Vec3 to)
    {
        HitResult casing = Clip(pos, from, to, s_casing.Get(FacingOf(state)));
        HitResult pole = Clip(pos, from, to, s_poles[FacingOf(state).Data3D]);
        if (casing == null || pole == null)
            return casing ?? pole;
        return casing.Location.DistanceTo(from) <= pole.Location.DistanceTo(from) ? casing : pole;
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState state = base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer);
        BlockPos below = pos.Below();
        bool isAboveWork = WorkSpace.IsAt(level, pos.Below(WorkDistance), direction) &&
                           level.GetBlockState(below).GetBlock().MayReplaceWithPlace(level, below);
        return isAboveWork ? state.SetValue(Facing, Direction.Down) : state;
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (!level.IsClientSide && placer is Player && level.GetBlockEntity(pos) is DeployerBlockEntity deployer)
            deployer.SetOwner(placer.GetUUID());
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.GetMainHandItem().GetItem() is not WrenchItem;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.GetItemInHand(hand).GetItem() is WrenchItem || !IsOnHand(state, hitX, hitY, hitZ))
            return false;
        if (!level.IsClientSide && level.GetBlockEntity(pos) is DeployerBlockEntity deployer)
            player.SetItemInHand(hand, deployer.Swap(player.GetItemInHand(hand)));
        return true;
    }

    public bool Adjust(Player player, Level level, BlockPos pos, BlockState state, Direction side, float hitX,
        float hitY, float hitZ)
    {
        if (!IsOnHand(state, hitX, hitY, hitZ) || level.GetBlockEntity(pos) is not DeployerBlockEntity deployer)
            return false;
        deployer.ChangeMode();
        return true;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (!level.IsClientSide)
            (level.GetBlockEntity(pos) as DeployerBlockEntity)?.CheckPower();
    }

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos) as DeployerBlockEntity)?.Inventory;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is DeployerBlockEntity deployer)
        {
            deployer.Filter.Drop(level, pos);
            Containers.DropContents(level, pos, deployer.Inventory);
        }

        base.OnRemove(level, pos, state);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, AlongFirst }, 2);
    }

    private static bool IsOnHand(BlockState state, float hitX, float hitY, float hitZ)
    {
        Direction facing = FacingOf(state);
        float along = 0.5f + facing.StepX * (hitX - 0.5f) + facing.StepY * (hitY - 0.5f) +
                      facing.StepZ * (hitZ - 0.5f);
        return along >= HandStart;
    }

    private static AABB[] MakePoles()
    {
        const double low = 5.0 / 16.0;
        const double high = 11.0 / 16.0;
        var poles = new AABB[Direction.Values.Count];
        foreach (Direction facing in Direction.Values)
            poles[facing.Data3D] = AABB.NewPermanent(facing.Axis == DirectionAxis.X ? 0.0 : low,
                facing.Axis == DirectionAxis.Y ? 0.0 : low, facing.Axis == DirectionAxis.Z ? 0.0 : low,
                facing.Axis == DirectionAxis.X ? 1.0 : high, facing.Axis == DirectionAxis.Y ? 1.0 : high,
                facing.Axis == DirectionAxis.Z ? 1.0 : high);
        return poles;
    }
}

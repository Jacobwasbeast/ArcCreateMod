using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Sounds;

namespace ArcCreate.Crafters;

public sealed class CrafterBlock : HorizontalKineticBlock, IWorldlyContainerHolder, IWrenchedPart
{
    private const int FacingMask = 3;
    private const int PointingShift = 2;
    private const float JoinVolume = 0.25f;
    private const float JoinPitch = 0.1f;
    private const float SoundRange = 16.0f;

    public CrafterBlock() : base(Material.Metal)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(FacingProperty, Direction.North)
            .SetValue(Pointing, CrafterPointing.Up));
    }

    internal override (float From, float To) SpinRing => (0.75f, 0.85f);

    private static EnumProperty<CrafterPointing> Pointing { get; } =
        new("pointing", typeof(CrafterPointing), CrafterPointing.All);

    public override CogSize Cog => CogSize.Small;

    internal static CrafterPointing PointingOf(BlockState state) => state.GetValue(Pointing);

    internal static Direction TargetOf(BlockState state) => PointingOf(state).GetTarget(FacingOf(state));

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool HasShaftTowards(BlockState state, Direction face) => false;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMachines.CrafterType.Instantiate();

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState against = level.GetBlockState(pos.Relative(direction.GetOpposite()));
        if (against.GetBlock() == this && !placer.IsSneaking())
        {
            Direction shared = FacingOf(against);
            return DefaultBlockState.SetValue(FacingProperty, shared)
                .SetValue(Pointing, CrafterPointing.Against(direction, shared));
        }

        BlockState state = base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer);
        Direction facing = FacingOf(state);
        return direction == facing ? state : state.SetValue(Pointing, CrafterPointing.Against(direction, facing));
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    public bool Adjust(Player player, Level level, BlockPos pos, BlockState state, Direction side, float hitX,
        float hitY, float hitZ)
    {
        if (CrafterInputs.Find(level, pos) is not { } crafter)
            return false;
        if (side == FacingOf(state))
        {
            crafter.Reorient(state.SetValue(Pointing, PointingOf(state).Next));
            return true;
        }

        if (CrafterEdges.Find(level, pos, side, hitX, hitY, hitZ) is not { } edge ||
            CrafterInputs.Find(level, pos.Relative(edge)) is not { } beside)
            return false;
        CrafterInputs.Toggle(crafter, beside);
        level.PlaySound(null, pos, SoundEvents.ItemframeAddItem, SoundSource.Blocks, JoinVolume, JoinPitch,
            SoundRange);
        return true;
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.GetMainHandItem().GetItem() is not WrenchItem;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        return direction == FacingOf(state) && player.GetItemInHand(hand).GetItem() is not WrenchItem &&
               CrafterInputs.Find(level, pos) is { } crafter && crafter.Use(player, hand);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (!level.IsClientSide)
            CrafterInputs.Find(level, pos)?.CheckPower();
    }

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return CrafterInputs.Find(level, pos)?.Container;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && CrafterInputs.Find(level, pos) is { } crafter)
            crafter.BreakUp(state);
        base.OnRemove(level, pos, state);
    }

    public override BlockState GetBlockState(int data)
    {
        return base.GetBlockState(data & FacingMask)
            .SetValue(Pointing, CrafterPointing.InOrder[data >> PointingShift & FacingMask]);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        return base.ConvertBlockStateToLegacyData(state) | PointingOf(state).Id << PointingShift;
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { FacingProperty, Pointing }, 2);
    }
}

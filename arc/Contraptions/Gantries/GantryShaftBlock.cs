using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Gantries;

public sealed class GantryShaftBlock : FacingKineticBlock
{
    private static readonly BoxShape s_shape = new((4, 0, 4, 12, 16, 12));

    public GantryShaftBlock() : base(Material.Stone)
    {
        StoresAllStates = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North)
            .SetValue(Part, GantryPart.Single).SetValue(Powered, false));
    }

    internal override (float From, float To) SpinRing => (0.25f, 0.35f);

    internal static EnumProperty<GantryPart> Part { get; } = new("part", typeof(GantryPart), GantryPart.All);
    internal static BooleanProperty Powered { get; } = new("powered");

    internal static bool IsShaft(BlockState state) => state.GetBlock() is GantryShaftBlock;

    private static bool IsShaft(BlockState state, Direction facing) => IsShaft(state) && FacingOf(state) == facing;

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == GetRotationAxis(state);

    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        return CreateContraptions.GantryShaftType.Instantiate();
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        Direction facing = FacingOf(state);
        return s_shape.GetOutline(facing, AxisMath.Across(facing.Axis, true));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState state = base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer);
        Direction facing = FacingOf(state);
        BlockState followed = level.GetBlockState(pos.Relative(facing.GetOpposite()));
        if (!IsShaft(followed))
            followed = level.GetBlockState(pos.Relative(direction.GetOpposite()));
        if (!IsShaft(followed) || FacingOf(followed).Axis != facing.Axis)
            return state;
        facing = FacingOf(followed);
        return state.SetValue(Facing, placer.IsSneaking() ? facing.GetOpposite() : facing);
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        level.SetBlock(pos, Fit(level, pos, state).SetValue(Powered, IsSignalled(level, pos, FacingOf(state))),
            UpdateClients, false);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        state = UpdatePart(level, pos, state);
        bool wasPowered = state.GetValue(Powered);
        bool hasSignal = level.HasNeighborSignal(pos);
        if (!wasPowered && !hasSignal && IsSignalled(level, pos, FacingOf(state)))
            Switch(level, pos, state, true, UpdateAll);
        else if (wasPowered != hasSignal)
            SwitchLine(level, pos, FacingOf(state), hasSignal);
    }

    protected override void OnTurned(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide)
            NeighborChanged(state, level, pos, this, pos);
    }

    private static BlockState UpdatePart(Level level, BlockPos pos, BlockState state)
    {
        BlockState fitted = Fit(level, pos, state);
        if (fitted == state)
            return state;
        level.SetBlock(pos, fitted, UpdateClients, false);
        (level.GetBlockEntity(pos) as GantryShaftBlockEntity)?.StartCarriages();
        return fitted;
    }

    private static BlockState Fit(Level level, BlockPos pos, BlockState state)
    {
        Direction facing = FacingOf(state);
        return state.SetValue(Part, GantryPart.Of(IsShaft(level.GetBlockState(pos.Relative(facing)), facing),
            IsShaft(level.GetBlockState(pos.Relative(facing.GetOpposite())), facing)));
    }

    private static bool IsSignalled(Level level, BlockPos pos, Direction facing)
    {
        return level.HasNeighborSignal(pos) || IsPowered(level, pos.Relative(facing), facing) ||
               IsPowered(level, pos.Relative(facing.GetOpposite()), facing);
    }

    private static bool IsPowered(Level level, BlockPos pos, Direction facing)
    {
        if (!level.HasChunkAt(pos))
            return false;
        BlockState state = level.GetBlockState(pos);
        return IsShaft(state, facing) && state.GetValue(Powered);
    }

    private static void SwitchLine(Level level, BlockPos pos, Direction facing, bool isPowered)
    {
        var changed = new List<BlockPos> { pos };
        if (!Collect(level, pos, facing, facing, isPowered, changed) ||
            !Collect(level, pos, facing, facing.GetOpposite(), isPowered, changed))
            return;
        foreach (BlockPos shaft in changed)
            Switch(level, shaft, level.GetBlockState(shaft), isPowered, UpdateClients);
    }

    private static bool Collect(Level level, BlockPos start, Direction facing, Direction towards, bool isPowered,
        List<BlockPos> changed)
    {
        for (BlockPos pos = start.Relative(towards); level.HasChunkAt(pos); pos = pos.Relative(towards))
        {
            BlockState state = level.GetBlockState(pos);
            if (!IsShaft(state, facing) || state.GetValue(Powered) == isPowered)
                return true;
            if (!isPowered && level.HasNeighborSignal(pos))
                return false;
            changed.Add(pos);
        }

        return true;
    }

    private static void Switch(Level level, BlockPos pos, BlockState state, bool isPowered, int flags)
    {
        if (level.GetBlockEntity(pos) is not GantryShaftBlockEntity shaft)
            return;
        shaft.Switch(state.SetValue(Powered, isPowered), flags);
        shaft.StartCarriages();
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, Part, Powered }, 3);
    }
}

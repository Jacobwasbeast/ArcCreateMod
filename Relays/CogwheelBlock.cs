using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Kinetics;
using ArcCreate.Regulators;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Relays;

public sealed class CogwheelBlock : ShaftBlock
{
    private const double RimStart = 6.0 / 16.0;
    private const double RimEnd = 10.0 / 16.0;
    private const double SmallInset = 2.0 / 16.0;
    private readonly AABB[] _rims;

    public CogwheelBlock(CogSize size)
    {
        Cog = size;
        double near = size == CogSize.Small ? SmallInset : 0.0;
        double far = 1.0 - near;
        _rims = new[]
        {
            AABB.NewPermanent(RimStart, near, near, RimEnd, far, far),
            AABB.NewPermanent(near, RimStart, near, far, RimEnd, far),
            AABB.NewPermanent(near, near, RimStart, far, far, RimEnd)
        };
    }

    public override CogSize Cog { get; }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return _rims[(int)state.GetValue(Axis).Id];
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        AddCollisionAABB(pos, entityBox, collidingBoxes, GetShape(state, level, pos));
        AddCollisionAABB(pos, entityBox, collidingBoxes, base.GetShape(state, level, pos));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Axis, ChooseAxis(level, pos, direction, placer.IsSneaking()));
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        AwardMeshing(level, pos, state, placer as Player);
    }

    internal override BlockState GetPlaced(Level level, BlockPos pos, DirectionAxis axis) => GetState(axis);

    public override bool CanStand(Level level, BlockPos pos, BlockState state)
    {
        return Fits(level, pos, state.GetValue(Axis), Cog);
    }

    internal static bool Fits(Level level, BlockPos pos, DirectionAxis axis, CogSize size)
    {
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis == axis)
                continue;
            BlockState beside = level.GetBlockState(pos.Relative(side));
            CogSize other = CogOf(beside);
            if (other == CogSize.None || ((KineticBlock)beside.GetBlock()).GetRotationAxis(beside) == side.Axis)
                continue;
            if (other == CogSize.Large || size == CogSize.Large)
                return false;
        }

        return true;
    }

    private static void AwardMeshing(Level level, BlockPos pos, BlockState state, Player player)
    {
        DirectionAxis axis = state.GetValue(Axis);
        CogSize size = CogOf(state);
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis == axis)
                continue;
            BlockState across = level.GetBlockState(pos.Relative(side).Relative(AxisMath.Turn(side, axis)));
            if (across.GetBlock() is CogwheelBlock && across.GetValue(Axis) == axis && CogOf(across) != size)
                AndesiteAdvancements.Cogs.AwardTo(player);
        }
    }

    private DirectionAxis ChooseAxis(Level level, BlockPos pos, Direction clicked, bool sneaking)
    {
        if (sneaking)
            return clicked.Axis;
        BlockState below = level.GetBlockState(pos.Below());
        if (Cog == CogSize.Large && below.GetBlock() is SpeedControllerBlock controller)
            return AxisMath.Turn(AxisMath.Positive(controller.GetRotationAxis(below)), DirectionAxis.Y).Axis;
        BlockState against = level.GetBlockState(pos.Relative(clicked.GetOpposite()));
        if (CogOf(against) == CogSize.Small)
            return ((KineticBlock)against.GetBlock()).GetRotationAxis(against);
        return (FindShaft(level, pos) ?? clicked).Axis;
    }
}

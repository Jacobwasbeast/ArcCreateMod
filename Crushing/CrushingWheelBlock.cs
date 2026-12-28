using System;
using ArcCreate.Advancements;
using ArcCreate.Kinetics;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Crushing;

public sealed class CrushingWheelBlock : AxisKineticBlock
{
    private const int WheelGap = 2;

    public CrushingWheelBlock() : base(Material.Metal)
    {
    }

    internal override (float From, float To) SpinRing => (1.0f, 1.125f);

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == state.GetValue(Axis);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.CrushingWheelType.Instantiate();

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override bool CanStand(Level level, BlockPos pos, BlockState state)
    {
        DirectionAxis axis = state.GetValue(Axis);
        foreach (Direction side in Direction.Values)
        {
            BlockState beside = level.GetBlockState(pos.Relative(side));
            if (beside.GetBlock() is CrusherBlock && side.Axis != axis)
                return false;
            if (beside.GetBlock() is CrushingWheelBlock &&
                (beside.GetValue(Axis) != axis || side.Axis != axis))
                return false;
        }

        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        if (level.IsClientSide)
            return;
        foreach (Direction side in Direction.Values)
        {
            BlockPos beside = pos.Relative(side);
            if (side.Axis != state.GetValue(Axis) && level.GetBlockState(beside).GetBlock() is CrusherBlock)
                level.RemoveBlock(beside);
        }
    }

    protected override void OnTurned(Level level, BlockPos pos, BlockState state)
    {
        foreach (Direction side in Direction.Values)
        {
            BlockPos beside = pos.Relative(side);
            if (level.GetBlockState(beside).GetBlock() is CrusherBlock)
                level.RemoveBlock(beside);
        }
    }

    internal static void UpdateCrushers(Level level, BlockPos pos, CrushingWheelBlockEntity wheel)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not CrushingWheelBlock)
            return;
        DirectionAxis axis = state.GetValue(Axis);
        foreach (Direction side in Direction.Values)
            if (side.Axis != axis)
                UpdateCrusher(level, pos, axis, side, wheel);
    }

    private static void UpdateCrusher(Level level, BlockPos pos, DirectionAxis axis, Direction side,
        CrushingWheelBlockEntity wheel)
    {
        BlockPos between = pos.Relative(side);
        if (!level.HasChunkAt(pos.Relative(side, WheelGap)))
            return;
        BlockState current = level.GetBlockState(between);
        bool isCrusher = current.GetBlock() is CrusherBlock;
        BlockState far = level.GetBlockState(pos.Relative(side, WheelGap));
        if (far.GetBlock() is not CrushingWheelBlock || far.GetValue(Axis) != axis ||
            level.GetBlockEntity(pos.Relative(side, WheelGap)) is not CrushingWheelBlockEntity other)
        {
            if (isCrusher)
                level.RemoveBlock(between);
            return;
        }

        if (!isCrusher && !current.GetBlock().MayReplaceWithPlace(level, between))
            return;
        bool isRunning = wheel.Speed * other.Speed < 0.0f;
        Direction output = isRunning ? GetOutput(axis, side, wheel.Speed > 0.0f) : Direction.Down;
        BlockState wanted = CreateMod.Crusher.GetState(output, isRunning);
        if (current != wanted)
            level.SetBlockAndUpdate(between, wanted);
        if (isRunning)
            BrassAdvancements.CrushingWheel.AwardTo(wheel);
        if (isRunning && Math.Abs(wheel.Speed) >= KineticSettings.FastestSpeed.Value)
            BrassAdvancements.FastestCrusher.AwardTo(wheel);
        if (level.GetBlockEntity(between) is CrusherBlockEntity crusher)
            crusher.SetWheelSpeed(isRunning ? wheel.Speed : 0.0f);
    }

    private static Direction GetOutput(DirectionAxis axis, Direction side, bool isForward)
    {
        Direction along = AxisMath.Positive(axis);
        int sign = isForward ? 1 : -1;
        int x = (along.StepY * side.StepZ - along.StepZ * side.StepY) * sign;
        int y = (along.StepZ * side.StepX - along.StepX * side.StepZ) * sign;
        int z = (along.StepX * side.StepY - along.StepY * side.StepX) * sign;
        return Direction.FromVec3(new Vec3(x, y, z));
    }
}

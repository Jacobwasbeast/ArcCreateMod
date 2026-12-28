using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Brackets;
using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Fluids.Pipes;

public sealed class PipeBlock : SixWayPipeBlock, IBracketable, IWrenchedPart
{
    private const int StraightSides = 2;
    private const double Near = 4.0 / 16.0;
    private const double Far = 12.0 / 16.0;

    private static readonly AABB s_core = AABB.NewPermanent(Near, Near, Near, Far, Far, Far);

    private static readonly AABB[] s_arms =
    {
        AABB.NewPermanent(Near, 0.0, Near, Far, Near, Far),
        AABB.NewPermanent(Near, Far, Near, Far, 1.0, Far),
        AABB.NewPermanent(Near, Near, 0.0, Far, Far, Near),
        AABB.NewPermanent(Near, Near, Far, Far, Far, 1.0),
        AABB.NewPermanent(0.0, Near, Near, Near, Far, Far),
        AABB.NewPermanent(Far, Near, Near, 1.0, Far, Far)
    };

    BracketType IBracketable.BracketType => BracketType.Pipe;

    DirectionAxis IBracketable.FindBracketAxis(BlockState state) => PipeSearch.FindStraightAxis(state);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.PipeType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return new AABB(IsOpenAt(state, Direction.West) ? 0.0 : Near, IsOpenAt(state, Direction.Down) ? 0.0 : Near,
            IsOpenAt(state, Direction.North) ? 0.0 : Near, IsOpenAt(state, Direction.East) ? 1.0 : Far,
            IsOpenAt(state, Direction.UP) ? 1.0 : Far, IsOpenAt(state, Direction.South) ? 1.0 : Far);
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        AddCollisionAABB(pos, entityBox, collidingBoxes, s_core);
        for (int side = 0; side < s_arms.Length; side++)
            if (IsOpenAt(state, Direction.From3DDataValue(side)))
                AddCollisionAABB(pos, entityBox, collidingBoxes, s_arms[side]);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return Connect(level, pos, DefaultBlockState, Direction.FromVec3(placer.GetViewVector(1.0f)), null);
    }

    public bool Adjust(Player player, Level level, BlockPos pos, BlockState state, Direction side, float hitX,
        float hitY, float hitZ)
    {
        if (BracketSlot.IsBraced(level, pos))
            return false;
        DirectionAxis along = PipeSearch.FindStraightAxis(state) ?? FindAimed(side.Axis, hitX, hitY, hitZ);
        if (side.Axis == along)
            return false;
        if (level.GetBlockEntity(pos) is IPipe { Flow.IsFlowing: true })
            CopperAdvancements.GlassPipe.AwardTo(player);
        (level.GetBlockEntity(pos) as IReorientable)?.Reorient(CreatePipes.Glass.GetState(along));
        return true;
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (!BracketSlot.Detach(level, pos, player))
            return false;
        Direction along = PipeSearch.FindStraightAxis(state) is { } axis ? AxisMath.Positive(axis) : Direction.UP;
        BlockState connected = Connect(level, pos, state, along, null);
        if (connected != state)
            level.SetBlockAndUpdate(pos, connected);
        return false;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        foreach (Direction side in Direction.Values)
        {
            if (!pos.Relative(side).Equals(fromPos))
                continue;
            BlockState connected = Connect(level, pos, state, side, side.GetOpposite());
            if (connected == state)
                return;
            level.SetBlock(pos, connected, UpdateAll, false);
            PipePropagator.Schedule(level, pos, this);
            return;
        }
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        BracketSlot.Drop(level, pos);
        base.OnRemove(level, pos, state);
    }

    internal BlockState Connect(Level level, BlockPos pos, BlockState state, Direction preferred, Direction ignored)
    {
        if (BracketSlot.IsBraced(level, pos))
            return state;
        BlockState connected = state;
        Direction only = null;
        int count = 0;
        foreach (Direction side in Direction.Values)
        {
            if (side != ignored)
                connected = Open(connected, side, PipeSearch.CanConnect(level, pos.Relative(side), side));
            if (!IsOpenAt(connected, side))
                continue;
            only = side;
            count++;
        }

        if (count > 1)
            return connected;
        if (count == 0 && CountOpen(state) == StraightSides)
            return state;
        Direction along = only ?? preferred;
        return Open(Open(connected, along), along.GetOpposite());
    }

    private static DirectionAxis FindAimed(DirectionAxis skipped, float hitX, float hitY, float hitZ)
    {
        DirectionAxis aimed = null;
        double furthest = double.MinValue;
        foreach (Direction side in Direction.Values)
        {
            double reach = (hitX - 0.5) * side.StepX + (hitY - 0.5) * side.StepY + (hitZ - 0.5) * side.StepZ;
            if (side.Axis == skipped || reach <= furthest)
                continue;
            furthest = reach;
            aimed = side.Axis;
        }

        return aimed;
    }

    private int CountOpen(BlockState state)
    {
        int count = 0;
        foreach (Direction side in Direction.Values)
            if (IsOpenAt(state, side))
                count++;
        return count;
    }
}

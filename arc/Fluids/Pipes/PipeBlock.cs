using System;
using System.Collections.Generic;
using ArcCreate.Brackets;
using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Fluids.Pipes;

public sealed class PipeBlock : BaseEntityBlock, IPipeBlock, IWrenchable, IBracketable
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

    private static readonly BooleanProperty[] s_open =
    {
        new("down"), new("up"), new("north"), new("south"), new("west"), new("east")
    };

    public PipeBlock() : base(Material.Metal)
    {
        StoresAllStates = true;
        DerivedInit();
        BlockState state = StateDefinition.Any();
        foreach (BooleanProperty open in s_open)
            state = state.SetValue(open, false);
        RegisterDefaultState(state);
    }

    public bool IsOpenAt(BlockState state, Direction side) => state.GetValue(s_open[side.Data3D]);

    public bool LetsThrough(BlockState state) => true;

    BracketType IBracketable.BracketType => BracketType.Pipe;

    DirectionAxis IBracketable.FindBracketAxis(BlockState state) => PipeSearch.FindStraightAxis(state);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Undefined;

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
            if (state.GetValue(s_open[side]))
                AddCollisionAABB(pos, entityBox, collidingBoxes, s_arms[side]);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return Connect(level, pos, DefaultBlockState, Direction.FromVec3(placer.GetViewVector(1.0f)), null);
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (!BracketSlot.Detach(level, pos, player))
            return false;
        Direction along = PipeSearch.FindStraightAxis(state) is { } axis ? AxisMath.Positive(axis) : Direction.UP;
        BlockState connected = Connect(level, pos, state, along, null);
        if (connected != state)
            level.SetBlockAndUpdate(pos, connected);
        return false;
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        PipePropagator.Schedule(level, pos, this);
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
            {
                PipePropagator.OnNeighborChanged(level, pos, state, fromPos);
                return;
            }

            level.SetBlock(pos, connected, UpdateAll, false);
            PipePropagator.Schedule(level, pos, this);
            return;
        }
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        PipePropagator.Rebuild(level, pos, state);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide)
            PipePropagator.Rebuild(level, pos, state);
        BracketSlot.Drop(level, pos);
        base.OnRemove(level, pos, state);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation) => Move(state, rotation.Rotate);

    public override BlockState Mirror(BlockState state, Mirror mirror) => Move(state, mirror.Apply);

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, Array.ConvertAll<BooleanProperty, Property>(s_open, open => open),
            (uint)s_open.Length);
    }

    private BlockState Connect(Level level, BlockPos pos, BlockState state, Direction preferred, Direction ignored)
    {
        if (BracketSlot.IsBraced(level, pos))
            return state;
        BlockState connected = state;
        Direction only = null;
        int count = 0;
        foreach (Direction side in Direction.Values)
        {
            if (side != ignored)
                connected = connected.SetValue(s_open[side.Data3D],
                    PipeSearch.CanConnect(level, pos.Relative(side), side));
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
        return connected.SetValue(s_open[along.Data3D], true).SetValue(s_open[along.GetOpposite().Data3D], true);
    }

    private static int CountOpen(BlockState state)
    {
        int count = 0;
        foreach (BooleanProperty open in s_open)
            if (state.GetValue(open))
                count++;
        return count;
    }

    private BlockState Move(BlockState state, Func<Direction, Direction> turn)
    {
        BlockState moved = state;
        foreach (Direction side in Direction.Values)
            moved = moved.SetValue(s_open[turn(side).Data3D], IsOpenAt(state, side));
        return moved;
    }
}

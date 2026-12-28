using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Fluids.Liquids;

public sealed class ThickFluidBlock : LiquidBlock
{
    private const int FlowDelay = 25;
    private const int Source = 0;
    private const int Falling = 8;
    private const int Thinning = 2;
    private const int HoleReach = 3;
    private const int NoHole = int.MaxValue;
    private const double Drag = 0.8;
    private const double Lift = 0.075;
    private const double SwimLift = 0.04;

    private readonly Func<Block> _lavaStone;

    public ThickFluidBlock(MaterialColor color, Func<Block> lavaStone)
        : base(new LiquidMaterial(color).DestroyOnPush())
    {
        _lavaStone = lavaStone;
        DerivedInit();
        SetTicking(false);
    }

    internal Block LavaStone => _lavaStone();

    public override int GetTickDelay(Level level) => FlowDelay;

    public override bool IsWaterBlocking() => true;

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        level.AddToTickNextTick(pos, this, FlowDelay);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        level.AddToTickNextTick(pos, this, FlowDelay);
    }

    public override bool UpdateLiquid(Level level, BlockPos pos, BlockState state)
    {
        foreach (Direction side in Direction.Values)
        {
            if (side == Direction.UP)
                continue;
            BlockPos beside = pos.Relative(side);
            BlockState lava = level.GetBlockState(beside);
            if (lava.GetMaterial() != Material.Lava)
                continue;
            Block made = lava.GetValue(Level) == Source ? Blocks.Obsidian : LavaStone;
            level.SetBlockAndUpdate(beside, made.DefaultBlockState);
            Fizz(level, beside);
        }

        return false;
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (!pos.Equals(new BlockPos(entity)) || entity is Player { Abilities.Flying: true })
            return;
        entity.FallDistance = 0.0f;
        entity.Xd *= Drag;
        entity.Yd = entity.Yd * Drag + Lift;
        entity.Zd *= Drag;
        if (entity is LivingEntity { Jumping: true })
            entity.Yd += SwimLift;
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        int depth = state.GetValue(Level);
        if (depth != Source)
        {
            int fed = GetFedDepth(level, pos);
            if (fed > Falling)
            {
                level.RemoveBlock(pos);
                return;
            }

            if (fed != depth)
                level.SetBlock(pos, state.SetValue(Level, fed), UpdateAll, false);
            depth = fed;
        }

        BlockPos below = pos.Below();
        if (CanFlowInto(level, below))
            Flow(level, below, Falling);
        else if (depth == Source || !IsSame(level, below))
            Spread(level, pos, (depth == Falling ? Source : depth) + Thinning);
    }

    internal static bool CanFlowInto(Level level, BlockPos pos)
    {
        if (!level.HasChunkAt(pos))
            return false;
        BlockState state = level.GetBlockState(pos);
        Block block = state.GetBlock();
        return block.Material == Material.Air ||
               !block.Material.IsLiquid() && !block.IsWaterBlocking() && !block.CanContainLiquid(state);
    }

    internal bool CanPourInto(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        return CanFlowInto(level, pos) || state.GetMaterial().IsLiquid() && !IsSource(state);
    }

    internal void Pour(Level level, BlockPos pos) => Flow(level, pos, Source);

    internal static bool IsSource(BlockState state)
    {
        return state.GetBlock() is ThickFluidBlock && state.GetValue(Level) == Source;
    }

    private bool IsSame(Level level, BlockPos pos) => level.GetBlockState(pos).GetBlock() == this;

    private int GetFedDepth(Level level, BlockPos pos)
    {
        if (IsSame(level, pos.Above()))
            return Falling;
        int least = Falling;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            BlockState beside = level.GetBlockState(pos.Relative(side));
            if (beside.GetBlock() == this)
                least = Math.Min(least, beside.GetValue(Level) % Falling);
        }

        int fed = least + Thinning;
        return fed < Falling ? fed : Falling + 1;
    }

    private void Flow(Level level, BlockPos pos, int depth)
    {
        if (level.GetBlockState(pos).GetMaterial() is var present && present != Material.Air && !present.IsLiquid())
            level.DestroyBlock(pos, true);
        level.SetBlock(pos, DefaultBlockState.SetValue(Level, depth), UpdateAll, false);
    }

    private void Spread(Level level, BlockPos pos, int depth)
    {
        if (depth >= Falling)
            return;
        Direction[] sides = DirectionPlane.Horizontal.Iterator();
        var holes = new int[sides.Length];
        int nearest = NoHole;
        for (int i = 0; i < sides.Length; i++)
        {
            BlockPos beside = pos.Relative(sides[i]);
            holes[i] = CanPass(level, beside) ? FindHole(level, beside, 0, sides[i].GetOpposite()) : NoHole;
            nearest = Math.Min(nearest, holes[i]);
        }

        for (int i = 0; i < sides.Length; i++)
            if (holes[i] == nearest && CanFlowInto(level, pos.Relative(sides[i])))
                Flow(level, pos.Relative(sides[i]), depth);
    }

    private int FindHole(Level level, BlockPos pos, int distance, Direction from)
    {
        BlockPos below = pos.Below();
        if (IsSame(level, below) || CanFlowInto(level, below))
            return distance;
        if (distance == HoleReach)
            return NoHole;
        int nearest = NoHole;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            if (side != from && CanPass(level, pos.Relative(side)))
                nearest = Math.Min(nearest, FindHole(level, pos.Relative(side), distance + 1, side.GetOpposite()));
        return nearest;
    }

    private bool CanPass(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        return state.GetBlock() == this ? state.GetValue(Level) != Source : CanFlowInto(level, pos);
    }
}

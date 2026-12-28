using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Shapes;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Contraptions.Pulleys;

public sealed class RopeBlock : Block
{
    private const int CheckDelay = 1;

    private readonly BoxShape _shape;
    private readonly Block _pulley;

    internal RopeBlock(Block pulley, BoxShape shape, bool isEnd) : base(isEnd ? Material.Stone : Material.Wool)
    {
        _pulley = pulley;
        _shape = shape;
        IsEnd = isEnd;
        Climbable = true;
    }

    internal bool IsEnd { get; }

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override int GetResourceCount(Random random) => 0;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return _shape.GetOutline(Direction.UP, DirectionAxis.Z);
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        _shape.Collide(pos, entityBox, collidingBoxes, Direction.UP, DirectionAxis.Z);
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(Item.ByBlock(_pulley));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && !RopeLine.IsWhole(level, pos, this))
            level.AddToTickNextTick(pos, this, CheckDelay);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (!RopeLine.IsWhole(level, pos, this))
            RopeLine.Break(level, pos);
    }
}

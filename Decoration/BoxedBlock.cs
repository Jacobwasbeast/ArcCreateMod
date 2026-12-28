using System.Collections.Generic;
using ArcCreate.Shapes;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration;

public abstract class BoxedBlock : PropertyBlock
{
    protected BoxedBlock(Material material, params Property[] properties) : base(material, properties)
    {
    }

    protected abstract BoxSet GetBoxes(BlockState state);

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => GetBoxes(state).Outline;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        GetBoxes(state).AddCollisions(this, pos, entityBox, collidingBoxes);
    }

    public override void GetOutlineAABBs(BlockState state, Level level, BlockPos pos, List<AABB> boxes)
    {
        GetBoxes(state).AddOutlines(pos, boxes);
    }

    public override HitResult Clip(BlockState state, Level level, BlockPos pos, Vec3 from, Vec3 to)
    {
        return GetBoxes(state).Clip(this, pos, from, to);
    }

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override bool IsTopSolidBlocking(BlockState state) => FaceSupport.IsTopFull(state);
}

using System.Collections.Generic;
using ArcCreate.Decoration;
using ArcCreate.Shapes;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Portals;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Mounted;

public sealed class CartAnchorBlock : PropertyBlock
{
    public CartAnchorBlock() : base(Material.Stone, PortalBlock.Axis)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(PortalBlock.Axis, DirectionAxis.X));
    }

    internal BlockState Facing(DirectionAxis axis) => DefaultBlockState.SetValue(PortalBlock.Axis, axis);

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
    }

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => NullAABB;

    public override bool IsCubeShaped(BlockState state) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override bool IsSolidRender(BlockState state) => false;
}

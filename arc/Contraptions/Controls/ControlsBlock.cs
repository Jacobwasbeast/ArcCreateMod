using System;
using System.Collections.Generic;
using ArcCreate.Decoration;
using ArcCreate.Logistics;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Controls;

public sealed class ControlsBlock : HorizontalBlock, IEntityBlock
{
    private const float SlotHeight = 14.0f;
    private const float SlotDepth = 5.5f;
    private const float SlotPitch = 67.5f;

    private static readonly BoxSet[] s_shapes = Turn(new SidedBoxes((0.0, 0.0, 6.0, 2.0, 16.0, 16.0),
        (14.0, 0.0, 6.0, 16.0, 16.0, 16.0), (0.0, 0.0, 14.0, 16.0, 16.0, 16.0), (0.0, 0.0, 6.0, 16.0, 12.0, 16.0),
        (0.0, 0.0, 4.0, 16.0, 2.0, 16.0)));

    private static readonly BoxSet[] s_collisions = Turn(new SidedBoxes((0.0, 0.0, 6.0, 2.0, 16.0, 16.0),
        (14.0, 0.0, 6.0, 16.0, 16.0, 16.0), (0.0, 0.0, 14.0, 16.0, 16.0, 16.0), (0.0, 0.0, 7.0, 16.0, 12.0, 16.0)));

    public ControlsBlock() : base(Material.Stone, Facing)
    {
        BlockEntity = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North));
    }

    internal static FilterSlot GetSlot(BlockState state) => new(FacingOf(state), SlotHeight, SlotDepth, SlotPitch);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public BlockEntity NewBlockEntity(Level level, int data) => CreateActors.ControlsType.Instantiate();

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction look = placer.GetDirection();
        return DefaultBlockState.SetValue(Facing, placer.IsSneaking() ? look : look.GetOpposite());
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is ControlsBlockEntity controls)
            controls.FollowPower();
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (FilterClick.Use(level, pos, player, hand, GetSlot(state), hitX, hitY, hitZ))
            return true;
        if (level.GetBlockEntity(pos) is not ControlsBlockEntity controls)
            return false;
        if (level.IsClientSide)
            controls.Press();
        else
            controls.Switch(player);
        return true;
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        s_collisions[FacingOf(state).Data2D].AddCollisions(this, pos, entityBox, collidingBoxes);
    }

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("open", "false");
        identity.Set("virtual", "false");
        identity.Set("waterlogged", "false");
    }

    protected override BoxSet GetBoxes(BlockState state) => s_shapes[FacingOf(state).Data2D];

    private static BoxSet[] Turn(SidedBoxes boxes)
    {
        return Array.ConvertAll(new[] { Direction.South, Direction.West, Direction.North, Direction.East },
            side => new BoxSet(boxes.Get(side)));
    }
}

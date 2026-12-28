using System;
using System.Collections.Generic;
using ArcCreate.Decoration;
using ArcCreate.Logistics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Driving;

public sealed class TrainControlsBlock : HorizontalBlock
{
    private static readonly BoxSet[] s_shapes =
        Turn(new SidedBoxes((0.0, 0.0, 6.0, 16.0, 16.0, 16.0), (0.0, 0.0, 4.0, 16.0, 2.0, 16.0)));

    private static readonly BoxSet[] s_collisions = Turn(new SidedBoxes((0.0, 0.0, 6.0, 16.0, 16.0, 16.0)));

    public TrainControlsBlock() : base(Material.Metal, Facing, Open)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(Open, false));
    }

    private static AbstractProperty<bool> Open { get; } = (AbstractProperty<bool>)BooleanProperty.Create("open");

    internal static Direction GetFacing(BlockState state) => FacingOf(state);

    internal static BlockState SetOpen(BlockState state, bool isOpen) => state.SetValue(Open, isOpen);

    public override bool CanContainLiquid(BlockState state) => true;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction look = placer.GetDirection();
        return DefaultBlockState.SetValue(Facing, placer.IsSneaking() ? look : look.GetOpposite());
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && state.GetValue(Open))
            level.SetBlock(pos, SetOpen(state, false), UpdateClients, false);
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        s_collisions[FacingOf(state).Data2D].AddCollisions(this, pos, entityBox, collidingBoxes);
    }

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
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

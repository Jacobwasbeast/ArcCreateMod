using System.Collections.Generic;
using ArcCreate.Decoration;
using ArcCreate.Schematics.Stations;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Schematics.Table;

public sealed class SchematicTableBlock : StationBlock
{
    private static readonly BoxSet s_pole = new((4.0, 0.0, 4.0, 12.0, 2.0, 12.0), (5.0, 2.0, 5.0, 11.0, 14.0, 11.0));

    private static readonly BoxSet s_alongX =
        new((4.0, 0.0, 4.0, 12.0, 12.0, 12.0), (0.0, 11.0, 2.0, 16.0, 14.0, 14.0));

    private static readonly BoxSet s_alongZ =
        new((4.0, 0.0, 4.0, 12.0, 12.0, 12.0), (2.0, 11.0, 0.0, 14.0, 14.0, 16.0));

    public SchematicTableBlock() : base(Material.Wood, Facing)
    {
        RegisterDefaultState(DefaultBlockState.SetValue(Facing, Direction.North));
    }

    private static DirectionProperty Facing => HorizontalDirectionalBlock.FacingProperty;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateSchematics.TableType.Instantiate();

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Facing, placer.GetDirection().GetOpposite());
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(state.GetValue(Facing)));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        s_pole.AddCollisions(this, pos, entityBox, collidingBoxes);
    }

    protected override BoxSet GetBoxes(BlockState state)
    {
        return state.GetValue(Facing).Axis == DirectionAxis.Z ? s_alongX : s_alongZ;
    }
}

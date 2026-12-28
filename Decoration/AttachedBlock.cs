using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration;

public abstract class AttachedBlock : HorizontalBlock
{
    protected AttachedBlock(Material material, params Property[] others) : base(material, Combine(others))
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Face, GrindstoneBlock.Wall)
            .SetValue(Facing, Direction.North));
    }

    private static AbstractProperty<AttachFace> Face => GrindstoneBlock.Face;

    internal static AttachFace FaceOf(BlockState state) => state.GetValue(Face);

    internal static Direction OutwardOf(BlockState state)
    {
        AttachFace face = FaceOf(state);
        if (face == GrindstoneBlock.Wall)
            return FacingOf(state);
        return face == GrindstoneBlock.Ceiling ? Direction.Down : Direction.UP;
    }

    public override bool MayPlace(Level level, BlockPos pos, Direction direction) => MayPlace(level, pos);

    public override bool MayPlace(Level level, BlockPos pos)
    {
        if (!base.MayPlace(level, pos))
            return false;
        foreach (Direction side in Direction.Values)
            if (Holds(level, pos, side))
                return true;
        return false;
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        foreach (Direction side in PlacementAssist.SortByLook(placer, direction))
        {
            if (!Holds(level, pos, side))
                continue;
            if (side == Direction.UP)
                return Place(GrindstoneBlock.Ceiling, placer.GetDirection());
            return side == Direction.Down
                ? Place(GrindstoneBlock.Floor, GetFloorFacing(placer))
                : Place(GrindstoneBlock.Wall, side.GetOpposite());
        }

        return DefaultBlockState;
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        return Holds(level, pos, OutwardOf(state).GetOpposite());
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide || CanSurvive(level, pos, state))
            return;
        SpawnResources(level, pos, state, 0);
        level.RemoveBlock(pos);
    }

    protected abstract bool Holds(Level level, BlockPos pos, Direction side);

    protected virtual Direction GetFloorFacing(LivingEntity placer) => placer.GetDirection();

    protected void UpdateNeighbours(Level level, BlockPos pos, BlockState state)
    {
        level.UpdateNeighborsAt(pos, this, false);
        level.UpdateNeighborsAt(pos.Relative(OutwardOf(state).GetOpposite()), this, false);
    }

    private static Property[] Combine(Property[] others)
    {
        var properties = new Property[others.Length + 2];
        properties[0] = Face;
        properties[1] = Facing;
        Array.Copy(others, 0, properties, 2, others.Length);
        return properties;
    }

    private BlockState Place(AttachFace face, Direction facing)
    {
        return DefaultBlockState.SetValue(Face, face).SetValue(Facing, facing);
    }
}

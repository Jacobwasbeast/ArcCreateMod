using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration;

public abstract class HorizontalBlock : BoxedBlock, IWrenchable
{
    protected HorizontalBlock(Material material, params Property[] properties) : base(material, properties)
    {
    }

    protected static DirectionProperty Facing => HorizontalDirectionalBlock.FacingProperty;

    internal static Direction FacingOf(BlockState state) => state.GetValue(Facing);

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(FacingOf(state)));
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (face.Axis != DirectionAxis.Y)
            return false;
        BlockState turned = state.SetValue(Facing, FacingOf(state).GetClockWise());
        return CanSurvive(level, pos, turned) && level.SetBlock(pos, turned, UpdateAll, false);
    }
}

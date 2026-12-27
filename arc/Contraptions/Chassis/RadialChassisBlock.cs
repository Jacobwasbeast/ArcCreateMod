using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Chassis;

public sealed class RadialChassisBlock : ChassisBlock
{
    private static readonly AbstractProperty<bool>[] s_sides =
    {
        (AbstractProperty<bool>)BooleanProperty.Create("sticky_south"),
        (AbstractProperty<bool>)BooleanProperty.Create("sticky_west"),
        (AbstractProperty<bool>)BooleanProperty.Create("sticky_north"),
        (AbstractProperty<bool>)BooleanProperty.Create("sticky_east")
    };

    public RadialChassisBlock() : base(AxisProperty, s_sides[0], s_sides[1], s_sides[2], s_sides[3])
    {
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateChassis.RadialType.Instantiate();

    protected override AbstractProperty<bool> FindSide(DirectionAxis axis, Direction side)
    {
        if (side.Axis == axis)
            return null;
        Direction lying = side;
        if (axis != DirectionAxis.Y && side.Axis == DirectionAxis.Y)
            lying = side == Direction.UP ? Direction.North : Direction.South;
        else if (axis == DirectionAxis.X)
            lying = side.GetCounterClockWise();
        return s_sides[lying.Data2D];
    }
}

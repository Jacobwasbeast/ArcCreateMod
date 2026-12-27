using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Dispensing;

internal class MovedDispense
{
    protected const double MuzzleReach = 0.7;
    private const double UprightDrop = 0.125;
    private const double SideDrop = 0.15625;
    private const double Scatter = 0.0075 * 6.0;
    private const double LeastSpeed = 0.2;
    private const double ExtraSpeed = 0.1;
    private const int SmokeRow = 3;
    private const int SmokeCentre = 4;

    internal static MovedDispense Ordinary { get; } = new();

    protected virtual int SoundEvent => LevelEvent.SoundDispenserDispense;

    internal ItemInstance Dispense(ItemInstance stack, ActorContext context, BlockPos pos, Vector3d facing)
    {
        Direction nearest = facing.GetNearest();
        BlockPos target = pos.Relative(nearest);
        if (HopperBlockEntity.GetContainerAt(context.Level, target.X, target.Y, target.Z) is { } container)
        {
            ItemInstance rest = HopperBlockEntity.AddItem(null, container, stack.Copy().Split(1),
                nearest.GetOpposite());
            if (rest.IsEmpty())
                stack.Shrink(1);
            return stack;
        }

        ItemInstance left = Execute(stack, context, pos, facing);
        ShowEffects(context.Level, pos, nearest);
        return left;
    }

    protected virtual ItemInstance Execute(ItemInstance stack, ActorContext context, BlockPos pos, Vector3d facing)
    {
        Level level = context.Level;
        double drop = facing.GetNearest().Axis == DirectionAxis.Y ? UprightDrop : SideDrop;
        double speed = level.Random.NextDouble() * ExtraSpeed + LeastSpeed;
        Vector3d from = Vector3d.CentreOf(pos) + facing;
        level.AddEntity(new ItemEntity(level, from.X, from.Y - drop, from.Z, stack.Split(1))
        {
            Xd = level.Random.NextGaussian() * Scatter + facing.X * speed + context.Motion.X,
            Yd = level.Random.NextGaussian() * Scatter + facing.Y * speed + context.Motion.Y,
            Zd = level.Random.NextGaussian() * Scatter + facing.Z * speed + context.Motion.Z
        });
        return stack;
    }

    protected virtual void ShowEffects(Level level, BlockPos pos, Direction direction)
    {
        level.LevelEvent(SoundEvent, pos, 0);
        level.LevelEvent(LevelEvent.ParticlesShoot, pos,
            direction.StepX + direction.StepZ * SmokeRow + SmokeCentre);
    }
}

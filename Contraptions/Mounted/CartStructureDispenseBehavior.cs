using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Mounted;

internal sealed class CartStructureDispenseBehavior : DefaultDispenseItemBehavior
{
    private const double Reach = 1.125;
    private const double Lift = 0.1;
    private const double SlopeLift = 0.5;

    private readonly DefaultDispenseItemBehavior _drop = new();

    public override ItemInstance Execute(BlockSource source, ItemInstance item,
        ref DefaultDispenseItemBehaviorOutcome outcome)
    {
        Direction facing = source.GetBlockState().GetValue(DispenserBlock.Facing);
        Level level = source.GetWorld();
        BlockPos front = source.GetPos().Relative(facing);
        BlockState state = level.GetBlockState(front);
        double floor = front.Y;
        if (!BaseRailBlock.IsRail(state) && level.IsEmptyBlock(front))
        {
            state = level.GetBlockState(front.Below());
            floor -= 1.0;
        }

        if (!BaseRailBlock.IsRail(state) || !CartStructureItem.HasRoom(level))
            return _drop.Dispense(source, item);
        outcome = DefaultDispenseItemBehaviorOutcome.Success;
        double lift = CartStructureItem.IsSlope(state) ? Lift + SlopeLift : Lift;
        ((CartStructureItem)item.GetItem()).Place(level,
            new Vec3(source.GetX() + facing.StepX * Reach, floor + lift, source.GetZ() + facing.StepZ * Reach), item,
            facing);
        item.Shrink(1);
        return item;
    }

    public override void PlaySound(BlockSource source, DefaultDispenseItemBehaviorOutcome outcome)
    {
        source.GetWorld().LevelEvent(LevelEvent.SoundDispenserDispense, source.GetPos(), 0);
    }
}

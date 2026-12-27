using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Dispensing;

internal class GameDispense : MovedDispense
{
    private readonly DispenseItemBehavior _behaviour;

    internal GameDispense(DispenseItemBehavior behaviour)
    {
        _behaviour = behaviour;
    }

    protected override ItemInstance Execute(ItemInstance stack, ActorContext context, BlockPos pos, Vector3d facing)
    {
        var source = new MovedDispenserSource(context.Level, pos,
            context.State.SetValue(DirectionalBlock.Facing, facing.GetNearest()));
        return _behaviour.Dispense(source, stack);
    }

    protected override void ShowEffects(Level level, BlockPos pos, Direction direction)
    {
    }
}

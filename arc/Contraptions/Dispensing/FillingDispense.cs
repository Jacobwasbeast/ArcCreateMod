using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Contraptions.Dispensing;

internal sealed class FillingDispense : GameDispense
{
    internal FillingDispense(DispenseItemBehavior behaviour) : base(behaviour)
    {
    }

    protected override ItemInstance Execute(ItemInstance stack, ActorContext context, BlockPos pos, Vector3d facing)
    {
        ItemInstance filled = base.Execute(stack.Split(1), context, pos, facing);
        if (stack.IsEmpty())
            return filled;
        if (!filled.IsEmpty() && !ActorItems.Store(context, filled))
            Ordinary.Dispense(filled, context, pos, facing);
        return stack;
    }
}

using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Fluids.Liquids;

internal sealed class FluidBucketDispenseBehavior : DefaultDispenseItemBehavior
{
    private readonly DefaultDispenseItemBehavior _drop = new();

    public override ItemInstance Execute(BlockSource source, ItemInstance item,
        ref DefaultDispenseItemBehaviorOutcome outcome)
    {
        BlockPos front = source.GetPos().Relative(source.GetBlockState().GetValue(DispenserBlock.Facing));
        if (!((FluidBucketItem)item.GetItem()).TryPour(source.GetWorld(), front))
            return _drop.Dispense(source, item);
        outcome = DefaultDispenseItemBehaviorOutcome.Success;
        return new ItemInstance(Items.Bucket);
    }
}

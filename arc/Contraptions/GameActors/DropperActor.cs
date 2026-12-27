using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Dispensing;
using ArcCreate.Contraptions.Storage;
using ArcCreate.Logistics;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Contraptions.GameActors;

internal class DropperActor : ActorBehaviour
{
    private const int NoSlot = -1;

    public override void Visit(ActorContext context, BlockPos pos)
    {
        if (context.Level.IsClientSide || context.Contraption.Storage.Find(context.Block.Pos) is not { } items)
            return;
        int slot = FindSlot(items, context.Contraption.Storage.AllItems, context.Level.Random);
        if (slot == NoSlot)
        {
            context.Level.LevelEvent(LevelEvent.SoundDispenserFail, pos, 0);
            return;
        }

        ItemInstance stack = items.GetItem((uint)slot).Copy();
        Vector3d facing = context.Turn(Vector3d.StepOf(context.State.GetValue(DirectionalBlock.Facing))).Normalize();
        items.SetItem((uint)slot, FindDispense(stack).Dispense(stack, context, pos, facing));
    }

    protected virtual MovedDispense FindDispense(ItemInstance stack) => MovedDispense.Ordinary;

    private static int FindSlot(MovedItems items, ICombinedStorage all, Random random)
    {
        int found = NoSlot;
        int filled = 0;
        for (uint slot = 0; slot < items.GetContainerSize(); slot++)
        {
            ItemInstance stack = items.GetItem(slot);
            if (stack.IsEmpty() || stack.GetCount() == 1 && stack.GetMaxStackSize() > 1 && !TopUp(items, slot, all))
                continue;
            filled++;
            if (random.NextInt(filled) == 0)
                found = (int)slot;
        }

        return found;
    }

    private static bool TopUp(MovedItems items, uint slot, ICombinedStorage all)
    {
        ItemInstance stack = items.GetItem(slot).Copy();
        items.SetItem(slot, ItemInstance.Empty);
        ItemInstance taken = ItemStorages.Take(all, stack.GetMaxStackSize() - 1, false,
            other => other.SameItem(stack) && ItemInstance.TagMatches(other, stack));
        items.SetItem(slot, stack);
        if (taken.IsEmpty())
            return false;
        stack.SetCount(taken.GetCount() + 1);
        return true;
    }
}

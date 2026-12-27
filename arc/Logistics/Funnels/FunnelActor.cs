using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Logistics.Funnels;

internal sealed class FunnelActor : ActorBehaviour
{
    private const double FarReach = 0.65;
    private const double NearReach = 0.15;
    private const double SideDrop = 0.5;
    private const int PickupDelay = 5;
    private const int FullStack = 64;
    private const float Volume = 1.0f / 16.0f;
    private const float Pitch = 0.1f;
    private const float SoundRange = 16.0f;

    public override Vector3d GetReach(ActorContext context)
    {
        Direction facing = BaseFunnelBlock.FindFacing(context.State);
        return Vector3d.StepOf(facing) * (facing == Direction.UP || Collects(context) ? FarReach : NearReach);
    }

    public override void Visit(ActorContext context, BlockPos pos)
    {
        if (context.Level.IsClientSide)
            return;
        if (Collects(context))
            Collect(context, pos);
        else
            Drop(context, pos);
    }

    private static bool Collects(ActorContext context)
    {
        return ((BaseFunnelBlock)context.State.GetBlock()).Collects(context.State);
    }

    private static ItemFilter FindFilter(ActorContext context)
    {
        if (context.Scratch is ItemFilter known)
            return known;
        var filter = new ItemFilter(FunnelBlockEntity.FilterTag);
        filter.Load(context.Block.Data);
        context.Scratch = filter;
        return filter;
    }

    private static void Drop(ActorContext context, BlockPos pos)
    {
        Level level = context.Level;
        Vector3d from = context.Position.GetValueOrDefault();
        if (BaseFunnelBlock.FindFacing(context.State) != Direction.Down)
            from -= new Vector3d(0.0, SideDrop, 0.0);
        if (Collision.Exists(level, pos) ||
            level.GetEntitiesOfClass(typeof(ItemEntity), CellOf(from.ToBlockPos())).Count > 0)
            return;
        int most = ((BaseFunnelBlock)context.State.GetBlock()).HasFilter ? FullStack : 1;
        ItemInstance stack = ItemStorages.Take(context.Contraption.Storage.AllItems, most, false,
            FindFilter(context).Accepts);
        if (stack.IsEmpty())
            return;
        level.PlaySound(null, pos, SoundEvents.ItemPickup, SoundSource.Blocks, Volume, Pitch, SoundRange);
        level.AddEntity(new ItemEntity(level, from.X, from.Y, from.Z, stack)
        {
            Xd = 0.0, Yd = 0.0, Zd = 0.0, PickupDelay = PickupDelay
        });
    }

    private static void Collect(ActorContext context, BlockPos pos)
    {
        ItemFilter filter = FindFilter(context);
        foreach (Entity entity in context.Level.GetEntitiesOfClass(typeof(ItemEntity), CellOf(pos)))
        {
            if (entity is not ItemEntity { Removed: false } dropped || !filter.Accepts(dropped.GetItem()))
                continue;
            ItemInstance stack = dropped.GetItem().Copy();
            if (ActorItems.Store(context, stack))
                dropped.Remove();
            else if (stack.GetCount() < dropped.GetItem().GetCount())
                dropped.SetItem(stack);
        }
    }

    private static AABB CellOf(BlockPos pos)
    {
        return AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1.0, pos.Y + 1.0, pos.Z + 1.0);
    }
}

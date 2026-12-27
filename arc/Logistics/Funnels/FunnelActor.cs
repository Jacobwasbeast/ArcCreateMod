using System.Collections.Generic;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Packages;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Logistics.Funnels;

internal sealed class FunnelActor : ActorBehaviour
{
    private const double Reach = 0.65;
    private const double DropReach = 0.15;
    private const double DropDepth = 0.5;
    private const int PickupDelay = 5;
    private const float DropVolume = 1.0f / 16.0f;
    private const float DropPitch = 0.1f;
    private const float SoundRange = 16.0f;

    private readonly FunnelBlock _funnel;

    internal FunnelActor(FunnelBlock funnel)
    {
        _funnel = funnel;
    }

    public override Vector3d GetReach(ActorContext context)
    {
        Direction facing = _funnel.FacingOf(context.State);
        bool drops = facing != Direction.UP && !_funnel.Collects(context.State);
        return Vector3d.StepOf(facing) * (drops ? DropReach : Reach);
    }

    public override void Visit(ActorContext context, BlockPos pos)
    {
        if (context.Level.IsClientSide || context.Position is not Vector3d position)
            return;
        CompoundTag data = context.Block.Data;
        var filter = new ItemFilter(FunnelBlockEntity.FilterTag);
        filter.Load(data);
        if (_funnel.Collects(context.State))
            Collect(context, pos, filter);
        else
            Drop(context, pos, position, filter);
    }

    private static void Collect(ActorContext context, BlockPos pos, ItemFilter filter)
    {
        Collect(context, filter, context.Level.GetEntitiesOfClass(typeof(ItemEntity), CellOf(pos)));
        Collect(context, filter, context.Level.GetEntitiesOfClass(typeof(PackageEntity), CellOf(pos)));
    }

    private static void Collect(ActorContext context, ItemFilter filter, List<Entity> found)
    {
        foreach (Entity entity in found)
        {
            ItemInstance loose = LooseItems.Find(entity);
            if (loose.IsEmpty() || !filter.Accepts(loose))
                continue;
            ItemInstance stack = loose.Copy();
            ActorItems.Store(context, stack);
            LooseItems.Leave(entity, stack);
        }
    }

    private void Drop(ActorContext context, BlockPos pos, Vector3d position, ItemFilter filter)
    {
        Level level = context.Level;
        double y = _funnel.FacingOf(context.State) == Direction.Down ? position.Y : position.Y - DropDepth;
        var place = new BlockPos(position.X, y, position.Z);
        if (Collision.Exists(level, pos) || LooseItems.FindIn(level, CellOf(place)) != null)
            return;
        var amount = new FilterAmount();
        if (_funnel.HasFilter)
            amount.Load(context.Block.Data, filter.Item);
        ItemInstance stack = ItemStorages.Take(context.Contraption.Storage.AllItems,
            _funnel.HasFilter ? amount.Most : 1, amount.IsExact, filter.Accepts);
        if (stack.IsEmpty())
            return;
        level.PlaySound(null, pos, SoundEvents.ItemPickup, SoundSource.Blocks, DropVolume, DropPitch, SoundRange);
        level.AddEntity(new ItemEntity(level, position.X, y, position.Z, stack)
        {
            Xd = 0.0, Yd = 0.0, Zd = 0.0, PickupDelay = PickupDelay
        });
    }

    private static AABB CellOf(BlockPos pos)
    {
        return AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1.0, pos.Y + 1.0, pos.Z + 1.0);
    }
}

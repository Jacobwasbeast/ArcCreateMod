using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Networking;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Machines;

internal sealed class BasinActor : ActorBehaviour
{
    private const double FallSpeed = 0.05;

    public override void Tick(ActorContext context)
    {
        if (context.Level.IsClientSide || context.Scratch != null || context.Position is not { } position)
            return;
        Vector3d up = context.Turn(Vector3d.StepOf(Direction.UP));
        if (up.GetNearest() != Direction.Down)
            return;
        var inventory = new BasinInventory(() => { });
        context.Scratch = inventory;
        inventory.Load(context.Block.Data.GetCompound(BasinBlockEntity.InventoryTag));
        inventory.TakeInputs(stack => Drop(context, position, up, stack));
        inventory.TakeResults(stack => Drop(context, position, up, stack));
        CompoundTag emptied = inventory.Save();
        context.Block.Data.Put(BasinBlockEntity.InventoryTag, emptied);
        context.Block.ClientData.Put(BasinBlockEntity.InventoryTag, emptied.Copy());
        ContraptionPackets.SendBlockData(context.Contraption.Entity, context.Block);
    }

    private static void Drop(ActorContext context, Vector3d position, Vector3d up, ItemInstance stack)
    {
        context.Level.AddEntity(new ItemEntity(context.Level, position.X, position.Y, position.Z, stack)
        {
            Xd = up.X * FallSpeed, Yd = up.Y * FallSpeed, Zd = up.Z * FallSpeed
        });
    }
}

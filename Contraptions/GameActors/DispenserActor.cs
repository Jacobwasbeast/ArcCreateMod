using ArcCreate.Contraptions.Dispensing;
using ConsolesForever.Items;

namespace ArcCreate.Contraptions.GameActors;

internal sealed class DispenserActor : DropperActor
{
    protected override MovedDispense FindDispense(ItemInstance stack) => MovedDispenses.Find(stack.GetItem());
}

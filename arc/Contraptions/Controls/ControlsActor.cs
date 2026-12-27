using ArcCreate.Contraptions.Actors;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Controls;

internal sealed class ControlsActor : ActorBehaviour
{
    public override bool CanBeSwitched => false;

    internal static ItemInstance GetFilter(ActorContext context) => ControlsBlockEntity.GetFilter(DataOf(context));

    internal static bool IsOffAtStart(ActorContext context) => ControlsBlockEntity.IsOff(DataOf(context));

    public override void Start(ActorContext context) => context.Contraption.Controls.Start(context);

    public override void Stop(ActorContext context)
    {
        if (!context.Level.IsClientSide)
            ControlsBlockEntity.SetOff(context.Block.Data, context.Contraption.Switches.IsOff(GetFilter(context)));
    }

    public override void Tick(ActorContext context)
    {
        if (!context.Level.IsClientSide || context.FindShown() is not ControlsBlockEntity shown)
            return;
        shown.ReleaseButton();
        context.Contraption.Controls.Show(context, shown);
    }

    private static CompoundTag DataOf(ActorContext context) => context.Block.Data ?? context.Block.ClientData;
}

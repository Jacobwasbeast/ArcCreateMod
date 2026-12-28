using ArcCreate.Contraptions.Actors;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Contraptions.Controls;

internal sealed class ActorSwitchTask : ControlsTask
{
    internal const string TurnOnPrompt = "tooltip.arccreate.turn_on";
    internal const string TurnOffPrompt = "tooltip.arccreate.turn_off";

    internal static ActorSwitchTask Instance { get; } = new();

    internal override bool IsOffAtStart(ActorContext context) => ControlsActor.IsOffAtStart(context);

    internal override string GetPrompt(ActorContext context)
    {
        if (context.FindShown() is not ControlsBlockEntity shown)
            return null;
        return context.Contraption.Switches.IsOff(shown.Filter.Item) ? TurnOnPrompt : TurnOffPrompt;
    }

    internal override void Use(ActorContext context, Player player)
    {
        if (context.Level.IsClientSide)
        {
            (context.FindShown() as ControlsBlockEntity)?.Press();
            return;
        }

        ItemInstance filter = ControlsActor.GetFilter(context);
        bool isOn = context.Contraption.Switches.Toggle(filter);
        context.Contraption.Entity.ShareSwitch(filter, isOn);
        ControlsStatus.Report(player, context.Position.GetValueOrDefault().ToBlockPos(), filter, isOn);
    }

    internal override void Show(ActorContext context, ControlsBlockEntity shown)
    {
        shown.Indicator = context.Contraption.Switches.IsOff(shown.Filter.Item) ? ControlsBlockEntity.OffAngle : 0.0f;
    }
}

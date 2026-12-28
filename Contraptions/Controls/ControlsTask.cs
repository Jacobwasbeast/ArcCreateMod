using ArcCreate.Contraptions.Actors;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Contraptions.Controls;

internal abstract class ControlsTask
{
    internal virtual void Start(ActorContext context)
    {
    }

    internal virtual bool IsOffAtStart(ActorContext context) => false;

    internal abstract string GetPrompt(ActorContext context);

    internal abstract void Use(ActorContext context, Player player);

    internal abstract void Show(ActorContext context, ControlsBlockEntity shown);
}

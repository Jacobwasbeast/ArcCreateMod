using ArcCreate.Advancements;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Mounted;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Items;

namespace ArcCreate.Deployers;

internal readonly struct LaidTracks
{
    private readonly DeployerHand _hand;
    private readonly Block _track;
    private readonly int _count;

    internal LaidTracks(DeployerHand hand)
    {
        _hand = hand;
        _track = (hand.Held.GetItem() as BlockItem)?.Block;
        _count = hand.Held.GetCount();
    }

    internal void AwardOwner(ActorContext context)
    {
        if (_track != null && (_hand.Held.IsEmpty() || _hand.Held.GetCount() < _count))
            AwardOwner(context, _hand.Owner, _track);
    }

    internal static void AwardOwner(ActorContext context, string owner, Block placed)
    {
        if (placed is BaseRailBlock or TrackBlock && context.Contraption is CartContraption or CarriageContraption)
            BrassAdvancements.SelfDeploying.AwardTo(context.Level.GetPlayerByUUID(owner));
    }
}

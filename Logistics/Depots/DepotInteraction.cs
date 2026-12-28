using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Interactions;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcCreate.Logistics.Depots;

internal sealed class DepotInteraction : MovedInteraction
{
    private const float Volume = 0.25f;
    private const float Pitch = 1.25f;
    private const float Range = 16.0f;

    public override bool Use(ContraptionEntity entity, MovedBlock block, Player player, InteractionHand hand)
    {
        if (hand != InteractionHand.MainHand)
            return false;
        if (entity.Level.IsClientSide)
            return true;
        if (entity.Contraption.Storage.Find(block.Pos) is not { } depot)
            return false;
        ItemInstance held = player.GetItemInHand(hand);
        ItemInstance shown = depot.GetItem(0);
        if (held.IsEmpty() && shown.IsEmpty())
            return true;
        depot.SetItem(0, held.Copy());
        player.SetItemInHand(hand, shown.Copy());
        entity.Level.PlaySound(null, entity.ToWorld(Vector3d.CentreOf(block.Pos), 1.0f).ToBlockPos(),
            SoundEvents.ItemframeAddItem, SoundSource.Blocks, Volume, Pitch, Range);
        return true;
    }
}

using ArcCreate.Notices;
using ArcCreate.Wrenches;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Logistics.Filters;

internal static class FilterClick
{
    private const string InvalidKey = "create.logistics.filter.invalid_item";
    private const float Volume = 0.25f;
    private const float Pitch = 0.1f;
    private const float DenyPitch = 0.5f;
    private const float SoundRange = 16.0f;

    internal static bool Use(Level level, BlockPos pos, Player player, InteractionHand hand, FilterSlot? found,
        float hitX, float hitY, float hitZ)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.Abilities.MayBuild || held.GetItem() is WrenchItem || found is not { } slot ||
            !slot.Contains(hitX, hitY, hitZ))
            return false;
        if (level.IsClientSide || level.GetBlockEntity(pos) is not IFiltered filtered)
            return true;
        if (filtered is ISelectiveFilter selective && !selective.AllowsFilter(held))
        {
            PlayerNotice.Tell(player, InvalidKey);
            level.PlaySound(null, pos, SoundEvents.NoteBass, SoundSource.Blocks, 1.0f, DenyPitch, SoundRange);
            return true;
        }

        filtered.SetFilter(held);
        level.PlaySound(null, pos, SoundEvents.ItemframeAddItem, SoundSource.Blocks, Volume, Pitch, SoundRange);
        return true;
    }
}

using ArcCreate.Advancements;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Belts;

public sealed class BeltConnectorItem : Item
{
    private const string FirstShaftTag = "FirstShaft";
    private const int Cooldown = 5;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.IsSneaking() &&
            (!BeltChain.IsShaft(level, pos) || !player.MayUseItemAt(pos, direction, held)))
            return InteractionResult.Fail;
        if (simulate || level.IsClientSide)
            return InteractionResult.Success;
        BlockPos? first = GetFirstShaft(held);
        if (player.IsSneaking())
        {
            ForgetFirstShaft(held);
            return InteractionResult.Success;
        }

        player.Field0x738.AddCooldown(this, Cooldown);
        if (first is not { } start || !BeltChain.IsShaft(level, start))
        {
            var tag = held.Tag ?? new CompoundTag();
            tag.PutLong(FirstShaftTag, pos.CompressBlockPos());
            held.SetTag(tag);
            return InteractionResult.Success;
        }

        if (start != pos && !BeltChain.CanBuild(level, start, pos))
            return InteractionResult.Fail;
        ForgetFirstShaft(held);
        if (start == pos)
            return InteractionResult.Success;
        BeltChain.Build(level, start, pos);
        AndesiteAdvancements.Belt.AwardTo(player);
        held.Shrink(1);
        return InteractionResult.Success;
    }

    public override void InventoryTick(ItemInstance itemInstance, Level level, Entity entity, int slot, bool selected)
    {
        if (selected && level.IsClientSide && entity is Player player && player.IsLocalPlayer() &&
            GetFirstShaft(itemInstance) is { } first && BeltChain.IsShaft(level, first))
            BeltPreview.Show(level, player, first);
    }

    private static BlockPos? GetFirstShaft(ItemInstance held)
    {
        return held.Tag != null && held.Tag.Contains(FirstShaftTag)
            ? BlockPos.DecompressBlockPos(held.Tag.GetLong(FirstShaftTag))
            : null;
    }

    private static void ForgetFirstShaft(ItemInstance held)
    {
        if (held.Tag == null)
            return;
        held.Tag.Remove(FirstShaftTag);
        if (held.Tag.IsEmpty())
            held.SetTag(null);
    }
}

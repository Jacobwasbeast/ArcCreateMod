using System;
using ArcCreate.Settings.Server;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.DisplayLinks;

public sealed class DisplayLinkItem : BlockItem
{
    private const string TargetTag = "SelectedPos";
    private const string DimensionTag = "SelectedDim";

    public DisplayLinkItem(DisplayLinkBlock block) : base(block)
    {
    }

    internal static event Action<Player, string> Answered;

    internal static BlockPos? GetTarget(ItemInstance held)
    {
        return held.Tag != null && held.Tag.Contains(TargetTag)
            ? BlockPos.DecompressBlockPos(held.Tag.GetLong(TargetTag))
            : null;
    }

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        ItemInstance held = player.GetItemInHand(hand);
        BlockPos pos = hit.AsBlockPos;
        if (held.GetItem() is not DisplayLinkItem item ||
            level.GetBlockState(pos).GetBlock() is DisplayLinkBlock && !player.IsSneaking())
            return InteractionResult.Pass;
        int count = held.GetCount();
        InteractionResult result = item.UseOn(player, level, pos, hand, hit.Direction,
            (float)(hit.Location.X - pos.X), (float)(hit.Location.Y - pos.Y), (float)(hit.Location.Z - pos.Z), false);
        if (player.Abilities.Instabuild)
            held.SetCount(count);
        return result;
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (simulate)
            return InteractionResult.Success;
        ItemInstance held = player.GetItemInHand(hand);
        if (GetTarget(held) is not { } target)
        {
            Select(level, pos, held);
            Answer(player, level, "set");
            return InteractionResult.Success;
        }

        if (player.IsSneaking())
        {
            Forget(level, held);
            Answer(player, level, "clear");
            return InteractionResult.Success;
        }

        BlockPos placed = level.GetBlockState(pos).GetBlock().MayReplaceWithPlace(level, pos)
            ? pos
            : pos.Relative(direction);
        int range = LogisticsSettings.DisplayLinkRange.Value;
        if (target.DistSqr(placed) >= range * range || held.Tag.GetInt(DimensionTag) != GetDimension(level))
        {
            Answer(player, level, "too_far");
            return InteractionResult.Fail;
        }

        InteractionResult result =
            base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, false);
        if (result != InteractionResult.Success)
            return result;
        if (!level.IsClientSide && level.GetBlockEntity(placed) is DisplayLinkBlockEntity link)
            link.Aim(target);
        Forget(level, held);
        Answer(player, level, "success");
        return result;
    }

    private static int GetDimension(Level level) => level.Dimension.GetDimensionType().Id;

    private static void Answer(Player player, Level level, string answer)
    {
        if (level.IsClientSide)
            Answered?.Invoke(player, "create.display_link." + answer);
    }

    private static void Select(Level level, BlockPos pos, ItemInstance held)
    {
        if (level.IsClientSide)
            return;
        CompoundTag tag = held.Tag ?? new CompoundTag();
        tag.PutLong(TargetTag, pos.CompressBlockPos());
        tag.PutInt(DimensionTag, GetDimension(level));
        held.SetTag(tag);
    }

    private static void Forget(Level level, ItemInstance held)
    {
        if (level.IsClientSide || held.Tag == null)
            return;
        held.Tag.Remove(TargetTag);
        held.Tag.Remove(DimensionTag);
        if (held.Tag.IsEmpty())
            held.SetTag(null);
    }
}

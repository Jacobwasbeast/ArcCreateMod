using System;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcCreate.Equipment.Clipboards;

public sealed class ClipboardItem : BlockItem
{
    private const int MenuPause = 10;

    public ClipboardItem(ClipboardBlock block) : base(block)
    {
    }

    internal static event Action<Player, ItemInstance> Opening;

    internal static ItemInstance Make(ClipboardBlockEntity clipboard, ClipboardBlock block)
    {
        var item = new ItemInstance(block);
        ClipboardContent.Put(item, clipboard.Content);
        if (clipboard.CustomName.Length > 0)
            item.SetHoverName(clipboard.CustomName);
        return item;
    }

    internal static void Unpack(ItemInstance item, ClipboardBlockEntity clipboard)
    {
        if (item.HasCustomHoverName())
            clipboard.CustomName = item.GetHoverName();
        clipboard.Write(ClipboardContent.Of(item), null);
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (player.IsSneaking())
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        if (hand != InteractionHand.MainHand)
            return InteractionResult.Pass;
        if (!simulate)
            Open(level, player, player.GetItemInHand(hand));
        return InteractionResult.Success;
    }

    public override bool TestUse(Level level, Player player, InteractionHand hand)
    {
        return hand == InteractionHand.MainHand;
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (hand != InteractionHand.MainHand)
            return new InteractionResultHolder(InteractionResult.Pass, held);
        Open(level, player, held);
        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData)
    {
        return tooltipData.Player.IsSneaking() ? base.GetUseTooltip(tooltipData) : StringId.TooltipsOpen;
    }

    private void Open(Level level, Player player, ItemInstance held)
    {
        player.Field0x738.AddCooldown(this, MenuPause);
        if (level.IsClientSide)
        {
            Opening?.Invoke(player, held);
            return;
        }

        ClipboardContent content = ClipboardContent.Of(held) ?? new ClipboardContent();
        content.Kind = ClipboardKind.Editing;
        ClipboardContent.Put(held, content);
    }
}

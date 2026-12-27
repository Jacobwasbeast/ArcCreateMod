using System.Collections.Generic;
using System.Globalization;
using ArcCreate.Notices;
using ArcCreate.Packages.Orders;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Packs;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Stock.Shops;

public sealed class ShoppingListItem : Item
{
    private const string KeyPrefix = "create.table_cloth.";
    private const string DiscardPrompt = "tooltip.arccreate.shop_discard";

    public ShoppingListItem()
    {
        SetMaxStackSize(1);
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (!Discards(player, hand))
            return InteractionResult.Pass;
        return simulate ? InteractionResult.Success : Use(level, player, hand).Result;
    }

    public override bool TestUse(Level level, Player player, InteractionHand hand) => Discards(player, hand);

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!Discards(player, hand))
            return new InteractionResultHolder(InteractionResult.Pass, held);
        PlayerNotice.Tell(player, KeyPrefix + "shopping_list_discarded");
        if (!level.IsClientSide)
            StockSounds.Play(level, player.GetCommandSenderBlockPosition(), SoundEvents.BookPageTurn);
        player.SetItemInHand(hand, ItemInstance.Empty);
        return new InteractionResultHolder(InteractionResult.Success, ItemInstance.Empty);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData)
    {
        return Discards(tooltipData.Player, InteractionHand.MainHand) ? DiscardPrompt : null;
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        base.AppendHoverText(itemInstance, player, lines, advanced);
        if (player?.Level is { } level && ShoppingList.Read(itemInstance) is { } list)
        {
            AddItems(lines, list.SumGoods(level), MinecraftColour.HTMLColor7);
            AddLine(lines, "", MinecraftColour.Notset);
            AddLine(lines, L10N.GetString(KeyPrefix + "total_cost"), MinecraftColour.HTMLColor6);
            AddItems(lines, list.SumCosts(level), MinecraftColour.HTMLColorE);
        }

        AddLine(lines, L10N.GetString(KeyPrefix + "hand_to_shop_keeper"), MinecraftColour.HTMLColor7);
        AddLine(lines, L10N.GetString(KeyPrefix + "sneak_click_discard"), MinecraftColour.HTMLColor8);
    }

    private static bool Discards(Player player, InteractionHand hand)
    {
        return hand == InteractionHand.MainHand && player.IsSneaking();
    }

    private static void AddItems(List<HtmlString> lines, ItemSummary items, MinecraftColour colour)
    {
        foreach (CountedItem item in items.ByCount)
            AddLine(lines, item.Stack.GetHoverName() + " x" + item.Count.ToString(CultureInfo.InvariantCulture),
                colour);
    }

    private static void AddLine(List<HtmlString> lines, string text, MinecraftColour colour)
    {
        lines.Add(new HtmlString("", colour, false, false, 0) { Text = text });
    }
}

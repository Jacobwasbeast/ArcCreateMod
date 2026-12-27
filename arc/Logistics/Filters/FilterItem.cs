using System.Collections.Generic;
using Arc.Api.ScreenHandler;
using ArcCreate.Logistics.Filters.Menus;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Packs;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Logistics.Filters;

internal abstract class FilterItem : Item, ICopyable
{
    private const string EditPrompt = "tooltip.arccreate.edit_filter";
    private const string EntryMark = "- ";
    private const string MoreEntries = "- ...";
    private const int ShownEntries = 4;

    internal abstract string SettingsTag { get; }

    public bool IsSet(ItemInstance filter) => filter.HasTag() && filter.Tag.Contains(SettingsTag);

    internal abstract FilterTest MakeTest(ItemInstance filter);

    internal abstract FilterMenu MakeMenu(Inventory inventory, ItemInstance filter);

    protected abstract string GetModeKey(ItemInstance filter);

    protected abstract void FindEntries(ItemInstance filter, List<string> entries);

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        return simulate && Opens(player, hand) ? InteractionResult.Success : Use(level, player, hand).Result;
    }

    public override bool TestUse(Level level, Player player, InteractionHand hand) => Opens(player, hand);

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance filter = player.GetItemInHand(hand);
        if (!Opens(player, hand))
            return new InteractionResultHolder(InteractionResult.Pass, filter);
        if (player is ServerPlayer { Connection: not null } server)
            server.OpenHandledScreen(new FilterOpening(this, filter));
        return new InteractionResultHolder(InteractionResult.Success, filter);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData)
    {
        return Opens(tooltipData.Player, InteractionHand.MainHand) ? EditPrompt : null;
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        base.AppendHoverText(itemInstance, player, lines, advanced);
        var entries = new List<string>();
        FindEntries(itemInstance, entries);
        if (entries.Count == 0)
            return;
        AddLine(lines, "", MinecraftColour.Notset);
        AddLine(lines, L10N.GetString(GetModeKey(itemInstance)), MinecraftColour.HTMLColor6);
        for (int i = 0; i < entries.Count && i < ShownEntries; i++)
            AddLine(lines, EntryMark + entries[i], MinecraftColour.HTMLColor7);
        if (entries.Count > ShownEntries)
            AddLine(lines, MoreEntries, MinecraftColour.HTMLColor8);
    }

    private static bool Opens(Player player, InteractionHand hand)
    {
        return hand == InteractionHand.MainHand && !player.IsSneaking();
    }

    private static void AddLine(List<HtmlString> lines, string text, MinecraftColour colour)
    {
        lines.Add(new HtmlString("", colour, false, false, 0) { Text = text });
    }
}

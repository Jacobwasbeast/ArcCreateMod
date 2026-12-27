using System.Collections.Generic;
using ArcCreate.Logistics.Filters;
using ArcCreate.Trains.Schedules.Instructions;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcCreate.Trains.Schedules;

public sealed class ScheduleItem : Item, ICopyable
{
    private const string EditPrompt = "tooltip.arccreate.edit_schedule";
    private const string ScheduleTag = "Schedule";
    private const string StopMark = "> ";
    private const string NextMark = "-> ";
    private const string MoreMark = "> ...";
    private const int ShownStops = 8;

    public bool IsSet(ItemInstance item) => item.HasTag() && item.Tag.Contains(ScheduleTag);

    internal static Schedule Read(ItemInstance item)
    {
        return item.GetItem() is ScheduleItem schedule && schedule.IsSet(item)
            ? Schedule.Load(item.Tag.GetCompound(ScheduleTag))
            : null;
    }

    internal static void Write(ItemInstance item, Schedule schedule)
    {
        CompoundTag tag = item.Tag ?? new CompoundTag();
        if (schedule.Steps.Count == 0)
            tag.Remove(ScheduleTag);
        else
            tag.Put(ScheduleTag, schedule.Save());
        item.SetTag(tag.IsEmpty() ? null : tag);
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        return simulate && Opens(player, hand) ? InteractionResult.Success : Use(level, player, hand).Result;
    }

    public override bool TestUse(Level level, Player player, InteractionHand hand) => Opens(player, hand);

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!Opens(player, hand))
            return new InteractionResultHolder(InteractionResult.Pass, held);
        SchedulePackets.Open(player);
        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData)
    {
        return Opens(tooltipData.Player, InteractionHand.MainHand) ? EditPrompt : null;
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        base.AppendHoverText(itemInstance, player, lines, advanced);
        if (Read(itemInstance) is not { } schedule)
            return;
        int shown = 0;
        for (int i = 0; i < schedule.Steps.Count; i++)
        {
            if (schedule.Steps[i].Instruction is not TravelInstruction travel)
                continue;
            if (shown++ == ShownStops)
            {
                AddLine(lines, MoreMark, MinecraftColour.HTMLColor8);
                return;
            }

            bool isNext = i == schedule.Progress && schedule.Steps.Count > 1;
            AddLine(lines, (isNext ? NextMark : StopMark) + travel.Station,
                isNext ? MinecraftColour.HTMLColorE : MinecraftColour.HTMLColor6);
        }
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

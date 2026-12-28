using System;
using System.Collections.Generic;
using ArcCreate.Trains.Schedules;
using ArcCreate.Trains.Schedules.Conditions;
using ConsolesForever.Client;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Schedules;

internal sealed class SchedulePage
{
    internal const int None = -1;
    private const string KeyPrefix = "arccreate.schedule.";
    private const string AddMark = "+";
    private const float LabelRoom = 30.0f;
    private const float Gap = 2.0f;
    private const float AddWidth = 18.0f;
    private const float Padding = 6.0f;

    private readonly List<ScheduleChip> _chips = new();
    private readonly List<ScheduleLine> _lines = new();
    private float _width;
    private float _used;

    internal IReadOnlyList<ScheduleChip> Chips => _chips;
    internal IReadOnlyList<ScheduleLine> Lines => _lines;

    internal int Find(ChipKind kind, PartPlace place)
    {
        for (int i = 0; i < _chips.Count; i++)
            if (_chips[i].Kind == kind && _chips[i].Place == place)
                return i;
        return None;
    }

    internal void Write(Schedule schedule, float width)
    {
        _chips.Clear();
        _lines.Clear();
        _width = width;
        for (int i = 0; i < schedule.Steps.Count; i++)
        {
            ScheduleStep step = schedule.Steps[i];
            Start(i, step.Instruction.HasWait ? StripPiece.Travel : StripPiece.Act, "");
            Add(ChipKind.Step, new PartPlace(i), width, step.Instruction.Summary, step.Instruction.Icon);
            if (step.Instruction.HasWait)
                WriteWaits(i, step);
        }

        int count = schedule.Steps.Count;
        Start(count, StripPiece.End, "");
        Add(ChipKind.AddStep, new PartPlace(count), width, L10N.GetString(KeyPrefix + "add_stop"), ItemInstance.Empty);
    }

    private void WriteWaits(int index, ScheduleStep step)
    {
        for (int i = 0; i < step.Waits.Count; i++)
        {
            Start(index, i == 0 ? StripPiece.Wait : StripPiece.Dots,
                L10N.GetString(KeyPrefix + (i == 0 ? "when" : "or")));
            for (int j = 0; j < step.Waits[i].Count; j++)
            {
                WaitCondition condition = step.Waits[i][j];
                Add(ChipKind.Condition, new PartPlace(index, i, j), Measure(condition), condition.Summary,
                    condition.Icon);
            }

            Add(ChipKind.AddCondition, new PartPlace(index, i, step.Waits[i].Count), AddWidth, AddMark,
                ItemInstance.Empty);
        }

        string more = L10N.GetString(KeyPrefix + "add_or");
        Add(ChipKind.AddWait, new PartPlace(index, step.Waits.Count, 0), MeasureText(more) + Padding * 2.0f, more,
            ItemInstance.Empty);
    }

    private float Measure(WaitCondition condition)
    {
        float icon = condition.Icon.IsEmpty() ? 0.0f : ChipPainter.IconRoom;
        return Math.Min(MeasureText(condition.Summary) + Padding * 2.0f + icon, _width - LabelRoom);
    }

    private static int MeasureText(string text) => Minecraft.GetInstance().Font.Width(text);

    private void Start(int step, StripPiece piece, string label)
    {
        _lines.Add(new ScheduleLine(step, piece, label));
        _used = label.Length == 0 ? 0.0f : LabelRoom;
    }

    private void Add(ChipKind kind, PartPlace place, float width, string label, ItemInstance icon)
    {
        if (_used > 0.0f && _used + width > _width)
        {
            Start(place.Step, StripPiece.Dots, "");
            _used = LabelRoom;
        }

        _chips.Add(new ScheduleChip(kind, place, _lines.Count - 1, _used, width, label, icon));
        _used += width + Gap;
    }
}

using ConsolesForever.Items;

namespace ArcCreate.Screens.Schedules;

internal readonly record struct ScheduleChip(ChipKind Kind, PartPlace Place, int Line, float X, float Width,
    string Label, ItemInstance Icon);

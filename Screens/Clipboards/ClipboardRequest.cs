using ArcCreate.Equipment.Clipboards;
using ConsolesForever.Core;

namespace ArcCreate.Screens.Clipboards;

internal sealed record ClipboardRequest(ClipboardContent Content, int Slot, BlockPos? Pos);

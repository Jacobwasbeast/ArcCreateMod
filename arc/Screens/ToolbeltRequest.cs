using System.Collections.Generic;
using ArcCreate.Equipment.Toolboxes;

namespace ArcCreate.Screens;

internal sealed record ToolbeltRequest(List<ToolboxBlockEntity> Toolboxes, ToolboxBlockEntity Linked, bool IsLost);

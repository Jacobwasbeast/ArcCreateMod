using ConsolesForever.Entities.Players;

namespace ArcCreate.Equipment.Toolboxes;

internal readonly record struct ToolboxUser(Player Player, int Compartment, int HotbarSlot);

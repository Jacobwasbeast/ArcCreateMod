using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Logistics.Ejectors;

internal static class EjectorInput
{
    internal static Action<Player, BlockPos> TargetChosen { get; set; }
    internal static Func<Entity, bool> IsLocalPlayer { get; set; }
    internal static Action<Entity, BlockPos> SteppedOn { get; set; }
}

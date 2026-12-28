using System;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Trains.Driving;

internal static class ThrottleInput
{
    internal static Func<Player, int, bool> Scrolled { get; set; }
    internal static Func<Player, int, bool> Selected { get; set; }
}

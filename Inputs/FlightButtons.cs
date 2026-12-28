using ConsolesForever.Client.Players;
using ConsolesForever.Platform;

namespace ArcCreate.Inputs;

internal static class FlightButtons
{
    /// <summary>A flying player steers with the directional pad on a controller.</summary>
    internal static bool AreUsedBy(LocalPlayer player)
    {
        return player.Abilities.Flying && !C4JInput.Instance.UsesKeyboard(player.UserIndex);
    }
}

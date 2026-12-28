using ConsolesForever.Client.Players;
using ConsolesForever.Entities.Players;
using ConsolesForever.Platform;

namespace ArcCreate.Trains.Driving;

internal static class ThrottleControl
{
    private const float Slots = 9.0f;

    internal static void Register()
    {
        ThrottleInput.Scrolled = Scroll;
        ThrottleInput.Selected = Select;
    }

    private static bool Scroll(Player player, int direction)
    {
        if (Find(player) is not { } session)
            return false;
        bool isLeftUp = C4JInput.Instance.UsesKeyboard(((LocalPlayer)player).UserIndex);
        session.Scroll(direction > 0 == isLeftUp ? 1 : -1);
        return true;
    }

    private static bool Select(Player player, int slot)
    {
        if (Find(player) is not { } session || !C4JInput.Instance.UsesTouch(((LocalPlayer)player).UserIndex))
            return false;
        session.Choose((slot + 1) / Slots);
        return true;
    }

    private static DriveSession Find(Player player)
    {
        return player is LocalPlayer { UserIndex: >= 0 } local && DriveSession.Of(local) is { IsDriving: true } session
            ? session
            : null;
    }
}

using ArcCreate.Ponder.Scenes;

namespace ArcCreate.Ponder;

internal static class PonderScenes
{
    internal static void Register()
    {
        PonderBook.For("shaft").Add("shaft/relay", KineticsScenes.ShaftAsRelay);
    }
}

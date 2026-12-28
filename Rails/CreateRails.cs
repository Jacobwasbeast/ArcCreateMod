using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Rails;

internal static class CreateRails
{
    private const float RailHardness = 0.7f;

    internal static ControllerRailBlock Controller { get; private set; }

    internal static void Register()
    {
        Controller = CreateRegistry.AddBlock("controller_rail", SoundType.Metal, new ControllerRailBlock(),
            RailHardness, RailHardness);
        CreateRegistry.AddItem("controller_rail", new BlockItem(Controller));
    }
}

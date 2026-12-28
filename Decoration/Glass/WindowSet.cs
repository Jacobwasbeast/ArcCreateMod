using ConsolesForever.Blocks;

namespace ArcCreate.Decoration.Glass;

internal sealed class WindowSet
{
    internal WindowSet(string name, MaterialColor color, bool isTinted)
    {
        Name = name;
        Window = BuildingBlocks.Add(name, new WindowBlock(isTinted), CreateGlass.MakeSettings(Blocks.Glass, color));
        Pane = CreateGlass.AddPane(name, isTinted, color);
    }

    internal string Name { get; }
    internal WindowBlock Window { get; }
    internal WindowPaneBlock Pane { get; }
}

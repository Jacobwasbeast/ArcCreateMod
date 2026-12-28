using ArcCreate.Schematics.Templates;

namespace ArcCreate.Schematics.Files;

internal sealed class KeptSchematic
{
    internal KeptSchematic(SchematicLoad load)
    {
        Load = load;
    }

    internal SchematicLoad Load { get; }
    internal int LastUse { get; set; }
}

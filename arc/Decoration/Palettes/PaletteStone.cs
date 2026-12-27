using Arc.Api.ObjectBuilder;
using ConsolesForever.Blocks;

namespace ArcCreate.Decoration.Palettes;

internal sealed class PaletteStone
{
    internal PaletteStone(string name, ArcBlockSettings settings)
    {
        Name = name;
        AddFamily("cut_" + name, "cut_" + name, settings);
        AddFamily("polished_cut_" + name, "polished_cut_" + name, settings);
        AddFamily("cut_" + name + "_bricks", "cut_" + name + "_brick", settings);
        AddFamily("small_" + name + "_bricks", "small_" + name + "_brick", settings);
        Layered = BuildingBlocks.Add("layered_" + name, new Block(settings.GetMaterial()), settings);
        Pillar = BuildingBlocks.Add(name + "_pillar", new JoinedPillarBlock(settings.GetMaterial()), settings);
    }

    internal string Name { get; }
    internal Block Layered { get; }
    internal JoinedPillarBlock Pillar { get; }

    private static void AddFamily(string name, string part, ArcBlockSettings settings)
    {
        Block full = BuildingBlocks.Add(name, new Block(settings.GetMaterial()), settings);
        BuildingBlocks.AddStairs(part + "_stairs", full, settings);
        BuildingBlocks.AddSlab(part + "_slab", full, settings);
        BuildingBlocks.AddWall(part + "_wall", full, settings);
    }
}

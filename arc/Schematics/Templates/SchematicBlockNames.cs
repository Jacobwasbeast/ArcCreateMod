using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Templates;

internal static class SchematicBlockNames
{
    private const string NameTag = "Name";
    private const int FirstNamedVersion = 1451;

    private static readonly Dictionary<string, string> s_renamed = new()
    {
        ["minecraft:short_grass"] = "minecraft:grass",
        ["minecraft:dirt_path"] = "minecraft:grass_path",
        ["minecraft:water_cauldron"] = "minecraft:cauldron",
        ["minecraft:lava_cauldron"] = "minecraft:cauldron",
        ["minecraft:powder_snow_cauldron"] = "minecraft:cauldron"
    };

    internal static BlockState Read(CompoundTag tag, int version)
    {
        if (version < FirstNamedVersion)
            return NbtUtils.ReadBlockState(tag);
        if (s_renamed.TryGetValue(tag.GetString(NameTag), out string name))
            tag.PutString(NameTag, name);
        return NbtUtils.ReadNamedBlockState(tag);
    }
}

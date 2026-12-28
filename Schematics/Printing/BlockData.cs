using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Blocks;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Printing;

internal static class BlockData
{
    internal delegate void Turning(CompoundTag data, SchematicPlacement placement);

    private static readonly string[] s_ownTags = { "id", "x", "y", "z", "keepPacked" };

    private static readonly string[] s_settings =
    {
        "ScrollValue", "Filter", "FilterAmount", "UpTo", "FrequencyFirst", "FrequencyLast", "Transmitter", "Bracket"
    };

    private static readonly Tag<Block> s_safe = TagRegistry.Block(new Identifier(CreateMod.Id, "safe_nbt"));
    private static readonly Dictionary<Block, string[]> s_kept = new();
    private static readonly Dictionary<Block, Turning> s_turnings = new();

    internal static void Keep(Block block, params string[] tags) => s_kept.Add(block, tags);

    internal static void Turn(Block block, Turning turning) => s_turnings.Add(block, turning);

    internal static CompoundTag Take(Block block, CompoundTag saved, SchematicPlacement placement)
    {
        CompoundTag taken;
        if (IsOwn(block))
        {
            taken = new CompoundTag();
            Copy(saved, taken, s_settings);
            if (s_kept.TryGetValue(block, out string[] tags))
                Copy(saved, taken, tags);
        }
        else if (s_safe.Contains(block))
        {
            taken = saved.Copy();
            foreach (string tag in s_ownTags)
                taken.Remove(tag);
        }
        else
        {
            return null;
        }

        if (s_turnings.TryGetValue(block, out Turning turning))
            turning(taken, placement);
        return taken;
    }

    internal static bool IsOwn(Block block) => Block.BlockRegistry.GetKey(block).NameSpace == CreateMod.Id;

    private static void Copy(CompoundTag from, CompoundTag to, string[] tags)
    {
        foreach (string tag in tags)
            if (from.Get(tag) is { } value)
                to.Put(tag, value.Copy());
    }
}

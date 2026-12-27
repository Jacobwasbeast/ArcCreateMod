using System;
using ArcCreate.Materials;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Belts;

public sealed class BeltCasing : IStringRepresentable
{
    private readonly string _name;
    private readonly Func<Block> _block;

    private BeltCasing(string name, Func<Block> block)
    {
        _name = name;
        _block = block;
    }

    internal static BeltCasing None { get; } = new("none", () => null);
    internal static BeltCasing Andesite { get; } = new("andesite", () => CreateMaterials.AndesiteCasing);
    internal static BeltCasing Brass { get; } = new("brass", () => CreateMaterials.BrassCasing);

    internal Block Block => _block();

    internal static BeltCasing Of(ItemInstance held)
    {
        if (held.GetItem() == Item.ByBlock(Andesite.Block))
            return Andesite;
        return held.GetItem() == Item.ByBlock(Brass.Block) ? Brass : None;
    }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}

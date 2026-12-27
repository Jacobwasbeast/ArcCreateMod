using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Materials;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;

namespace ArcCreate.Decoration.Cloths;

internal static class CreateCloths
{
    private const string Suffix = "_table_cloth";
    private const float CarpetHardness = 0.1f;
    private const float StoneHardness = 1.5f;
    private const float MetalHardness = 3.0f;
    private const float Resistance = 6.0f;

    internal static List<TableClothBlock> TableCloths { get; } = new();
    internal static BlockEntityType<TableClothBlockEntity> TableClothType { get; private set; }

    internal static void Register()
    {
        foreach (DyeColor color in DyeColor.ByBlockData)
            Add(color.GetJavaName(), Material.ClothDecoration,
                ArcBlockSettings.Of(Material.ClothDecoration, MaterialColor.GetDyeMaterial(color))
                    .Strength(CarpetHardness).Sounds(SoundType.Cloth));
        AddCover("andesite", Material.Stone, MaterialColor.Stone, StoneHardness, SoundType.Stone);
        AddCover("brass", Material.Metal, MaterialColor.TerracottaYellow, MetalHardness, SoundType.Metal);
        AddCover("copper", Material.Metal, MaterialColor.ColorOrange, MetalHardness, CreateSoundTypes.Copper);
        TableClothType = CreateRegistry.AddType("table_cloth", () => new TableClothBlockEntity(),
            TableCloths.ToArray());
    }

    private static void AddCover(string name, Material material, MaterialColor color, float hardness, SoundType sounds)
    {
        Add(name, material, ArcBlockSettings.Of(material, color).Strength(hardness, Resistance).Sounds(sounds)
            .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false));
    }

    private static void Add(string name, Material material, ArcBlockSettings settings)
    {
        var cloth = new TableClothBlock(material);
        CreateRegistry.AddBlock(name + Suffix, cloth, settings.NonOpaque());
        CreateRegistry.AddItem(name + Suffix, new BlockItem(cloth));
        TableCloths.Add(cloth);
    }
}

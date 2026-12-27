using Arc.Api.ItemGroups;
using Arc.Api.Util;
using ArcCreate.Decoration.Palettes;
using ArcCreate.Decoration.Strata;
using ConsolesForever.Items;

namespace ArcCreate.Decoration;

internal static class CreateDecoration
{
    internal static void Register()
    {
        CreatePalettes.Register();
        StrataGeneration.Register();
        ArcItemGroupBuilder.Create(new Identifier(CreateMod.Id, "palettes"))
            .Icon(() => new ItemInstance(CreatePalettes.Limestone))
            .AppendItems(stacks =>
            {
                foreach (Item item in CreateRegistry.BuildingItems)
                    stacks.Add(new ItemInstance(item));
            }).Build();
    }
}

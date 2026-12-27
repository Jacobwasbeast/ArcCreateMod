using Arc.Api.ItemGroups;
using Arc.Api.Util;
using ArcCreate.Decoration.Bells;
using ArcCreate.Decoration.Cardboard;
using ArcCreate.Decoration.Clocks;
using ArcCreate.Decoration.Cloths;
using ArcCreate.Decoration.Copper;
using ArcCreate.Decoration.Copycats;
using ArcCreate.Decoration.Displays;
using ArcCreate.Decoration.Doors;
using ArcCreate.Decoration.Glass;
using ArcCreate.Decoration.Metalwork;
using ArcCreate.Decoration.Palettes;
using ArcCreate.Decoration.Quartz;
using ArcCreate.Decoration.Seats;
using ArcCreate.Decoration.Strata;
using ConsolesForever.Items;

namespace ArcCreate.Decoration;

internal static class CreateDecoration
{
    internal static void Register()
    {
        CreateCloths.Register();
        CreateDisplays.Register();
        CreateBells.Register();
        CreateClocks.Register();
        CreateQuartz.RegisterLamp();
        CreateMetalwork.RegisterFrames();
        CreateCopycats.Register();
        CreateSeats.Register();
        CreateDoors.Register();
        CreateMetalwork.RegisterIron();
        CreateCardboard.Register();
        CreateQuartz.RegisterBlocks();
        CreateCopper.Register();
        CreateGlass.Register();
        CreatePalettes.Register();
        StrataGeneration.Register();
        ArcItemGroupBuilder.Create(new Identifier(CreateMod.Id, "palettes"))
            .Icon(() => new ItemInstance(CreateGlass.OrnateIron.Window))
            .AppendItems(stacks =>
            {
                foreach (Item item in CreateRegistry.BuildingItems)
                    stacks.Add(new ItemInstance(item));
            }).Build();
    }
}

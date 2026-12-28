using Arc.Api.BlockEntities;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Materials;
using ArcCreate.Relays.Encased;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Fluids.Pipes;

internal static class CreatePipes
{
    internal static GlassPipeBlock Glass { get; private set; }
    internal static EncasedPipeBlock Encased { get; private set; }
    internal static SmartPipeBlock Smart { get; private set; }
    internal static BlockEntityType<GlassPipeBlockEntity> GlassType { get; private set; }
    internal static BlockEntityType<SmartPipeBlockEntity> SmartType { get; private set; }

    internal static void Register()
    {
        PipeBlock pipe = CreateMod.Pipe;
        Glass = CreateRegistry.AddBlock("glass_fluid_pipe", SoundType.Metal, new GlassPipeBlock(pipe));
        GlassType = CreateRegistry.AddType("glass_fluid_pipe", () => new GlassPipeBlockEntity(), Glass);
        Encased = CreateRegistry.AddBlock("encased_fluid_pipe", SoundType.Metal, new EncasedPipeBlock(pipe));
        Encasings.Add(pipe, CreateMaterials.CopperCasing, Encased);
        Encasings.Add(Glass, CreateMaterials.CopperCasing, Encased);
        Smart = CreateRegistry.AddBlock("smart_fluid_pipe", SoundType.Metal, new SmartPipeBlock());
        SmartType = CreateRegistry.AddType("smart_fluid_pipe", () => new SmartPipeBlockEntity(), Smart);
        CreateRegistry.AddItem("smart_fluid_pipe", new BlockItem(Smart));
        var movement = new SixWayMovement();
        BlockMovement.Register(pipe, movement);
        BlockMovement.Register(Encased, movement);
    }
}

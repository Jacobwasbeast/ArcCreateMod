using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using Arc.Api.Transfer;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Controls;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Harvesters;
using ArcCreate.Ploughs;
using ArcCreate.Portable;
using ArcCreate.Rollers;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using static ArcCreate.CreateRegistry;

namespace ArcCreate;

internal static class CreateActors
{
    private const float Hardness = 1.5f;
    private const float CopperHardness = 3.0f;
    private const float Resistance = 6.0f;

    internal static HarvesterBlock Harvester { get; private set; }
    internal static RollerBlock Roller { get; private set; }
    internal static InterfaceBlock ItemInterface { get; private set; }
    internal static InterfaceBlock FluidInterface { get; private set; }
    internal static BlockEntityType<HarvesterBlockEntity> HarvesterType { get; private set; }
    internal static BlockEntityType<RollerBlockEntity> RollerType { get; private set; }
    internal static BlockEntityType<ItemInterfaceBlockEntity> ItemInterfaceType { get; private set; }
    internal static BlockEntityType<FluidInterfaceBlockEntity> FluidInterfaceType { get; private set; }
    internal static ControlsBlock Controls { get; private set; }
    internal static BlockEntityType<ControlsBlockEntity> ControlsType { get; private set; }

    internal static void Register()
    {
        Harvester = AddActor("mechanical_harvester", new HarvesterBlock(), MaterialColor.Metal,
            new HarvesterActor());
        AddItem("mechanical_harvester", new AttachedActorItem(Harvester));
        HarvesterType = AddType("mechanical_harvester", () => new HarvesterBlockEntity(), Harvester);
        PloughBlock plough = AddActor("mechanical_plough", new PloughBlock(), MaterialColor.ColorGrey,
            new PloughActor());
        AddItem("mechanical_plough", new AttachedActorItem(plough));
        Roller = AddActor("mechanical_roller", new RollerBlock(), MaterialColor.ColorGrey, new RollerActor());
        AddItem("mechanical_roller", new RollerItem(Roller));
        RollerType = AddType("mechanical_roller", () => new RollerBlockEntity(), Roller);
        BlockMovement.Register(Harvester, new AttachedMovement());
        BlockMovement.Register(plough, new AttachedMovement());
        BlockMovement.Register(Roller, new AttachedMovement { SupportsFront = true });
        RegisterInterfaces();
        Controls = AddActor("contraption_controls", new ControlsBlock(), MaterialColor.Podzol,
            new ControlsActor());
        AddItem("contraption_controls", new BlockItem(Controls));
        ControlsType = AddType("contraption_controls", () => new ControlsBlockEntity(), Controls);
        MovedInteraction.Register(Controls, new ControlsInteraction());
    }

    private static void RegisterInterfaces()
    {
        var actor = new InterfaceActor();
        ItemInterface = AddActor("portable_storage_interface", new InterfaceBlock(false), MaterialColor.Podzol, actor);
        FluidInterface = AddActor("portable_fluid_interface", new InterfaceBlock(true),
            MaterialColor.TerracottaSilver, actor, CopperHardness, SoundType.Metal);
        AddItem("portable_storage_interface", new BlockItem(ItemInterface));
        AddItem("portable_fluid_interface", new BlockItem(FluidInterface));
        ItemInterfaceType = AddType("portable_storage_interface", () => new ItemInterfaceBlockEntity(), ItemInterface);
        FluidInterfaceType =
            AddType("portable_fluid_interface", () => new FluidInterfaceBlockEntity(), FluidInterface);
        ItemStorage.Sided.RegisterForBlockEntity(ItemInterfaceType, (entity, side) => entity.Storage);
        FluidStorage.Sided.RegisterForBlockEntity(FluidInterfaceType, (entity, side) => entity.Storage);
        BlockMovement.Register(ItemInterface, new FrontedMovement());
    }

    private static T AddActor<T>(string name, T block, MaterialColor color, ActorBehaviour behaviour,
        float hardness = Hardness, SoundType sounds = null) where T : Block
    {
        AddBlock(name, block, ArcBlockSettings.Of(block.Material, color).Strength(hardness, Resistance)
            .Sounds(sounds ?? SoundType.Stone).NonOpaque().BreakByTool(ArcToolTags.Pickaxes)
            .BreakByTool(ArcToolTags.Axes).BreakByHand(false));
        ActorBehaviour.Register(block, behaviour);
        return block;
    }
}

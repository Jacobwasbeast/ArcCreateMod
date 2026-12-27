using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Harvesters;
using ArcCreate.Ploughs;
using ArcCreate.Rollers;
using ConsolesForever.Blocks;
using static ArcCreate.CreateRegistry;

namespace ArcCreate;

internal static class CreateActors
{
    private const float Hardness = 1.5f;
    private const float Resistance = 6.0f;

    internal static HarvesterBlock Harvester { get; private set; }
    internal static RollerBlock Roller { get; private set; }
    internal static BlockEntityType<HarvesterBlockEntity> HarvesterType { get; private set; }
    internal static BlockEntityType<RollerBlockEntity> RollerType { get; private set; }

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
    }

    private static T AddActor<T>(string name, T block, MaterialColor color, ActorBehaviour behaviour) where T : Block
    {
        AddBlock(name, block, ArcBlockSettings.Of(block.Material, color).Strength(Hardness, Resistance)
            .Sounds(SoundType.Stone).NonOpaque().BreakByTool(ArcToolTags.Pickaxes).BreakByTool(ArcToolTags.Axes)
            .BreakByHand(false));
        ActorBehaviour.Register(block, behaviour);
        return block;
    }
}

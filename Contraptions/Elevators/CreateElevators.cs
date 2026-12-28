using Arc.Api.BlockEntities;
using Arc.Api.Event.Lifecycle;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Contraptions.Elevators;

internal static class CreateElevators
{
    private const float PulleyImpact = 4.0f;
    private const float Hardness = 5.0f;
    private const float Resistance = 6.0f;

    internal static ElevatorContactBlock Contact { get; private set; }
    internal static BlockEntityType<ElevatorPulleyBlockEntity> PulleyType { get; private set; }
    internal static BlockEntityType<ElevatorContactBlockEntity> ContactType { get; private set; }

    internal static void Register()
    {
        ContraptionTypes.Register(ElevatorContraption.Id, () => new ElevatorContraption());
        ElevatorPulleyBlock pulley = CreateRegistry.AddBlock("elevator_pulley", SoundType.Metal,
            new ElevatorPulleyBlock { StressImpact = PulleyImpact }, Hardness, Resistance);
        CreateRegistry.AddItem("elevator_pulley", new KineticItem(pulley));
        PulleyType = CreateRegistry.AddType("elevator_pulley", () => new ElevatorPulleyBlockEntity(), pulley);
        BlockMovement.Register(pulley, new ElevatorPulleyMovement());
        Contact = CreateRegistry.AddBlock("elevator_contact", new ElevatorContactBlock(),
            ArcBlockSettings.Of(Material.Metal, MaterialColor.TerracottaYellow).Strength(Hardness, Resistance)
                .Sounds(SoundType.Metal).BreakByTool(ArcToolTags.Pickaxes).BreakByTool(ArcToolTags.Axes));
        CreateRegistry.AddUnlistedItem("elevator_contact", new BlockItem(Contact));
        ContactType = CreateRegistry.AddType("elevator_contact", () => new ElevatorContactBlockEntity(), Contact);
        ElevatorPackets.Register();
        ServerBlockEntityEvents.BlockEntityUnload.Register((entity, world) =>
        {
            if (entity is ElevatorContactBlockEntity contact)
                contact.Leave();
        });
        ServerWorldEvents.Unload.Register((server, world) => ElevatorColumns.Forget(world));
        ServerLifecycleEvents.ServerStopped.Register(server => ElevatorColumns.Clear());
    }
}

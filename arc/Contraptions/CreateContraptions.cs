using Arc.Api.BlockEntities;
using Arc.Api.Entity;
using Arc.Api.Event.Lifecycle;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using ArcCreate.Contraptions.Bearings;
using ArcCreate.Contraptions.Networking;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;

namespace ArcCreate.Contraptions;

internal static class CreateContraptions
{
    private const float BearingHardness = 2.0f;
    private const float BearingResistance = 3.0f;
    private const float BearingImpact = 4.0f;
    private const float WindmillCapacity = 512.0f;
    private const int TrackRange = 320;
    private const int UpdateRate = 40;

    internal static EntityType<ControlledContraptionEntity> ControlledType { get; private set; }
    internal static BlockEntityType<MechanicalBearingBlockEntity> MechanicalBearingType { get; private set; }
    internal static BlockEntityType<WindmillBearingBlockEntity> WindmillBearingType { get; private set; }

    internal static void Register()
    {
        ContraptionTypes.Register(BearingContraption.Id, () => new BearingContraption());
        ControlledType = Registry.Register(Registry.EntityTypes, CreateMod.Id + ":stationary_contraption",
            ArcEntityTypeBuilder.Create<ControlledContraptionEntity>(SpawnGroup.Misc,
                    (type, level) => new ControlledContraptionEntity(level))
                .Dimensions(EntityDimensions.Fixed(1.0f, 1.0f)).TrackRangeBlocks(TrackRange)
                .TrackedUpdateRate(UpdateRate).ForceTrackedVelocityUpdates(false).FireImmune().DisableSummon()
                .Build());
        var bearing = CreateRegistry.AddBlock("mechanical_bearing", SoundType.Wood,
            new MechanicalBearingBlock { StressImpact = BearingImpact }, BearingHardness, BearingResistance);
        var windmill = CreateRegistry.AddBlock("windmill_bearing", SoundType.Wood,
            new WindmillBearingBlock { StressCapacity = WindmillCapacity }, BearingHardness, BearingResistance);
        CreateRegistry.AddItem("mechanical_bearing", new KineticItem(bearing));
        CreateRegistry.AddItem("windmill_bearing", new KineticItem(windmill));
        MechanicalBearingType = CreateRegistry.AddType("mechanical_bearing",
            () => new MechanicalBearingBlockEntity(), bearing);
        WindmillBearingType = CreateRegistry.AddType("windmill_bearing", () => new WindmillBearingBlockEntity(),
            windmill);
        ContraptionPackets.Register();
        var world = new ContraptionWorld();
        ServerEntityEvents.EntityLoad.Register((entity, level) => world.Add(entity));
        ServerEntityEvents.EntityUnload.Register((entity, level) => world.Remove(entity));
        ServerTickEvents.EndWorldTick.Register(world.Tick);
        ServerWorldEvents.Unload.Register((server, level) =>
        {
            world.Forget(level);
            ContraptionLevel.Forget(level);
        });
    }
}

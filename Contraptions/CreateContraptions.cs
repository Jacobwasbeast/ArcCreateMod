using System;
using Arc.Api.BlockEntities;
using Arc.Api.Entity;
using Arc.Api.Event.Lifecycle;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using Arc.Api.Tool;
using ArcCreate.Contraptions.Bearings;
using ArcCreate.Contraptions.Chassis;
using ArcCreate.Contraptions.Elevators;
using ArcCreate.Contraptions.Gantries;
using ArcCreate.Contraptions.Glue;
using ArcCreate.Contraptions.Mounted;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Contraptions.Networking;
using ArcCreate.Contraptions.Pistons;
using ArcCreate.Contraptions.Pulleys;
using ArcCreate.Contraptions.Stabilizing;
using ArcCreate.Contraptions.Sails;
using ArcCreate.Contraptions.Stickers;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions;

internal static class CreateContraptions
{
    private const float BearingHardness = 2.0f;
    private const float BearingResistance = 3.0f;
    private const float BearingImpact = 4.0f;
    private const float WindmillCapacity = 512.0f;
    private const float PistonImpact = 4.0f;
    private const float PulleyImpact = 4.0f;
    private const float PoleHardness = 1.5f;
    private const float SailHardness = 2.0f;
    private const int TrackRange = 320;
    private const int UpdateRate = 40;

    private static readonly SailBlock[] s_sails = new SailBlock[DyeColor.ByBlockData.Length + 1];

    internal static MechanicalBearingBlock MechanicalBearing { get; private set; }
    internal static EntityType<ControlledContraptionEntity> ControlledType { get; private set; }
    internal static EntityType<GantryContraptionEntity> GantryType { get; private set; }
    internal static BlockEntityType<MechanicalBearingBlockEntity> MechanicalBearingType { get; private set; }
    internal static BlockEntityType<WindmillBearingBlockEntity> WindmillBearingType { get; private set; }
    internal static BlockEntityType<ClockworkBearingBlockEntity> ClockworkBearingType { get; private set; }
    internal static BlockEntityType<MechanicalPistonBlockEntity> PistonType { get; private set; }
    internal static BlockEntityType<RopePulleyBlockEntity> RopePulleyType { get; private set; }
    internal static BlockEntityType<GantryShaftBlockEntity> GantryShaftType { get; private set; }
    internal static BlockEntityType<GantryCarriageBlockEntity> GantryCarriageType { get; private set; }
    internal static BlockEntityType<StickerBlockEntity> StickerType { get; private set; }
    internal static RopeBlock Rope { get; private set; }
    internal static RopeBlock PulleyMagnet { get; private set; }
    internal static PistonPoleBlock PistonPole { get; private set; }
    internal static PistonHeadBlock PistonHead { get; private set; }

    internal static void Register()
    {
        ContraptionTypes.Register(BearingContraption.Id, () => new BearingContraption());
        ControlledType = AddMover("stationary_contraption", level => new ControlledContraptionEntity(level));
        MechanicalBearing = CreateRegistry.AddBlock("mechanical_bearing", SoundType.Wood,
            new MechanicalBearingBlock { StressImpact = BearingImpact }, BearingHardness, BearingResistance);
        var windmill = CreateRegistry.AddBlock("windmill_bearing", SoundType.Wood,
            new WindmillBearingBlock { StressCapacity = WindmillCapacity }, BearingHardness, BearingResistance);
        CreateRegistry.AddItem("mechanical_bearing", new KineticItem(MechanicalBearing));
        CreateRegistry.AddItem("windmill_bearing", new KineticItem(windmill));
        MechanicalBearingType = CreateRegistry.AddType("mechanical_bearing",
            () => new MechanicalBearingBlockEntity(), MechanicalBearing);
        WindmillBearingType = CreateRegistry.AddType("windmill_bearing", () => new WindmillBearingBlockEntity(),
            windmill);
        CreateStabilizing.Register(MechanicalBearing);
        BlockMovement.Register(windmill, new WindmillMovement());
        RegisterClockwork();
        RegisterPistons();
        RegisterPulley();
        CreateElevators.Register();
        RegisterGantry();
        RegisterSails();
        CreateMounted.Register();
        CreateChassis.Register();
        CreateGlue.Register();
        RegisterSticker();
        ContraptionPackets.Register();
        RiderPackets.Register();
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

    internal static SailBlock FindSail(DyeColor color)
    {
        return s_sails[color == null ? s_sails.Length - 1 : Array.IndexOf(DyeColor.ByBlockData, color)];
    }

    internal static EntityType<T> AddMover<T>(string name, Func<Level, T> create) where T : ContraptionEntity
    {
        return Registry.Register(Registry.EntityTypes, CreateMod.Id + ":" + name,
            ArcEntityTypeBuilder.Create<T>(SpawnGroup.Misc, (type, level) => create(level))
                .Dimensions(EntityDimensions.Fixed(1.0f, 1.0f)).TrackRangeBlocks(TrackRange)
                .TrackedUpdateRate(UpdateRate).ForceTrackedVelocityUpdates(false).FireImmune().DisableSummon()
                .Build());
    }

    private static void RegisterClockwork()
    {
        ContraptionTypes.Register(ClockworkContraption.Id, () => new ClockworkContraption());
        ClockworkBearingBlock bearing = CreateRegistry.AddBlock("clockwork_bearing", SoundType.Wood,
            new ClockworkBearingBlock { StressImpact = BearingImpact }, BearingHardness, BearingResistance);
        CreateRegistry.AddItem("clockwork_bearing", new KineticItem(bearing));
        ClockworkBearingType = CreateRegistry.AddType("clockwork_bearing", () => new ClockworkBearingBlockEntity(),
            bearing);
        BlockMovement.Register(bearing, new BearingMovement());
    }

    private static void RegisterPistons()
    {
        ContraptionTypes.Register(PistonContraption.Id, () => new PistonContraption());
        MechanicalPistonBlock sticky = CreateRegistry.AddBlock("sticky_mechanical_piston", SoundType.Stone,
            new MechanicalPistonBlock(null) { StressImpact = PistonImpact });
        MechanicalPistonBlock normal = CreateRegistry.AddBlock("mechanical_piston", SoundType.Stone,
            new MechanicalPistonBlock(sticky) { StressImpact = PistonImpact });
        CreateRegistry.AddItem("mechanical_piston", new KineticItem(normal));
        CreateRegistry.AddItem("sticky_mechanical_piston", new KineticItem(sticky));
        PistonPole = CreateRegistry.AddBlock("piston_extension_pole", SoundType.Scaffolding, new PistonPoleBlock(),
            PoleHardness, PoleHardness);
        CreateRegistry.AddItem("piston_extension_pole",
            new PoleItem(PistonPole, state => PistonPoleBlock.FacingOf(state).Axis));
        PistonHead = CreateRegistry.AddBlock("mechanical_piston_head", SoundType.Stone,
            new PistonHeadBlock(PistonPole), PoleHardness, PoleHardness);
        PistonType = CreateRegistry.AddType("mechanical_piston", () => new MechanicalPistonBlockEntity(), normal,
            sticky);
        var parts = new PistonPartMovement();
        BlockMovement.Register(PistonPole, parts);
        BlockMovement.Register(PistonHead, parts);
        var pistons = new PistonMovement();
        BlockMovement.Register(normal, pistons);
        BlockMovement.Register(sticky, pistons);
    }

    private static void RegisterPulley()
    {
        ContraptionTypes.Register(PulleyContraption.Id, () => new PulleyContraption());
        RopePulleyBlock pulley = CreateRegistry.AddBlock("rope_pulley", SoundType.Stone,
            new RopePulleyBlock { StressImpact = PulleyImpact });
        CreateRegistry.AddItem("rope_pulley", new KineticItem(pulley));
        Rope = CreateRegistry.AddBlock("rope", SoundType.Cloth,
            new RopeBlock(pulley, new BoxShape((6, 0, 6, 10, 16, 10)), false), 0.0f, 0.0f);
        PulleyMagnet = CreateRegistry.AddBlock("pulley_magnet", SoundType.Stone,
            new RopeBlock(pulley, new BoxShape((3, -3, 3, 13, 2, 13), (6, 0, 6, 10, 16, 10)), true));
        RopePulleyType = CreateRegistry.AddType("rope_pulley", () => new RopePulleyBlockEntity(), pulley);
        BlockMovement.Register(pulley, new PulleyMovement());
    }

    private static void RegisterGantry()
    {
        ContraptionTypes.Register(GantryContraption.Id, () => new GantryContraption());
        GantryType = AddMover("gantry_contraption", level => new GantryContraptionEntity(level));
        GantryShaftBlock shaft = CreateRegistry.AddBlock("gantry_shaft", SoundType.Stone, new GantryShaftBlock());
        CreateRegistry.AddItem("gantry_shaft", new PoleItem(shaft, shaft.GetRotationAxis));
        GantryShaftType = CreateRegistry.AddType("gantry_shaft", () => new GantryShaftBlockEntity(), shaft);
        GantryCarriageBlock carriage = CreateRegistry.AddBlock("gantry_carriage", SoundType.Stone,
            new GantryCarriageBlock());
        CreateRegistry.AddItem("gantry_carriage", new KineticItem(carriage));
        GantryCarriageType = CreateRegistry.AddType("gantry_pinion", () => new GantryCarriageBlockEntity(),
            carriage);
        BlockMovement.Register(shaft, new GantryShaftMovement());
        BlockMovement.Register(carriage, new GantryCarriageMovement());
    }

    private static void RegisterSticker()
    {
        StickerBlock sticker = CreateRegistry.AddBlock("sticker", SoundType.Stone, new StickerBlock());
        CreateRegistry.AddItem("sticker", new BlockItem(sticker));
        StickerType = CreateRegistry.AddType("sticker", () => new StickerBlockEntity(), sticker);
        BlockMovement.Register(sticker, new StickerMovement());
    }

    private static void RegisterSails()
    {
        var movement = new SailMovement();
        for (int i = 0; i < s_sails.Length; i++)
        {
            DyeColor color = i < DyeColor.ByBlockData.Length ? DyeColor.ByBlockData[i] : null;
            MaterialColor shown = color == null ? MaterialColor.Dirt : MaterialColor.GetDyeMaterial(color);
            var sail = new SailBlock(color);
            s_sails[i] = CreateRegistry.AddBlock(sail.Name, sail,
                ArcBlockSettings.Of(Material.Wood, shown).Strength(SailHardness, BearingResistance)
                    .Sounds(SoundType.Scaffolding).NonOpaque().BreakByTool(ArcToolTags.Axes));
            BlockMovement.Register(sail, movement);
        }

        foreach (SailBlock sail in new[] { FindSail(null), FindSail(DyeColor.White) })
            CreateRegistry.AddItem(sail.Name, new SailItem(sail));
    }
}

using ArcCreate.Decoration;
using Arc.Api.BlockEntities;
using Arc.Api.Event.Player;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Redstone.Contacts;
using ArcCreate.Redstone.Controllers;
using ArcCreate.Redstone.Detectors;
using ArcCreate.Redstone.Diodes;
using ArcCreate.Redstone.DisplayLinks;
using ArcCreate.Redstone.Levers;
using ArcCreate.Redstone.Links;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Redstone;

internal static class CreateRedstone
{
    private const float StoneHardness = 1.5f;
    private const float StoneResistance = 6.0f;
    private const float LeverHardness = 0.5f;

    internal static ContactBlock Contact { get; private set; }
    internal static AnalogLeverBlock AnalogLever { get; private set; }
    internal static BlockEntityType<AnalogLeverBlockEntity> AnalogLeverType { get; private set; }
    internal static BlockEntityType<PulseRepeaterBlockEntity> PulseRepeaterType { get; private set; }
    internal static BlockEntityType<PulseExtenderBlockEntity> PulseExtenderType { get; private set; }
    internal static BlockEntityType<PulseTimerBlockEntity> PulseTimerType { get; private set; }

    internal static void Register()
    {
        RegisterContact();
        RegisterLever();
        AddGate("powered_latch", new PoweredLatchBlock());
        AddGate("powered_toggle_latch", new ToggleLatchBlock());
        PulseRepeaterType = AddPulse("pulse_repeater", () => new PulseRepeaterBlockEntity());
        PulseExtenderType = AddPulse("pulse_extender", () => new PulseExtenderBlockEntity());
        PulseTimerType = AddPulse("pulse_timer", () => new PulseTimerBlockEntity());
        CreateLinks.Register();
        CreateControllers.Register();
        CreateDetectors.Register();
        CreateDisplayLinks.Register();
    }

    private static void RegisterContact()
    {
        Contact = Add("redstone_contact", new ContactBlock(),
            ArcBlockSettings.Of(Material.Stone, MaterialColor.ColorGrey).Strength(StoneHardness, StoneResistance)
                .Sounds(SoundType.Stone).BreakByTool(ArcToolTags.Pickaxes).BreakByTool(ArcToolTags.Axes));
        BlockMovement.Register(Contact, new ContactMovement());
        ActorBehaviour.Register(Contact, new ContactActor(Contact));
    }

    private static void RegisterLever()
    {
        AnalogLever = Add("analog_lever", new AnalogLeverBlock(),
            ArcBlockSettings.Of(Material.Decoration).Strength(LeverHardness, LeverHardness).Sounds(SoundType.Wood)
                .BreakByTool(ArcToolTags.Pickaxes).BreakByTool(ArcToolTags.Axes).NonOpaque());
        AnalogLeverType = CreateRegistry.AddType("analog_lever", () => new AnalogLeverBlockEntity(), AnalogLever);
        BlockMovement.Register(AnalogLever,
            new SupportedMovement(state => AttachedBlock.OutwardOf(state).GetOpposite()));
        UseBlockCallback.Event.Register(AnalogLeverBlock.Use);
    }

    private static BlockEntityType<T> AddPulse<T>(string name, BlockEntityType<T>.Factory create)
        where T : PulseBlockEntity
    {
        return CreateRegistry.AddType(name, create, AddGate(name, new PulseBlock(() => create())));
    }

    private static T AddGate<T>(string name, T gate) where T : GateBlock
    {
        Add(name, gate, ArcBlockSettings.Of(Material.Decoration).BreakInstantly().Sounds(SoundType.Wood).NonOpaque());
        BlockMovement.Register(gate, new SupportedMovement(state => Direction.Down));
        return gate;
    }

    internal static T Add<T>(string name, T block, ArcBlockSettings settings) where T : Block
    {
        CreateRegistry.AddBlock(name, block, settings);
        CreateRegistry.AddItem(name, new BlockItem(block));
        return block;
    }
}

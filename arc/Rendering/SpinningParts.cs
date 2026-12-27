using Arc.Api.Client.Models;
using ArcCreate.Rendering.Carts;
using ArcCreate.Rendering.Contraptions;
using ArcCreate.Rendering.Equipment;
using ArcCreate.Rendering.Hats;
using ArcCreate.Rendering.Tracks;
using ArcCreate.Rendering.Trains;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class SpinningParts
{
    internal static SpinningPart Shaft { get; } = new("block/shaft", Direction.UP);
    internal static SpinningPart ShaftHalf { get; } = new("block/shaft_half", Direction.South);
    internal static SpinningPart Cogwheel { get; } = new("block/cogwheel", Direction.UP);
    internal static SpinningPart CogwheelShaft { get; } = new("block/cogwheel_shaft", Direction.UP);
    internal static SpinningPart LargeCogwheel { get; } = new("block/large_cogwheel_shaftless", Direction.UP);
    internal static SpinningPart CrankBase { get; } = new("block/hand_crank/block", Direction.UP);
    internal static SpinningPart CrankHandle { get; } = new("block/hand_crank/handle", Direction.North);
    internal static SpinningPart MillstoneCog { get; } = new("block/millstone/inner", Direction.UP);
    internal static SpinningPart PressHead { get; } = new("block/mechanical_press/head", Direction.North);
    internal static SpinningPart CogwheelRim { get; } = new("block/cogwheel_shaftless", Direction.UP);
    internal static SpinningPart MixerPole { get; } = new("block/mechanical_mixer/pole", Direction.UP);
    internal static SpinningPart MixerHead { get; } = new("block/mechanical_mixer/head", Direction.UP);
    internal static SpinningPart Propeller { get; } = new("block/encased_fan/propeller", Direction.South);
    internal static SpinningPart BeltPulley { get; } = new("block/belt_pulley", Direction.UP);
    internal static SpinningPart CrushingWheel { get; } = new("block/crushing_wheel/block", Direction.UP);
    internal static SpinningPart PumpCog { get; } = new("block/mechanical_pump/cog", Direction.South);
    internal static SpinningPart BearingTop { get; } = new("block/bearing/top", Direction.UP);
    internal static SpinningPart WoodenBearingTop { get; } = new("block/bearing/top_wooden", Direction.UP);
    internal static SpinningPart StickerHead { get; } = new("block/sticker/head", Direction.UP);
    internal static SpinningPart[] SpoutNozzle { get; } =
    {
        new("block/spout/top", Direction.UP), new("block/spout/middle", Direction.UP),
        new("block/spout/bottom", Direction.UP)
    };

    internal static SpinningPart FunnelFlap { get; } = new("block/funnel/flap", Direction.North);
    internal static SpinningPart TunnelFlap { get; } = new("block/belt_tunnel/flap", Direction.North);
    internal static SpinningPart BeltFunnelFlap { get; } = new("block/belt_funnel/flap", Direction.North);
    internal static SpinningPart ValvePointer { get; } = new("block/fluid_valve/pointer", Direction.UP);

    internal static void Load(ModelLoadingContext context)
    {
        RecordedPart.Reload();
        foreach (SpinningPart part in new[]
                 {
                     Shaft, ShaftHalf, Cogwheel, CogwheelShaft, LargeCogwheel, CrankBase, CrankHandle, MillstoneCog,
                     PressHead, CogwheelRim, MixerPole, MixerHead, Propeller, BeltPulley, CrushingWheel,
                     PumpCog, FunnelFlap, BeltFunnelFlap, TunnelFlap, ValvePointer, SpoutNozzle[0],
                     SpoutNozzle[1], SpoutNozzle[2], BearingTop, WoodenBearingTop, StickerHead
                 })
            part.Request(context);
        MachineParts.Request(context);
        RollingParts.Request(context);
        PortableParts.Items.Request(context);
        PortableParts.Fluids.Request(context);
        BeltSurfaces.Request(context);
        BurnerParts.Request(context);
        RotationParts.Request(context);
        HangingRope.Request(context);
        ElevatorBelt.Request(context);
        GantryParts.Request(context);
        CouplingParts.Request(context);
        TrackParts.Request(context);
        BogeyParts.Request(context);
        ControlParts.Request(context);
        BacktankParts.Request(context);
        ToolboxParts.Request(context);
        BlueprintRenderer.Request(context);
        HatParts.Request(context);
        ObjModels.Load(context);
        WheelPart.Load(context);
        TankModels.Load(context);
        PipeModels.Load(context);
        BeltCasingModel.Load(context);
        TunnelModel.Load(context);
        VaultModel.Load(context);
        ShapedModel.Load(context);
        CrafterModel.Load(context);
    }
}

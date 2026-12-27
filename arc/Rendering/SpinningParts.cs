using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class SpinningParts
{
    private const string WheelFolder = "models/block/water_wheel/";
    private const float ItemScale = 0.8f;

    private static readonly Dictionary<string, string> s_wheelTextures = new()
    {
        ["Casing"] = "create:block/gearbox",
        ["axis"] = "create:block/axis",
        ["axis_top"] = "create:block/axis_top",
        ["waterwheel_metal"] = "create:block/waterwheel_metal",
        ["waterwheel_log"] = "minecraft:block/spruce_log",
        ["waterwheel_plank"] = "minecraft:block/spruce_planks"
    };

    private static readonly Identifier s_wheel = new(CreateMod.Id, "block/water_wheel/wheel");
    private static readonly Identifier s_wheelItem = new(CreateMod.Id, "item/water_wheel");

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
    internal static SpinningPart WaterWheel { get; } = new(s_wheel.GetPath(), Direction.UP);

    internal static void Load(ModelLoadingContext context)
    {
        RecordedPart.Reload();
        foreach (SpinningPart part in new[]
                 {
                     Shaft, ShaftHalf, Cogwheel, CogwheelShaft, LargeCogwheel, CrankBase, CrankHandle, MillstoneCog,
                     PressHead, CogwheelRim, MixerPole, MixerHead, Propeller, BeltPulley, WaterWheel
                 })
            part.Request(context);
        BeltSurfaces.Request(context);
        context.ModifyAfterBake((variant, atlas, model) =>
        {
            if (variant.Id == s_wheel)
                FillWheel(context, atlas, model, "water_wheel.obj", 1.0f);
            else if (variant.Id == s_wheelItem)
                FillWheel(context, atlas, model, "water_wheel_item.obj", ItemScale);
            return model;
        });
    }

    private static void FillWheel(ModelLoadingContext context, IIconRegister atlas, JavaBakedModel model, string file,
        float scale)
    {
        var id = new Identifier(CreateMod.Id, WheelFolder + file);
        model.Quads = ObjModel.Read(context.Resources.GetResource(id).GetInputStream(), atlas, s_wheelTextures,
            scale);
    }
}

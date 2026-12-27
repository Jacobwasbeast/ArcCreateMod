using System;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class PipeModels
{
    private const string Pipe = "block/fluid_pipe/";
    private const string Casing = Pipe + "casing";
    private const string Pump = "block/mechanical_pump/block";
    private const string Valve = "block/fluid_valve/block_";
    private const string Smart = "block/smart_fluid_pipe/block";
    private const string EncasedOpening = "block/encased_fluid_pipe/block_open";
    private const string Window = Pipe + "window";
    private const int QuarterTurn = 90;

    internal static void Load(ModelLoadingContext context)
    {
        PipeTrims.Request(context);
        var casing = new ModelVariant(new Identifier(CreateMod.Id, Casing));
        context.RegisterVariantProvider(CreateMod.Pipe, state => PipeTrims.HasCasing(state) ? casing : null);
        context.ModifyAfterBake((variant, atlas, model) =>
        {
            if (variant.Id.GetNamespace() != CreateMod.Id || model.Quads.Count == 0)
                return model;
            string path = variant.Id.GetPath();
            if (path == EncasedOpening)
                return new PipeOpeningModel(model, SideOf(variant));
            if (path is Casing or Pump or Smart or Window || path.StartsWith(Valve, StringComparison.Ordinal))
                return new PipeModel(model, null);
            return path.StartsWith(Pipe, StringComparison.Ordinal) && AcrossOf(path) is { } across
                ? new PipeModel(model, across)
                : model;
        });
    }

    private static Direction SideOf(ModelVariant opening)
    {
        if (opening.XRotation != 0)
            return opening.XRotation == QuarterTurn ? Direction.UP : Direction.Down;
        return Direction.From2DDataValue(opening.YRotation / QuarterTurn);
    }

    private static DirectionAxis AcrossOf(string path)
    {
        foreach (DirectionAxis axis in DirectionAxis.Values)
            if (path.EndsWith("_" + axis.Name, StringComparison.Ordinal))
                return axis;
        return null;
    }
}

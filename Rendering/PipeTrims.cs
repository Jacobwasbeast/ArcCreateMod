using System;
using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ArcCreate.Fluids.Hoses;
using ArcCreate.Fluids.Pipes;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Models;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal static class PipeTrims
{
    private const int Sides = 6;
    private const int SidesAround = 4;
    private static readonly string[] s_parts = { "connection", "rim_connector", "rim", "drain" };
    private static readonly JavaBakedModel[] s_models = new JavaBakedModel[s_parts.Length * Sides];

    internal static void Request(ModelLoadingContext context)
    {
        Array.Clear(s_models);
        for (int i = 0; i < s_models.Length; i++)
            context.AddModel(GetId(i));
    }

    internal static PipeTrim Find(LevelSource view, BlockPos pos, BlockState state, Direction side)
    {
        if (!PipeSearch.IsOpenAt(state, side))
            return PipeTrim.None;
        BlockState beside = view.GetBlockState(pos.Relative(side));
        PipeTrim trim = FindBase(beside, side);
        return state.GetBlock() switch
        {
            PipeBlock => FindForPipe(view, pos, state, beside, side, trim),
            EncasedPipeBlock => HasDrain(trim) ? trim : PipeTrim.None,
            PumpBlock => HasDrain(trim) ? trim : PipeTrim.None,
            _ => FindForStraight(state, beside, side, trim) & ~PipeTrim.Connector
        };
    }

    private static PipeTrim FindBase(BlockState beside, Direction side)
    {
        Direction back = side.GetOpposite();
        if (beside.GetBlock() is PumpBlock && FacingKineticBlock.FacingOf(beside) == back)
            return PipeTrim.None;
        if (beside.GetBlock() is EncasedPipeBlock && PipeSearch.IsOpenAt(beside, back))
            return PipeTrim.Connector | PipeTrim.Rim;
        return FluidStorage.Sided.GetProvider(beside.GetBlock()) != null && beside.GetBlock() is not HosePulleyBlock
            ? PipeTrim.Connector | PipeTrim.Drain
            : PipeTrim.Connector | PipeTrim.Rim;
    }

    private static PipeTrim FindForPipe(LevelSource view, BlockPos pos, BlockState state, BlockState beside,
        Direction side, PipeTrim trim)
    {
        if (trim == PipeTrim.None)
            return PipeTrim.Connector;
        if (HasDrain(trim))
            return trim;
        if (beside.GetBlock() is EncasedPipeBlock or GlassPipeBlock)
            return trim;
        if (beside.GetBlock() is not PipeBlock)
            return PipeSearch.IsOpenAt(beside, side.GetOpposite()) ? PipeTrim.Connector : trim;
        if (BlockEntityRenderData.Get(view, pos.Relative(side)) is BlockState &&
            PipeSearch.FindStraightAxis(beside) != side.Axis)
            return trim;
        return IsStraight(state, side) ? PipeTrim.Connection : PipeTrim.Connector;
    }

    private static PipeTrim FindForStraight(BlockState state, BlockState beside, Direction side, PipeTrim trim)
    {
        bool isRim = (trim & PipeTrim.Rim) != 0;
        if (isRim && (state.GetBlock() is ValveBlock || beside.GetBlock() is PipeBlock))
            return PipeTrim.None;
        if (isRim && state.GetBlock() is not GlassPipeBlock && beside.GetBlock() is GlassPipeBlock)
            return trim;
        bool isAligned = beside.GetBlock() is GlassPipeBlock or SmartPipeBlock or ValveBlock &&
                         PipeSearch.IsOpenAt(beside, side.GetOpposite());
        return isAligned ? PipeTrim.None : trim;
    }

    private static bool HasDrain(PipeTrim trim) => (trim & PipeTrim.Drain) != 0;

    internal static bool HasCasing(BlockState state)
    {
        foreach (DirectionAxis axis in DirectionAxis.Values)
        {
            int open = 0;
            foreach (Direction side in Direction.Values)
                if (side.Axis != axis && PipeSearch.IsOpenAt(state, side))
                    open++;
            if (open > SidesAround / 2)
                return true;
        }

        return false;
    }

    internal static void Add(List<JavaModelQuad> quads, PipeTrim trim, Direction side)
    {
        for (int part = 0; part < s_parts.Length; part++)
        {
            if (((int)trim & 1 << part) == 0)
                continue;
            int index = part * Sides + side.Data3D;
            s_models[index] ??= ModelLoadingRegistry.GetModel(GetId(index));
            quads.AddRange(s_models[index].Quads);
        }
    }

    private static bool IsStraight(BlockState state, Direction along)
    {
        foreach (Direction side in Direction.Values)
            if (PipeSearch.IsOpenAt(state, side) != (side.Axis == along.Axis))
                return false;
        return true;
    }

    private static Identifier GetId(int index)
    {
        return new Identifier(CreateMod.Id,
            "block/fluid_pipe/" + s_parts[index / Sides] + "/" + Direction.From3DDataValue(index % Sides).Name);
    }
}

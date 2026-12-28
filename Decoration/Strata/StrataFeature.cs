using System;
using System.Collections.Generic;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Levels.Generation.Noise;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Strata;

public sealed class StrataFeature : Feature
{
    private const int Size = 32;
    private const float Radius = Size * 0.5f;
    private const int Bound = Size / 2 - 1;
    private const int ChunkCentre = 8;
    private const float LargestShift = 1.75f;
    private const float NoiseScale = 0.125f;
    private const float LargestShrink = 0.25f;
    private const float LeastReach = 0.5f;
    private const int PlaceFlags = (int)UpdateFlag.Invisible | (int)UpdateFlag.NoObservers |
                                   (int)UpdateFlag.LightIfChanged | (int)UpdateFlag.ChunkOnly;

    private readonly StrataPattern[] _patterns;
    private readonly Block[] _replaceable;

    internal StrataFeature(StrataPattern[] patterns, Block[] replaceable)
    {
        _patterns = patterns;
        _replaceable = replaceable;
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        if (TerrainSettings.IsDisabled.IsOn)
            return false;
        BlockPos centre = origin.Offset(ChunkCentre, 0, ChunkCentre);
        List<StrataBand> bands = Stack(_patterns[random.NextInt(_patterns.Length)], random);
        if (centre.Y >= level.GetTopSolidBlockPos(centre).Y)
            return false;
        float upward = StrictMathF.Cbrt(random.NextFloat() * 2.0f - 1.0f);
        float sideways = Mth.Sqrt(1.0f - upward * upward);
        float turn = random.NextFloat() * MathF.Tau;
        float leanX = Mth.Cos(turn) * sideways;
        float leanZ = Mth.Sin(turn) * sideways;
        var shift = new SimplexNoise(random);
        var shrink = new SimplexNoise(random);
        bool isPlaced = false;
        for (int z = -Bound; z <= Bound; z++)
        for (int x = -Bound; x <= Bound; x++)
        for (int y = -Bound; y <= Bound; y++)
        {
            float distance = (x * x + y * y + z * z) / (Radius * Radius);
            BlockPos pos = centre.Offset(x, y, z);
            if (distance > 1.0f || pos.Y < 0 || pos.Y >= Level.MaxBuildHeight)
                continue;
            float height = (leanX * x + upward * y + leanZ * z) / Radius +
                           Sample(shift, pos) * (LargestShift / (Size + 1));
            StrataBand band = FindBand(bands, height);
            if (distance > band.Reach)
                continue;
            float edge = 1.0f - LargestShrink * (1.0f - Sample(shrink, pos)) * 0.5f;
            if (distance > band.Reach * edge || band.Layer.Roll(random) is not { } block || !IsReplaceable(level, pos))
                continue;
            level.SetBlockAndData(pos.X, pos.Y, pos.Z, Block.GetId(block),
                block.ConvertBlockStateToLegacyData(block.DefaultBlockState), PlaceFlags);
            isPlaced = true;
        }

        return isPlaced;
    }

    private static List<StrataBand> Stack(StrataPattern pattern, Random random)
    {
        const int Needed = Size + 1;
        var layers = new List<(StrataLayer Layer, float Thickness)>();
        float total = 0.0f;
        StrataLayer current = null;
        while (total < Needed)
        {
            current = pattern.RollNext(current, random);
            float thickness = Mth.Lerp(current.Thinnest, current.Thickest, random.NextFloat());
            layers.Add((current, thickness));
            total += thickness;
        }

        var bands = new List<StrataBand>(layers.Count);
        float height = (Needed - total) * random.NextFloat();
        foreach ((StrataLayer layer, float thickness) in layers)
        {
            float start = bands.Count == 0 ? float.NegativeInfinity : height * (2.0f / Needed) - 1.0f;
            height += thickness;
            if (height >= 0.0f)
                bands.Add(new StrataBand(layer, start, Mth.Lerp(LeastReach, 1.0f, random.NextFloat())));
        }

        return bands;
    }

    private static StrataBand FindBand(List<StrataBand> bands, float height)
    {
        int index = bands.Count - 1;
        while (bands[index].Start > height)
            index--;
        return bands[index];
    }

    private static float Sample(SimplexNoise noise, BlockPos pos)
    {
        return (float)noise.GetValue(pos.X * NoiseScale, pos.Y * NoiseScale, pos.Z * NoiseScale);
    }

    private bool IsReplaceable(Level level, BlockPos pos)
    {
        return Array.IndexOf(_replaceable, level.GetBlockState(pos).GetBlock()) >= 0;
    }
}

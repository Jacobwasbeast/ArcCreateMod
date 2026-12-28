using System;
using System.Collections.Generic;
using ArcCreate.Ponder.Levels;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Sounds;

namespace ArcCreate.Soundscapes;

internal sealed class MachineNoise
{
    private const float FastestSpeed = 256.0f;
    private const float StillPitch = 0.45f;
    private const float LowestPitch = 0.85f;
    private const float CogVolume = 1.5f;
    private const float RumbleVolume = 0.25f;
    private const float CrushVolume = 1.545f;
    private const float GravelVolume = 0.425f;
    private const float CrushPitch = 0.75f;
    private const float BreakVolume = 2.0f;
    private const float BreakPitch = 1.75f;

    private MachineNoise(NoiseLayer loop, params NoiseLayer[] repeats)
    {
        Loop = loop;
        Repeats = repeats;
    }

    internal static event Action<MachineNoise, BlockEntity, float> Heard;

    internal static MachineNoise Turning { get; private set; }
    internal static MachineNoise Cogs { get; private set; }
    internal static MachineNoise Milling { get; private set; }
    internal static MachineNoise Crushing { get; private set; }
    internal static IReadOnlyList<MachineNoise> All { get; private set; }

    internal NoiseLayer Loop { get; }
    internal NoiseLayer[] Repeats { get; }

    internal static void Register()
    {
        var hits = new NoiseLayer(SoundType.Netherrack.HitSound, CrushVolume, CrushPitch, 1);
        var gravel = new NoiseLayer(SoundEvents.GravelPlace, GravelVolume, CrushPitch, 2);
        Turning = new MachineNoise(new NoiseLayer(SoundEvents.MinecartInside, RumbleVolume, 1.0f, 0));
        Cogs = new MachineNoise(new NoiseLayer(CreateRegistry.AddSound("cogs"), CogVolume, 1.0f, 0));
        Milling = new MachineNoise(null, hits, gravel);
        Crushing = new MachineNoise(null, hits, gravel,
            new NoiseLayer(SoundType.NetheriteBlock.BreakSound, BreakVolume, BreakPitch, 2));
        All = new[] { Turning, Cogs, Milling, Crushing };
    }

    internal void Make(BlockEntity source, float speed)
    {
        if (source.Level is not SceneLevel)
            Heard?.Invoke(this, source,
                Math.Clamp(Math.Abs(speed) / FastestSpeed + StillPitch, LowestPitch, 1.0f));
    }
}

using System;
using Arc.Api.Transfer;

namespace ArcCreate.Fluids.Pipes;

internal sealed class PipeStream
{
    private const float LowestPace = 1.0f / 32.0f;
    private const float FullPressure = 128.0f;

    internal PipeStream(FluidVariant fluid, bool isInbound, float progress = 0.0f)
    {
        Fluid = fluid;
        IsInbound = isInbound;
        Progress = LastProgress = progress;
    }

    internal FluidVariant Fluid { get; }
    internal bool IsInbound { get; set; }
    internal float Pace { get; private set; }
    internal float Progress { get; private set; }
    internal float LastProgress { get; private set; }
    internal bool IsComplete => Progress >= 1.0f;

    internal void Advance(float pressure)
    {
        LastProgress = Progress;
        Pace = LowestPace + Math.Min(pressure / FullPressure, 1.0f) * (1.0f - LowestPace);
        Progress = Math.Min(Progress + Pace, 1.0f);
    }
}

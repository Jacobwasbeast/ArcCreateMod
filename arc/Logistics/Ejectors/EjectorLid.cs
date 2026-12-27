using System;

namespace ArcCreate.Logistics.Ejectors;

internal sealed class EjectorLid
{
    private const float Swing = 0.8f;
    private const float NearlyOpen = 1.0f - 1.0f / 16.0f;

    private float _last = 1.0f;

    internal float Opening { get; private set; } = 1.0f;

    internal float Get(float partialTicks) => _last + (Opening - _last) * partialTicks;

    internal bool SwingOpen()
    {
        _last = Opening;
        Opening += (1.0f - Opening) * Swing;
        return Opening > NearlyOpen;
    }

    internal void Open()
    {
        _last = Opening;
        Opening = 1.0f;
    }

    internal void Close()
    {
        _last = Opening;
        Opening = 0.0f;
    }

    internal bool Lower(float step)
    {
        bool wasClosed = Opening == 0.0f;
        _last = Opening;
        Opening = Math.Max(Opening - step, 0.0f);
        return wasClosed;
    }

    internal void Place(float opening) => Opening = opening;
}

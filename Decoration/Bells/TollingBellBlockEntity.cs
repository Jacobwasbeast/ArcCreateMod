using System;
using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;

namespace ArcCreate.Decoration.Bells;

public abstract class TollingBellBlockEntity : BlockEntity, ITickable
{
    internal const int RingEvent = 1;
    private const int RingLength = 74;
    private const float Pace = 1.5f;
    private const float Reach = 1.2f;
    private const float Decay = 2.5f;
    private const float DecayPace = 3.0f;

    internal bool IsRinging { get; private set; }
    internal Direction RingDirection { get; private set; } = Direction.North;
    internal virtual bool CanRing => true;
    protected int RingingTicks { get; private set; }

    public override bool TriggerEvent(int id, int param)
    {
        if (id != RingEvent)
            return base.TriggerEvent(id, param);
        IsRinging = true;
        RingingTicks = 0;
        RingDirection = Direction.From3DDataValue(param);
        OnRing();
        return true;
    }

    public override void Tick()
    {
        if (!IsRinging || ++RingingTicks < RingLength)
            return;
        IsRinging = false;
        RingingTicks = 0;
    }

    internal float GetSwing(float partialTicks)
    {
        float time = (RingingTicks + partialTicks) / Pace;
        return Reach * MathF.Sin(time / MathF.PI) / (Decay + time / DecayPace);
    }

    protected virtual void OnRing()
    {
    }
}

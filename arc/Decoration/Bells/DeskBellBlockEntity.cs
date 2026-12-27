using System;
using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Decoration.Bells;

public sealed class DeskBellBlockEntity : BlockEntity, ITickable
{
    internal const int DingEvent = 1;
    private const int RingLength = 20;

    internal int RingingTicks { get; private set; }
    internal float WobbleStart { get; private set; }

    public override ulong GetType() => CreateBells.DeskType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new DeskBellBlockEntity();
        Clone(copy);
        return copy;
    }

    public override bool TriggerEvent(int id, int param)
    {
        if (id != DingEvent)
            return base.TriggerEvent(id, param);
        RingingTicks = RingLength;
        WobbleStart = Level.Random.NextFloat() * MathF.Tau;
        return true;
    }

    public override void Tick()
    {
        if (RingingTicks > 0)
            RingingTicks--;
    }

    internal float GetStrength(float partialTicks) => MathF.Max(RingingTicks - partialTicks, 0.0f) / RingLength;
}

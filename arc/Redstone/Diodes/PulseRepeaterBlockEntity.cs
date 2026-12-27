using ConsolesForever.Blocks.States;

namespace ArcCreate.Redstone.Diodes;

public sealed class PulseRepeaterBlockEntity : PulseBlockEntity
{
    public PulseRepeaterBlockEntity() : base(ShortestDelay)
    {
    }

    public override ulong GetType() => CreateRedstone.PulseRepeaterType.GetGameType();

    protected override PulseBlockEntity Create() => new PulseRepeaterBlockEntity();

    protected override void Advance(PulseBlock block, BlockState state)
    {
        bool isPowered = GateBlock.IsPowered(state);
        if (Elapsed <= 0 && !isPowered)
            return;
        if (Elapsed > Delay + 1)
        {
            if (!isPowered && !GateBlock.IsPowering(state))
                Elapsed = 0;
            return;
        }

        Elapsed++;
        if (Elapsed == Delay - 1)
            block.SetPowering(Level, Pos, state, true);
        if (Elapsed == Delay + 1)
            block.SetPowering(Level, Pos, state, false);
    }
}

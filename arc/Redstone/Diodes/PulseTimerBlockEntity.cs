using ConsolesForever.Blocks.States;

namespace ArcCreate.Redstone.Diodes;

public sealed class PulseTimerBlockEntity : PulseBlockEntity
{
    private const int UsualDelay = 20;

    public PulseTimerBlockEntity() : base(UsualDelay)
    {
    }

    public override ulong GetType() => CreateRedstone.PulseTimerType.GetGameType();

    protected override PulseBlockEntity Create() => new PulseTimerBlockEntity();

    protected override void Advance(PulseBlock block, BlockState state)
    {
        bool isPowered = GateBlock.IsPowered(state);
        Elapsed = isPowered || Elapsed >= Delay - 1 ? 0 : Elapsed + 1;
        int lastLit = Delay == ShortestDelay ? 0 : 1;
        block.SetPowering(Level, Pos, state, !isPowered && Elapsed <= lastLit);
    }
}

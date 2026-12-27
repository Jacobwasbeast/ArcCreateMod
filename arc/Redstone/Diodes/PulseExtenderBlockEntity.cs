using ConsolesForever.Blocks.States;

namespace ArcCreate.Redstone.Diodes;

public sealed class PulseExtenderBlockEntity : PulseBlockEntity
{
    public PulseExtenderBlockEntity() : base(ShortestDelay)
    {
    }

    public override ulong GetType() => CreateRedstone.PulseExtenderType.GetGameType();

    protected override PulseBlockEntity Create() => new PulseExtenderBlockEntity();

    protected override void Advance(PulseBlock block, BlockState state)
    {
        if (GateBlock.IsPowered(state))
        {
            block.SetPowering(Level, Pos, state, true);
            Elapsed = Delay;
            return;
        }

        if (Elapsed <= 0)
            return;
        if (Elapsed == 1)
            block.SetPowering(Level, Pos, state, false);
        Elapsed--;
    }
}

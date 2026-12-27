using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Fluids.Pipes;

public sealed class PipeBlockEntity : BracketedPipeBlockEntity
{
    public override ulong GetType() => CreateMod.PipeType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new PipeBlockEntity();
        Clone(copy);
        return copy;
    }
}

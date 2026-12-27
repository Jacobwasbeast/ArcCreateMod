using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Fluids.Pipes;

public sealed class GlassPipeBlockEntity : BracketedPipeBlockEntity
{
    public GlassPipeBlockEntity() : base(true)
    {
    }

    public override ulong GetType() => CreatePipes.GlassType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new GlassPipeBlockEntity();
        Clone(copy);
        return copy;
    }
}

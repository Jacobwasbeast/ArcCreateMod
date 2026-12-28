using ArcCreate.Brackets;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Pipes;

public abstract class BracketedPipeBlockEntity : BasePipeBlockEntity, IBracketed
{
    protected BracketedPipeBlockEntity(bool hasWindow = false) : base(hasWindow)
    {
    }

    BracketSlot IBracketed.Bracket => Bracket;
    internal BracketSlot Bracket { get; } = new();

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        Bracket.Load(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        Bracket.Save(tag);
        return base.ToClientTag(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Bracket.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Bracket.Save(tag);
        return tag;
    }
}

using ArcCreate.Brackets;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Nbt;

namespace ArcCreate.Relays;

public sealed class RelayBlockEntity : KineticBlockEntity, IBracketed
{
    BracketSlot IBracketed.Bracket => Bracket;

    internal BracketSlot Bracket { get; } = new();

    public override ulong GetType() => CreateMod.RelayType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new RelayBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        Bracket.Load(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        Bracket.Save(tag);
        return tag;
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

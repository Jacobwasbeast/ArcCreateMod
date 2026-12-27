using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Pipes;

public sealed class PipeBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable, IPipe
{
    private readonly PipeFlow _flow;
    private readonly PipeStreams _streams = new();

    public PipeBlockEntity()
    {
        _flow = new PipeFlow(this, () => this.Sync());
    }

    PipeFlow IPipe.Flow => _flow;

    public override ulong GetType() => CreateMod.PipeType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new PipeBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
            _streams.Tick(Level, Pos);
        else
            _flow.Tick();
    }

    public void FromClientTag(CompoundTag tag) => _streams.Load(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        _flow.SaveShown(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _flow.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        _flow.Save(tag);
        return tag;
    }
}

using Arc.Api.BlockEntities;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Pipes;

public abstract class BasePipeBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable, IPipe,
    IReorientable
{
    private readonly PipeFlow _flow;

    protected BasePipeBlockEntity(bool hasWindow = false)
    {
        _flow = new PipeFlow(this, () => this.Sync(), LetsIn, hasWindow);
    }

    PipeFlow IPipe.Flow => _flow;
    internal PipeStreams Streams { get; } = new();

    protected virtual bool LetsIn(FluidVariant fluid) => true;

    void IReorientable.Reorient(BlockState state)
    {
        Level level = Level;
        BlockPos pos = Pos;
        var flow = new CompoundTag();
        _flow.Save(flow);
        level.SetBlock(pos, state, Block.UpdateAll, false);
        PipeSearch.Find(level, pos)?.Adopt(flow);
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
            Streams.Tick(Level, Pos);
        else
            _flow.Tick();
    }

    public virtual void FromClientTag(CompoundTag tag) => Streams.Load(tag);

    public virtual CompoundTag ToClientTag(CompoundTag tag)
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

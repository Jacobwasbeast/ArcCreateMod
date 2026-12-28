using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Breaking;

public abstract class BreakingBlockEntity : KineticBlockEntity
{
    private readonly BlockBreaker _breaker;

    protected BreakingBlockEntity()
    {
        _breaker = new BlockBreaker(CanBreak);
    }

    protected virtual bool IsBreaking => true;
    protected abstract BlockPos Target { get; }

    internal void RetryNextTick() => _breaker.RetryNextTick();

    protected virtual bool CanBreak(BlockPos pos, BlockState state, float hardness)
    {
        return BreakRules.IsBreakable(state, hardness);
    }

    protected virtual void Break(BlockPos pos, BlockState state)
    {
        foreach (ItemInstance drop in BlockDrops.Destroy(Level, pos, state))
            DroppedItems.DropStill(Level, pos, drop);
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved() || !IsBreaking || Speed == 0.0f)
            return;
        BlockPos target = Target;
        if (_breaker.Advance(Level, Pos, target, Speed))
            Break(target, Level.GetBlockState(target));
    }

    public override void SetRemoved()
    {
        if (Level is { IsClientSide: false })
            _breaker.Cancel(Level);
        base.SetRemoved();
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _breaker.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        _breaker.Save(tag);
        return tag;
    }
}

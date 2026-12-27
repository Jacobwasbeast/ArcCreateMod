using System;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks.Building.Falling;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Breaking;

internal abstract class BreakingActor : ActorBehaviour
{
    private const float SpeedDivisor = 5.0f;
    private const float Slowest = 100.0f / 128.0f;
    private const float Fastest = 1600.0f;
    private const int FallTicks = 10;

    protected virtual MachineDamage Damage => null;
    protected virtual bool ThrowsEntities => Damage != null;

    protected virtual bool CanBreak(Level level, BlockPos pos, BlockState state)
    {
        return BreakRules.IsBreakable(state, state.GetDestroySpeed(level, pos));
    }

    protected virtual bool IsPlacedToBreak(ActorContext context) => true;

    protected virtual float GetBreakSpeed(ActorContext context)
    {
        return Math.Clamp(Math.Abs(context.AnimationSpeed) / SpeedDivisor, Slowest, Fastest);
    }

    protected virtual void Break(ActorContext context, BlockPos pos, BlockState state)
    {
        foreach (ItemInstance drop in BlockDrops.Destroy(context.Level, pos, state))
            ActorItems.Collect(context, drop);
    }

    protected virtual void OnBroken(ActorContext context, BlockPos pos, BlockState state)
    {
        if (state.GetBlock() is not FallingBlock)
            return;
        BreakerOf(context).RetryAfter(pos, FallTicks);
        context.Stalls = true;
    }

    protected virtual void TickClient(ActorContext context)
    {
    }

    public override void Visit(ActorContext context, BlockPos pos)
    {
        Level level = context.Level;
        BlockState state = level.GetBlockState(pos);
        if (!state.IsSolidBlockingCubeAndNotSignalSource())
            ActorContact.Touch(context, pos, Damage, ThrowsEntities);
        if (level.IsClientSide || !CanBreak(level, pos, state) || !IsPlacedToBreak(context))
            return;
        BreakerOf(context).Begin(pos);
        context.Stalls = true;
    }

    public sealed override void Tick(ActorContext context)
    {
        if (context.Level.IsClientSide)
        {
            TickClient(context);
            return;
        }

        MovedBreaker breaker = BreakerOf(context);
        context.Stalls = false;
        if (breaker.Target is BlockPos target && context.LocalMotion != Vector3d.Zero)
            Work(context, breaker, target);
        if (breaker.Wait(out BlockPos? ready))
            context.Stalls = true;
        else if (ready is BlockPos pos)
            Visit(context, pos);
    }

    private void Work(ActorContext context, MovedBreaker breaker, BlockPos target)
    {
        Level level = context.Level;
        BlockState state = level.GetBlockState(target);
        if (!CanBreak(level, target, state))
        {
            breaker.Cancel(level);
            return;
        }

        context.Stalls = true;
        if (!breaker.Advance(level, target, GetBreakSpeed(context)))
            return;
        breaker.Cancel(level);
        context.Stalls = false;
        BlockPos highest = target;
        while (level.GetBlockState(highest.Above()).GetBlock() is FallingBlock)
            highest = highest.Above();
        state = level.GetBlockState(highest);
        Break(context, highest, state);
        OnBroken(context, target, state);
    }

    public override void Stop(ActorContext context)
    {
        if (!context.Level.IsClientSide)
            BreakerOf(context).Cancel(context.Level);
    }

    public override void BeforeSave(ActorContext context) => BreakerOf(context).Save(context.Data);

    private static MovedBreaker BreakerOf(ActorContext context)
    {
        if (context.Scratch is MovedBreaker current)
            return current;
        var breaker = new MovedBreaker(context.Data);
        context.Scratch = breaker;
        return breaker;
    }
}

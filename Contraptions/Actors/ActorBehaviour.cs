using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Actors;

public abstract class ActorBehaviour
{
    private static readonly Dictionary<Block, ActorBehaviour> s_behaviours = new();

    public static void Register(Block block, ActorBehaviour behaviour) => s_behaviours[block] = behaviour;

    public static ActorBehaviour Of(BlockState state)
    {
        return s_behaviours.TryGetValue(state.GetBlock(), out ActorBehaviour behaviour) ? behaviour : null;
    }

    public virtual bool CanBeSwitched => true;
    public virtual bool TicksWhileDisabled => false;
    public virtual bool DrawsItself => false;
    public virtual bool StartsStill => false;
    public virtual bool BreaksBlocks => false;

    public virtual bool IsActive(ActorContext context) => !context.IsDisabled;

    public virtual Vector3d GetReach(ActorContext context) => Vector3d.Zero;

    public virtual bool Clears(Level level, BlockPos pos, BlockState state) => false;

    public virtual void Start(ActorContext context)
    {
    }

    public virtual void Stop(ActorContext context)
    {
    }

    public virtual void SwitchOff(ActorContext context) => context.Stalls = false;

    public virtual void Tick(ActorContext context)
    {
    }

    public virtual void Visit(ActorContext context, BlockPos pos)
    {
    }

    public virtual void OnMotionChanged(ActorContext context, Vector3d before)
    {
    }

    public virtual void OnThrown(Entity entity)
    {
    }

    public virtual void BeforeSave(ActorContext context)
    {
    }
}

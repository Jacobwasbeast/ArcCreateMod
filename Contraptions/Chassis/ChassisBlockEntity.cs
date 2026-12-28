using System.Collections.Generic;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Logistics.Filters;
using ArcCreate.Settings;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Chassis;

public abstract class ChassisBlockEntity : BlockEntity, INumberedGroup
{
    private const float SlotDepth = 15.5f;

    private readonly NumberSetting _reach;

    private protected ChassisBlockEntity(NumberRange range)
    {
        _reach = new NumberSetting(range, ContraptionSettings.ChassisReach.Value / 2);
    }

    NumberSetting INumbered.Number => _reach;

    bool INumbered.NeedsWrench => true;

    private protected int Reach => _reach.Value;

    internal abstract void AddBeside(BlockState state, List<BlockPos> found);

    internal abstract void AddHeld(BlockState state, Direction pushed, List<BlockPos> held);

    protected abstract ChassisBlockEntity Create();

    private protected bool CanHold(BlockPos pos, BlockState state)
    {
        BlockMovement movement = BlockMovement.Of(state);
        return movement.IsNecessary(Level, pos, state) && !movement.IsBrittle(state);
    }

    void INumberedGroup.CollectGroup(List<INumbered> group)
    {
        var frontier = new List<BlockPos> { Pos };
        var beside = new List<BlockPos>();
        for (int i = 0; i < frontier.Count; i++)
        {
            if (!Level.HasChunkAt(frontier[i]) || Level.GetBlockEntity(frontier[i]) is not ChassisBlockEntity chassis)
                continue;
            group.Add(chassis);
            beside.Clear();
            chassis.AddBeside(Level.GetBlockState(frontier[i]), beside);
            foreach (BlockPos pos in beside)
                if (!frontier.Contains(pos))
                    frontier.Add(pos);
        }
    }

    public override BlockEntity Clone()
    {
        ChassisBlockEntity copy = Create();
        Clone(copy);
        copy._reach.Set(_reach.Value);
        return copy;
    }

    FilterSlot? INumbered.FindNumberSlot(Direction side)
    {
        return FilterSlot.Centred(side, SlotDepth, side.Axis == DirectionAxis.Y ? Direction.South : Direction.Down);
    }

    void INumbered.OnNumberChanged()
    {
    }

    public void FromClientTag(CompoundTag tag) => _reach.Load(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        _reach.Save(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _reach.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        _reach.Save(tag);
        return base.Save(tag);
    }
}

using System;
using ArcCreate.Logistics;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Arms;

internal class ArmPoint
{
    private const string TypeTag = "Type";
    private const string PosTag = "Pos";
    private const string ColumnTag = "X";
    private const string HeightTag = "Y";
    private const string RowTag = "Z";
    private const string InputTag = "Input";
    private const int OutputColor = 0xDDC166;
    private const int InputColor = 0x7FCDE0;

    private readonly ArmPointType _type;
    private ArmPose? _pose;

    internal ArmPoint(ArmPointType type, Level level, BlockPos pos)
    {
        _type = type;
        Level = level;
        Pos = pos;
        State = level.GetBlockState(pos);
    }

    internal Level Level { get; }
    internal BlockPos Pos { get; }
    internal bool IsInput { get; private set; }
    internal int Color => IsInput ? InputColor : OutputColor;
    internal virtual bool HasMusic => false;
    protected BlockState State { get; private set; }
    protected virtual Direction Claw => Direction.Down;
    protected virtual Vec3 Target => new(Pos.X + 0.5, Pos.Y + _type.Height, Pos.Z + 0.5);

    private IWorldlyContainer Container =>
        (State.GetBlock() as IWorldlyContainerHolder)?.GetContainer(State, Level, Pos);

    internal static ArmPoint Load(CompoundTag tag, Level level, BlockPos arm)
    {
        CompoundTag offset = tag.GetCompound(PosTag);
        BlockPos pos = arm + new BlockPos(offset.GetInt(ColumnTag), offset.GetInt(HeightTag), offset.GetInt(RowTag));
        if (!ArmPoints.IsInRange(arm, pos) || ArmPointTypes.Get(tag.GetString(TypeTag)) is not { } type ||
            !type.Fits(level, pos, level.GetBlockState(pos)))
            return null;
        ArmPoint point = type.Make(level, pos);
        point.IsInput = type.GivesItems && tag.GetBoolean(InputTag);
        return point;
    }

    internal CompoundTag Save(BlockPos arm)
    {
        var offset = new CompoundTag();
        offset.PutInt(ColumnTag, Pos.X - arm.X);
        offset.PutInt(HeightTag, Pos.Y - arm.Y);
        offset.PutInt(RowTag, Pos.Z - arm.Z);
        var tag = new CompoundTag();
        tag.PutString(TypeTag, _type.Name);
        tag.Put(PosTag, offset);
        tag.PutBoolean(InputTag, IsInput);
        return tag;
    }

    internal void Switch() => IsInput = _type.GivesItems && !IsInput;

    internal bool Refresh()
    {
        BlockState state = Level.GetBlockState(Pos);
        if (state != State)
        {
            State = state;
            _pose = null;
            OnStateChanged();
        }

        return _type.Fits(Level, Pos, state);
    }

    internal ArmPose GetPose(BlockPos arm, bool isOnCeiling)
    {
        return _pose ??= ArmPose.Reach(arm, Target, Claw, isOnCeiling);
    }

    internal virtual void Hold()
    {
    }

    internal virtual int CountRoom(ItemInstance stack)
    {
        return Container is { } container ? ContainerSlots.Insert(container, stack, Direction.UP, true) : 0;
    }

    internal virtual ItemInstance Deposit(ItemInstance stack)
    {
        if (Container is { } container)
            stack.Shrink(ContainerSlots.Insert(container, stack, Direction.UP, false));
        return stack;
    }

    internal virtual ItemInstance Take(Func<ItemInstance, int> countWanted, bool simulate)
    {
        return Container is { } container
            ? ContainerSlots.Take(container, Direction.UP, countWanted, simulate)
            : ItemInstance.Empty;
    }

    protected virtual void OnStateChanged()
    {
    }

    protected Vec3 GetMiddle(double alongClaw)
    {
        Direction claw = Claw;
        return new Vec3(Pos.X + 0.5 + claw.StepX * alongClaw, Pos.Y + 0.5 + claw.StepY * alongClaw,
            Pos.Z + 0.5 + claw.StepZ * alongClaw);
    }
}

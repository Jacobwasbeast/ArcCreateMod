using Arc.Api.BlockEntities;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Logistics.Filters;
using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Rollers;

public sealed class RollerBlockEntity : BlockEntity, ISelectiveFilter, INumbered, IRollingBlock
{
    private const int LongestRow = 100;
    private const int IconRow = 4;

    private static readonly NumberRange s_modes = new("create.contraptions.roller_mode",
        new NumberOption("create.contraptions.roller_mode.tunnel_pave", 9, IconRow),
        new NumberOption("create.contraptions.roller_mode.straight_fill", 10, IconRow),
        new NumberOption("create.contraptions.roller_mode.wide_fill", 11, IconRow));

    private readonly NumberSetting _mode = new(s_modes, 0);

    private float _rollSpeed;

    internal ItemFilter Filter { get; } = new(PaveMaterial.FilterTag);

    float IRollingBlock.RollSpeed
    {
        get => _rollSpeed;
        set => _rollSpeed = value;
    }

    NumberSetting INumbered.Number => _mode;

    bool INumbered.NeedsWrench => false;

    private BlockState State => Level.GetBlockState(Pos);

    internal static RollerMode GetMode(CompoundTag tag)
    {
        var mode = new NumberSetting(s_modes, 0);
        mode.Load(tag);
        return (RollerMode)mode.Value;
    }

    public override ulong GetType() => CreateActors.RollerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new RollerBlockEntity();
        Clone(copy);
        copy.Filter.Set(Filter.Item);
        copy._mode.Set(_mode.Value);
        return copy;
    }

    FilterSlot? INumbered.FindNumberSlot(Direction side) => RollerSlots.FindMode(State, side);

    void INumbered.OnNumberChanged() => ShareAlongRow();

    FilterSlot? IFiltered.FindFilterSlot(Direction side) => RollerSlots.FindFilter(State, side);

    ItemFilter IFiltered.FindFilter(Direction side) => Filter;

    bool ISelectiveFilter.AllowsFilter(ItemInstance item)
    {
        return item.IsEmpty() || PaveMaterial.IsPavable(Level, Pos, item);
    }

    void IFiltered.OnFilterChanged()
    {
        Publish();
        ShareAlongRow();
    }

    internal void CopyBeside()
    {
        BlockState state = State;
        Direction along = AttachedActorBlock.FacingOf(state).GetClockWise();
        RollerBlockEntity other = FindAlike(Pos.Relative(along), state) ??
                                  FindAlike(Pos.Relative(along.GetOpposite()), state);
        if (other == null)
            return;
        Copy(other);
        ShareAlongRow();
    }

    private void ShareAlongRow()
    {
        BlockState state = State;
        Direction along = AttachedActorBlock.FacingOf(state).GetClockWise();
        ShareTowards(along, state);
        ShareTowards(along.GetOpposite(), state);
    }

    private void ShareTowards(Direction side, BlockState state)
    {
        for (int i = 1; i < LongestRow && FindAlike(Pos.Relative(side, i), state) is { } other; i++)
            other.Copy(this);
    }

    private RollerBlockEntity FindAlike(BlockPos pos, BlockState state)
    {
        return Level.GetBlockState(pos) == state ? Level.GetBlockEntity(pos) as RollerBlockEntity : null;
    }

    private void Copy(RollerBlockEntity other)
    {
        Filter.Set(other.Filter.Item);
        _mode.Set(other._mode.Value);
        Publish();
    }

    private void Publish()
    {
        this.Sync();
        Level.BlockEntityChanged(Pos, this);
    }

    public void FromClientTag(CompoundTag tag)
    {
        Filter.Load(tag);
        _mode.Load(tag);
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Filter.Save(tag);
        _mode.Save(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        FromClientTag(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        return ToClientTag(tag);
    }
}

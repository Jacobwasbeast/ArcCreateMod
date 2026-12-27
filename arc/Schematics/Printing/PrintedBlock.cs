using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Printing;

internal sealed class PrintedBlock : PrintedPart
{
    private const string StateTag = "State";
    private const string DataTag = "Data";

    private readonly CompoundTag _data;

    internal PrintedBlock(BlockPos target, BlockState state, CompoundTag data) : base(target)
    {
        State = state;
        _data = data;
    }

    internal PrintedBlock(BlockPos target, CompoundTag tag) : this(target,
        NbtUtils.ReadNamedBlockState(tag.GetCompound(StateTag)),
        tag.Contains(DataTag) ? tag.GetCompound(DataTag) : null)
    {
    }

    internal BlockState State { get; }
    internal override bool IsClearing => State.GetBlock() == Blocks.Air;
    protected override string Kind => BlockKind;

    internal override void Place(Level level) => SchematicPlacer.Place(level, Target, State, _data);

    protected override void Write(CompoundTag tag)
    {
        tag.Put(StateTag, NbtUtils.WriteBlockState(State));
        if (_data != null)
            tag.Put(DataTag, _data);
    }
}

using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions;

public sealed class MovedBlock
{
    internal MovedBlock(BlockPos pos, BlockState state, CompoundTag data, CompoundTag clientData)
    {
        Pos = pos;
        State = state;
        Data = data;
        ClientData = clientData;
    }

    public BlockPos Pos { get; }
    public BlockState State { get; internal set; }
    public CompoundTag Data { get; internal set; }
    internal CompoundTag ClientData { get; set; }
}

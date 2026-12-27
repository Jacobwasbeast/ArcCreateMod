using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Commands;

internal readonly record struct ClonedBlock(BlockPos Pos, BlockState State, CompoundTag Data);

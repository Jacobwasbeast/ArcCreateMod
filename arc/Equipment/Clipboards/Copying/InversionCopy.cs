using ArcCreate.Redstone.Diodes;
using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Clipboards.Copying;

internal sealed class InversionCopy : CopiedSetting
{
    private const string InvertedTag = "Inverted";

    internal override bool IsOn(BlockEntity entity, Direction side)
    {
        return entity is PulseBlockEntity && GetState(entity).GetBlock() is PulseBlock;
    }

    internal override void Copy(BlockEntity entity, Direction side, CompoundTag values)
    {
        Open(values, CopyKeys.Block).PutBoolean(InvertedTag, PulseBlock.IsInverted(GetState(entity)));
    }

    internal override bool CanPaste(CompoundTag values, BlockEntity entity, Direction side)
    {
        return Has(values, CopyKeys.Block, InvertedTag);
    }

    internal override bool Paste(CompoundTag values, BlockEntity entity, Direction side, Player player)
    {
        BlockState state = GetState(entity);
        ((PulseBlock)state.GetBlock()).SetInverted(entity.Level, entity.GetBlockPos(), state,
            values.GetCompound(CopyKeys.Block).GetBoolean(InvertedTag));
        return true;
    }

    private static BlockState GetState(BlockEntity entity) => entity.Level.GetBlockState(entity.GetBlockPos());
}

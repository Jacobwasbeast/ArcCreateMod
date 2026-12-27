using Arc.Api.BlockEntities;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Schematics.Printing;

internal static class SchematicPlacer
{
    private const int QuietUpdate = (int)(UpdateFlag.Clients | UpdateFlag.NoObservers);
    private const int SmokePuffs = 8;
    private const double SmokeSpread = 0.25;
    private const float HissVolume = 0.5f;
    private const float HissPitch = 2.6f;
    private const float HissSpread = 0.8f;
    private const float SoundRange = 16.0f;

    internal static void Place(Level level, BlockPos pos, BlockState state, CompoundTag data)
    {
        if (level.IsOutsideBuildHeight(pos))
            return;
        state = BlockReset.Of(state);
        if (level.Dimension.IsUltraWarm() && state.GetMaterial() == Material.Water)
        {
            Evaporate(level, pos);
            return;
        }

        if (data != null && level.GetBlockState(pos) == state && level.GetBlockEntity(pos) is IMergedBlockEntity merged)
        {
            merged.Merge(data);
            return;
        }

        level.SetBlock(pos, state, QuietUpdate, false);
        PlacePartner(level, pos, state);
        if (state.GetBlock() is BaseRailBlock rail)
            rail.NeighborChanged(state, level, pos, level.GetBlockState(pos.Below()).GetBlock(), pos.Below());
        if (data != null && level.GetBlockEntity(pos) is { } entity)
        {
            Load(entity, data, pos);
            entity.SetChanged();
            if (entity is IBlockEntityClientSerializable synced)
                synced.Sync();
        }

        Block block = state.GetBlock();
        if (block is DiodeBlock || BlockData.IsOwn(block))
            block.SetPlacedBy(level, pos, state, null, new ItemInstance(block));
    }

    internal static void Load(BlockEntity entity, CompoundTag data, BlockPos pos)
    {
        CompoundTag tag = data.Copy();
        tag.PutInt("x", pos.X);
        tag.PutInt("y", pos.Y);
        tag.PutInt("z", pos.Z);
        entity.Load(tag);
    }

    internal static (BlockPos Pos, BlockState State)? FindPartner(BlockPos pos, BlockState state)
    {
        return state.GetBlock() switch
        {
            DoorBlock when state.GetValue(DoorBlock.Half) == DoorBlock.Lower =>
                (pos.Above(), state.SetValue(DoorBlock.Half, DoorBlock.Upper)),
            DoublePlantBlock when state.GetValue(DoublePlantBlock.Half) == DoublePlantBlock.LowerHalf =>
                (pos.Above(), state.SetValue(DoublePlantBlock.Half, DoublePlantBlock.UpperHalf)),
            BedBlock when state.GetValue(BedBlock.Part) == BedBlock.BedFoot =>
                (pos.Relative(state.GetValue(HorizontalDirectionalBlock.FacingProperty)),
                    state.SetValue(BedBlock.Part, BedBlock.BedHead)),
            _ => null
        };
    }

    internal static bool IsSecondHalf(BlockState state)
    {
        return state.GetBlock() switch
        {
            DoorBlock => state.GetValue(DoorBlock.Half) == DoorBlock.Upper,
            DoublePlantBlock => state.GetValue(DoublePlantBlock.Half) == DoublePlantBlock.UpperHalf,
            BedBlock => state.GetValue(BedBlock.Part) == BedBlock.BedHead,
            _ => false
        };
    }

    private static void PlacePartner(Level level, BlockPos pos, BlockState state)
    {
        if (FindPartner(pos, state) is { } partner && !level.IsOutsideBuildHeight(partner.Pos))
            level.SetBlock(partner.Pos, partner.State, QuietUpdate, false);
    }

    private static void Evaporate(Level level, BlockPos pos)
    {
        level.PlaySound(null, pos, SoundEvents.FireExtinguish, SoundSource.Blocks, HissVolume,
            HissPitch + (level.Random.NextFloat() - level.Random.NextFloat()) * HissSpread, SoundRange);
        level.SendParticles(ParticleType.ParticleLargeSmoke, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, SmokePuffs,
            SmokeSpread, SmokeSpread, SmokeSpread, 0.0, null);
    }
}

using Arc.Api.Transfer;
using ArcCreate.Fluids.Liquids;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Fluids.Pipes;

internal static class WorldFluid
{
    internal const int FullCauldron = 6;
    private const long HiveAmount = FluidConstants.Bucket / 4;
    private const int Drying = 7;
    private const int SourcesToRefill = 2;
    private const float FizzVolume = 0.5f;
    private const float FizzPitch = 2.6f;
    private const float FizzPitchSpread = 0.8f;
    private const float SoundRange = 16.0f;

    internal static bool IsVessel(BlockState state) => state.GetBlock() is CauldronBlock or BeehiveBlock;

    internal static bool IsOpen(Level level, BlockPos pos, BlockState state)
    {
        return IsVessel(state) || state.GetBlock().MayReplaceWithPlace(level, pos);
    }

    internal static LiquidBlock FluidOf(BlockState state)
    {
        return state.GetBlock() switch
        {
            LiquidBlock water when water.Material == Material.Water => Blocks.Water,
            LiquidBlock lava when lava.Material == Material.Lava => Blocks.Lava,
            LiquidBlock other => other,
            _ => state.GetMaterial() == Material.BubbleColumn ? Blocks.Water : null
        };
    }

    internal static bool IsSource(BlockState state)
    {
        return state.GetBlock() is LiquidBlock
            ? state.GetValue(LiquidBlock.Level) == 0
            : state.GetMaterial() == Material.BubbleColumn;
    }

    internal static FluidVariant At(Level level, BlockPos pos)
    {
        if (!level.HasChunkAt(pos))
            return FluidVariant.Blank;
        BlockState state = level.GetBlockState(pos);
        if (IsSource(state))
            return FluidVariant.Of(FluidOf(state));
        return state.GetBlock() switch
        {
            BeehiveBlock when IsRipe(state) => FluidVariant.Of(CreateFluids.Honey),
            CauldronBlock when state.GetValue(CauldronBlock.Level) == FullCauldron && HasPlainWater(level, pos) =>
                FluidVariant.Of(Blocks.Water),
            _ => FluidVariant.Blank
        };
    }

    internal static long AmountAt(Level level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetBlock() is BeehiveBlock ? HiveAmount : FluidConstants.Bucket;
    }

    private static bool IsRipe(BlockState state)
    {
        return state.GetValue(BeehiveBlock.HoneyLevel) >= BeehiveBlock.MaxHoneyLevels;
    }

    internal static bool HasPlainWater(Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is CauldronBlockEntity { HasCustomColor: false, PotionId: "" };
    }

    internal static void Take(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is CauldronBlock cauldron)
            cauldron.SetWaterLevel(level, pos, state, 0);
        else if (state.GetBlock() is BeehiveBlock)
            level.SetBlock(pos, state.SetValue(BeehiveBlock.HoneyLevel, 0), Block.UpdateAll, false);
        else if (!Refills(level, pos, state))
            level.SetBlock(pos, GetFlowing(FluidOf(state)).DefaultBlockState.SetValue(LiquidBlock.Level, Drying),
                Block.UpdateAll, false);
    }

    internal static bool CanSpill(Level level, BlockPos pos, FluidVariant fluid)
    {
        if (!level.HasChunkAt(pos))
            return false;
        BlockState state = level.GetBlockState(pos);
        if (!state.GetBlock().MayReplaceWithPlace(level, pos))
            return false;
        if (fluid.Fluid is StoredFluidBlock)
            return true;
        return FluidOf(state) is not { } present || present == fluid.Fluid && !IsSource(state);
    }

    internal static void Spill(Level level, BlockPos pos, FluidVariant fluid)
    {
        if (fluid.Fluid.Material == Material.Water && level.Dimension.IsUltraWarm())
        {
            level.PlaySound(null, pos, SoundEvents.FireExtinguish, SoundSource.Blocks, FizzVolume,
                FizzPitch + (level.Random.NextFloat() - level.Random.NextFloat()) * FizzPitchSpread, SoundRange);
            return;
        }

        level.SetBlock(pos, GetFlowing(fluid.Fluid).DefaultBlockState, Block.UpdateAll, false);
    }

    private static LiquidBlock GetFlowing(LiquidBlock fluid)
    {
        return fluid == Blocks.Water ? Blocks.FlowingWater : fluid == Blocks.Lava ? Blocks.FlowingLava : fluid;
    }

    private static bool Refills(Level level, BlockPos pos, BlockState state)
    {
        if (state.GetMaterial() != Material.Water)
            return false;
        BlockState below = level.GetBlockState(pos.Below());
        if (!below.GetMaterial().IsSolid() && !(below.GetMaterial() == Material.Water && IsSource(below)))
            return false;
        int sources = 0;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            BlockState beside = level.GetBlockState(pos.Relative(side));
            if (beside.GetMaterial() == Material.Water && IsSource(beside))
                sources++;
        }

        return sources >= SourcesToRefill;
    }
}

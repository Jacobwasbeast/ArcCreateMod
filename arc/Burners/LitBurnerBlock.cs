using System;
using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcCreate.Fans.Treatments;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Burners;

public sealed class LitBurnerBlock : CageBlock, IAirCatalyst
{
    private const int RegularLight = 12;
    private const int SoulLight = 9;
    private const int LavaChance = 5;

    private static readonly Tag<Item> s_soulBases = TagRegistry.Item(
        new Identifier("minecraft:soul_fire_base_blocks"));

    public LitBurnerBlock()
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Flame, FlameType.Regular));
    }

    internal static EnumProperty<FlameType> Flame { get; } = new("flame_type", typeof(FlameType),
        new HashSet<FlameType> { FlameType.Regular, FlameType.Soul });

    public AirCatalyst GetCatalyst(BlockState state) => IsSoul(state) ? AirCatalyst.Haunting : AirCatalyst.Smoking;

    public override int GetLightEmission(BlockState state) => IsSoul(state) ? SoulLight : RegularLight;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos) => IsSoul(state) ? 2 : 1;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        ItemInstance held = player.GetMainHandItem();
        return held.GetItem() is ShovelItem || TurnsSoul(state, held);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() is ShovelItem)
        {
            level.PlaySound(player, pos, SoundEvents.FireExtinguish, SoundSource.Blocks, 0.5f, 2.0f, SoundRange);
            if (level.IsClientSide)
                return true;
            held.HurtAndBreak(1, player);
            level.SetBlock(pos, CreateMod.BurnerBlock.DefaultBlockState, UpdateAll, false);
            return true;
        }

        if (!TurnsSoul(state, held))
            return false;
        level.PlaySound(player, pos, SoundType.SoulSand.PlaceSound, SoundSource.Blocks, 1.0f,
            level.Random.NextFloat() * 0.4f + 0.8f, SoundRange);
        if (!level.IsClientSide)
            level.SetBlock(pos, state.SetValue(Flame, FlameType.Soul), UpdateAll, false);
        return true;
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        Crackle(level, pos, random, 0.25f, 0.25f);
        level.AddParticle(ParticleType.ParticleLargeSmoke, pos.X + 0.5 + Scatter(random),
            pos.Y + random.NextDouble() + random.NextDouble(), pos.Z + 0.5 + Scatter(random), 0.0, 0.07, 0.0,
            Array.Empty<int>());
        if (!IsSoul(state) && random.NextInt(LavaChance) == 0)
            level.AddParticle(ParticleType.ParticleLava, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5,
                random.NextFloat() / 2.0f, 5.0E-5, random.NextFloat() / 2.0f, Array.Empty<int>());
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(Flame, data == 0 ? FlameType.Regular : FlameType.Soul);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => IsSoul(state) ? 1 : 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Flame }, 1);
    }

    private static bool IsSoul(BlockState state) => state.GetValue(Flame) == FlameType.Soul;

    private static bool TurnsSoul(BlockState state, ItemInstance held)
    {
        return !IsSoul(state) && !held.IsEmpty() && s_soulBases.Contains(held.GetItem());
    }

    private static double Scatter(Random random) => (random.NextDouble() - 0.5) * 2.0 / 3.0;
}

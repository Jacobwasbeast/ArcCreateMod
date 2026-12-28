using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Wrenches;

public sealed class WrenchItem : Item
{
    private const float Volume = 0.25f;
    private const float TurnPitch = 1.25f;
    private const float RemovePitch = 0.75f;
    private const float SoundRange = 16.0f;

    private static readonly Tag<Block> s_removable = TagRegistry.Block(new Identifier(CreateMod.Id, "wrench_pickup"));

    public WrenchItem()
    {
        SetMaxStackSize(1);
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockState state = level.GetBlockState(pos);
        var wrenchable = state.GetBlock() as IWrenchable;
        bool removes = player.IsSneaking();
        if (!player.Abilities.MayBuild ||
            wrenchable == null && !(removes && s_removable.Contains(state.GetBlock())))
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        if (simulate || level.IsClientSide)
            return InteractionResult.Success;
        if (removes && wrenchable is IStrippable covered && covered.Strip(level, pos, state, player, hitX, hitY, hitZ))
            return InteractionResult.Success;

        if (removes && wrenchable is IWrenchTarget target)
            pos = target.GetWrenched(level, pos, state);
        if (removes)
        {
            if (wrenchable is IWrenchRemoved removed)
                removed.OnWrenchRemoval(level, pos, player);
            Remove(level, pos, player);
            PlayRemoval(level, pos);
        }
        else if (!(wrenchable is IWrenchedPart part &&
                   part.Adjust(player, level, pos, state, direction, hitX, hitY, hitZ)) &&
                 wrenchable.Turn(level, pos, state, direction, player))
        {
            PlayTurn(level, pos);
        }

        return InteractionResult.Success;
    }

    internal static void PlayTurn(Level level, BlockPos pos)
    {
        level.PlaySound(null, pos, SoundEvents.WoodenTrapdoorClose, SoundSource.Blocks, Volume,
            TurnPitch * (level.Random.NextFloat() + 0.5f), SoundRange);
    }

    internal static void PlayRemoval(Level level, BlockPos pos)
    {
        float pitch = RemovePitch * (level.Random.NextFloat() * 0.5f + 0.5f);
        level.PlaySound(null, pos, SoundEvents.ItemPickup, SoundSource.Blocks, Volume, pitch, SoundRange);
        level.PlaySound(null, pos, SoundType.NetheriteBlock.HitSound, SoundSource.Blocks, Volume, pitch, SoundRange);
    }

    private static void Remove(Level level, BlockPos pos, Player player)
    {
        level.DestroyBlock(pos, !player.Abilities.Instabuild);
        List<Entity> dropped = level.GetEntitiesOfClass(typeof(ItemEntity),
            AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1.0, pos.Y + 1.0, pos.Z + 1.0));
        foreach (Entity entity in dropped.ToArray())
        {
            var item = (ItemEntity)entity;
            if (item.TickCount > 0)
                continue;
            item.PickupDelay = 0;
            item.PlayerTouch(player);
        }
    }
}

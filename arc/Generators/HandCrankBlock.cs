using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Generators;

public sealed class HandCrankBlock : FacingKineticBlock
{
    internal const float TurnSpeed = 32.0f;
    private const float HungerPerTurn = 0.01f;
    private const double Low = 1.0 / 16.0;
    private const double High = 15.0 / 16.0;
    private const double Top = 0.5;

    private static readonly AABB[] s_shapes =
    {
        AABB.NewPermanent(Low, Top, Low, High, 1.0, High),
        AABB.NewPermanent(Low, 0.0, Low, High, Top, High),
        AABB.NewPermanent(Low, Low, Top, High, High, 1.0),
        AABB.NewPermanent(Low, Low, 0.0, High, High, Top),
        AABB.NewPermanent(Top, Low, Low, 1.0, High, High),
        AABB.NewPermanent(0.0, Low, Low, Top, High, High)
    };

    public HandCrankBlock() : base(Material.Wood)
    {
    }

    public override bool HasShaftTowards(BlockState state, Direction face) => face == FacingOf(state).GetOpposite();

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.HandCrankType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shapes[FacingOf(state).Data3D];
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction shaft = placer.IsSneaking() ? null : FindShaft(level, pos);
        return DefaultBlockState.SetValue(Facing, shaft?.GetOpposite() ?? direction);
    }

    public override bool CanStand(Level level, BlockPos pos, BlockState state)
    {
        BlockPos support = pos.Relative(FacingOf(state).GetOpposite());
        BlockState held = level.GetBlockState(support);
        var boxes = new List<AABB>();
        held.GetBlock().AddCollisionAABBs(held, level, support, AABB.NewTemp(support.X, support.Y, support.Z,
            support.X + 1.0, support.Y + 1.0, support.Z + 1.0), boxes, null, false);
        return boxes.Count > 0;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && fromPos == pos.Relative(FacingOf(state).GetOpposite()) &&
            !CanStand(level, pos, state))
            level.DestroyBlock(pos, true);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return !player.IsSpectator();
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.IsSpectator())
            return false;
        if (!level.IsClientSide && level.GetBlockEntity(pos) is HandCrankBlockEntity crank)
        {
            crank.Turn(player.IsSneaking());
            player.CauseFoodExhaustion(TurnSpeed * HungerPerTurn);
        }

        return true;
    }
}

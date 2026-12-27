using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Contraptions.Sails;

public sealed class SailBlock : TurnableBlock
{
    private const float BounceFactor = 0.26f;
    private const float ItemBounceFactor = 0.8f;
    private const float DyePitch = 1.1f;
    private const float DyePitchSpread = 0.2f;
    private const float SoundRange = 16.0f;

    private static readonly BoxShape s_canvasShape = new((0, 5, 0, 16, 10, 16));
    private static readonly BoxShape s_frameShape = new((0, 5, 0, 16, 9, 2), (0, 5, 14, 16, 9, 16),
        (0, 5, 2, 2, 9, 14), (14, 5, 2, 16, 9, 14));

    private readonly DyeColor _color;

    public SailBlock(DyeColor color) : base(Material.Wood)
    {
        _color = color;
    }

    internal bool IsFrame => _color == null;
    internal string Name => IsFrame ? "sail_frame" : _color.GetJavaName() + "_sail";
    private BoxShape Shape => IsFrame ? s_frameShape : s_canvasShape;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Facing, Direction.FromVec3(placer.GetViewVector(1.0f)).GetOpposite());
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        Direction facing = FacingOf(state);
        return Shape.GetOutline(facing, AxisMath.Across(facing.Axis, true));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        Direction facing = FacingOf(state);
        Shape.Collide(pos, entityBox, collidingBoxes, facing, AxisMath.Across(facing.Axis, true));
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        Item held = player.GetMainHandItem().GetItem();
        return player.MayBuild() && (held is ShearsItem || !IsFrame && DyeItem.GetColor(held) != null);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!TestUse(level, pos, state, player))
            return false;
        if (level.IsClientSide)
            return true;
        DyeColor color = null;
        if (player.GetItemInHand(hand).GetItem() is ShearsItem)
        {
            level.PlaySound(null, pos, SoundEvents.SheepShear, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
        }
        else
        {
            color = DyeItem.GetColor(player.GetItemInHand(hand).GetItem());
            level.PlaySound(null, pos, SoundEvents.SlimeSquish, SoundSource.Blocks, 1.0f,
                DyePitch - level.Random.NextFloat() * DyePitchSpread, SoundRange);
        }

        SailPainting.Paint(level, pos, state, CreateContraptions.FindSail(color), (hitX, hitY, hitZ));
        return true;
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData)
    {
        Item held = tooltipData.ItemInstance?.GetItem();
        if (held is ShearsItem)
            return StringId.TooltipsShear;
        return !IsFrame && DyeItem.IsDye(held) ? StringId.TooltipsDye : base.GetInteractTooltip(tooltipData);
    }

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override Item GetResource(BlockState state, Random random, int lootBonus)
    {
        return Item.ByBlock(IsFrame ? this : CreateContraptions.FindSail(DyeColor.White));
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(GetResource(state, level.Random, 0));
    }

    public override void FallOn(Level level, BlockPos pos, Entity entity, float fallDistance)
    {
        if (IsFrame)
            base.FallOn(level, pos, entity, fallDistance);
        else
            entity.CauseFallDamage(fallDistance, 0.0f);
    }

    public override void UpdateEntityAfterFallOn(Level level, Entity entity)
    {
        if (IsFrame || entity.IsSneaking() || entity.Yd >= 0.0)
            base.UpdateEntityAfterFallOn(level, entity);
        else
            entity.Yd *= -BounceFactor * (entity is LivingEntity ? 1.0f : ItemBounceFactor);
    }
}

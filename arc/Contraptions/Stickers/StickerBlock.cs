using System;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Stickers;

public sealed class StickerBlock : TurnableBlock, IEntityBlock
{
    private const int FacingMask = 7;
    private const int PoweredBit = 8;
    private const int ExtendedBit = 16;
    private const float ItemBounce = 0.8f;
    private const double SlowestSpeed = 0.1;
    private const double Drag = 0.4;
    private const double DragPerSpeed = 0.2;

    private static readonly AbstractProperty<bool> s_powered =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    private static readonly AbstractProperty<bool> s_extended =
        (AbstractProperty<bool>)BooleanProperty.Create("extended");

    public StickerBlock() : base(Material.Stone)
    {
        BlockEntity = true;
        RegisterDefaultState(DefaultBlockState.SetValue(s_powered, false).SetValue(s_extended, false));
    }

    internal static bool IsExtended(BlockState state)
    {
        return state.GetBlock() is StickerBlock && state.GetValue(s_extended);
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateContraptions.StickerType.Instantiate();

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer)
            .SetValue(s_powered, level.HasNeighborSignal(pos));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        bool isPowered = level.HasNeighborSignal(pos);
        if (level.IsClientSide || state.GetValue(s_powered) == isPowered)
            return;
        state = state.SetValue(s_powered, isPowered);
        if (isPowered)
            state = state.SetValue(s_extended, !state.GetValue(s_extended));
        level.SetBlock(pos, state, UpdateClients, false);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override void FallOn(Level level, BlockPos pos, Entity entity, float fallDistance)
    {
        if (IsUpright(level, pos) && !entity.IsSneaking())
            entity.CauseFallDamage(fallDistance, 0.0f);
        else
            base.FallOn(level, pos, entity, fallDistance);
    }

    public override void UpdateEntityAfterFallOn(Level level, Entity entity)
    {
        var below = new BlockPos(entity.X, entity.Y - 1.0, entity.Z);
        if (entity.IsSneaking() || !IsUpright(level, below))
            base.UpdateEntityAfterFallOn(level, entity);
        else if (entity.Yd < 0.0)
            entity.Yd *= entity is LivingEntity ? -1.0f : -ItemBounce;
    }

    public override void StepOn(Level level, BlockPos pos, Entity entity)
    {
        double speed = Math.Abs(entity.Yd);
        if (speed < SlowestSpeed && !entity.IsSneaking() && IsUpright(level, pos))
        {
            double kept = Drag + speed * DragPerSpeed;
            entity.Xd *= kept;
            entity.Zd *= kept;
        }

        base.StepOn(level, pos, entity);
    }

    public override BlockState GetBlockState(int data)
    {
        return base.GetBlockState(data & FacingMask).SetValue(s_powered, (data & PoweredBit) != 0)
            .SetValue(s_extended, (data & ExtendedBit) != 0);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        return FacingOf(state).Data3D | (state.GetValue(s_powered) ? PoweredBit : 0) |
               (state.GetValue(s_extended) ? ExtendedBit : 0);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        StoresAllStates = true;
        return new BlockStateDefinition(this, new Property[] { Facing, s_powered, s_extended }, 3);
    }

    private bool IsUpright(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        return state.GetBlock() == this && FacingOf(state) == Direction.UP;
    }
}

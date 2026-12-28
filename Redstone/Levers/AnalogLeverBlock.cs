using System;
using ArcCreate.Decoration;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Redstone.Levers;

public sealed class AnalogLeverBlock : AttachedBlock, IEntityBlock
{
    private const float ClickVolume = 0.2f;
    private const float LowestPitch = 0.25f;
    private const float PitchSpan = 0.5f;
    private const int PitchStart = 5;
    private const float SoundRange = 16.0f;
    private const float SparkChance = 0.25f;
    private const double SparkForward = 0.1;
    private const double SparkOutward = 0.2;

    private static readonly DirectionalBoxes s_floor = new((5.0, 0.0, 4.0, 11.0, 6.0, 12.0));
    private static readonly BoxSet s_floorAcross = new((4.0, 0.0, 5.0, 12.0, 6.0, 11.0));
    private static readonly BoxSet s_ceilingAcross = new((4.0, 10.0, 5.0, 12.0, 16.0, 11.0));

    public AnalogLeverBlock() : base(Material.Decoration)
    {
        BlockEntity = true;
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateRedstone.AnalogLeverType.Instantiate();

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => NullAABB;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override bool TestUse() => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override bool IsSignalSource(BlockState state) => true;

    public override int GetSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return levelSource.GetBlockEntity(pos) is AnalogLeverBlockEntity lever ? lever.Strength : 0;
    }

    public override int GetDirectSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return OutwardOf(state) == direction ? GetSignal(state, levelSource, pos, direction) : 0;
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (GetSignal(state, level, pos, Direction.UP) != 0 && random.NextFloat() < SparkChance)
            Spark(level, pos, state);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (GetSignal(state, level, pos, Direction.UP) != 0)
            UpdateNeighbours(level, pos, state);
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        BlockPos pos = hit.AsBlockPos;
        if (level.GetBlockEntity(pos) is not AnalogLeverBlockEntity lever)
            return InteractionResult.Pass;
        if (level.IsClientSide)
        {
            Spark(level, pos, level.GetBlockState(pos));
            return InteractionResult.Success;
        }

        lever.Pull(player.IsSneaking());
        float pitch = LowestPitch + (float)(lever.Strength + PitchStart) / AnalogLeverBlockEntity.Strongest *
            PitchSpan;
        level.PlaySound(null, pos, SoundEvents.LeverClick, SoundSource.Blocks, ClickVolume, pitch, SoundRange);
        return InteractionResult.Success;
    }

    internal void ShowStrength(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() == this)
            UpdateNeighbours(level, pos, state);
    }

    protected override bool Holds(Level level, BlockPos pos, Direction side)
    {
        return ButtonBlock.CanAttachTo(level, pos, side.GetOpposite());
    }

    protected override BoxSet GetBoxes(BlockState state)
    {
        Direction outward = OutwardOf(state);
        if (outward.Axis != DirectionAxis.Y || FacingOf(state).Axis != DirectionAxis.X)
            return s_floor.Get(outward);
        return outward == Direction.UP ? s_floorAcross : s_ceilingAcross;
    }

    private static void Spark(Level level, BlockPos pos, BlockState state)
    {
        Direction back = FacingOf(state).GetOpposite();
        Direction inward = OutwardOf(state).GetOpposite();
        level.AddParticle(ParticleType.ParticleRedDust,
            pos.X + 0.5 + SparkForward * back.StepX + SparkOutward * inward.StepX,
            pos.Y + 0.5 + SparkForward * back.StepY + SparkOutward * inward.StepY,
            pos.Z + 0.5 + SparkForward * back.StepZ + SparkOutward * inward.StepZ, 0.0, 0.0, 0.0,
            Array.Empty<int>());
    }
}

using System;
using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Gauges;

public sealed class GaugeBlock : SidewaysKineticBlock
{
    private const float SignalScale = 14.0f;
    private const int StrongestSignal = 15;
    private const int AlarmParticles = 4;
    private const float ParticleChance = 0.25f;
    private const double ParticleDepth = 0.55;
    private const double ParticleRadius = 0.3;
    private const float ColourSteps = 255.0f;

    private static readonly BoxShape s_shape = new((1, 0, 0, 15, 2, 16), (2, 2, 1, 14, 14, 15));

    private readonly Func<BlockEntity> _create;

    public GaugeBlock(Func<BlockEntity> create) : base(Material.Wood)
    {
        _create = create;
        StoresAllStates = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.UP).SetValue(AlongFirst, false));
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => _create();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shape.GetOutline(FacingOf(state), GetRotationAxis(state));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        s_shape.Collide(pos, entityBox, collidingBoxes, FacingOf(state), GetRotationAxis(state));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState against = level.GetBlockState(pos.Relative(direction.GetOpposite()));
        Direction ahead = placer.GetDirection();
        if (against.GetBlock() is not KineticBlock block || !block.HasShaftTowards(against, direction))
            return Place(level, pos, direction, ahead.Axis != DirectionAxis.X);
        bool isPositive = AxisMath.IsPositive(Direction.FromVec3(placer.GetViewVector(1.0f)));
        if (direction.Axis == DirectionAxis.X)
            return Place(isPositive ? Direction.North : Direction.South, true);
        return direction.Axis == DirectionAxis.Y
            ? Place(ahead.GetOpposite(), ahead.Axis == DirectionAxis.X)
            : Place(isPositive ? Direction.West : Direction.East, false);
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is GaugeBlockEntity gauge
            ? (int)MathF.Ceiling(Math.Clamp(gauge.Target * SignalScale, 0.0f, StrongestSignal))
            : 0;
    }

    internal bool ShowsDial(Level level, BlockPos pos, BlockState state, Direction face)
    {
        DirectionAxis axis = GetRotationAxis(state);
        Direction facing = FacingOf(state);
        if (face.Axis == DirectionAxis.Y || face == facing.GetOpposite() || face.Axis == axis ||
            axis == DirectionAxis.Y && face != facing)
            return false;
        return !level.IsSolidRender(pos.Relative(face));
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (level.GetBlockEntity(pos) is not GaugeBlockEntity gauge || gauge.Target == 0.0f)
            return;
        bool isAlarmed = gauge.Target > 1.0f;
        foreach (Direction face in DirectionPlane.Horizontal.Iterator())
        {
            if (!ShowsDial(level, pos, state, face) || !isAlarmed && random.NextFloat() > ParticleChance)
                continue;
            for (int i = 0; i < (isAlarmed ? AlarmParticles : 1); i++)
                AddParticle(level, pos, face, gauge.Colour, random.NextFloat() * MathF.Tau);
        }
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, AlongFirst }, 2);
    }

    private static void AddParticle(Level level, BlockPos pos, Direction face, int colour, float angle)
    {
        double across = MathF.Cos(angle) * ParticleRadius;
        double up = MathF.Sin(angle) * ParticleRadius;
        level.AddParticle(ParticleType.ParticleRedDust, pos.X + 0.5 + face.StepX * ParticleDepth + face.StepZ * across,
            pos.Y + 0.5 + up, pos.Z + 0.5 + face.StepZ * ParticleDepth + face.StepX * across,
            Math.Max(colour >> 16 & 0xff, 1) / ColourSteps, (colour >> 8 & 0xff) / ColourSteps,
            (colour & 0xff) / ColourSteps, Array.Empty<int>());
    }
}

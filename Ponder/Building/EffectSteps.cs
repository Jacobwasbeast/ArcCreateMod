using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Glue;
using ArcCreate.Kinetics;
using ArcCreate.Ponder.Playback;
using ArcCreate.Rendering;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Building;

internal sealed class EffectSteps
{
    private const int SuccessColour = 0x80FF80;
    private const int RedstoneColour = 0xFF0000;
    private const int IndicatorAmount = 10;
    private const int IndicatorCycles = 2;
    private const int ForwardColour = 0xEB5E0B;
    private const int BackwardColour = 0x1687A7;
    private const float LeastRed = 1.0E-4f;

    private readonly SceneBuilder _scene;
    private readonly Random _random = new();

    internal EffectSteps(SceneBuilder scene)
    {
        _scene = scene;
    }

    internal void EmitParticles(Vector3d at, ParticleEmitter emitter, float perTick, int ticks)
    {
        _scene.Add(new ParticleStep(at, emitter, perTick, ticks));
    }

    internal static ParticleEmitter SimpleEmitter(ParticleType type, Vector3d motion, params int[] arguments)
    {
        return (particles, at) => particles.Add(type.Id, at.X, at.Y, at.Z, motion.X, motion.Y, motion.Z, arguments);
    }

    internal ParticleEmitter WithinBlockSpace(ParticleType type, Vector3d motion, params int[] arguments)
    {
        return (particles, at) => particles.Add(type.Id, Math.Floor(at.X) + _random.NextDouble(),
            Math.Floor(at.Y) + _random.NextDouble(), Math.Floor(at.Z) + _random.NextDouble(), motion.X, motion.Y,
            motion.Z, arguments);
    }

    internal void IndicateSuccess(BlockPos pos) => CreateRedstoneParticles(pos, SuccessColour, IndicatorAmount);

    internal void IndicateRedstone(BlockPos pos) => CreateRedstoneParticles(pos, RedstoneColour, IndicatorAmount);

    internal void CreateRedstoneParticles(BlockPos pos, int colour, int amount)
    {
        var tint = new Vector3d(Math.Max((colour >> 16 & 0xFF) / 255.0f, LeastRed), (colour >> 8 & 0xFF) / 255.0f,
            (colour & 0xFF) / 255.0f);
        EmitParticles(Vector3d.CentreOf(pos), WithinBlockSpace(ParticleType.ParticleRedDust, tint), amount,
            IndicatorCycles);
    }

    internal void RotationSpeedIndicator(BlockPos pos) => ShowSpin(pos, false);

    internal void RotationDirectionIndicator(BlockPos pos) => ShowSpin(pos, true);

    internal void SuperGlue(BlockPos pos, Direction side, bool coversBlock)
    {
        _scene.Run(stage => GlueEffects.CoverFace(stage.World.Stage, pos, side, coversBlock));
    }

    private void ShowSpin(BlockPos pos, bool showsDirection)
    {
        _scene.Run(stage =>
        {
            BlockState state = stage.World.GetBlock(pos);
            if (state.GetBlock() is not KineticBlock block ||
                stage.World.Stage.GetBlockEntity(pos) is not KineticBlockEntity entity)
                return;
            float speed = entity.TheoreticalSpeed;
            int colour = showsDirection
                ? speed > 0.0f ? ForwardColour : BackwardColour
                : SpeedLevel.Of(speed).Colour;
            SpinRingProvider.Show(stage.World.Stage, pos, block, block.GetRotationAxis(state), speed, colour);
        });
    }
}

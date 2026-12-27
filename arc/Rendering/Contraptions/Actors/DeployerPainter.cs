using System;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Deployers;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions.Actors;

internal sealed class DeployerPainter : ActorPainter
{
    private const double WorkSpeed = 0.5;
    private const double WorkReach = 0.25;
    private const double Furthest = 0.5;

    internal override void Draw(ActorContext context, float partialTicks)
    {
        BlockState state = context.State;
        Direction facing = FacingKineticBlock.FacingOf(state);
        BlockPos pos = context.Block.Pos;
        var offset = (float)FindOffset(context, partialTicks);
        SpinningPart hand = MovedDeployer.GetMode(context.Block.ClientData) == DeployerMode.Punch
            ? MachineParts.PunchingHand
            : MachineParts.PointingHand;
        DirectionAxis axis = KineticBlock.AxisOf(state);
        SpinningParts.Shaft.Draw(pos.X, pos.Y, pos.Z, AxisMath.Positive(axis), axis,
            RotationClock.GetOffset(axis, pos));
        DeployerRenderer.DrawArm(state, hand, pos.X + facing.StepX * offset, pos.Y + facing.StepY * offset,
            pos.Z + facing.StepZ * offset);
    }

    private static double FindOffset(ActorContext context, float partialTicks)
    {
        if (context.IsDisabled)
            return 0.0;
        if (context.Contraption.IsStalled || context.IsStill || context.Position is not Vector3d position)
            return Math.Sin(RotationClock.GetTime(partialTicks) * WorkSpeed) * WorkReach + WorkReach;
        Vector3d centre = Vector3d.CentreOf(position.ToBlockPos());
        double distance = (position - centre).Length;
        double next = (position + context.Motion - centre).Length;
        return Furthest - Math.Clamp(distance + (next - distance) * partialTicks, 0.0, 1.0);
    }
}

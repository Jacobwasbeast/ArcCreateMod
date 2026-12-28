using ArcCreate.Contraptions.Gantries;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class GantryCarriageRenderer : KineticRenderer
{
    private const float WheelRatio = 0.5f;
    private const float WheelDepth = 9.0f / 16.0f;
    private const float QuarterTurn = 90.0f;
    private const float HalfTurn = 180.0f;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        if (block is not GantryCarriageBlock carriage)
            return;
        DirectionAxis axis = carriage.GetRotationAxis(state);
        SpinningParts.Shaft.Draw(x, y, z, AxisMath.Positive(axis), axis,
            Turned(entity.Speed, partialTicks) + GetOffset(axis, entity.Pos));
        Direction facing = FacingKineticBlock.FacingOf(state);
        bool isAcross = state.GetValue(SidewaysKineticBlock.AlongFirst) == (facing.Axis == DirectionAxis.X);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        GlStateManager.Rotatef(GetYaw(facing), 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(facing == Direction.UP ? 0.0f : facing == Direction.Down ? HalfTurn : QuarterTurn, 1.0f,
            0.0f, 0.0f);
        GlStateManager.Rotatef(isAcross ? QuarterTurn : 0.0f, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(0.0f, -WheelDepth, 0.0f);
        GlStateManager.Rotatef(-GetWheelAngle(entity, carriage.GetCrossAxis(state), axis, facing, partialTicks), 1.0f,
            0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, WheelDepth, 0.0f);
        GantryParts.Wheels.DrawHere(Direction.UP);
        GlStateManager.PopMatrix();
    }

    private static float GetWheelAngle(KineticBlockEntity entity, DirectionAxis cross, DirectionAxis axis,
        Direction facing, float partialTicks)
    {
        BlockPos shown = AxisMath.IsPositive(facing) ? entity.Pos : entity.Pos.Relative(facing.GetOpposite());
        float angle = Turned(entity.Speed * WheelRatio, partialTicks) + GetOffset(axis, shown);
        bool isMirrored = cross == DirectionAxis.X && facing == Direction.UP ||
                          cross == DirectionAxis.Y && (facing == Direction.North || facing == Direction.East);
        return isMirrored ? -angle : angle;
    }

    private static float GetYaw(Direction facing)
    {
        if (facing.Axis == DirectionAxis.X)
            return facing == Direction.East ? QuarterTurn : -QuarterTurn;
        return facing == Direction.North ? HalfTurn : 0.0f;
    }
}

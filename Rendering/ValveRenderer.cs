using ArcCreate.Fluids.Pipes;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class ValveRenderer : KineticRenderer
{
    private const float QuarterTurn = 90.0f;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        DirectionAxis shaft = block.GetRotationAxis(state);
        SpinningParts.Shaft.Draw(x, y, z, AxisMath.Positive(shaft), shaft,
            Turned(entity.Speed, partialTicks) + GetOffset(shaft, entity.Pos));
        Direction facing = FacingKineticBlock.FacingOf(state);
        DirectionAxis pipe = ((ValveBlock)block).GetCrossAxis(state);
        float turn = -QuarterTurn * ((ValveBlockEntity)entity).GetPointer(partialTicks);
        if (pipe == DirectionAxis.Y || shaft == DirectionAxis.X)
            turn += QuarterTurn;
        if (!AxisMath.IsPositive(facing))
            turn = -turn;
        SpinningParts.ValvePointer.Draw(x, y, z, facing, facing.Axis, GetRest(facing) + turn);
    }

    private static float GetRest(Direction facing)
    {
        if (facing.Axis == DirectionAxis.X)
            return QuarterTurn;
        return facing == Direction.North ? 2.0f * QuarterTurn : 0.0f;
    }
}

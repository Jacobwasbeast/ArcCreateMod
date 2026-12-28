using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class RelayRenderer : KineticRenderer
{
    private const float LargeToothOffset = 11.25f;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        DirectionAxis axis = block.GetRotationAxis(state);
        Direction towards = AxisMath.Positive(axis);
        float offset = GetOffset(axis, entity.Pos);
        float angle = Turned(entity.Speed, partialTicks) + offset;
        if (block.Cog == CogSize.None)
        {
            SpinningParts.Shaft.Draw(x, y, z, towards, axis, angle);
            return;
        }

        bool isLarge = block.Cog == CogSize.Large;
        bool isWhole = block.HasShaftTowards(state, towards) && block.HasShaftTowards(state, towards.GetOpposite());
        if (isWhole && !isLarge)
        {
            SpinningParts.Cogwheel.Draw(x, y, z, towards, axis, angle);
            return;
        }

        SpinningPart rim = isLarge ? SpinningParts.LargeCogwheel : SpinningParts.CogwheelRim;
        rim.Draw(x, y, z, towards, axis, isLarge && offset == 0.0f ? angle + LargeToothOffset : angle);
        if (isWhole)
        {
            SpinningParts.CogwheelShaft.Draw(x, y, z, towards, axis, angle);
            return;
        }

        DrawShaft(block, state, towards, (x, y, z), angle);
        DrawShaft(block, state, towards.GetOpposite(), (x, y, z), angle);
    }

    private static void DrawShaft(KineticBlock block, BlockState state, Direction side,
        (float X, float Y, float Z) place, float angle)
    {
        if (block.HasShaftTowards(state, side))
            SpinningParts.ShaftHalf.Draw(place.X, place.Y, place.Z, side, side.Axis, angle);
    }
}

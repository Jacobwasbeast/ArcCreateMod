using System;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class FanRenderer : KineticRenderer
{
    private const float BladeRatio = 5.0f;
    private const float SlowestBlade = 80.0f;
    private const float FastestBlade = 1280.0f;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        Direction back = FacingKineticBlock.FacingOf(state).GetOpposite();
        SpinningParts.ShaftHalf.Draw(x, y, z, back, back.Axis,
            Turned(entity.Speed, partialTicks) + GetOffset(back.Axis, entity.Pos));
        float blades = Math.Sign(entity.Speed) *
                       Math.Clamp(Math.Abs(entity.Speed) * BladeRatio, SlowestBlade, FastestBlade);
        SpinningParts.Propeller.Draw(x, y, z, back, back.Axis, Turned(blades, partialTicks));
    }
}

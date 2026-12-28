using Arc.Api.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class PortableParts
{
    private const float MiddleStart = 0.375f;

    private readonly SpinningPart _middle;
    private readonly SpinningPart _litMiddle;
    private readonly SpinningPart _top;

    private PortableParts(string model)
    {
        _middle = new SpinningPart(model + "/block_middle", Direction.UP);
        _litMiddle = new SpinningPart(model + "/block_middle_powered", Direction.UP);
        _top = new SpinningPart(model + "/block_top", Direction.UP);
    }

    internal static PortableParts Items { get; } = new("block/portable_storage_interface");
    internal static PortableParts Fluids { get; } = new("block/portable_fluid_interface");

    internal void Request(ModelLoadingContext context)
    {
        _middle.Request(context);
        _litMiddle.Request(context);
        _top.Request(context);
    }

    internal void Draw(Direction facing, bool isLit, float reach, float x, float y, float z)
    {
        Draw(isLit ? _litMiddle : _middle, facing, reach / 2.0f + MiddleStart, x, y, z);
        Draw(_top, facing, reach, x, y, z);
    }

    private static void Draw(SpinningPart part, Direction facing, float ahead, float x, float y, float z)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f + facing.StepX * ahead, y + 0.5f + facing.StepY * ahead,
            z + 0.5f + facing.StepZ * ahead);
        part.DrawHere(facing);
        GlStateManager.PopMatrix();
    }
}

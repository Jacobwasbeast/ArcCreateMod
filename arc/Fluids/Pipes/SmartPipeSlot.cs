using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Fluids.Pipes;

internal static class SmartPipeSlot
{
    private const float Tilt = 45.0f;

    internal static FilterSlot Find(BlockState state)
    {
        Direction facing = SmartPipeBlock.FacingOf(state);
        AttachFace face = SmartPipeBlock.FaceOf(state);
        if (face == GrindstoneBlock.Wall)
            return new FilterSlot(facing, 11.4f, 15.45f, Tilt);
        return face == GrindstoneBlock.Ceiling
            ? new FilterSlot(facing, 0.55f, 4.6f, -Tilt, true)
            : new FilterSlot(facing, 15.45f, 4.625f, Tilt, true);
    }
}

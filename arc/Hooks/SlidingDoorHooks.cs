using Arc;
using ArcCreate.Decoration.Doors;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Hooks;

[Mixin(typeof(DoorBlock))]
public static class SlidingDoorHooks
{
    [Inject("IsDoor", At.Head)]
    public static void CountSliding(Block block, ref CallbackInfo ci, ref bool result)
    {
        if (block is not SlidingDoorBlock)
            return;
        result = true;
        ci.Cancel();
    }

    [Inject("IsWoodenDoor(BlockState)", At.Head)]
    public static void OpenByHand(BlockState state, ref CallbackInfo ci, ref bool result)
    {
        if (state.GetBlock() is not SlidingDoorBlock)
            return;
        result = true;
        ci.Cancel();
    }

    [Inject("SetOpen", At.Head)]
    public static void Slide(DoorBlock self, Level level, BlockPos pos, bool open, ref CallbackInfo ci)
    {
        if (self is not SlidingDoorBlock door)
            return;
        door.SlideTo(level, pos, open);
        ci.Cancel();
    }
}

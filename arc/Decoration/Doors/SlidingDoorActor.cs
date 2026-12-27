using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Interactions;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Sounds;

namespace ArcCreate.Decoration.Doors;

internal sealed class SlidingDoorActor : ActorBehaviour
{
    private const string OpenTag = "Open";
    private const double Depth = 0.45;
    private const float Volume = 0.125f;
    private const float SoundRange = 16.0f;

    public override bool TicksWhileDisabled => true;

    public override void Tick(ActorContext context)
    {
        bool open = context.State.GetValue(DoorBlock.Open);
        if (!context.Level.IsClientSide)
        {
            if (open && !context.Data.Contains(OpenTag))
                Close(context);
            context.Data.PutBoolean(OpenTag, false);
            return;
        }

        if (context.FindShown() is not SlidingDoorBlockEntity shown || !shown.Slide(open) || open)
            return;
        Vector3d position = context.Position.GetValueOrDefault();
        context.Level.PlayLocalSound(position.X, position.Y, position.Z, SoundEvents.IronDoorClose, SoundSource.Blocks,
            Volume, 1.0f, false, SoundRange);
    }

    private static void Close(ActorContext context)
    {
        DoorInteraction.SetOpen(context.Contraption.Entity, context.Block, false);
        Direction facing = FindFacing(context);
        BlockPos beside = context.Position.GetValueOrDefault().ToBlockPos().Relative(facing);
        BlockState door = context.Level.GetBlockState(beside);
        if (door.GetBlock() is DoorBlock && door.GetValue(DoorBlock.Facing).Axis == facing.Axis)
            ((DoorBlock)door.GetBlock()).SetOpen(context.Level, beside, false);
    }

    private static Direction FindFacing(ActorContext context)
    {
        Direction facing = context.State.GetValue(DoorBlock.Facing);
        AABB bounds = context.Contraption.Bounds;
        Vector3d centre = new Vector3d(bounds.MinX + bounds.MaxX, bounds.MinY + bounds.MaxY,
            bounds.MinZ + bounds.MaxZ) * 0.5;
        Vector3d along = Vector3d.StepOf(facing);
        double ahead = (Vector3d.CentreOf(context.Block.Pos) - along * Depth - centre).Dot(along);
        return context.Turn(ahead < 0.0 ? facing.GetOpposite() : facing);
    }
}

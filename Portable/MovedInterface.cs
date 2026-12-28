using ArcCreate.Contraptions.Actors;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Portable;

internal sealed class MovedInterface
{
    private const string TargetTag = "WorkingPos";

    internal BlockPos? Target { get; set; }
    internal SteadyExtension Extension { get; } = new();

    internal static MovedInterface Of(ActorContext context)
    {
        if (context.Scratch is MovedInterface moved)
            return moved;
        moved = new MovedInterface();
        if (context.Data.Contains(TargetTag))
        {
            int[] target = context.Data.GetIntArray(TargetTag);
            moved.Target = new BlockPos(target[0], target[1], target[2]);
        }

        context.Scratch = moved;
        return moved;
    }

    internal void Save(CompoundTag tag)
    {
        if (Target is BlockPos target)
            tag.PutIntArray(TargetTag, new[] { target.X, target.Y, target.Z });
        else
            tag.Remove(TargetTag);
    }
}

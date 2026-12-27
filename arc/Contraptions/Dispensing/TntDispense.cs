using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions.Dispensing;

internal sealed class TntDispense : MovedDispense
{
    private const float SoundRange = 16.0f;

    protected override ItemInstance Execute(ItemInstance stack, ActorContext context, BlockPos pos, Vector3d facing)
    {
        Level level = context.Level;
        if (!level.NewPrimedTntAllowed() || MinecraftApp.Instance.GetGameHostOption(GameHostOption.TNT) == 0)
            return stack;
        Vector3d from = Vector3d.CentreOf(pos) + facing * MuzzleReach;
        var tnt = new PrimedTnt(level, from.X, from.Y, from.Z, null);
        tnt.Push(context.Motion.X, context.Motion.Y, context.Motion.Z);
        level.AddEntity(tnt);
        level.PlaySound(null, tnt.X, tnt.Y, tnt.Z, SoundEvents.TNTPrimed, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
        stack.Shrink(1);
        return stack;
    }
}

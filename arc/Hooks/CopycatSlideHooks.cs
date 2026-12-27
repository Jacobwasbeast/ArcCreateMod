using Arc;
using ArcCreate.Decoration.Copycats;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcCreate.Hooks;

[Mixin(typeof(LivingEntity))]
public static class CopycatSlideHooks
{
    [Inject("GetFrictionForTravel", At.Return)]
    public static void SlideLikeMaterial(LivingEntity self, ref CallbackInfo ci, ref float result)
    {
        if (!self.OnGround)
            return;
        var pos = new BlockPos(Mth.Floor(self.X), Mth.Floor(self.BoundingBox.MinY - 1.0), Mth.Floor(self.Z));
        if (self.Level.GetBlockState(pos).GetBlock() is CopycatBlock copycat)
            result *= CopycatMaterials.Get(self.Level, pos).GetBlock().Friction / copycat.Friction;
    }
}

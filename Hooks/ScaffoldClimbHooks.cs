using Arc;
using ArcCreate.Decoration.Metalwork;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Entities;

namespace ArcCreate.Hooks;

[Mixin(typeof(LivingEntity))]
public static class ScaffoldClimbHooks
{
    [Redirect(nameof(LivingEntity.Travel), "ScaffoldingBlock::IsScaffolding")]
    public static bool SlipsDown(BlockState state)
    {
        return state.GetBlock() is MetalScaffoldBlock || ScaffoldingBlock.IsScaffolding(state);
    }
}

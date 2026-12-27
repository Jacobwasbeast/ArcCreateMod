using Arc;
using ArcCreate.Decoration.Metalwork;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer;

namespace ArcCreate.Hooks;

[Mixin(typeof(HitOutlineRenderer))]
public static class ScaffoldOutlineHooks
{
    [Redirect("RenderHitOutline", "ScaffoldingBlock::IsScaffolding")]
    public static bool FillsBlock(BlockState state)
    {
        return state.GetBlock() is MetalScaffoldBlock || ScaffoldingBlock.IsScaffolding(state);
    }
}

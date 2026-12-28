using Arc;
using ArcCreate.Rendering.Equipment;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Hooks;

[Mixin(typeof(ItemInHandRenderer))]
public static class HeldItemHooks
{
    [Inject("RenderArmWithItem", At.Head)]
    public static void DrawTool(ItemInHandRenderer self, LocalPlayer player, float partialTick, float pitch,
        InteractionHand hand, float swingProgress, ItemInstance item, float equipProgress, ref CallbackInfo ci)
    {
        if (GripHands.Draw(self, player, partialTick, hand, swingProgress, item, equipProgress) ||
            GadgetHands.Draw(self, player, partialTick, hand, swingProgress, item, equipProgress))
            ci.Cancel();
    }
}

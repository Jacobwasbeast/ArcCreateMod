using Arc.Api.Client.Hints;
using ArcCreate.Equipment.Growing;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Client;
using ConsolesForever.Core;
using ConsolesForever.Util.Text;

namespace ArcCreate.Rendering.Equipment;

internal static class FertilizerPrompt
{
    internal static void Register() => ButtonPromptCallback.Event.Register(Show);

    private static void Show(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer()?.GetMainHandItem().GetItem() == TreeFertilizerItem.Fertilizer &&
            Minecraft.GetInstance().HitResult is { Type: HitResultType.Block } hit &&
            prompts.GetPlayer().Level.GetBlockState(hit.AsBlockPos).GetBlock() is SaplingBlock)
            prompts.SetUse(StringId.TooltipsGrow);
    }
}

using Arc.Api.Client.Hints;
using ArcCreate.Equipment.Blueprints;
using ConsolesForever.Client;
using ConsolesForever.Core;
using ConsolesForever.Util.Text;

namespace ArcCreate.Rendering.Equipment;

internal static class BlueprintPrompt
{
    internal static void Register() => ButtonPromptCallback.Event.Register(Show);

    private static void Show(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer() is not { } player || player.GetMainHandItem().GetItem() != CreateBlueprints.Item ||
            Minecraft.GetInstance().HitResult is not { Type: HitResultType.Block } hit)
            return;
        BlockPos pos = hit.AsBlockPos;
        if (player.Level.GetBlockState(pos).GetMaterial().IsSolid() &&
            player.Level.GetBlockState(pos.Relative(hit.Direction)).GetMaterial().IsReplaceable())
            prompts.SetUse(StringId.TooltipsHang);
    }
}

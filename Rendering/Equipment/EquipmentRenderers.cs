using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Equipment.Backtanks;
using ArcCreate.Equipment.Clipboards;
using ArcCreate.Equipment.Toolboxes;
using ArcCreate.Rendering.Hats;
using ConsolesForever.Client;
using ConsolesForever.Client.Models;

namespace ArcCreate.Rendering.Equipment;

internal static class EquipmentRenderers
{
    internal static void Register()
    {
        BlockEntityRendererRegistry.Instance.Register(CreateBacktanks.BacktankType,
            dispatcher => new BacktankRenderer());
        BlockEntityRendererRegistry.Instance.Register(CreateToolboxes.ToolboxType,
            dispatcher => new ToolboxRenderer());
        LivingEntityFeatureRendererRegistrationCallback.Event.Register((entityType, renderer, helper) =>
        {
            if (renderer.GetModel() is HumanoidModel)
                helper.Register(new WornBacktankLayer(renderer));
            if (HeadSpot.Find(renderer.GetModel()) != null)
                helper.Register(new HatLayer(renderer));
        });
        AirTool.FindViewer = () => Minecraft.GetInstance().Player;
        PlayerAims.Register();
        AirReadout.Register();
        GripRenderer.Register();
        GadgetHands.Register();
        CannonRenderer.Register();
        PotatoProjectileRenderer.Register();
        CardboardSwordRenderer.Register();
        HidingBoxes.Register();
        BoxBlur.Register();
        FertilizerPrompt.Register();
        SymmetryWandRenderer.Register();
        SymmetryMirrors.Register();
        WorldshaperRenderer.Register();
        ShaperOutline.Register();
        ShaperBeam.Register();
        ToolbeltMarkers.Register();
        BlueprintRenderer.Register();
        BlueprintReadout.Register();
        BlueprintPrompt.Register();
        GogglesRenderer.Register();
        GoggleReadout.Register();
        ItemModelRegistry.RegisterPredicate(CreateClipboards.Clipboard, new Identifier(CreateMod.Id, "clipboard_type"),
            (stack, level, holder) => (float)ClipboardContent.GetKind(stack));
    }
}

using Arc.Api.Client.Rendering;
using ArcCreate.Equipment.Backtanks;
using ConsolesForever.Client.Models;

namespace ArcCreate.Rendering.Equipment;

internal static class EquipmentRenderers
{
    internal static void Register()
    {
        BlockEntityRendererRegistry.Instance.Register(CreateBacktanks.BacktankType,
            dispatcher => new BacktankRenderer());
        LivingEntityFeatureRendererRegistrationCallback.Event.Register((entityType, renderer, helper) =>
        {
            if (renderer.GetModel() is HumanoidModel)
                helper.Register(new WornBacktankLayer(renderer));
        });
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
    }
}

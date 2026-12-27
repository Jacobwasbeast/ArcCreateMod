using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Rendering.Equipment;

internal sealed class LiningLayer : HumanoidArmorLayer
{
    private static readonly ResourceLocation s_texture = new(CreateMod.Id, "models/armor/netherite_diving_layer_2");

    internal LiningLayer(LivingEntityRenderer renderer) : base(renderer)
    {
    }

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        HumanoidModel model = ModelArmorInner;
        model.CopyPropertiesFrom(Renderer.GetModel());
        model.PrepareMobModel(entity, limbSwing, limbSwingAmount, partialTicks);
        SetPartVisibility(model, EquipmentSlot.Chest);
        Renderer.BindTexture(s_texture);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        model.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
    }
}

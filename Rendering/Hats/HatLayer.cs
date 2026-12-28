using ArcCreate.Equipment.Hats;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Rendering.Hats;

internal sealed class HatLayer : RenderLayer
{
    private const float Drop = -2.25f / 16.0f;
    private const float Tilt = -8.5f;

    private readonly LivingEntityRenderer _renderer;

    internal HatLayer(LivingEntityRenderer renderer)
    {
        _renderer = renderer;
    }

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        Hat hat = EntityHats.Choose(entity);
        if (hat == Hat.None)
            return;
        Model model = _renderer.GetModel(entity);
        if (HeadSpot.Find(model) is not { } spot)
            return;
        GlStateManager.PushMatrix();
        spot.MoveThere(model.Young);
        HatFit.Find(entity).MoveOnto(spot.Head);
        GlStateManager.Scalef(1.0f, -1.0f, -1.0f);
        GlStateManager.Translatef(0.0f, Drop, 0.0f);
        GlStateManager.Rotatef(Tilt, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.5f, 0.5f, 0.5f);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        _renderer.BindTexture(Textures.BlocksLocation);
        HatParts.Of(hat).DrawHere(Direction.UP);
        GlStateManager.PopMatrix();
    }

    public override bool ColorsOnDamage() => false;
}

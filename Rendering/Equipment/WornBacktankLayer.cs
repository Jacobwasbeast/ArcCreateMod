using ArcCreate.Equipment;
using ArcCreate.Equipment.Backtanks;
using ArcCreate.Kinetics;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Rendering.Equipment;

internal sealed class WornBacktankLayer : RenderLayer
{
    private const float Pixel = 0.0625f;
    private const float SneakDrop = 0.2f;
    private const float Drop = 2.0f * Pixel;
    private const float Depth = 0.5f;
    private const float ShaftDrop = -3.0f * Pixel;
    private const float CogPace = 2.0f;

    private readonly LivingEntityRenderer _renderer;
    private readonly LiningLayer _lining;

    internal WornBacktankLayer(LivingEntityRenderer renderer)
    {
        _renderer = renderer;
        _lining = new LiningLayer(renderer);
    }

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (entity is Player { } player && (player.IsSleeping() || player.IsSpectator()) ||
            entity.GetItemSlot(EquipmentSlot.Chest).GetItem() is not BacktankItem tank)
            return;
        if (tank.Material == EquipmentMaterials.Netherite)
            _lining.Render(entity, limbSwing, limbSwingAmount, partialTicks, ageInTicks, netHeadYaw, headPitch, scale,
                useDisplayList);
        BacktankParts parts = BacktankParts.Of(tank.Block);
        GlStateManager.PushMatrix();
        if (entity.IsSneaking())
            GlStateManager.Translatef(0.0f, SneakDrop, 0.0f);
        ((HumanoidModel)_renderer.GetModel()).Body.TranslateTo(Pixel);
        GlStateManager.Translatef(0.0f, Drop, Depth);
        GlStateManager.Scalef(1.0f, -1.0f, -1.0f);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        _renderer.BindTexture(Textures.BlocksLocation);
        parts.Body.DrawHere(Direction.South);
        parts.DrawCogs(Direction.South,
            (float)(RotationClock.GetTime(partialTicks) * CogPace % RotationClock.FullTurn));
        GlStateManager.Translatef(0.0f, ShaftDrop, 0.0f);
        parts.Shaft.DrawHere(Direction.UP);
        GlStateManager.PopMatrix();
    }

    public override bool ColorsOnDamage() => true;
}

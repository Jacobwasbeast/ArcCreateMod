using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Playback;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Elements;

internal sealed class HangingParrotElement : ParrotElement
{
    private const float HookHeight = 1.5f;
    private const float SwingPace = 0.2f;
    private const float Swing = 10.0f;
    private const float FlapSpeedWhenHanging = 2.0f;
    private const float QuarterTurn = 90.0f;
    private const float WrenchSize = 0.75f;
    private const float WrenchHeight = 1.1f;

    private readonly ItemInstance _wrench;
    private int _age;

    internal HangingParrotElement(Vector3d place, ParrotPose pose, ItemInstance wrench) : base(place, pose)
    {
        _wrench = wrench;
    }

    protected override void Act(SceneStage stage)
    {
        base.Act(stage);
        _age++;
        ((Parrot)Entity).FlapSpeed = FlapSpeedWhenHanging;
    }

    protected override void DrawEntity(float partialTicks)
    {
        float yaw = Entity.YRotO + (Entity.YRot - Entity.YRotO) * partialTicks;
        GlStateManager.Rotatef(-yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(0.0f, HookHeight, 0.0f);
        GlStateManager.Rotatef(MathF.Sin((_age + partialTicks) * SwingPace) * Swing, 0.0f, 0.0f, 1.0f);
        GlStateManager.Translatef(0.0f, -HookHeight, 0.0f);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, WrenchHeight, 0.0f);
        GlStateManager.Rotatef(QuarterTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Scalef(WrenchSize, WrenchSize, WrenchSize);
        Minecraft.GetInstance().ItemRenderer.RenderStatic(_wrench, null, TransformType.Fixed, 1.0f, false, null);
        GlStateManager.PopMatrix();
        GlStateManager.Rotatef(yaw, 0.0f, 1.0f, 0.0f);
        base.DrawEntity(partialTicks);
    }
}

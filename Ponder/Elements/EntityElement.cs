using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Playback;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Ponder.Elements;

internal abstract class EntityElement : ModelElement
{
    protected EntityElement(Vector3d place) : base(place)
    {
    }

    protected Entity Entity { get; private set; }

    protected abstract Entity Create(Level level);

    protected abstract void Act(SceneStage stage);

    protected virtual float GetYaw(float partialTicks) => 0.0f;

    internal override void Tick(SceneStage stage)
    {
        base.Tick(stage);
        Entity ??= Create(stage.World.Stage);
        Entity.TickCount++;
        Entity.OnGround = true;
        Entity.XOld = Entity.X;
        Entity.YOld = Entity.Y;
        Entity.ZOld = Entity.Z;
        Vector3d place = Place.Value;
        Entity.SetPos(place.X, place.Y, place.Z);
        Entity.YRotO = Entity.YRot;
        Entity.XRotO = Entity.XRot;
        Act(stage);
    }

    internal override void Draw(float partialTicks)
    {
        if (!IsVisible || Entity == null)
            return;
        Vector3d place = Place.Get(partialTicks) + Drift * (GetFade(partialTicks) - 1.0f);
        Vector3d turn = Turn.Get(partialTicks);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)place.X, (float)place.Y, (float)place.Z);
        GlStateManager.Rotatef((float)turn.X, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef((float)turn.Z, 0.0f, 0.0f, 1.0f);
        GlStateManager.Rotatef((float)turn.Y, 0.0f, 1.0f, 0.0f);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        DrawEntity(partialTicks);
        GlStateManager.PopMatrix();
    }

    protected virtual void DrawEntity(float partialTicks)
    {
        Minecraft.GetInstance().EntityRenderDispatcher.Render(Entity, 0.0, 0.0, 0.0, GetYaw(partialTicks),
            partialTicks, false, false, false, false);
    }
}

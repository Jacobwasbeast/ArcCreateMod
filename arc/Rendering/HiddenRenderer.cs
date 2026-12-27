using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Entities;

namespace ArcCreate.Rendering;

internal sealed class HiddenRenderer : EntityRenderer
{
    internal HiddenRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
    }

    public override void PostRender(Entity entity, double x, double y, double z, float yaw, float partialTick,
        bool renderShadowFlag)
    {
    }
}

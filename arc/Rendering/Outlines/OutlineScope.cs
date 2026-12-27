using System;
using Arc.Api.Client.Rendering;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcCreate.Rendering.Outlines;

internal readonly struct OutlineScope : IDisposable
{
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const float FullLight = 240.0f;

    internal OutlineScope(WorldRenderContext context, double x, double y, double z)
    {
        Entity camera = context.CameraEntity;
        float partialTicks = context.TickDelta();
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)(x - (camera.XOld + (camera.X - camera.XOld) * partialTicks)),
            (float)(y - (camera.YOld + (camera.Y - camera.YOld) * partialTicks)),
            (float)(z - (camera.ZOld + (camera.Z - camera.ZOld) * partialTicks)));
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.DisableLighting();
        GlStateManager.DisableCull();
        GlStateManager.MultiTexCoord2f(FullLight, FullLight);
    }

    public void Dispose()
    {
        GlStateManager.EnableCull();
        GlStateManager.EnableLighting();
        GlStateManager.DisableBlend();
        GlStateManager.PopMatrix();
    }
}

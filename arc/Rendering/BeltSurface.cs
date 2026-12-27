using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Rendering;

internal sealed class BeltSurface : RecordedPart
{
    private const int ModelMatrix = 0;
    private const int TextureMatrix = 2;
    private const float TextureWidth = 16.0f;
    private const float TextureHeight = 32.0f;

    internal BeltSurface(string name) : base("block/belt/" + name, 1)
    {
    }

    internal void Draw(float scroll)
    {
        int list = GetList(0);
        if (list == NoList)
            return;
        GlStateManager.MatrixMode(TextureMatrix);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, scroll, 0.0f);
        GlStateManager.CallList(list);
        GlStateManager.PopMatrix();
        GlStateManager.MatrixMode(ModelMatrix);
    }

    protected override (float X, float Y, float Z) Turn((float X, float Y, float Z) point, int list) => point;

    protected override (float U, float V) GetUv(JavaModelQuad quad, int corner)
    {
        return (quad.Uv[corner][0] / TextureWidth, quad.Uv[corner][1] / TextureHeight);
    }
}

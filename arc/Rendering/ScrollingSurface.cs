using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Rendering;

internal sealed class ScrollingSurface : RecordedPart
{
    private const int ModelMatrix = 0;
    private const int TextureMatrix = 2;

    private readonly float _textureWidth;
    private readonly float _textureHeight;

    internal ScrollingSurface(string model, float textureWidth, float textureHeight) : base(model, 1)
    {
        _textureWidth = textureWidth;
        _textureHeight = textureHeight;
    }

    internal void Draw(float scrollU, float scrollV)
    {
        int list = GetList(0);
        if (list == NoList)
            return;
        GlStateManager.MatrixMode(TextureMatrix);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(scrollU, scrollV, 0.0f);
        GlStateManager.CallList(list);
        GlStateManager.PopMatrix();
        GlStateManager.MatrixMode(ModelMatrix);
    }

    protected override (float X, float Y, float Z) Turn((float X, float Y, float Z) point, int list) => point;

    protected override (float U, float V) GetUv(JavaModelQuad quad, int corner)
    {
        return (quad.Uv[corner][0] / _textureWidth, quad.Uv[corner][1] / _textureHeight);
    }
}

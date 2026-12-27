using System;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcCreate.Rendering;

internal static class QuadCopy
{
    internal static JavaModelQuad Make(JavaModelQuad quad, TextureAtlasSprite sprite)
    {
        var copy = new JavaModelQuad
        {
            Position = quad.Position,
            Sprite = sprite,
            CullFace = quad.CullFace,
            Face = quad.Face,
            TintIndex = quad.TintIndex,
            Shade = quad.Shade,
            AmbientOcclusion = quad.AmbientOcclusion,
            Emission = quad.Emission,
            AxisAligned = quad.AxisAligned
        };
        for (int i = 0; i < quad.Uv.Length; i++)
            Array.Copy(quad.Uv[i], copy.Uv[i], quad.Uv[i].Length);
        Array.Copy(quad.UvCentre, copy.UvCentre, quad.UvCentre.Length);
        return copy;
    }
}

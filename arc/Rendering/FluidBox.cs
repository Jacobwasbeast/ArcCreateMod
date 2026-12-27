using System;
using Arc.Api.Client.Rendering;
using Arc.Api.Transfer;
using ConsolesForever.Client.Renderer.Blocks.Liquids;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal static class FluidBox
{
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const float TextureSize = 16.0f;
    private const float FullBright = 240.0f;
    private const float FullColor = 255.0f;
    private const float NorthSouthShade = 0.8f;
    private const float EastWestShade = 0.6f;

    internal static void Begin()
    {
        GlStateManager.DisableLighting();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
    }

    internal static void End()
    {
        GlStateManager.DisableBlend();
        GlStateManager.EnableLighting();
    }

    internal static (LiquidSprites Sprites, int Color) Dip(FluidVariant fluid, Level level, BlockPos pos)
    {
        FluidVariantRenderHandler handler = FluidVariantRendering.GetHandler(fluid);
        if (fluid.Fluid.DefaultBlockState.GetLightEmission() > 0)
            GlStateManager.MultiTexCoord2f(FullBright, FullBright);
        return (handler.GetSprites(fluid, level, pos), handler.GetColor(fluid, level, pos));
    }

    internal static void Draw(FluidVariant fluid, Level level, BlockPos pos, (float X, float Y, float Z) origin,
        (float X, float Y, float Z) from, (float X, float Y, float Z) to)
    {
        (LiquidSprites sprites, int color) = Dip(fluid, level, pos);
        TextureAtlasSprite sprite = sprites.Still;
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        builder.Begin();
        SetColor(builder, color, 1.0f);
        for (float x = from.X; x < to.X; x = Next(x, to.X))
            for (float z = from.Z; z < to.Z; z = Next(z, to.Z))
                AddTop(builder, sprite, origin, x, Next(x, to.X), to.Y, z, Next(z, to.Z));
        for (float y = from.Y; y < to.Y; y = Next(y, to.Y))
        {
            float top = Next(y, to.Y);
            SetColor(builder, color, NorthSouthShade);
            for (float x = from.X; x < to.X; x = Next(x, to.X))
            {
                float end = Next(x, to.X);
                AddSide(builder, sprite, origin, (end, from.Z), (x, from.Z), y, top, x, end);
                AddSide(builder, sprite, origin, (x, to.Z), (end, to.Z), y, top, x, end);
            }

            SetColor(builder, color, EastWestShade);
            for (float z = from.Z; z < to.Z; z = Next(z, to.Z))
            {
                float end = Next(z, to.Z);
                AddSide(builder, sprite, origin, (from.X, z), (from.X, end), y, top, z, end);
                AddSide(builder, sprite, origin, (to.X, end), (to.X, z), y, top, z, end);
            }
        }

        builder.End();
    }

    private static float Next(float at, float end) => Math.Min(MathF.Floor(at) + 1.0f, end);

    internal static void SetColor(BufferBuilder builder, int color, float shade)
    {
        builder.SetColor((color >> 16 & 0xFF) / FullColor * shade, (color >> 8 & 0xFF) / FullColor * shade,
            (color & 0xFF) / FullColor * shade, 1.0f);
    }

    private static void AddTop(BufferBuilder builder, TextureAtlasSprite sprite, (float X, float Y, float Z) origin,
        float x0, float x1, float y, float z0, float z1)
    {
        float u0 = GetU(sprite, x0, x0);
        float u1 = GetU(sprite, x0, x1);
        float v0 = GetV(sprite, z0, z0);
        float v1 = GetV(sprite, z0, z1);
        builder.VertexUV(origin.X + x0, origin.Y + y, origin.Z + z1, u0, v1);
        builder.VertexUV(origin.X + x1, origin.Y + y, origin.Z + z1, u1, v1);
        builder.VertexUV(origin.X + x1, origin.Y + y, origin.Z + z0, u1, v0);
        builder.VertexUV(origin.X + x0, origin.Y + y, origin.Z + z0, u0, v0);
    }

    private static void AddSide(BufferBuilder builder, TextureAtlasSprite sprite, (float X, float Y, float Z) origin,
        (float X, float Z) left, (float X, float Z) right, float y0, float y1, float start, float end)
    {
        float u0 = GetU(sprite, start, start);
        float u1 = GetU(sprite, start, end);
        float v0 = GetV(sprite, y0, y0);
        float v1 = GetV(sprite, y0, y1);
        builder.VertexUV(origin.X + left.X, origin.Y + y0, origin.Z + left.Z, u0, v0);
        builder.VertexUV(origin.X + right.X, origin.Y + y0, origin.Z + right.Z, u1, v0);
        builder.VertexUV(origin.X + right.X, origin.Y + y1, origin.Z + right.Z, u1, v1);
        builder.VertexUV(origin.X + left.X, origin.Y + y1, origin.Z + left.Z, u0, v1);
    }

    private static float GetU(TextureAtlasSprite sprite, float start, float at)
    {
        return sprite.GetU((at - MathF.Floor(start)) * TextureSize);
    }

    private static float GetV(TextureAtlasSprite sprite, float start, float at)
    {
        return sprite.GetV((at - MathF.Floor(start)) * TextureSize);
    }
}

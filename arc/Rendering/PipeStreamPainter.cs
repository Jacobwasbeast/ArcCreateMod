using ArcCreate.Kinetics;
using ArcCreate.Fluids.Pipes;
using ConsolesForever.Client.Renderer.Blocks.Liquids;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal static class PipeStreamPainter
{
    private const float Radius = 3.0f / 16.0f;
    private const float Middle = 0.5f;
    private const float TextureSize = 16.0f;
    private const float FlowScale = 0.5f;
    private const float VerticalShade = 1.0f;
    private const float BottomShade = 0.5f;
    private const float NorthSouthShade = 0.8f;
    private const float EastWestShade = 0.6f;

    internal static void Draw(ShownStream stream, Level level, BlockPos pos, (float X, float Y, float Z) origin,
        float progress, bool hasCap)
    {
        (LiquidSprites sprites, int color) = FluidBox.Dip(stream.Fluid, level, pos);
        Direction towards = stream.IsInbound ? stream.Side.GetOpposite() : stream.Side;
        float start = stream.IsInbound ? 0.0f : Middle;
        float end = start + progress * Middle;
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        builder.Begin();
        foreach (Direction face in Direction.Values)
            if (face.Axis != towards.Axis)
                AddSide(builder, sprites.Flowing, color, origin, towards, face, start, end);
        if (hasCap)
            AddCap(builder, sprites.Still, color, origin, towards, end);
        builder.End();
    }

    private static void AddSide(BufferBuilder builder, TextureAtlasSprite sprite, int color,
        (float X, float Y, float Z) origin, Direction towards, Direction face, float start, float end)
    {
        FluidBox.SetColor(builder, color, ShadeOf(face));
        Direction right = Cross(face, towards);
        float u0 = sprite.GetU((Middle - Radius) * TextureSize * FlowScale);
        float u1 = sprite.GetU((Middle + Radius) * TextureSize * FlowScale);
        float v0 = sprite.GetV(start * TextureSize * FlowScale);
        float v1 = sprite.GetV(end * TextureSize * FlowScale);
        Add(builder, origin, towards, end - Middle, face, Radius, right, -Radius, u0, v1);
        Add(builder, origin, towards, end - Middle, face, Radius, right, Radius, u1, v1);
        Add(builder, origin, towards, start - Middle, face, Radius, right, Radius, u1, v0);
        Add(builder, origin, towards, start - Middle, face, Radius, right, -Radius, u0, v0);
    }

    private static void AddCap(BufferBuilder builder, TextureAtlasSprite sprite, int color,
        (float X, float Y, float Z) origin, Direction towards, float end)
    {
        FluidBox.SetColor(builder, color, ShadeOf(towards));
        Direction up = towards.Axis == DirectionAxis.Y ? Direction.North : Direction.UP;
        Direction right = Cross(up, towards);
        float u0 = sprite.GetU((Middle - Radius) * TextureSize);
        float u1 = sprite.GetU((Middle + Radius) * TextureSize);
        float v0 = sprite.GetV((Middle - Radius) * TextureSize);
        float v1 = sprite.GetV((Middle + Radius) * TextureSize);
        Add(builder, origin, towards, end - Middle, up, -Radius, right, -Radius, u0, v1);
        Add(builder, origin, towards, end - Middle, up, -Radius, right, Radius, u1, v1);
        Add(builder, origin, towards, end - Middle, up, Radius, right, Radius, u1, v0);
        Add(builder, origin, towards, end - Middle, up, Radius, right, -Radius, u0, v0);
    }

    private static void Add(BufferBuilder builder, (float X, float Y, float Z) origin, Direction first, float along,
        Direction second, float across, Direction third, float aside, float u, float v)
    {
        builder.VertexUV(
            origin.X + Middle + first.StepX * along + second.StepX * across + third.StepX * aside,
            origin.Y + Middle + first.StepY * along + second.StepY * across + third.StepY * aside,
            origin.Z + Middle + first.StepZ * along + second.StepZ * across + third.StepZ * aside, u, v);
    }

    private static Direction Cross(Direction first, Direction second)
    {
        int x = first.StepY * second.StepZ - first.StepZ * second.StepY;
        int y = first.StepZ * second.StepX - first.StepX * second.StepZ;
        int z = first.StepX * second.StepY - first.StepY * second.StepX;
        return AxisMath.Straight(new BlockPos(x, y, z));
    }

    private static float ShadeOf(Direction face)
    {
        if (face.Axis == DirectionAxis.Y)
            return face == Direction.UP ? VerticalShade : BottomShade;
        return face.Axis == DirectionAxis.Z ? NorthSouthShade : EastWestShade;
    }
}

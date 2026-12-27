using System;
using ConsolesForever.Client.Renderer.Vertex;

namespace ArcCreate.Rendering.Contraptions;

internal static class VertexShading
{
    private const int Words = 8;
    private const int ColorWord = 5;
    private const int NormalWord = 6;
    private const int LightWord = 7;
    private const int CurrentLight = unchecked((int)0xFE00FE00);
    private const int CornersPerQuad = 4;
    private const float Straight = 0.999f;
    private const float DownShade = 0.5f;
    private const float NorthSouthShade = 0.8f;
    private const float WestEastShade = 0.6f;

    internal static void UseLighting(BufferBuilder builder, int start)
    {
        int[] words = builder.RawBuffer;
        int quad = CornersPerQuad;
        for (int first = start; first + quad * Words <= builder.RawBufferIndex; first += quad * Words)
        {
            (float x, float y, float z) = FindNormal(words, first, quad);
            builder.SetNormal(x, y, z);
            float shade = y < -Straight ? DownShade :
                MathF.Abs(z) > Straight ? NorthSouthShade :
                MathF.Abs(x) > Straight ? WestEastShade : 1.0f;
            for (int corner = 0; corner < quad; corner++)
            {
                int vertex = first + corner * Words;
                words[vertex + ColorWord] = Brighten((uint)words[vertex + ColorWord], shade);
                words[vertex + NormalWord] = builder.Normal;
                words[vertex + LightWord] = CurrentLight;
            }
        }
    }

    private static (float X, float Y, float Z) FindNormal(int[] words, int first, int quad)
    {
        (float ax, float ay, float az) = Subtract(words, first + 2 * Words, first);
        (float bx, float by, float bz) = Subtract(words, first + (quad - 1) * Words, first + Words);
        float x = ay * bz - az * by;
        float y = az * bx - ax * bz;
        float z = ax * by - ay * bx;
        float length = MathF.Sqrt(x * x + y * y + z * z);
        return length == 0.0f ? (0.0f, 1.0f, 0.0f) : (x / length, y / length, z / length);
    }

    private static (float X, float Y, float Z) Subtract(int[] words, int a, int b)
    {
        return (Read(words, a) - Read(words, b), Read(words, a + 1) - Read(words, b + 1),
            Read(words, a + 2) - Read(words, b + 2));
    }

    private static float Read(int[] words, int index) => BitConverter.Int32BitsToSingle(words[index]);

    private static int Brighten(uint color, float shade)
    {
        uint red = BrightenChannel(color >> 24, shade);
        uint green = BrightenChannel(color >> 16 & 0xFF, shade);
        uint blue = BrightenChannel(color >> 8 & 0xFF, shade);
        return (int)(red << 24 | green << 16 | blue << 8 | color & 0xFF);
    }

    private static uint BrightenChannel(uint channel, float shade) => (uint)MathF.Min(255.0f, channel / shade);
}

using System;
using Arc.Api.Client.Rendering;
using ArcCreate.Gauges;
using ArcCreate.Materials;
using ConsolesForever.Client;

namespace ArcCreate.Rendering;

internal static class CompoundTints
{
    private const int Dusk = 0x6E5773;
    private const int Violet = 0x6B3074;
    private const int Period = 3142;
    private const float HalfTurn = 180.0f;

    internal static void Register()
    {
        ColorProviderRegistry.Item.Register((stack, tint) => GetTint(), CreateMaterials.ChromaticCompound);
    }

    private static int GetTint()
    {
        float look = (Minecraft.GetInstance().Player?.YRot ?? 0.0f) / HalfTurn;
        float time = Environment.TickCount64 % Period * 2.0f / Period;
        return ColourMix.Mix(Dusk, Violet, (MathF.Sin((look + time) * MathF.PI) + 1.0f) / 2.0f);
    }
}

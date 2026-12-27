using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Particles.Terrain;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal sealed class FluidDropParticle : TerrainParticle
{
    private const float Shade = 0.8f;
    private const int FullColor = 0xFF;
    private const int FullBright = 240;

    internal FluidDropParticle(Level level, double x, double y, double z, double xa, double ya, double za,
        BlockState fluid, int tint) : base(level, x, y, z, xa, ya, za, fluid)
    {
        Gravity = 1.0f;
        Red = (tint >> 16 & FullColor) / (float)FullColor * Shade;
        Green = (tint >> 8 & FullColor) / (float)FullColor * Shade;
        Blue = (tint & FullColor) / (float)FullColor * Shade;
        Xd = xa;
        Yd = ya;
        Zd = za;
        Init();
    }

    public override bool IsSemiTransparent() => BlockState.GetMaterial() == Material.Water;

    public override int GetLightColor(float partialTicks)
    {
        int light = base.GetLightColor(partialTicks);
        return BlockState.GetLightEmission() > 0 ? light & ~0xFFFF | FullBright : light;
    }
}

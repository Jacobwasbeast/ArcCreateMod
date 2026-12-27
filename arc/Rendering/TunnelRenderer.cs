using ArcCreate.Logistics.Tunnels;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class TunnelRenderer : BlockEntityRenderer
{
    private const float Pivot = 1.0f / 16.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        if (breakProgress >= 0)
            return;
        var tunnel = (TunnelBlockEntity)blockEntity;
        BindTexture(Textures.BlocksLocation);
        for (int i = 0; i < Direction.Values.Count; i++)
        {
            Direction side = Direction.Values[i];
            if (side.Axis != DirectionAxis.Y && tunnel.FindFlap(side) is { } flap)
                Flaps.Draw(SpinningParts.TunnelFlap, (float)x, (float)y, (float)z, side, flap.Get(a), 0.0f, Pivot);
        }
    }
}

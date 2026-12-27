using Arc.Api.Client.Models;
using ArcCreate.Redstone.Diodes;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class PulseRenderer : BlockEntityRenderer
{
    private static readonly SpinningPart s_light = new("block/diodes/indicator", Direction.UP);

    internal static void Load(ModelLoadingContext context) => s_light.Request(context);

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        if (breakProgress >= 0)
            return;
        BindTexture(Textures.BlocksLocation);
        RedstoneGlow.Begin(((PulseBlockEntity)blockEntity).Progress);
        s_light.Draw((float)x, (float)y, (float)z, Direction.UP, DirectionAxis.Y, 0.0f);
        RedstoneGlow.End();
        NumberPainter.Draw(Dispatcher, blockEntity, (float)x, (float)y, (float)z);
    }
}

using ArcCreate.Fluids.Pipes;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcCreate.Rendering;

internal sealed class GlassPipeRenderer : BlockEntityRenderer
{
    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var pipe = (GlassPipeBlockEntity)blockEntity;
        if (breakProgress >= 0 || pipe.Streams.All.Length == 0)
            return;
        BindTexture(Textures.BlocksLocation);
        FluidBox.Begin();
        foreach (ShownStream stream in pipe.Streams.All)
        {
            float progress = stream.GetProgress(a);
            PipeStreamPainter.Draw(stream, pipe.Level, pipe.Pos, ((float)x, (float)y, (float)z), progress,
                progress < 1.0f || EndsHere(pipe, stream));
        }

        FluidBox.End();
    }

    private static bool EndsHere(GlassPipeBlockEntity pipe, ShownStream stream)
    {
        if (stream.IsInbound)
            return pipe.Streams.At(stream.Side.GetOpposite()) == null;
        return pipe.Level.GetBlockEntity(pipe.Pos.Relative(stream.Side)) is not BasePipeBlockEntity next ||
               next.Streams.At(stream.Side.GetOpposite()) is not { } beyond ||
               !beyond.IsInbound && !beyond.IsComplete;
    }
}

using ArcCreate.Redstone.Links;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;

namespace ArcCreate.Rendering;

internal sealed class RedstoneLinkRenderer : BlockEntityRenderer
{
    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var link = (RedstoneLinkBlockEntity)blockEntity;
        BlockState state = link.Level.GetBlockState(link.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not RedstoneLinkBlock || !FilterPainter.IsSeen(x, y, z))
            return;
        Draw(link.Frequencies.First, state, true, (float)x, (float)y, (float)z);
        Draw(link.Frequencies.Second, state, false, (float)x, (float)y, (float)z);
    }

    private static void Draw(Frequency frequency, BlockState state, bool isFirst, float x, float y, float z)
    {
        if (!frequency.Stack.IsEmpty())
            FilterPainter.Draw(frequency.Stack, LinkSlots.Get(state, isFirst), x, y, z);
    }
}

using System.Collections.Generic;
using ArcCreate.Contraptions.Actors;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;

namespace ArcCreate.Rendering.Contraptions.Actors;

internal abstract class ActorPainter
{
    private static readonly Dictionary<Block, ActorPainter> s_painters = new();

    internal static void Register(Block block, ActorPainter painter) => s_painters[block] = painter;

    internal static ActorPainter Of(BlockState state)
    {
        return s_painters.TryGetValue(state.GetBlock(), out ActorPainter painter) ? painter : null;
    }

    internal abstract void Draw(ActorContext context, float partialTicks);
}

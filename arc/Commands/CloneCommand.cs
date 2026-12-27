using Arc.Api.Brigadier.Builder;
using Arc.Api.Brigadier.Context;
using Arc.Api.Command;
using Arc.Api.Command.Argument;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Server.Commands;

namespace ArcCreate.Commands;

internal static class CloneCommand
{
    private const int MostBlocks = 32768;
    private const int ChunkBits = 4;

    internal static LiteralArgumentBuilder<CommandSource> Build()
    {
        return CommandManager.Literal("clone")
            .Requires(CreateCommands.IsOperator)
            .Executes(Explain)
            .Then(CommandManager.Argument("begin", BlockPosArgumentType.BlockPos())
                .Then(CommandManager.Argument("end", BlockPosArgumentType.BlockPos())
                    .Then(CommandManager.Argument("destination", BlockPosArgumentType.BlockPos())
                        .Executes(context => Clone(context, true))
                        .Then(CommandManager.Literal("skipBlocks").Executes(context => Clone(context, false))))));
    }

    private static int Explain(CommandContext<CommandSource> context)
    {
        context.GetSource().SendFeedback("Clones the blocks and super glue of an area to another place", false);
        return 1;
    }

    private static int Clone(CommandContext<CommandSource> context, bool takesBlocks)
    {
        CommandSource source = context.GetSource();
        Level level = source.GetWorld();
        BlockPos begin = BlockPosArgumentType.GetLoadedBlockPos(context, "begin");
        BlockPos end = BlockPosArgumentType.GetLoadedBlockPos(context, "end");
        BlockPos destination = BlockPosArgumentType.GetLoadedBlockPos(context, "destination");
        BoundingBox area = BoundingBox.CreateProper(begin.X, begin.Y, begin.Z, end.X, end.Y, end.Z);
        long blocks = (long)area.GetXSpan() * area.GetYSpan() * area.GetZSpan();
        if (blocks > MostBlocks)
        {
            source.SendError($"Too many blocks in the area ({blocks} > {MostBlocks})");
            return 0;
        }

        BlockPos offset = destination - new BlockPos(area.X0, area.Y0, area.Z0);
        var landing = new BoundingBox(area);
        landing.Move(offset.X, offset.Y, offset.Z);
        if (landing.Y1 >= Level.MaxBuildHeight)
            throw BlockPosArgumentType.OutOfWorldException.Create();
        if (!IsLoaded(level, area) || !IsLoaded(level, landing))
            throw BlockPosArgumentType.UnloadedException.Create();
        var copy = new ClonedArea(level, area, takesBlocks);
        int cloned = copy.PlaceBlocks(offset);
        int glued = copy.PlaceGlue(offset);
        if (takesBlocks)
            source.SendFeedback($"Cloned {cloned} blocks", true);
        source.SendFeedback($"Applied glue {glued} times", true);
        return cloned + glued;
    }

    private static bool IsLoaded(Level level, BoundingBox area)
    {
        for (int x = area.X0 >> ChunkBits; x <= area.X1 >> ChunkBits; x++)
            for (int z = area.Z0 >> ChunkBits; z <= area.Z1 >> ChunkBits; z++)
                if (!level.HasChunkAt(new BlockPos(x << ChunkBits, area.Y0, z << ChunkBits)))
                    return false;
        return true;
    }
}

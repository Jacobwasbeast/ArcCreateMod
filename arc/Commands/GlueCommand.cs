using System;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Brigadier.Context;
using Arc.Api.Command;
using Arc.Api.Command.Argument;
using ArcCreate.Contraptions.Glue;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Server.Commands;

namespace ArcCreate.Commands;

internal static class GlueCommand
{
    private const int Step = GluePackets.LongestArea - 1;
    private const int MostPieces = 512;
    private const float Volume = 0.5f;
    private const float Pitch = 0.95f;

    internal static LiteralArgumentBuilder<CommandSource> Build()
    {
        return CommandManager.Literal("glue")
            .Requires(CreateCommands.IsOperator)
            .Then(CommandManager.Argument("from", BlockPosArgumentType.BlockPos())
                .Then(CommandManager.Argument("to", BlockPosArgumentType.BlockPos()).Executes(Glue)));
    }

    private static int Glue(CommandContext<CommandSource> context)
    {
        CommandSource source = context.GetSource();
        BlockPos from = BlockPosArgumentType.GetLoadedBlockPos(context, "from");
        BlockPos to = BlockPosArgumentType.GetLoadedBlockPos(context, "to");
        BoundingBox area = BoundingBox.CreateProper(from.X, from.Y, from.Z, to.X, to.Y, to.Z);
        long pieces = (long)CountPieces(area.GetXSpan()) * CountPieces(area.GetYSpan()) *
                      CountPieces(area.GetZSpan());
        if (pieces > MostPieces)
        {
            source.SendError("That area is too large to glue");
            return 0;
        }

        Level level = source.GetWorld();
        for (int x = 0; x < CountPieces(area.GetXSpan()); x++)
            for (int y = 0; y < CountPieces(area.GetYSpan()); y++)
                for (int z = 0; z < CountPieces(area.GetZSpan()); z++)
                    AddPiece(level, area, new BlockPos(x, y, z));
        GlueEffects.PlaySlime(level, to, Volume, Pitch);
        source.SendFeedback($"Glued {area.GetXSpan()} x {area.GetYSpan()} x {area.GetZSpan()} blocks", true);
        return (int)pieces;
    }

    private static int CountPieces(int length) => Math.Max(1, (length - 2) / Step + 1);

    private static void AddPiece(Level level, BoundingBox area, BlockPos piece)
    {
        var from = new BlockPos(area.X0 + piece.X * Step, area.Y0 + piece.Y * Step, area.Z0 + piece.Z * Step);
        var to = new BlockPos(Math.Min(from.X + Step, area.X1), Math.Min(from.Y + Step, area.Y1),
            Math.Min(from.Z + Step, area.Z1));
        level.AddEntity(new SuperGlueEntity(level, from, to));
    }
}

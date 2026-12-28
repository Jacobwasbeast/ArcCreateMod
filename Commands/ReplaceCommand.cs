using System;
using Arc.Api.Brigadier.Arguments;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Brigadier.Context;
using Arc.Api.Command;
using Arc.Api.Command.Argument;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Server.Commands;

namespace ArcCreate.Commands;

internal static class ReplaceCommand
{
    private const int MostBlocks = 1 << 20;

    internal static LiteralArgumentBuilder<CommandSource> Build()
    {
        return CommandManager.Literal("replaceInCommandBlocks")
            .Requires(CreateCommands.IsOperator)
            .Then(CommandManager.Argument("begin", BlockPosArgumentType.BlockPos())
                .Then(CommandManager.Argument("end", BlockPosArgumentType.BlockPos())
                    .Then(CommandManager.Argument("toReplace", StringArgumentType.String())
                        .Then(CommandManager.Argument("replaceWith", StringArgumentType.String())
                            .Executes(Replace)))));
    }

    private static int Replace(CommandContext<CommandSource> context)
    {
        CommandSource source = context.GetSource();
        BlockPos begin = BlockPosArgumentType.GetLoadedBlockPos(context, "begin");
        BlockPos end = BlockPosArgumentType.GetLoadedBlockPos(context, "end");
        string wanted = StringArgumentType.GetString(context, "toReplace");
        string replacement = StringArgumentType.GetString(context, "replaceWith");
        BoundingBox area = BoundingBox.CreateProper(begin.X, begin.Y, begin.Z, end.X, end.Y, end.Z);
        if (wanted.Length == 0 || (long)area.GetXSpan() * area.GetYSpan() * area.GetZSpan() > MostBlocks)
        {
            source.SendError(wanted.Length == 0 ? "There is nothing to replace" : "That area is too large");
            return 0;
        }

        int changed = 0;
        for (int y = area.Y0; y <= area.Y1; y++)
            for (int z = area.Z0; z <= area.Z1; z++)
                for (int x = area.X0; x <= area.X1; x++)
                    if (Replace(source.GetWorld(), new BlockPos(x, y, z), wanted, replacement))
                        changed++;
        if (changed == 0)
            source.SendError($"Couldn't find \"{wanted}\" anywhere");
        else
            source.SendFeedback($"Replaced occurrences in {changed} blocks", true);
        return changed;
    }

    private static bool Replace(Level level, BlockPos pos, string wanted, string replacement)
    {
        if (!level.HasChunkAt(pos) || level.GetBlockEntity(pos) is not CommandBlockEntity { CommandBlock: { } logic })
            return false;
        string command = logic.Command;
        if (command == null || !command.Contains(wanted, StringComparison.Ordinal))
            return false;
        logic.Command = command.Replace(wanted, replacement, StringComparison.Ordinal);
        level.GetBlockEntity(pos).SetChanged();
        BlockState state = level.GetBlockState(pos);
        level.SendBlockUpdated(pos, state, state, Block.UpdateClients, false);
        return true;
    }
}

using System.Collections.Generic;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Brigadier.Context;
using Arc.Api.Command;
using Arc.Api.Command.Argument;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Contraptions;
using ConsolesForever.Core;
using ConsolesForever.Server.Commands;
using ConsolesForever.Server.Players;

namespace ArcCreate.Commands;

internal static class HighlightCommand
{
    private const double Reach = 5.0;

    internal static Identifier Channel { get; } = new(CreateMod.Id, "highlight");

    internal static LiteralArgumentBuilder<CommandSource> Build()
    {
        return CommandManager.Literal("highlight")
            .Executes(ShowProblem)
            .Then(CommandManager.Argument("pos", BlockPosArgumentType.BlockPos())
                .Executes(context => Show(context.GetSource().GetPlayer(),
                    BlockPosArgumentType.GetLoadedBlockPos(context, "pos")))
                .Then(CommandManager.Argument("players", EntityArgumentType.Players())
                    .Requires(CreateCommands.IsOperator)
                    .Executes(ShowToPlayers)));
    }

    private static int ShowToPlayers(CommandContext<CommandSource> context)
    {
        BlockPos pos = BlockPosArgumentType.GetLoadedBlockPos(context, "pos");
        List<ServerPlayer> players = EntityArgumentType.GetPlayers(context, "players");
        foreach (ServerPlayer player in players)
            Show(player, pos);
        return players.Count;
    }

    private static int Show(ServerPlayer player, BlockPos pos)
    {
        ServerPlayNetworking.Send(player, Channel, PacketByteBufs.Create().WriteBlockPos(pos));
        return 1;
    }

    private static int ShowProblem(CommandContext<CommandSource> context)
    {
        CommandSource source = context.GetSource();
        ServerPlayer player = source.GetPlayer();
        Vec3 eyes = player.GetEyePosition(1.0f);
        HitResult hit = player.Level.Clip(eyes, eyes.Add(player.GetViewVector(1.0f).Scale(Reach)));
        if (hit is not { Type: HitResultType.Block } ||
            player.Level.GetBlockEntity(hit.AsBlockPos) is not IAssembler { Error: { } error })
        {
            source.SendError("Try looking at a block that has failed to assemble a contraption and try again");
            return 0;
        }

        if (error.Position is { } pos)
            return Show(player, pos);
        source.SendError("Can't highlight a specific position for this issue");
        return 0;
    }
}

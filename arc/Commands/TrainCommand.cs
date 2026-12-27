using Arc.Api.Brigadier.Arguments;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Brigadier.Context;
using Arc.Api.Command;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ConsolesForever.Server.Commands;
using ConsolesForever.Server.Players;

namespace ArcCreate.Commands;

internal static class TrainCommand
{
    private const string TrainName = "train";
    private const double Height = 5.0;

    internal static LiteralArgumentBuilder<CommandSource> Build()
    {
        return CommandManager.Literal("train")
            .Requires(CreateCommands.IsOperator)
            .Then(CommandManager.Literal("remove").Then(BuildTrain().Executes(Remove)))
            .Then(CommandManager.Literal("tp").Then(BuildTrain().Executes(Teleport)));
    }

    private static RequiredArgumentBuilder<CommandSource, string> BuildTrain()
    {
        return CommandManager.Argument(TrainName, StringArgumentType.String())
            .Suggests((context, builder) => CommandManager.SuggestMatching(TrainIds.FindAll(), builder));
    }

    private static Train FindTrain(CommandContext<CommandSource> context)
    {
        return TrainIds.Find(StringArgumentType.GetString(context, TrainName));
    }

    private static int Remove(CommandContext<CommandSource> context)
    {
        Train train = FindTrain(context);
        train.Railway.Trains.Remove(train.Id);
        context.GetSource().SendFeedback($"Train '{TrainIds.NameOf(train)}' removed successfully", true);
        return 1;
    }

    private static int Teleport(CommandContext<CommandSource> context)
    {
        CommandSource source = context.GetSource();
        ServerPlayer player = source.GetPlayer();
        if (!player.Abilities.Instabuild && !player.IsSpectator())
        {
            source.SendError("Can only teleport to a train when in Creative or Spectator mode");
            return 0;
        }

        Train train = FindTrain(context);
        if (train.FindPlace() is not { } place)
        {
            source.SendError("Unable to teleport to the train. No valid location found");
            return 0;
        }

        double x = place.Pos.X + 0.5;
        double y = place.Pos.Y + Height;
        double z = place.Pos.Z + 0.5;
        player.StopRiding();
        if (Railway.GetDimension(player.Level) == place.Dimension)
            player.TeleportTo(x, y, z);
        else
            player.Server.Players.TeleportToDimension(player, place.Dimension, x, y, z, player.YRot, player.XRot);
        source.SendFeedback($"Teleported to train '{TrainIds.NameOf(train)}'", true);
        return 1;
    }
}

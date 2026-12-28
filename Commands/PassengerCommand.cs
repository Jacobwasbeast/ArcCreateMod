using System.Collections.Generic;
using Arc.Api.Brigadier.Arguments;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Brigadier.Context;
using Arc.Api.Command;
using Arc.Api.Command.Argument;
using ArcCreate.Contraptions;
using ArcCreate.Trains.Carriages;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Server.Commands;

namespace ArcCreate.Commands;

internal static class PassengerCommand
{
    internal static LiteralArgumentBuilder<CommandSource> Build()
    {
        return CommandManager.Literal("passenger")
            .Requires(CreateCommands.IsOperator)
            .Then(CommandManager.Argument("rider", EntityArgumentType.Entity())
                .Then(CommandManager.Argument("vehicle", EntityArgumentType.Entity())
                    .Executes(context => Seat(context, 0))
                    .Then(CommandManager.Argument("seatIndex", IntegerArgumentType.Integer(0))
                        .Executes(context => Seat(context,
                            IntegerArgumentType.GetInteger(context, "seatIndex"))))));
    }

    private static int Seat(CommandContext<CommandSource> context, int index)
    {
        Entity rider = EntityArgumentType.GetEntity(context, "rider");
        Entity vehicle = EntityArgumentType.GetEntity(context, "vehicle");
        CommandSource source = context.GetSource();
        if (vehicle == rider || rider is CarriageEntity or ControlledContraptionEntity || rider.Level != vehicle.Level)
        {
            source.SendError("That entity cannot ride there");
            return 0;
        }

        if (vehicle is ContraptionEntity body)
        {
            List<BlockPos> seats = body.Contraption.Seats.FindAll();
            if (index >= seats.Count)
            {
                source.SendError($"That contraption has {seats.Count} seats");
                return 0;
            }

            body.Contraption.Seats.Sit(rider, seats[index]);
        }
        else
        {
            rider.StartRiding(vehicle, true);
        }

        source.SendFeedback("Seated " + TargetSelector.DisplayName(rider), true);
        return 1;
    }
}

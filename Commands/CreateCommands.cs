using Arc.Api.Brigadier;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Command;
using ConsolesForever.Server.Commands;
using ConsolesForever.Server.Commands.Chat;

namespace ArcCreate.Commands;

internal static class CreateCommands
{
    private const string Root = "create";
    private const string Shortcut = "c";

    internal static void Register()
    {
        CommandRegistrationCallback.Event.Register((dispatcher, dedicated) => Register(dispatcher));
    }

    internal static bool IsOperator(CommandSource source)
    {
        return source.HasPermissionLevel((int)ChatCommandPermission.Operator);
    }

    private static void Register(CommandDispatcher<CommandSource> dispatcher)
    {
        dispatcher.Register(Build(Root));
        dispatcher.Register(Build(Shortcut));
    }

    private static LiteralArgumentBuilder<CommandSource> Build(string name)
    {
        return CommandManager.Literal(name)
            .Then(HighlightCommand.Build())
            .Then(RailwayReport.Build())
            .Then(TrainCommand.Build())
            .Then(PassengerCommand.Build())
            .Then(CouplingCommand.Build())
            .Then(CloneCommand.Build())
            .Then(GlueCommand.Build())
            .Then(CommandManager.Literal("util").Then(ReplaceCommand.Build()));
    }
}

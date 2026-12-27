using System.Collections.Generic;
using Arc.Api.Brigadier;
using Arc.Api.Brigadier.Builder;
using Arc.Api.Brigadier.Context;
using Arc.Api.Brigadier.Exceptions;
using Arc.Api.Command;
using Arc.Api.Command.Argument;
using ArcCreate.Carts.Couplings;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Server.Commands;

namespace ArcCreate.Commands;

internal static class CouplingCommand
{
    private static readonly SimpleCommandExceptionType s_notCarts =
        new(new LiteralMessage("Only minecarts can be coupled"));

    private static readonly SimpleCommandExceptionType s_differentDimensions =
        new(new LiteralMessage("Minecarts have to be in the same dimension"));

    private static readonly DynamicCommandExceptionType s_notTwo = new(count =>
        new LiteralMessage($"Your selector targeted {count} entities. You can only couple 2 minecarts at a time"));

    internal static LiteralArgumentBuilder<CommandSource> Build()
    {
        return CommandManager.Literal("coupling")
            .Requires(CreateCommands.IsOperator)
            .Then(CommandManager.Literal("add")
                .Then(CommandManager.Argument("cart1", EntityArgumentType.Entity())
                    .Then(CommandManager.Argument("cart2", EntityArgumentType.Entity()).Executes(AddTwo)))
                .Then(CommandManager.Argument("carts", EntityArgumentType.Entities()).Executes(AddSelected)))
            .Then(CommandManager.Literal("remove")
                .Then(CommandManager.Argument("cart1", EntityArgumentType.Entity())
                    .Then(CommandManager.Argument("cart2", EntityArgumentType.Entity()).Executes(Remove))))
            .Then(CommandManager.Literal("removeAll")
                .Then(CommandManager.Argument("cart", EntityArgumentType.Entity()).Executes(RemoveAll)));
    }

    private static int AddTwo(CommandContext<CommandSource> context)
    {
        return Add(context.GetSource(), FindCart(context, "cart1"), FindCart(context, "cart2"));
    }

    private static int AddSelected(CommandContext<CommandSource> context)
    {
        List<Entity> carts = EntityArgumentType.GetEntities(context, "carts");
        if (carts.Count != 2)
            throw s_notTwo.Create(carts.Count);
        return Add(context.GetSource(), ToCart(carts[0]), ToCart(carts[1]));
    }

    private static int Add(CommandSource source, Minecart first, Minecart second)
    {
        if (first.Level != second.Level)
            throw s_differentDimensions.Create();
        if (first == second || !CartCoupler.Couple(source.GetPlayerOrNull(), first, second, false))
        {
            source.SendError("Those minecarts cannot be coupled");
            return 0;
        }

        source.SendFeedback("Coupled the minecarts", true);
        return 1;
    }

    private static int Remove(CommandContext<CommandSource> context)
    {
        CommandSource source = context.GetSource();
        Minecart first = FindCart(context, "cart1");
        Minecart second = FindCart(context, "cart2");
        if (!CartCoupler.AreCoupled(first, second))
        {
            source.SendError("The specified minecarts are not coupled");
            return 0;
        }

        CartCoupler.Separate(first, second);
        source.SendFeedback("Removed the coupling", true);
        return 1;
    }

    private static int RemoveAll(CommandContext<CommandSource> context)
    {
        CommandSource source = context.GetSource();
        int couplings = CartCoupler.Decouple(FindCart(context, "cart"));
        if (couplings == 0)
            source.SendError("The minecart has no couplings attached");
        else
            source.SendFeedback(couplings == 1 ? "Removed the coupling" : $"Removed {couplings} couplings", true);
        return couplings;
    }

    private static Minecart FindCart(CommandContext<CommandSource> context, string name)
    {
        return ToCart(EntityArgumentType.GetEntity(context, name));
    }

    private static Minecart ToCart(Entity entity) => entity as Minecart ?? throw s_notCarts.Create();
}

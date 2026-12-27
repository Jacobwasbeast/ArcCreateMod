using System;
using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Brigadier;
using Arc.Api.Brigadier.Exceptions;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;

namespace ArcCreate.Commands;

internal static class TrainIds
{
    private const string HexDigits = "x16";
    private const int ShownDigits = 5;
    private const string NoName = "Unnamed Train";

    private static readonly DynamicCommandExceptionType s_missing =
        new(name => new LiteralMessage($"No train with the id or name '{name}' was found"));

    private static readonly DynamicCommandExceptionType s_unclear =
        new(name => new LiteralMessage($"More than one train fits '{name}'. Use more of the id"));

    internal static string Shorten(long id) => Write(id)[..ShownDigits];

    internal static string NameOf(Train train) => train.Name.Length == 0 ? NoName : train.Name;

    internal static List<string> FindAll()
    {
        var ids = new List<string>();
        foreach (Train train in Railway.Server.Trains.All)
            ids.Add(Shorten(train.Id));
        return ids;
    }

    internal static Train Find(string name)
    {
        Train found = null;
        if (name.Length == 0)
            throw s_missing.Create(name);
        foreach (Train train in Railway.Server.Trains.All)
        {
            if (!Write(train.Id).StartsWith(name, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(NameOf(train), name, StringComparison.OrdinalIgnoreCase))
                continue;
            if (found != null)
                throw s_unclear.Create(name);
            found = train;
        }

        return found ?? throw s_missing.Create(name);
    }

    private static string Write(long id) => id.ToString(HexDigits, CultureInfo.InvariantCulture);
}

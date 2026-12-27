using Arc.Api.Client.Models;
using ArcCreate.Contraptions.Gantries;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions;

internal static class GantryParts
{
    private const int LooksPerPart = 4;
    private static readonly GantryPart[] s_parts =
    {
        GantryPart.Start, GantryPart.Middle, GantryPart.End, GantryPart.Single
    };

    private static readonly SpinningPart[] s_shafts = MakeShafts();

    internal static SpinningPart Wheels { get; } = new("block/gantry_carriage/wheels", Direction.UP);

    internal static SpinningPart GetShaft(GantryPart part, bool isPowered, bool isFlipped)
    {
        return s_shafts[System.Array.IndexOf(s_parts, part) * LooksPerPart + (isPowered ? 2 : 0) + (isFlipped ? 1 : 0)];
    }

    internal static void Request(ModelLoadingContext context)
    {
        Wheels.Request(context);
        foreach (SpinningPart shaft in s_shafts)
            shaft.Request(context);
    }

    private static SpinningPart[] MakeShafts()
    {
        var shafts = new SpinningPart[s_parts.Length * LooksPerPart];
        for (int i = 0; i < shafts.Length; i++)
        {
            string name = s_parts[i / LooksPerPart].GetSerializedName();
            string look = ((i & 2) != 0 ? "_powered" : "") + ((i & 1) != 0 ? "_flipped" : "");
            shafts[i] = new SpinningPart(look == "" ? "block/gantry_shaft/block_" + name
                : "block/gantry_shaft_" + name + look, Direction.UP);
        }

        return shafts;
    }
}

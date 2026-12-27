using Arc.Api.Client.Models;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class MachineParts
{
    internal static SpinningPart DrillHead { get; } = new("block/mechanical_drill/head", Direction.South);
    internal static SpinningPart[] SawBlades { get; } =
    {
        MakeBlade("horizontal_inactive"), MakeBlade("horizontal_active"), MakeBlade("horizontal_reversed"),
        MakeBlade("vertical_inactive"), MakeBlade("vertical_active"), MakeBlade("vertical_reversed")
    };

    internal static SpinningPart DeployerPole { get; } = new("block/deployer/pole", Direction.South);
    internal static SpinningPart PunchingHand { get; } = new("block/deployer/hand_punching", Direction.South);
    internal static SpinningPart PointingHand { get; } = new("block/deployer/hand_pointing", Direction.South);
    internal static SpinningPart HoldingHand { get; } = new("block/deployer/hand_holding", Direction.South);

    internal static void Request(ModelLoadingContext context)
    {
        DrillHead.Request(context);
        foreach (SpinningPart blade in SawBlades)
            blade.Request(context);
        DeployerPole.Request(context);
        PunchingHand.Request(context);
        PointingHand.Request(context);
        HoldingHand.Request(context);
    }

    private static SpinningPart MakeBlade(string name)
    {
        return new SpinningPart("block/mechanical_saw/blade_" + name, Direction.South);
    }
}

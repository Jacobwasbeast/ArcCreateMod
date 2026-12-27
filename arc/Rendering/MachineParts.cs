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

    internal static SpinningPart CrafterLid { get; } = MakeCrafterPart("lid");
    internal static SpinningPart CrafterArrow { get; } = MakeCrafterPart("arrow");
    internal static SpinningPart CrafterBeltFrame { get; } = MakeCrafterPart("belt");
    internal static SpinningPart[] CrafterBelts { get; } =
    {
        MakeCrafterPart("belt_animated"), MakeCrafterPart("belt_animated", 0.25f),
        MakeCrafterPart("belt_animated", 0.5f), MakeCrafterPart("belt_animated", 0.75f)
    };

    internal static SpinningPart ArmCog { get; } = MakeArmPart("cog");
    internal static SpinningPart ArmBase { get; } = MakeArmPart("base");
    internal static SpinningPart ArmLowerBody { get; } = MakeArmPart("lower_body");
    internal static SpinningPart ArmUpperBody { get; } = MakeArmPart("upper_body");
    internal static SpinningPart ArmClaw { get; } = MakeArmPart("claw_base");
    internal static SpinningPart ArmLowerGrip { get; } = MakeArmPart("lower_claw_grip");
    internal static SpinningPart ArmUpperGrip { get; } = MakeArmPart("upper_claw_grip");

    internal static SpinningPart EjectorTop { get; } = new("block/weighted_ejector/top", Direction.South);

    internal static void Request(ModelLoadingContext context)
    {
        DrillHead.Request(context);
        EjectorTop.Request(context);
        foreach (SpinningPart blade in SawBlades)
            blade.Request(context);
        DeployerPole.Request(context);
        PunchingHand.Request(context);
        PointingHand.Request(context);
        HoldingHand.Request(context);
        CrafterLid.Request(context);
        CrafterArrow.Request(context);
        CrafterBeltFrame.Request(context);
        CrafterBelts[0].Request(context);
        ArmCog.Request(context);
        ArmBase.Request(context);
        ArmLowerBody.Request(context);
        ArmUpperBody.Request(context);
        ArmClaw.Request(context);
        ArmLowerGrip.Request(context);
        ArmUpperGrip.Request(context);
    }

    private static SpinningPart MakeArmPart(string name) => new("block/mechanical_arm/" + name, Direction.UP);

    private static SpinningPart MakeCrafterPart(string name, float shiftU = 0.0f)
    {
        return new SpinningPart("block/mechanical_crafter/" + name, Direction.West, shiftU);
    }

    private static SpinningPart MakeBlade(string name)
    {
        return new SpinningPart("block/mechanical_saw/blade_" + name, Direction.South);
    }
}

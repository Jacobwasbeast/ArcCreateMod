using System;
using ArcCreate.Equipment.Goggles.Info;
using ConsolesForever.Util.Text;

namespace ArcCreate.Kinetics;

internal static class KineticInfo
{
    internal const string CapacityKey = "create.tooltip.capacityProvided";

    internal static void AddImpact(InfoText text, KineticBlockEntity entity)
    {
        text.Add().Tell("create.tooltip.stressImpact", InfoColour.Grey);
        AddStress(text, entity.StressImpact * Math.Abs(entity.TheoreticalSpeed));
    }

    internal static void AddCapacity(InfoText text, float capacity)
    {
        text.Add().Tell("create.gui.goggles.generator_stats");
        text.Add().Tell(CapacityKey, InfoColour.Grey);
        AddStress(text, capacity);
    }

    internal static void AddProblem(InfoText text, KineticBlockEntity entity)
    {
        if (entity.Overstressed)
        {
            text.Add().Tell("create.gui.stressometer.overstressed", InfoColour.Gold);
            text.AddParagraph(L10N.GetString("create.gui.contraptions.network_overstressed"));
        }
        else if (entity.Speed != 0.0f && !entity.IsFastEnough)
        {
            text.Add().Tell("create.tooltip.speedRequirement", InfoColour.Gold);
            text.AddParagraph(InfoLine.Fill("create.gui.contraptions.not_fast_enough",
                L10N.GetString(entity.GetState().GetBlock().GetDescriptionId(-1))));
        }
    }

    private static void AddStress(InfoText text, float stress)
    {
        text.Add(1).Count(stress, InfoUnits.Stress, InfoColour.Aqua).Say(" ")
            .Tell("create.gui.goggles.at_current_speed", InfoColour.DarkGrey);
    }
}

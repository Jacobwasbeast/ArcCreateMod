using ArcCreate.Decoration;
using ArcCreate.Packages.Packagers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Stock.Gauges;

internal static class GaugeRules
{
    internal const string KeyPrefix = "create.factory_panel.";
    internal const double LongestWire = 16.0;
    private const double LongestMove = 24.0;

    internal static string FindProblem(GaugePanel panel, GaugePanel source)
    {
        if (GaugeWire.Find(panel.Inputs, source.Place) != null)
            return KeyPrefix + "already_connected";
        if (panel.Inputs.Count >= GaugeSettings.MostInputs)
            return KeyPrefix + "cannot_add_more_inputs";
        BlockState state = panel.Level.GetBlockState(panel.Gauge.Pos);
        if (panel.Level.GetBlockState(source.Gauge.Pos) != state)
            return KeyPrefix + "same_orientation";
        if (FindProblem(panel, source.Gauge.Pos) is { } problem)
            return problem;
        if (source.Gauge.IsRestocker)
            return KeyPrefix + "input_in_restock_mode";
        return source.Item.IsEmpty() || panel.Item.IsEmpty() ? KeyPrefix + "no_item" : null;
    }

    internal static string FindLinkProblem(GaugePanel panel, BlockPos link)
    {
        Direction outward = AttachedBlock.OutwardOf(panel.Level.GetBlockState(panel.Gauge.Pos));
        BlockState state = panel.Level.GetBlockState(link);
        return state.GetBlock() is DirectionalBlock && DirectionalBlock.FacingOf(state) != outward
            ? KeyPrefix + "same_orientation"
            : FindProblem(panel, link);
    }

    internal static GaugePlace FindNearestCorner(GaugePanel panel, BlockPos link)
    {
        GaugeFrame frame = GaugeFrame.Of(panel.Level.GetBlockState(panel.Gauge.Pos));
        var nearest = new GaugePlace(link, 0);
        int best = int.MaxValue;
        for (int slot = 0; slot < GaugeSlots.Count; slot++)
        {
            var place = new GaugePlace(link, slot);
            (int across, int along) = GaugePath.Measure(frame, place, panel.Place);
            int distance = across * across + along * along;
            if (distance > best)
                continue;
            best = distance;
            nearest = place;
        }

        return nearest;
    }

    internal static bool CanMove(GaugePanel panel, BlockPos to)
    {
        Level level = panel.Level;
        BlockState state = level.GetBlockState(panel.Gauge.Pos);
        Direction outward = AttachedBlock.OutwardOf(state);
        return GaugeFrame.Measure(to - panel.Gauge.Pos, outward) == 0 &&
               state.GetBlock().CanSurvive(level, to, state) &&
               level.GetBlockEntity(to.Relative(outward.GetOpposite())) is not PackagerBlockEntity
               {
                   ServesStock: true
               };
    }

    internal static bool IsInReach(GaugePanel panel, BlockPos to)
    {
        foreach (GaugeWire wire in panel.Links)
            if (!IsWithin(wire.From.Pos, to, LongestMove))
                return false;
        foreach (GaugeWire wire in panel.Inputs)
            if (!IsWithin(wire.From.Pos, to, LongestMove))
                return false;
        foreach (GaugePlace place in panel.Targets)
            if (!IsWithin(place.Pos, to, LongestMove))
                return false;
        return true;
    }

    internal static bool IsWithin(BlockPos first, BlockPos second, double distance)
    {
        return first.DistSqr(second) < distance * distance;
    }

    private static string FindProblem(GaugePanel panel, BlockPos other)
    {
        Direction outward = AttachedBlock.OutwardOf(panel.Level.GetBlockState(panel.Gauge.Pos));
        if (GaugeFrame.Measure(other - panel.Gauge.Pos, outward) != 0)
            return KeyPrefix + "same_surface";
        return IsWithin(other, panel.Gauge.Pos, LongestWire) ? null : KeyPrefix + "too_far_apart";
    }
}

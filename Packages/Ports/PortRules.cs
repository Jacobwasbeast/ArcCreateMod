using ArcCreate.Contraptions.Geometry;
using ArcCreate.Settings.Server;
using ConsolesForever.Core;

namespace ArcCreate.Packages.Ports;

internal static class PortRules
{
    private const string KeyStart = "create.package_port.";
    internal const string FitsKey = KeyStart + "valid";

    internal static Vector3d GetFoot(BlockPos port) => new(port.X + 0.5, port.Y, port.Z + 0.5);

    internal static string FindProblem(PortChoice choice, BlockPos port)
    {
        Vector3d way = choice.Point - GetFoot(port);
        if (way.Y < 0.0 && !choice.ReachesDown)
            return KeyStart + "cannot_reach_down";
        return way.Length > LogisticsSettings.PortRange.Value ? KeyStart + "too_far" : null;
    }
}

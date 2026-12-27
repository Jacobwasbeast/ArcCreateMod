using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;

namespace ArcCreate.Packages.Ports;

internal sealed record PortChoice(Vector3d Point, bool ReachesDown, Func<BlockPos, PortTarget> MakeTarget);

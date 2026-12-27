using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Server.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Trains.Carriages;

internal static class ActiveChunks
{
    private const int NeededMargin = 32;
    private const double ChunkSize = 16.0;

    internal static bool Contains(ServerLevel level, Vector3d place)
    {
        BlockPos pos = place.ToBlockPos();
        return IsNearPlayer(level, place) && level.HasChunksAt(
            pos.Offset(-NeededMargin, -NeededMargin, -NeededMargin),
            pos.Offset(NeededMargin, NeededMargin, NeededMargin));
    }

    private static bool IsNearPlayer(ServerLevel level, Vector3d place)
    {
        int distance = level.GetSimulationDistance();
        int chunkX = Mth.Floor(place.X / ChunkSize);
        int chunkZ = Mth.Floor(place.Z / ChunkSize);
        for (int i = 0; i < level.Players.Count; i++)
            if (Math.Abs(chunkX - Mth.Floor(level.Players[i].X / ChunkSize)) <= distance &&
                Math.Abs(chunkZ - Mth.Floor(level.Players[i].Z / ChunkSize)) <= distance)
                return true;
        return false;
    }
}

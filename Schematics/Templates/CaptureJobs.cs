using System.Collections.Generic;
using ArcCreate.Notices;
using ArcCreate.Schematics.Blueprints;
using ConsolesForever.Core;
using ConsolesForever.Server.Players;

namespace ArcCreate.Schematics.Templates;

internal static class CaptureJobs
{
    private const int MostJobs = 8;
    private const double Reach = 512.0;
    internal const string FailedKey = "create.schematicAndQuill.instant_failed";

    private static readonly List<CaptureJob> s_jobs = new();

    internal static void Start(ServerPlayer player, string title, BlockPos first, BlockPos second)
    {
        BoundingBox area = BoundingBox.CreateProper(first.X, first.Y, first.Z, second.X, second.Y, second.Z);
        if (s_jobs.Count >= MostJobs || !QuillItem.IsHeldBy(player) || SchematicCapture.IsTooLarge(area) ||
            player.DistanceToSqr(first.X, first.Y, first.Z) > Reach * Reach ||
            !player.Level.HasChunksAt(new BlockPos(area.X0, area.Y0, area.Z0),
                new BlockPos(area.X1, area.Y1, area.Z1)))
            PlayerNotice.Tell(player, FailedKey);
        else
            s_jobs.Add(new CaptureJob(player, title, area));
    }

    internal static void Clear() => s_jobs.Clear();

    internal static void Tick()
    {
        for (int i = s_jobs.Count - 1; i >= 0; i--)
            if (s_jobs[i].Advance())
                s_jobs.RemoveAt(i);
    }
}

using System.Collections.Generic;
using ArcCreate.Schematics.Blueprints;
using ConsolesForever.Levels;

namespace ArcCreate.Schematics.Printing;

internal static class PrintJobs
{
    private const int MostJobs = 8;

    private static readonly List<PrintJob> s_jobs = new();
    private static readonly List<(Level Level, PrintedPart Part)> s_landed = new();

    internal static void Start(Level level, Blueprint blueprint)
    {
        if (s_jobs.Count < MostJobs)
            s_jobs.Add(new PrintJob(level, blueprint));
    }

    internal static void Land(Level level, PrintedPart part) => s_landed.Add((level, part));

    internal static void Clear()
    {
        s_jobs.Clear();
        s_landed.Clear();
    }

    internal static void Tick()
    {
        foreach ((Level level, PrintedPart part) in s_landed)
            part.Place(level);
        s_landed.Clear();
        for (int i = s_jobs.Count - 1; i >= 0; i--)
            if (s_jobs[i].Advance())
                s_jobs.RemoveAt(i);
    }
}

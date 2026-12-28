using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fans.Treatments;

internal static class AirTreatments
{
    private static readonly AirTreatment[] s_all =
    {
        new Washing(), new Haunting(), new Smoking(), new Blasting()
    };

    internal static AirTreatment At(Level level, BlockPos pos)
    {
        foreach (AirTreatment treatment in s_all)
            if (treatment.IsSource(level, pos))
                return treatment;
        return null;
    }

    internal static AirTreatment Find(string name)
    {
        foreach (AirTreatment treatment in s_all)
            if (treatment.Name == name)
                return treatment;
        return null;
    }
}

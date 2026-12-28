using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Running;
using ConsolesForever.Core;

namespace ArcCreate.Trains.Stations;

internal static class TrainDisassembler
{
    private static readonly Vector3d s_centre = new(0.5, 0.0, 0.5);

    internal static bool Disassemble(Train train, AssemblyArea area)
    {
        if (!train.CanDisassemble)
            return false;
        int offset = 0;
        for (int i = 0; i < train.Carriages.Count; i++)
        {
            int index = train.IsBackwards ? train.Carriages.Count - 1 - i : i;
            Carriage carriage = train.Carriages[index];
            BlockPos pos = area.GetBogey(train.IsBackwards ? offset + carriage.Spacing : offset);
            Vector3d place = Vector3d.CornerOf(pos) + s_centre;
            carriage.Body.SetPos(place.X, place.Y, place.Z);
            carriage.Body.Disassemble();
            offset += carriage.Spacing;
            if (i < train.Spacings.Length)
                offset += train.Spacings[train.IsBackwards ? train.Spacings.Length - 1 - i : i];
        }
        train.Railway.Trains.Remove(train.Id);
        return true;
    }
}

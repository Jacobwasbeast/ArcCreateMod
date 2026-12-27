using ArcCreate.Advancements;
using ArcCreate.Trains.Driving;
using ArcCreate.Trains.Stations;

namespace ArcCreate.Trains.Running;

internal static class TrainAwards
{
    private const int LongTrain = 6;

    internal static void GiveBuilt(Train train, StationBlockEntity station)
    {
        TrainAdvancements.Train.AwardTo(station);
        if (train.Carriages.Count >= LongTrain)
            TrainAdvancements.LongTrain.AwardTo(station);
        foreach (Carriage carriage in train.Carriages)
            if (carriage.Contraption.BreaksBlocks)
                AndesiteAdvancements.ContraptionActors.AwardTo(station);
    }

    internal static void GiveCrash(Train train)
    {
        foreach (Carriage carriage in train.Carriages)
            foreach (CarriagePresence presence in carriage.Presences)
                presence.Body?.AwardCrash();
        TrainDrivers.AwardBackwardsCrash(train);
    }
}

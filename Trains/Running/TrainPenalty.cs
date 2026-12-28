namespace ArcCreate.Trains.Running;

internal static class TrainPenalty
{
    internal const double Station = 50.0;
    internal const double OccupiedStation = 300.0;
    internal const double DrivenTrain = 200.0;
    internal const double IdleTrain = 700.0;
    internal const double ArrivingTrain = 50.0;
    internal const double WaitingTrain = 50.0;
    internal const double AnyTrain = 25.0;
    internal const double RedSignal = 25.0;
    internal const double ForcedSignal = 400.0;
}

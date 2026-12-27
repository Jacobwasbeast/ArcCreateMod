namespace ArcCreate.Trains.Running;

internal sealed record TrainMessage(string Key, bool IsGood, params string[] Arguments);

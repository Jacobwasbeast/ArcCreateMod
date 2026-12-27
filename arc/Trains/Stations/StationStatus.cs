namespace ArcCreate.Trains.Stations;

internal readonly record struct StationStatus(long Train, bool IsPresent, bool CanDisassemble, bool IsBackwards);

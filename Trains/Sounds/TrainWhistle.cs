using ArcCreate.Contraptions;
using ArcCreate.Steam.Whistles;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Running;

namespace ArcCreate.Trains.Sounds;

internal readonly record struct TrainWhistle(bool IsLow, float Pitch)
{
    private const string PitchTag = "Pitch";
    private const int OctaveNotes = 12;

    internal static TrainWhistle Read(MovedBlock block)
    {
        WhistleSize size = block.State.GetValue(WhistleBlock.Size);
        int note = (block.ClientData ?? block.Data)?.GetInt(PitchTag) ?? 0;
        return new TrainWhistle(size == WhistleSize.Large,
            ArrivalChimes.PitchOf((size == WhistleSize.Small ? OctaveNotes : 0) - note));
    }

    internal static TrainWhistle? Find(Train train)
    {
        foreach (Carriage carriage in train.Carriages)
            if (carriage.Body?.Contraption is CarriageContraption { Whistle: { } pos } contraption)
                return Read(contraption.Blocks[pos]);
        return null;
    }
}

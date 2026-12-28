using System.Collections.Generic;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Running;
using ConsolesForever.Core;
using ConsolesForever.Sounds;

namespace ArcCreate.Trains.Sounds;

internal sealed class ArrivalMusic
{
    private const double StartDistance = 60.0;
    private const int TicksPerBlock = 2;
    private const float Volume = 5.0f;
    private const float Range = 80.0f;

    private readonly Train _train;
    private readonly List<Note> _notes = new();
    private int _next;
    private int _ticks;

    internal ArrivalMusic(Train train)
    {
        _train = train;
    }

    internal void Tick()
    {
        Navigation navigation = _train.Navigation;
        if (!navigation.IsArrivalAnnounced && navigation is { Destination: not null, Distance: < StartDistance })
            Start();
        if (_next >= _notes.Count)
            return;
        int reached = _notes[0].Depth + _ticks++ / TicksPerBlock;
        while (_next < _notes.Count && _notes[_next].Depth <= reached)
            Play(_notes[_next++]);
    }

    private void Start()
    {
        bool isBackwards = _train.Engine.Speed < 0.0;
        if (_train.Carriages[isBackwards ? _train.Carriages.Count - 1 : 0].Body == null)
            return;
        _train.Navigation.IsArrivalAnnounced = true;
        _notes.Clear();
        _next = 0;
        _ticks = 0;
        int offset = 0;
        for (int i = 0; i < _train.Carriages.Count; i++)
        {
            Carriage carriage = _train.Carriages[i];
            Collect(carriage, offset, isBackwards);
            offset += carriage.Spacing + (i < _train.Spacings.Length ? _train.Spacings[i] : 0);
        }

        _notes.Sort((first, second) => first.Depth.CompareTo(second.Depth));
    }

    private void Collect(Carriage carriage, int offset, bool isBackwards)
    {
        if (carriage.Body?.Contraption is not CarriageContraption contraption)
            return;
        foreach (MovedBlock block in contraption.Blocks.Values)
        {
            if (ArrivalChimes.Find(block) is not { } chime)
                continue;
            int depth = offset - contraption.GetDepth(block.Pos);
            _notes.Add(new Note(carriage, block.Pos, isBackwards ? -depth : depth, chime));
        }
    }

    private static void Play(Note note)
    {
        if (note.Carriage.Body is not { } body)
            return;
        Vector3d place = body.ToWorld(Vector3d.CentreOf(note.Pos), 1.0f);
        body.Level.PlaySound(null, place.X, place.Y, place.Z, note.Chime.Sound, SoundSource.Neutral, Volume,
            note.Chime.Pitch, Range);
    }

    private readonly record struct Note(Carriage Carriage, BlockPos Pos, int Depth, ArrivalChime Chime);
}

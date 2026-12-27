using System;
using System.Collections.Generic;
using ArcCreate.Contraptions;
using ArcCreate.Decoration.Bells;
using ArcCreate.Steam;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Sounds;

namespace ArcCreate.Trains.Sounds;

internal static class ArrivalChimes
{
    private const int MiddleNote = 12;
    private const float NotesPerOctave = 12.0f;

    private static readonly Dictionary<Block, Func<MovedBlock, ArrivalChime>> s_chimes = new();

    internal static void Register(Block block, Func<MovedBlock, ArrivalChime> read) => s_chimes[block] = read;

    internal static ArrivalChime? Find(MovedBlock block)
    {
        return s_chimes.TryGetValue(block.State.GetBlock(), out Func<MovedBlock, ArrivalChime> read)
            ? read(block)
            : null;
    }

    internal static float PitchOf(int note) => MathF.Pow(2.0f, note / NotesPerOctave);

    internal static void RegisterDefaults()
    {
        Register(Blocks.Bell, block => new ArrivalChime(SoundEvents.BellBlock));
        Register(CreateBells.Peculiar, block => new ArrivalChime(SoundEvents.BellBlock));
        Register(CreateBells.Haunted, block => new ArrivalChime(CreateBells.HauntedSound));
        Register(Blocks.NoteBlock, block =>
        {
            int instrument = block.State.GetValue(NoteBlock.Instrument).Index;
            return new ArrivalChime(((NoteBlock)Blocks.NoteBlock).GetInstrument(instrument),
                PitchOf(block.State.GetValue(NoteBlock.Note) - MiddleNote));
        });
        Register(CreateSteam.Whistle, block =>
        {
            TrainWhistle whistle = TrainWhistle.Read(block);
            return new ArrivalChime(whistle.IsLow ? TrainSounds.LowArrival : TrainSounds.Arrival, whistle.Pitch);
        });
    }
}

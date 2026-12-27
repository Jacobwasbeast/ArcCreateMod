using System;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Fluids.Tanks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcCreate.Steam.Whistles;

public sealed class WhistleBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable, IGoggleInfo
{
    internal const float OpenEnough = 0.5f;

    private const string PitchTag = "Pitch";
    private const char NoteSeparator = ';';
    private const int HighestNote = 24;
    private const int NotesPerExtension = 2;
    private const float NotesPerOctave = 12.0f;
    private const int JetInterval = 8;
    private const float OpenEase = 0.5f;
    private const float CloseStep = 0.4f;
    private const float JetHeight = 0.05f;
    private const float JetDepth = 0.3375f;
    private const float JetDepthPerSize = 1.0f / 16.0f;
    private const float JetReach = 1.5f;

    private int _note;
    private float _lastOpening;

    internal static event Action<WhistleBlockEntity> Blowing;

    internal bool IsBlowing { get; private set; }
    internal float Opening { get; private set; }
    internal float Pitch => PitchOf(_note);
    internal WhistleSize Size { get; private set; } = WhistleSize.Medium;

    internal static float PitchOf(int note) => MathF.Pow(2.0f, -note / NotesPerOctave);

    public override ulong GetType() => CreateSteam.WhistleType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new WhistleBlockEntity();
        Clone(copy);
        copy._note = _note;
        return copy;
    }

    internal float GetOpening(float partialTicks) => _lastOpening + (Opening - _lastOpening) * partialTicks;

    internal void MeasurePitch()
    {
        int note = 0;
        BlockPos pos = Pos.Above();
        while (note <= HighestNote && Level.GetBlockState(pos) is var state &&
               state.GetBlock() is WhistleExtensionBlock)
        {
            if (state.GetValue(WhistleExtensionBlock.Shape) == ExtensionShape.Single)
            {
                note++;
                break;
            }

            note += NotesPerExtension;
            pos = pos.Above();
        }

        if (note == _note)
            return;
        _note = note;
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
        BlockState whistle = Level.GetBlockState(Pos);
        if (whistle.GetBlock() is WhistleBlock block)
            TankBlock.Find(Level, Pos.Relative(block.GetTankSide(whistle)))?.Boiler.CheckOrgan();
    }

    public override void Tick()
    {
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is not WhistleBlock whistle)
            return;
        if (!Level.IsClientSide)
        {
            if (WhistleBlock.IsPowered(state))
                CopperAdvancements.SteamWhistle.AwardTo(this);
            return;
        }

        Size = state.GetValue(WhistleBlock.Size);
        bool wasBlowing = IsBlowing;
        IsBlowing = WhistleBlock.IsPowered(state) &&
                    TankBlock.Find(Level, Pos.Relative(whistle.GetTankSide(state))) is
                        { Boiler: { IsActive: true, IsHeated: true } };
        _lastOpening = Opening;
        Opening = IsBlowing ? Opening + (1.0f - Opening) * OpenEase : Math.Max(0.0f, Opening - CloseStep);
        if (!IsBlowing)
            return;
        Blowing?.Invoke(this);
        if (!wasBlowing || Level.GetGameTime() % JetInterval == 0)
            EmitJet(WhistleBlock.GetFacing(state).GetOpposite());
    }

    private void EmitJet(Direction away)
    {
        float depth = JetDepth + JetDepthPerSize * Size.Index;
        SteamJets.Emit(Level, Pos.X + 0.5 + away.StepX * depth, Pos.Y + 0.5 + JetHeight,
            Pos.Z + 0.5 + away.StepZ * depth, away.StepX * JetReach, 1.0, away.StepZ * JetReach);
    }

    void IGoggleInfo.AddGoggleInfo(InfoText text)
    {
        string[] notes = L10N.GetString("create.generic.notes").Split(NoteSeparator);
        text.Add().Tell("create.generic.pitch", InfoColour.White, notes[_note % notes.Length]);
    }

    public void FromClientTag(CompoundTag tag) => _note = tag.GetInt(PitchTag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.PutInt(PitchTag, _note);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _note = tag.GetInt(PitchTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        tag.PutInt(PitchTag, _note);
        return base.Save(tag);
    }
}

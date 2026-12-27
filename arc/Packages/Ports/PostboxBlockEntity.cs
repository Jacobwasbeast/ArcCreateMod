using System;
using ArcCreate.Contraptions;
using ArcCreate.Trains.Mail;
using ArcCreate.Trains.Stations;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Packages.Ports;

public sealed class PostboxBlockEntity : PortBlockEntity
{
    private const string FilledTag = "Filled";
    private const float Volume = 1.0f;
    private const float SoundRange = 16.0f;

    private const int Sparkles = 40;
    private const double SparkleSpread = 0.3;

    private bool _isFilled;
    private MailPort _port;

    internal StationFlag Flag { get; } =
        new(ContraptionSounds.ShowAssembled, ContraptionSounds.ShowDisassembled);

    public override ulong GetType() => CreatePorts.PostboxType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new PostboxBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        _isFilled = tag.GetBoolean(FilledTag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        tag.PutBoolean(FilledTag, !Contents.IsEmpty());
        return tag;
    }

    internal void Join(StationMail mail) => _port = mail.Attach(this);

    internal void Leave(StationMail mail)
    {
        mail?.Detach(Pos);
        _port = null;
    }

    internal void ShowDelivery()
    {
        (Level as ServerLevel)?.SendParticles(ParticleType.ParticleHappyVillager, Pos.X + 0.5, Pos.Y + 0.5,
            Pos.Z + 0.5, Sparkles, SparkleSpread, SparkleSpread, SparkleSpread, 0.0, Array.Empty<int>());
    }

    protected override void OnContentsChanged()
    {
        base.OnContentsChanged();
        _port?.Copy(this);
    }

    protected override void TickClient() => Flag.Tick(Level, Pos, _isFilled);

    protected override void TickServer()
    {
        BlockState state = Level.GetBlockState(Pos);
        bool isOpen = OpenCount > 0;
        if (PostboxBlock.IsOpen(state) == isOpen)
            return;
        Level.SetBlockAndUpdate(Pos, PostboxBlock.SetOpen(state, isOpen));
        Level.PlaySound(null, Pos, isOpen ? SoundEvents.BarrelOpen : SoundEvents.BarrelClose, SoundSource.Blocks,
            Volume, 1.0f, SoundRange);
    }
}

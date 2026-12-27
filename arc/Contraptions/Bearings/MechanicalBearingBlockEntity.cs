using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Bearings;

public sealed class MechanicalBearingBlockEntity : BearingBlockEntity
{
    private const string ModeTag = "ScrollValue";

    internal RotationMode Mode { get; private set; }

    public override ulong GetType() => CreateContraptions.MechanicalBearingType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new MechanicalBearingBlockEntity();
        Clone(copy);
        copy.Mode = Mode;
        return copy;
    }

    protected override bool PlacesWhenStopped(bool isReturned)
    {
        return Mode == RotationMode.Place || Mode == RotationMode.PlaceReturned && isReturned;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Mode = (RotationMode)tag.GetInt(ModeTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutInt(ModeTag, (int)Mode);
        return tag;
    }
}

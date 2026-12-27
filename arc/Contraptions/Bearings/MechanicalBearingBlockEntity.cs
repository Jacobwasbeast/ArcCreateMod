using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Contraptions.Bearings;

public sealed class MechanicalBearingBlockEntity : BearingBlockEntity
{
    private const int IconRow = 1;

    private static readonly NumberRange s_modes = new("create.contraptions.movement_mode",
        new NumberOption("create.contraptions.movement_mode.rotate_place", 6, IconRow),
        new NumberOption("create.contraptions.movement_mode.rotate_place_returned", 7, IconRow),
        new NumberOption("create.contraptions.movement_mode.rotate_never_place", 8, IconRow));

    public MechanicalBearingBlockEntity() : base(s_modes)
    {
    }

    public override ulong GetType() => CreateContraptions.MechanicalBearingType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new MechanicalBearingBlockEntity();
        Clone(copy);
        CopyChoice(copy);
        return copy;
    }

    protected override bool PlacesWhenStopped(bool isReturned)
    {
        var mode = (RotationMode)Choice;
        return mode == RotationMode.Place || mode == RotationMode.PlaceReturned && isReturned;
    }
}

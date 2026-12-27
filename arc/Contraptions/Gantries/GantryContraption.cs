using ArcCreate.Contraptions.Linear;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Gantries;

internal sealed class GantryContraption : TranslatingContraption
{
    internal const string Id = "gantry";
    private const string FacingTag = "Facing";

    internal Direction Facing { get; private set; }
    internal override string TypeId => Id;

    internal static GantryContraption Assemble(Level level, BlockPos carriage, Direction facing)
    {
        var contraption = new GantryContraption { Facing = facing, Anchor = carriage };
        contraption.Search(level, null);
        return contraption;
    }

    internal override bool IsAnchor(BlockPos pos) => pos == Anchor.Relative(Facing.GetOpposite());

    internal override void SaveDetails(CompoundTag tag) => tag.PutByte(FacingTag, (byte)Facing.Data3D);

    internal override void LoadDetails(CompoundTag tag)
    {
        Facing = Direction.From3DDataValue(tag.GetByte(FacingTag));
    }
}

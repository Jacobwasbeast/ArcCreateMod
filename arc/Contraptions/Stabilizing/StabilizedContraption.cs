using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Stabilizing;

internal sealed class StabilizedContraption : Contraption
{
    internal const string Id = "stabilized";
    private const string FacingTag = "Facing";
    private const string PlaceTag = "Place";

    internal Direction Facing { get; private set; }
    internal BlockPos Place { get; private set; }
    internal override string TypeId => Id;

    internal static StabilizedContraption Assemble(Level level, BlockPos anchor, Direction facing, BlockPos place)
    {
        var contraption = new StabilizedContraption { Anchor = anchor, Facing = facing, Place = place };
        contraption.Search(level, null);
        if (contraption.Blocks.Count == 0)
            return null;
        if (facing.Axis != DirectionAxis.Y)
            contraption.WidenBoundsAround(DirectionAxis.Y);
        return contraption;
    }

    internal override bool IsAnchor(BlockPos pos) => false;

    internal override void SaveDetails(CompoundTag tag)
    {
        tag.PutByte(FacingTag, (byte)Facing.Data3D);
        tag.PutLong(PlaceTag, Place.CompressBlockPos());
    }

    internal override void LoadDetails(CompoundTag tag)
    {
        Facing = Direction.From3DDataValue(tag.GetByte(FacingTag));
        Place = BlockPos.DecompressBlockPos(tag.GetLong(PlaceTag));
    }
}

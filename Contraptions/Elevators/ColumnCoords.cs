using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Elevators;

internal readonly record struct ColumnCoords(int X, int Z, Direction Side)
{
    private const string XTag = "X";
    private const string ZTag = "Z";
    private const string SideTag = "Side";

    internal BlockPos At(int y) => new(X, y, Z);

    internal ColumnCoords From(BlockPos origin) => new(X + origin.X, Z + origin.Z, Side);

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutInt(XTag, X);
        tag.PutInt(ZTag, Z);
        tag.PutByte(SideTag, (byte)Side.Data3D);
        return tag;
    }

    internal static ColumnCoords Load(CompoundTag tag)
    {
        return new ColumnCoords(tag.GetInt(XTag), tag.GetInt(ZTag), Direction.From3DDataValue(tag.GetByte(SideTag)));
    }
}

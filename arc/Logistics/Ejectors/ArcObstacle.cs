using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Ejectors;

internal sealed record ArcObstacle(double X, double Y, double Z, BlockPos Block, float Time)
{
    private const string XTag = "X";
    private const string YTag = "Y";
    private const string ZTag = "Z";
    private const string BlockTag = "Block";
    private const string TimeTag = "Time";

    internal static ArcObstacle Load(CompoundTag tag)
    {
        return new ArcObstacle(tag.GetDouble(XTag), tag.GetDouble(YTag), tag.GetDouble(ZTag),
            BlockPos.DecompressBlockPos(tag.GetLong(BlockTag)), tag.GetFloat(TimeTag));
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutDouble(XTag, X);
        tag.PutDouble(YTag, Y);
        tag.PutDouble(ZTag, Z);
        tag.PutLong(BlockTag, Block.CompressBlockPos());
        tag.PutFloat(TimeTag, Time);
        return tag;
    }
}

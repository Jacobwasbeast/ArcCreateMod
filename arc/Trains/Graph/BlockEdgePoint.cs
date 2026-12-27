using ArcCreate.Trains.Targets;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server;

namespace ArcCreate.Trains.Graph;

internal abstract class BlockEdgePoint : EdgePoint
{
    private const string PosTag = "BlockPos";
    private const string DimensionTag = "BlockDimension";

    internal BlockPos BlockPos { get; private set; }
    internal int BlockDimension { get; private set; }

    internal override void Attach(ITrackTargeting block, bool isForward)
    {
        BlockPos = block.Pos;
        BlockDimension = Railway.GetDimension(block.Level);
    }

    internal override void Detach(Railway railway, BlockPos pos) => Remove(railway);

    internal override void Invalidate(Railway railway)
    {
        InvalidateBlock(MinecraftServer.Instance.GetLevel(BlockDimension), BlockPos);
    }

    internal override void Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutLong(PosTag, BlockPos.CompressBlockPos());
        tag.PutInt(DimensionTag, BlockDimension);
    }

    protected override void LoadPlaced(CompoundTag tag)
    {
        BlockPos = BlockPos.DecompressBlockPos(tag.GetLong(PosTag));
        BlockDimension = tag.GetInt(DimensionTag);
    }
}

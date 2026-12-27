using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Packages.Ports;

internal abstract class PortTarget
{
    internal const string KindTag = "Type";
    private const string OffsetTag = "RelativePos";

    protected PortTarget(BlockPos offset)
    {
        Offset = offset;
    }

    protected PortTarget(CompoundTag tag) : this(NbtUtils.ReadBlockPos(tag.GetCompound(OffsetTag)))
    {
    }

    internal abstract Item Icon { get; }
    internal BlockPos Offset { get; private protected set; }
    protected abstract string Kind { get; }

    internal abstract bool Fits(PortBlockEntity port);

    internal abstract bool CanSend(PortBlockEntity port);

    internal abstract bool Send(PortBlockEntity port, ItemInstance box);

    internal abstract Vector3d? FindPoint(PortBlockEntity port);

    internal virtual void SetUp(PortBlockEntity port)
    {
    }

    internal virtual void Attach(PortBlockEntity port)
    {
    }

    internal virtual void Detach(PortBlockEntity port)
    {
    }

    internal virtual CompoundTag Save(CompoundTag tag)
    {
        tag.PutString(KindTag, Kind);
        tag.Put(OffsetTag, NbtUtils.WriteBlockPos(Offset));
        return tag;
    }

    private protected BlockEntity FindEntity(PortBlockEntity port)
    {
        BlockPos pos = port.Pos + Offset;
        return port.Level.HasChunkAt(pos) ? port.Level.GetBlockEntity(pos) : null;
    }
}

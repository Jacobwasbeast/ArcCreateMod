using ArcCreate.ChainConveyors;
using ArcCreate.ChainConveyors.Packages;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Relays;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Packages.Ports;

internal sealed class ChainTarget : PortTarget
{
    internal const string KindName = "chain_conveyor";
    private const string PositionTag = "ChainPos";
    private const string LinkTag = "Connection";
    private const string FlippedTag = "Flipped";

    private float _position;
    private BlockPos? _link;
    private bool _isFlipped;

    internal ChainTarget(BlockPos offset, BlockPos? link, float position, bool isFlipped = false) : base(offset)
    {
        _link = link;
        _position = position;
        _isFlipped = isFlipped;
    }

    internal ChainTarget(CompoundTag tag) : base(tag)
    {
        _position = tag.GetFloat(PositionTag);
        _isFlipped = tag.GetBoolean(FlippedTag);
        if (tag.Contains(LinkTag))
            _link = NbtUtils.ReadBlockPos(tag.GetCompound(LinkTag));
    }

    internal override Item Icon => Item.ByBlock(CreateRotation.ChainConveyor);
    protected override string Kind => KindName;

    internal override bool Fits(PortBlockEntity port) => port is FrogportBlockEntity;

    internal override bool CanSend(PortBlockEntity port)
    {
        return FindConveyor(port) is { } conveyor && IsLinked(conveyor) && conveyor.Speed != 0.0f &&
               conveyor.Boxes.HasRoomFor(_link);
    }

    internal override bool Send(PortBlockEntity port, ItemInstance box)
    {
        return FindConveyor(port) is { } conveyor && conveyor.Boxes.Add(new ChainBox(_position, box.Copy()), _link);
    }

    internal override Vector3d? FindPoint(PortBlockEntity port)
    {
        return FindConveyor(port)?.Boxes.FindPoint(_position, _link);
    }

    internal override void SetUp(PortBlockEntity port)
    {
        _isFlipped = FindConveyor(port)?.IsReversed == true;
    }

    internal override void Attach(PortBlockEntity port)
    {
        if (FindConveyor(port) is not { } conveyor)
            return;
        if (_link is { } link && conveyor.IsReversed != _isFlipped)
        {
            conveyor = CrossOver(port, conveyor, link);
            if (conveyor == null)
                return;
        }

        if (IsLinked(conveyor) && port.Filter is { } address)
            conveyor.Boxes.SetPort(BlockPos.Zero - Offset, new ChainPort(_position, _link, address));
    }

    internal override void Detach(PortBlockEntity port)
    {
        FindConveyor(port)?.Boxes.RemovePort(BlockPos.Zero - Offset, port.Filter);
    }

    internal override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutFloat(PositionTag, _position);
        tag.PutBoolean(FlippedTag, _isFlipped);
        if (_link is { } link)
            tag.Put(LinkTag, NbtUtils.WriteBlockPos(link));
        return tag;
    }

    private ChainConveyorBlockEntity CrossOver(PortBlockEntity port, ChainConveyorBlockEntity conveyor, BlockPos link)
    {
        BlockPos pos = conveyor.Pos + link;
        if (!port.Level.HasChunkAt(pos) || port.Level.GetBlockEntity(pos) is not ChainConveyorBlockEntity other)
            return null;
        Detach(port);
        if (conveyor.FindLink(link) is { } chain)
            _position = chain.Length - _position;
        _link = BlockPos.Zero - link;
        _isFlipped = !_isFlipped;
        Offset = other.Pos - port.Pos;
        port.MarkChanged();
        return other;
    }

    private bool IsLinked(ChainConveyorBlockEntity conveyor) => _link is not { } link || conveyor.IsLinkedTo(link);

    private ChainConveyorBlockEntity FindConveyor(PortBlockEntity port)
    {
        return FindEntity(port) as ChainConveyorBlockEntity;
    }
}

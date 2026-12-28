using System.Collections.Generic;
using ArcCreate.Burners;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Decoration.Doors;
using ArcCreate.Decoration.Seats;
using ArcCreate.Steam.Whistles;
using ArcCreate.Trains.Bogeys;
using ArcCreate.Trains.Driving;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Stations;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server;

namespace ArcCreate.Trains.Carriages;

internal sealed class CarriageContraption : Contraption
{
    internal const string Id = "carriage";
    private const string Messages = "create.train_assembly.";
    private const string DirectionTag = "AssemblyDirection";
    private const string FrontControlsTag = "FrontControls";
    private const string BackControlsTag = "BackControls";
    private const string FrontBurnerTag = "FrontBlazeConductor";
    private const string BackBurnerTag = "BackBlazeConductor";
    private const string WhistleTag = "Whistle";
    private const string SeatsTag = "ConductorSeats";
    private const string PosTag = "Pos";
    private const string ForwardTag = "Forward";
    private const string BackwardTag = "Backward";
    private const int MostBogeys = 2;

    private readonly Dictionary<BlockPos, DriverSides> _driverSeats = new();
    private readonly List<BlockPos> _bogeys = new();
    private readonly List<BlockPos> _burners = new();
    private readonly List<BlockPos> _seats = new();
    private bool _hasSidewaysControls;

    internal override string TypeId => Id;
    internal Direction Rear { get; private set; } = Direction.South;
    internal bool HasFrontControls { get; private set; }
    internal bool HasBackControls { get; private set; }
    internal DriverSides BurnerSides { get; private set; }
    internal BlockPos? Whistle { get; private set; }
    internal BlockPos? SecondBogey => _bogeys.Count > 1 ? _bogeys[1] + Anchor : null;
    internal PortalCutoff Cutoff { get; private set; } = PortalCutoff.None;

    internal static CarriageContraption Assemble(Level level, BlockPos bogey, Direction rear)
    {
        var contraption = new CarriageContraption { Anchor = bogey, Rear = rear };
        contraption.Search(level, null);
        if (contraption.Blocks.Count <= 1 || contraption._bogeys.Count == 0)
            return null;
        if (contraption._bogeys.Count > MostBogeys)
            throw new AssemblyException(Messages + "too_many_bogeys",
                contraption._bogeys.Count.ToString(System.Globalization.CultureInfo.InvariantCulture));
        if (contraption._hasSidewaysControls)
            throw new AssemblyException(Messages + "sideways_controls");
        contraption.FindDrivers();
        contraption.WidenBoundsAround(DirectionAxis.Y);
        return contraption;
    }

    internal CarriageContraption MakeTwin()
    {
        var twin = new CarriageContraption
        {
            Anchor = Anchor, Bounds = Bounds, Rear = Rear, HasFrontControls = HasFrontControls,
            HasBackControls = HasBackControls, BurnerSides = BurnerSides, Whistle = Whistle
        };
        foreach (MovedBlock block in Blocks.Values)
            twin.Add(block);
        for (int i = 0; i < Actors.Count; i++)
            twin.Actors[i].Load(Actors[i].Save());
        foreach ((BlockPos seat, DriverSides sides) in _driverSeats)
            twin._driverSeats.Add(seat, sides);
        twin.ShareStorage(this);
        return twin;
    }

    internal int GetDepth(BlockPos local) => -(int)Vector3d.StepOf(Rear).Dot(Vector3d.CornerOf(local));

    internal DriverSides GetDriverSides(BlockPos seat) => _driverSeats.GetValueOrDefault(seat);

    internal void Hide(PortalCutoff cutoff)
    {
        if (Cutoff == cutoff)
            return;
        Cutoff = cutoff;
        MarkChanged();
    }

    internal void Unstall()
    {
        IsStalled = false;
        foreach (var actor in Actors)
            actor.Stalls = false;
    }

    internal override bool IsAnchor(BlockPos pos) => false;

    internal override PortalView GetView(BlockPos local)
    {
        int depth = GetDepth(local);
        if (Cutoff.IsSeam(depth))
            return PortalView.Seam;
        return Cutoff.Shows(depth) ? PortalView.Shown : PortalView.Hidden;
    }

    internal override void RebuildColliders()
    {
        base.RebuildColliders();
        if (Cutoff != PortalCutoff.None)
            Colliders.Clear();
    }

    internal override void SaveDetails(CompoundTag tag)
    {
        tag.PutByte(DirectionTag, (byte)Rear.Data3D);
        tag.PutBoolean(FrontControlsTag, HasFrontControls);
        tag.PutBoolean(BackControlsTag, HasBackControls);
        tag.PutBoolean(FrontBurnerTag, BurnerSides.IsFront);
        tag.PutBoolean(BackBurnerTag, BurnerSides.IsBack);
        if (Whistle is { } whistle)
            tag.PutLong(WhistleTag, whistle.CompressBlockPos());
        var seats = new ListTag();
        foreach ((BlockPos pos, DriverSides sides) in _driverSeats)
        {
            var seat = new CompoundTag();
            seat.PutLong(PosTag, pos.CompressBlockPos());
            seat.PutBoolean(ForwardTag, sides.IsFront);
            seat.PutBoolean(BackwardTag, sides.IsBack);
            seats.Add(seat);
        }

        tag.Put(SeatsTag, seats);
    }

    internal override void LoadDetails(CompoundTag tag)
    {
        Rear = Direction.From3DDataValue(tag.GetByte(DirectionTag));
        HasFrontControls = tag.GetBoolean(FrontControlsTag);
        HasBackControls = tag.GetBoolean(BackControlsTag);
        BurnerSides = new DriverSides(tag.GetBoolean(FrontBurnerTag), tag.GetBoolean(BackBurnerTag));
        Whistle = tag.Contains(WhistleTag) ? BlockPos.DecompressBlockPos(tag.GetLong(WhistleTag)) : null;
        ListTag seats = tag.GetList(SeatsTag, Tag.TagCompound);
        for (int i = 0; i < seats.Size(); i++)
        {
            CompoundTag seat = seats.GetCompound(i);
            _driverSeats[BlockPos.DecompressBlockPos(seat.GetLong(PosTag))] =
                new DriverSides(seat.GetBoolean(ForwardTag), seat.GetBoolean(BackwardTag));
        }
    }

    protected override void OnBlockAdded(BlockPos local, BlockState state)
    {
        switch (state.GetBlock())
        {
            case BogeyBlock:
                _bogeys.Add(local);
                break;
            case BurnerBlock when BurnerBlock.HeatOf(state) != HeatLevel.None:
                _burners.Add(local);
                break;
            case SeatBlock:
                _seats.Add(local);
                break;
            case WhistleBlock:
                Whistle ??= local;
                break;
            case TrainControlsBlock:
                AddControls(TrainControlsBlock.GetFacing(state));
                break;
        }
    }

    private void AddControls(Direction facing)
    {
        if (facing == Rear)
            HasFrontControls = true;
        else if (facing == Rear.GetOpposite())
            HasBackControls = true;
        else
            _hasSidewaysControls = true;
    }

    internal override DoorControl? FindDoorControl(Level level)
    {
        return !IsStalled && Entity is CarriageEntity { Carriage.Train.Station: { } station } &&
               MinecraftServer.Instance.GetLevel(station.BlockDimension)?.GetBlockEntity(station.BlockPos) is
                   StationBlockEntity block
            ? block.Doors
            : null;
    }

    private void FindDrivers()
    {
        foreach (BlockPos burner in _burners)
            BurnerSides |= FindControls(burner);
        foreach (BlockPos seat in _seats)
            if (FindControls(seat) is { IsAny: true } sides)
                _driverSeats[seat] = sides;
    }

    internal DriverSides FindControls(BlockPos local)
    {
        return new DriverSides(IsAtControls(local, Rear.GetOpposite()), IsAtControls(local, Rear));
    }

    private bool IsAtControls(BlockPos local, Direction direction)
    {
        return Blocks.TryGetValue(local.Relative(direction), out MovedBlock block) &&
               block.State.GetBlock() is TrainControlsBlock &&
               TrainControlsBlock.GetFacing(block.State) == direction.GetOpposite();
    }
}

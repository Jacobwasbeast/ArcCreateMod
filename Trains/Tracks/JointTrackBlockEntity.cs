using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Schematics.Printing;
using ArcCreate.Trains.Curves;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Tracks;

public sealed class JointTrackBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable,
    IMergedBlockEntity
{
    private const string CurvesTag = "Connections";
    private const string BoundPlaceTag = "BoundLocation";
    private const string BoundDimensionTag = "BoundDimension";
    private const int RefreshInterval = 100;
    private const double ViewDistance = 192.0;

    private readonly Dictionary<BlockPos, Curve> _curves = new();
    private int _age;

    public JointTrackBlockEntity()
    {
        Tilt = new TrackTilt(this);
    }

    internal TrackTilt Tilt { get; }
    internal FarTrack? Bound { get; private set; }
    internal bool DropsCurves { get; set; } = true;
    internal IReadOnlyCollection<Curve> Curves => _curves.Values;
    internal BlockState State => Level.GetBlockState(Pos);

    public override double GetViewDistance() => ViewDistance * ViewDistance;

    public override ulong GetType() => CreateTracks.JointType.GetGameType();

    internal static JointTrackBlockEntity At(Level level, BlockPos pos)
    {
        return level.HasChunkAt(pos) && level.GetBlockEntity(pos) is JointTrackBlockEntity joint &&
               !joint.IsRemoved()
            ? joint
            : null;
    }

    internal static JointTrackBlockEntity Make(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (!TrackBlock.Is(state))
            return null;
        Place(level, pos, CreateTracks.Joint, state);
        return At(level, pos);
    }

    internal static void Bind(Level level, BlockPos pos, Direction facing, FarTrack far)
    {
        BlockState state = CreateTracks.Joint.DefaultBlockState.SetValue(TrackBlock.Shape,
            TrackShape.IntoPortal(facing));
        level.SetBlock(pos, state, ConsolesForever.Blocks.Block.UpdateAll, false);
        if (At(level, pos) is not { } joint)
            return;
        joint.Bound = far;
        joint.Publish();
    }

    internal Curve FindCurve(BlockPos target) => _curves.GetValueOrDefault(target);

    internal void Add(Curve curve)
    {
        if (_curves.TryGetValue(curve.Target, out Curve known) && known.Matches(curve))
            return;
        _curves[curve.Target] = curve;
        Level.AddToTickNextTick(Pos, State.GetBlock(), 1);
        Publish();
        if (curve.IsPrimary)
            FakeTrackBlock.Fill(Level, curve);
    }

    internal void Remove(BlockPos target)
    {
        Tilt.Remember();
        if (!_curves.Remove(target, out Curve removed))
            return;
        FakeTrackBlock.Clear(Level, removed);
        if (_curves.Count == 0 && !TrackBlock.ShapeOf(State).IsPortal)
            Place(Level, Pos, CreateTracks.Track, State);
        else
        {
            Level.AddToTickNextTick(Pos, State.GetBlock(), 1);
            Publish();
        }
    }

    internal List<Curve> TakeAll()
    {
        var taken = new List<Curve>(_curves.Values);
        foreach (Curve curve in taken)
            if (At(Level, curve.Target) is { } other)
                other.Remove(Pos);
        _curves.Clear();
        return taken;
    }

    internal void Discard()
    {
        foreach (Curve curve in TakeAll())
        {
            FakeTrackBlock.Clear(Level, curve);
            if (DropsCurves)
                CurveItems.Drop(Level, curve);
            CurveItems.ShowBreaking(Level, curve);
        }
    }

    internal void Publish()
    {
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    public override void Tick()
    {
        if (Level.IsClientSide || ++_age % RefreshInterval != 0)
            return;
        foreach (Curve curve in _curves.Values)
            if (curve.IsPrimary)
                FakeTrackBlock.Fill(Level, curve);
    }

    public override BlockEntity Clone()
    {
        var copy = new JointTrackBlockEntity { Bound = Bound };
        Clone(copy);
        foreach ((BlockPos target, Curve curve) in _curves)
            copy._curves.Add(target, curve);
        copy.Tilt.Copy(Tilt);
        return copy;
    }

    public void FromClientTag(CompoundTag tag) => Read(tag);

    public CompoundTag ToClientTag(CompoundTag tag) => Write(tag);

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag) => base.Save(Write(tag));

    void IMergedBlockEntity.Merge(CompoundTag data)
    {
        ListTag curves = data.GetList(CurvesTag, Tag.TagCompound);
        for (int i = 0; i < curves.Size(); i++)
            Add(CurveData.Read(curves.GetCompound(i), Pos));
    }

    private static void Place(Level level, BlockPos pos, TrackBlock block, BlockState shaped)
    {
        BlockState state = block.DefaultBlockState.SetValue(TrackBlock.Shape, TrackBlock.ShapeOf(shaped));
        level.SetBlock(pos, state, ConsolesForever.Blocks.Block.UpdateAll, false);
    }

    private CompoundTag Write(CompoundTag tag)
    {
        var curves = new ListTag();
        foreach (Curve curve in _curves.Values)
            curves.Add(CurveData.Write(curve, Pos));
        tag.Put(CurvesTag, curves);
        Tilt.Save(tag);
        if (Bound is not { } far)
            return tag;
        tag.PutLong(BoundPlaceTag, far.Pos.CompressBlockPos());
        tag.PutInt(BoundDimensionTag, far.Dimension);
        return tag;
    }

    private void Read(CompoundTag tag)
    {
        _curves.Clear();
        ListTag curves = tag.GetList(CurvesTag, Tag.TagCompound);
        for (int i = 0; i < curves.Size(); i++)
        {
            Curve curve = CurveData.Read(curves.GetCompound(i), Pos);
            _curves[curve.Target] = curve;
        }

        Tilt.Load(tag);
        Bound = tag.Contains(BoundPlaceTag)
            ? new FarTrack(BlockPos.DecompressBlockPos(tag.GetLong(BoundPlaceTag)), tag.GetInt(BoundDimensionTag))
            : null;
    }
}

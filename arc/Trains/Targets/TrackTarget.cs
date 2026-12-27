using System;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Targets;

internal sealed class TrackTarget
{
    private const string IdTag = "PointId";
    private const string PickTag = "Track";
    private const string StraightTag = "Straight";
    private const string DirectionTag = "Direction";
    private const string TurnedTag = "Turned";
    private const string SettingsTag = "Settings";
    private const double Nearness = 1.0E-5;
    private const double Opposite = -0.85;

    private readonly ITrackTargeting _block;
    private readonly EdgePointKind _kind;
    private readonly Action _changed;
    private long _id;
    private TrackPick _pick;
    private Vector3d? _direction;
    private Vector3d? _turned;
    private CompoundTag _settings;

    internal TrackTarget(ITrackTargeting block, EdgePointKind kind, Action changed)
    {
        _block = block;
        _kind = kind;
        _changed = changed;
    }

    internal bool IsStraight { get; private set; }
    internal TrackPick Pick => _pick.Move(_block.Pos);
    internal bool IsForward => _pick.IsForward;
    internal EdgePoint Point => _id == 0L || _settings != null ? null : Railway.Of(_block.Level)?.FindPoint(_id);
    internal bool HasTrack => TrackBlock.Is(_block.Level.GetBlockState(Pick.Pos));

    internal void Aim(TrackPick pick)
    {
        _pick = pick.Move(BlockPos.Zero - _block.Pos);
        _changed();
    }

    internal void Tick()
    {
        if (!_block.Level.IsClientSide && Point == null)
            Bind();
    }

    internal void Release()
    {
        if (!_block.Level.IsClientSide)
            Point?.Detach(Railway.Server, _block.Pos);
    }

    internal void Invalidate(CompoundTag settings)
    {
        _settings = settings;
        _changed();
    }

    internal void Turn(StructureTransform transform)
    {
        _id = 0L;
        _pick = _pick with
        {
            Pos = transform.ApplyOffset(_pick.Pos),
            CurveTarget = _pick.CurveTarget is { } end ? transform.ApplyOffset(end) : null
        };
        if (_direction is { } direction)
            _turned = transform.Apply(direction) - transform.Apply(Vector3d.Zero);
        _changed();
    }

    internal void CopyFrom(TrackTarget other)
    {
        _id = other._id;
        _pick = other._pick;
        _direction = other._direction;
        _turned = other._turned;
        _settings = other._settings;
        IsStraight = other.IsStraight;
    }

    internal static void ForgetPoint(CompoundTag tag) => tag.Remove(IdTag);

    internal void Save(CompoundTag tag)
    {
        tag.PutLong(IdTag, _id);
        tag.Put(PickTag, _pick.Save());
        tag.PutBoolean(StraightTag, IsStraight);
        if (_direction is { } direction)
            tag.Put(DirectionTag, CurveData.Write(direction));
        if (_turned is { } turned)
            tag.Put(TurnedTag, CurveData.Write(turned));
        if (_settings != null)
            tag.Put(SettingsTag, _settings);
    }

    internal void Load(CompoundTag tag)
    {
        _id = tag.GetLong(IdTag);
        _pick = TrackPick.Load(tag.GetCompound(PickTag));
        IsStraight = tag.GetBoolean(StraightTag);
        _direction = tag.Contains(DirectionTag) ? CurveData.ReadVector(tag, DirectionTag) : null;
        _turned = tag.Contains(TurnedTag) ? CurveData.ReadVector(tag, TurnedTag) : null;
        _settings = tag.Contains(SettingsTag) ? tag.GetCompound(SettingsTag) : null;
    }

    private void Bind()
    {
        Level level = _block.Level;
        if (TrackSpots.Find(level, Pick) is not { Edge: { } edge } spot || !AcceptDirection(edge, spot.Position))
            return;
        IsStraight = _pick.CurveTarget == null && IsAlongAxis(edge.LeavingDirection);
        foreach (EdgePoint known in edge.Data.Points)
        {
            if (Math.Abs(known.GetPositionOn(edge) - spot.Position) >= Nearness)
                continue;
            if (known.Kind != _kind && known.CanShareWith(_kind, IsForward))
                continue;
            if (known.Kind == _kind && known.CanMerge)
                Join(known);
            return;
        }

        EdgePoint point = _kind.Create();
        if (_settings != null)
            point.LoadSettings(_settings);
        point.Id = _id == 0L ? Railway.Server.TakeId() : _id;
        bool keepsDirection = IsForward || point is BlockEdgePoint;
        point.Place(keepsDirection ? spot.Ends : spot.Ends.Reverse(),
            keepsDirection ? spot.Position : edge.Length - spot.Position);
        Join(point);
        spot.Graph.AddPoint(point);
    }

    private void Join(EdgePoint point)
    {
        _id = point.Id;
        _settings = null;
        point.Attach(_block, IsForward);
        Railway.Server.MarkChanged();
        _changed();
    }

    private bool AcceptDirection(TrackEdge edge, double position)
    {
        Vector3d direction = edge.GetDirectionAt(position) * (IsForward ? -1.0 : 1.0);
        _direction = direction;
        Vector3d? turned = _turned;
        _turned = null;
        if (turned is not { } expected || direction.Dot(expected) >= Opposite)
            return true;
        _pick = _pick with { IsForward = !IsForward };
        return false;
    }

    private static bool IsAlongAxis(Vector3d direction)
    {
        int parts = (direction.X != 0.0 ? 1 : 0) + (direction.Y != 0.0 ? 1 : 0) + (direction.Z != 0.0 ? 1 : 0);
        return parts <= 1;
    }
}

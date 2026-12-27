using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Graph;
using ConsolesForever.Nbt;
using ConsolesForever.Server;
using ConsolesForever.Server.Levels;

namespace ArcCreate.Trains.Running;

internal sealed class CarriagePresence
{
    private const string DimensionTag = "Dimension";
    private const string CutoffTag = "Cutoff";
    private const string LeavingTag = "DiscardTicks";
    private const string PivotTag = "Pivot";
    private const string PlaceTag = "PositionAnchor";
    private const string FrontTag = "FrontAnchor";
    private const string BackTag = "BackAnchor";
    private const int LongestStay = 3;
    private const double LiftAtPortal = 1.0;

    private readonly Carriage _carriage;
    private float _cutoff;
    private int _ticksLeaving;

    internal CarriagePresence(Carriage carriage, int dimension)
    {
        _carriage = carriage;
        Dimension = dimension;
    }

    internal int Dimension { get; }
    internal CarriageEntity Body { get; set; }
    internal Vector3d? Place { get; set; }
    internal Vector3d? FrontAnchor { get; set; }
    internal Vector3d? BackAnchor { get; set; }
    internal TrackNodeLocation? Pivot { get; private set; }
    internal bool IsPlaced { get; set; }
    internal Vector3d? LeadingAnchor => _carriage.HasTwoBogeys ? FrontAnchor : Place;
    internal Vector3d? TrailingAnchor => _carriage.HasTwoBogeys ? BackAnchor : Place;
    internal PortalCutoff Cutoff => new(_cutoff, _carriage.Spacing);

    internal Vector3d? GetPortalPlace()
    {
        return Pivot is { } pivot ? pivot.Position + new Vector3d(0.0, LiftAtPortal, 0.0) : null;
    }

    internal void ForgetPivot()
    {
        PortalCutoff before = Cutoff;
        _cutoff = 0.0f;
        Pivot = null;
        if (Body != null && _carriage.Riders.HasStored || before != Cutoff)
            ApplyCutoff();
    }

    internal void ClearPivot() => Pivot = null;

    internal TrackNodeLocation? FindPivot(bool isLeading)
    {
        return Pivot ??= PortalScout.Find(_carriage, Dimension, isLeading);
    }

    internal void UpdateCutoff(bool isLeading)
    {
        PortalCutoff before = Cutoff;
        if (FrontAnchor is { } front && BackAnchor is { } back)
            _cutoff = GetPortalPlace() is { } portal ? Measure(front, back, portal, isLeading) : 0.0f;
        if (before != Cutoff)
            ApplyCutoff();
    }

    internal void ApplyCutoff()
    {
        if (Body?.Contraption is not CarriageContraption contraption)
            return;
        contraption.Hide(Cutoff);
        if (!Body.Level.IsClientSide)
            _carriage.Riders.Refresh(this);
    }

    internal bool Manage(bool isCrossed)
    {
        if (MinecraftServer.Instance.GetLevel(Dimension) is not { } level)
            return true;
        if (Body == null)
        {
            if (!isCrossed)
                return false;
            if (Place is { } place && ActiveChunks.Contains(level, place))
                Show(level);
        }
        else
        {
            _ticksLeaving = isCrossed ? 0 : _ticksLeaving + 1;
            bool isLeaving = _ticksLeaving > LongestStay;
            if (Body.Removed || isLeaving || Place is { } place && !ActiveChunks.Contains(level, place))
                Hide(isLeaving);
            if (isLeaving)
                return false;
        }

        Body?.Align(this);
        return true;
    }

    internal void Hide(bool isLeaving)
    {
        _carriage.Riders.Store(this, isLeaving);
        CarriageEntity body = Body;
        Body = null;
        if (_carriage.Train.Waiting == _carriage)
            _carriage.Train.Waiting = null;
        if (!body.Removed)
            body.Remove();
        _carriage.ReleaseContraption(body.Contraption);
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutInt(DimensionTag, Dimension);
        tag.PutFloat(CutoffTag, _cutoff);
        tag.PutInt(LeavingTag, _ticksLeaving);
        if (Pivot is { } pivot)
            tag.Put(PivotTag, pivot.Save());
        Save(tag, PlaceTag, Place);
        Save(tag, FrontTag, FrontAnchor);
        Save(tag, BackTag, BackAnchor);
        return tag;
    }

    internal static CarriagePresence Load(Carriage carriage, CompoundTag tag)
    {
        return new CarriagePresence(carriage, tag.GetInt(DimensionTag))
        {
            _cutoff = tag.GetFloat(CutoffTag),
            _ticksLeaving = tag.GetInt(LeavingTag),
            Pivot = tag.Contains(PivotTag) ? TrackNodeLocation.Load(tag.GetCompound(PivotTag)) : null,
            Place = Load(tag, PlaceTag),
            FrontAnchor = Load(tag, FrontTag),
            BackAnchor = Load(tag, BackTag)
        };
    }

    private void Show(ServerLevel level)
    {
        Body = new CarriageEntity(level, _carriage, _carriage.TakeContraption());
        Body.Align(this);
        level.AddEntity(Body);
        ApplyCutoff();
    }

    private float Measure(Vector3d front, Vector3d back, Vector3d portal, bool isLeading)
    {
        const double HalfWheels = TrainBogey.WheelSpacing / 2.0;
        double length = TrainBogey.WheelSpacing + _carriage.Spacing;
        if (_carriage.HasTwoBogeys)
        {
            Vector3d along = (back - front).Normalize();
            back += along * HalfWheels;
            front -= along * HalfWheels;
        }

        double fromFront = (front - portal).Length / length;
        double fromBack = (back - portal).Length / length;
        if (fromFront > fromBack && fromFront > 1.0)
            return isLeading ? 0.0f : -1.0f;
        if (fromFront < fromBack && fromBack > 1.0)
            return isLeading ? 1.0f : 0.0f;
        float share = (float)Math.Clamp(1.0 - (isLeading ? fromFront : fromBack), 0.0, 1.0);
        return isLeading ? share : -share;
    }

    private static void Save(CompoundTag tag, string name, Vector3d? place)
    {
        if (place is { } saved)
            tag.Put(name, CurveData.Write(saved));
    }

    private static Vector3d? Load(CompoundTag tag, string name)
    {
        return tag.Contains(name) ? CurveData.ReadVector(tag, name) : null;
    }
}

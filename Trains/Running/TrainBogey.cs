using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Bogeys;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Travel;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Running;

internal sealed class TrainBogey
{
    internal const double WheelSpacing = 2.0;
    private const string LargeTag = "Large";
    private const string LeadingTag = "Leading";
    private const string TrailingTag = "Trailing";
    private const double DegreesPerRadian = 180.0 / Math.PI;
    private const int WidestDerailTurn = 30;
    private const float QuarterTurn = 90.0f;
    private const float FullTurn = 360.0f;

    private SmoothAngle _wheelAngle;
    private SmoothAngle _yaw;
    private SmoothAngle _pitch;

    internal TrainBogey(bool isLarge, TravellingPoint leading, TravellingPoint trailing)
    {
        IsLarge = isLarge;
        Leading = leading;
        Trailing = trailing;
        DerailAngle = Random.Shared.Next(-WidestDerailTurn, WidestDerailTurn);
    }

    internal bool IsLarge { get; }
    internal TravellingPoint Leading { get; }
    internal TravellingPoint Trailing { get; }
    private float DerailAngle { get; }

    internal int? Dimension
    {
        get
        {
            if (Leading.Edge is not { IsBetweenDimensions: false } leading ||
                Trailing.Edge is not { IsBetweenDimensions: false } trailing)
                return null;
            int dimension = leading.From.Location.Dimension;
            return dimension == trailing.From.Location.Dimension ? dimension : null;
        }
    }

    internal bool IsOnTrack => Leading.Edge != null && Trailing.Edge != null;
    internal Vector3d Place => (Leading.Place + Trailing.Place) * 0.5;
    internal double Stretch => Dimension == null ? 0.0 : WheelSpacing - (Leading.Place - Trailing.Place).Length;

    internal float GetWheelAngle(float partialTicks) => _wheelAngle.Get(partialTicks);

    internal float GetYaw(float partialTicks) => _yaw.Get(partialTicks);

    internal float GetPitch(float partialTicks) => _pitch.Get(partialTicks);

    internal void Roll(double distance, float carriageYaw, bool isDerailed, int dimension, bool isFirst)
    {
        float pitch = 0.0f;
        float yaw;
        if (isDerailed || !IsOnTrack)
        {
            yaw = carriageYaw - QuarterTurn - DerailAngle;
        }
        else if (Dimension != dimension)
        {
            yaw = carriageYaw - QuarterTurn;
        }
        else
        {
            Vector3d along = Leading.Place - Trailing.Place;
            yaw = (float)(Math.Atan2(along.Z, along.X) * DegreesPerRadian) + QuarterTurn;
            pitch = (float)(Math.Atan2(along.Y, Math.Sqrt(along.X * along.X + along.Z * along.Z)) * DegreesPerRadian);
        }

        double turned = distance / BogeyBlock.GetWheelRadius(IsLarge) * DegreesPerRadian;
        float wheelAngle = (float)((_wheelAngle.Value - turned) % FullTurn);
        if (isFirst)
        {
            _wheelAngle.Set(wheelAngle);
            _pitch.Set(pitch);
            _yaw.Set(-yaw);
            return;
        }

        _wheelAngle.Turn(wheelAngle);
        _pitch.Turn(pitch);
        _yaw.Turn(-yaw);
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutBoolean(LargeTag, IsLarge);
        tag.Put(LeadingTag, Leading.Save());
        tag.Put(TrailingTag, Trailing.Save());
        return tag;
    }

    internal static TrainBogey Load(CompoundTag tag, TrackGraph graph)
    {
        return new TrainBogey(tag.GetBoolean(LargeTag), TravellingPoint.Load(tag.GetCompound(LeadingTag), graph),
            TravellingPoint.Load(tag.GetCompound(TrailingTag), graph));
    }
}

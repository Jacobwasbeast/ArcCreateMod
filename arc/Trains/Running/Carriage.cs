using System.Collections.Generic;
using ArcCreate.Contraptions;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Travel;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Running;

internal sealed class Carriage
{
    private const string FrontTag = "FirstBogey";
    private const string BackTag = "SecondBogey";
    private const string SpacingTag = "Spacing";
    private const string FrontDriverTag = "FrontConductor";
    private const string BackDriverTag = "BackConductor";
    private const string StalledTag = "Stalled";
    private const string ContraptionTag = "Contraption";
    private const string PresencesTag = "EntityPositioning";
    private const double Half = 0.5;

    private readonly Dictionary<int, CarriagePresence> _presences = new();
    private readonly List<int> _left = new();
    private readonly TrainBogey _second;
    private readonly WheelGuide _guide;

    internal Carriage(TrainBogey first, TrainBogey second, int spacing)
    {
        LeadingBogey = first;
        _second = second;
        Spacing = spacing;
        Riders = new CarriageRiders(this);
        _guide = new WheelGuide(this);
    }

    internal Train Train { get; private set; }
    internal int Index { get; private set; }
    internal CarriageContraption Contraption { get; set; }
    internal CarriageRiders Riders { get; }
    internal int Spacing { get; }
    internal bool IsBlocked { get; private set; }
    internal bool IsStalled { get; set; }
    internal bool HasFrontDriver { get; private set; }
    internal bool HasBackDriver { get; private set; }
    internal bool HasTwoBogeys => _second != null;
    internal TrainBogey LeadingBogey { get; }
    internal TrainBogey TrailingBogey => _second ?? LeadingBogey;
    internal TravellingPoint LeadingPoint => LeadingBogey.Leading;
    internal TravellingPoint TrailingPoint => TrailingBogey.Trailing;
    internal bool IsBetweenDimensions => _presences.Count > 1;
    internal Dictionary<int, CarriagePresence>.ValueCollection Presences => _presences.Values;

    internal CarriageEntity Body
    {
        get
        {
            foreach (CarriagePresence presence in _presences.Values)
                if (presence.Body != null)
                    return presence.Body;
            return null;
        }
    }

    internal double Stretch
    {
        get
        {
            if (!HasTwoBogeys || LeadingPoint.Edge != null && TrailingPoint.Edge != null &&
                LeadingPoint.From.Location.Dimension != TrailingPoint.From.Location.Dimension)
                return 0.0;
            double total = 0.0;
            int count = 0;
            foreach (CarriagePresence presence in _presences.Values)
            {
                if (presence.LeadingAnchor is not { } leading || presence.TrailingAnchor is not { } trailing)
                    continue;
                total += (leading - trailing).Length;
                count++;
            }

            return count == 0 ? 0.0 : Spacing - total / count;
        }
    }

    internal void Join(Train train, int index)
    {
        Train = train;
        Index = index;
    }

    internal CarriagePresence GetPresence(int dimension)
    {
        if (_presences.TryGetValue(dimension, out CarriagePresence presence))
            return presence;
        presence = new CarriagePresence(this, dimension);
        _presences.Add(dimension, presence);
        return presence;
    }

    internal CarriagePresence FindPresence(int dimension) => _presences.GetValueOrDefault(dimension);

    internal double Travel(double distance, TravellingPoint ahead, TravellingPoint behind, bool isFirst, bool isLast)
    {
        double stretch = Train.IsDerailed ? 0.0 : Stretch;
        IsBlocked = false;
        if (distance < 0.0)
        {
            if (HasTwoBogeys)
                distance = Travel(_second, distance, -stretch, LeadingBogey.Trailing, behind, false, isLast);
            distance = Travel(LeadingBogey, distance, stretch, ahead, HasTwoBogeys ? _second.Leading : behind,
                isFirst, isLast && !HasTwoBogeys);
        }
        else
        {
            distance = Travel(LeadingBogey, distance, stretch, ahead, HasTwoBogeys ? _second.Leading : behind,
                isFirst, isLast && !HasTwoBogeys);
            if (HasTwoBogeys)
                distance = Travel(_second, distance, -stretch, LeadingBogey.Trailing, behind, false, isLast);
        }

        CarriageAnchors.Update(this);
        ManageBodies();
        return distance;
    }

    internal bool EnterPortal(EdgeEnds ends)
    {
        foreach (CarriagePresence presence in _presences.Values)
            if (presence.Pivot is { } pivot &&
                (ends.First.IsSamePlace(pivot) || ends.Second.IsSamePlace(pivot)))
                return true;
        if (!IsBetweenDimensions)
            return true;
        Train.Status.LeaveTrack("double_portal");
        return false;
    }

    internal void ManageBodies()
    {
        foreach (CarriagePresence presence in _presences.Values)
            if (!presence.Manage(IsCrossing(presence.Dimension)))
                _left.Add(presence.Dimension);
        foreach (int dimension in _left)
            _presences.Remove(dimension);
        _left.Clear();
    }

    internal void FindDrivers()
    {
        if (IsBetweenDimensions || Riders.HasStored || Body is not { } body)
            return;
        DriverSides drivers = body.FindDrivers();
        HasFrontDriver = drivers.IsFront;
        HasBackDriver = drivers.IsBack;
    }

    internal CarriageContraption TakeContraption()
    {
        return Contraption.Entity == null ? Contraption : Contraption.MakeTwin();
    }

    internal void ReleaseContraption(Contraption released)
    {
        released.Entity = null;
        if (Body?.Contraption is not CarriageContraption other)
            return;
        released.Storage.Leave(released);
        Contraption = other;
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.Put(FrontTag, LeadingBogey.Save());
        if (HasTwoBogeys)
            tag.Put(BackTag, _second.Save());
        tag.PutInt(SpacingTag, Spacing);
        tag.PutBoolean(FrontDriverTag, HasFrontDriver);
        tag.PutBoolean(BackDriverTag, HasBackDriver);
        tag.PutBoolean(StalledTag, IsStalled);
        tag.Put(ContraptionTag, ContraptionData.Save(Contraption, false));
        Riders.Save(tag);
        var presences = new ListTag();
        foreach (CarriagePresence presence in _presences.Values)
            presences.Add(presence.Save());
        tag.Put(PresencesTag, presences);
        return tag;
    }

    internal static Carriage Load(CompoundTag tag, TrackGraph graph)
    {
        TrainBogey second = tag.Contains(BackTag) ? TrainBogey.Load(tag.GetCompound(BackTag), graph) : null;
        if (ContraptionData.Load(tag.GetCompound(ContraptionTag), false) is not CarriageContraption contraption)
            return null;
        var carriage = new Carriage(TrainBogey.Load(tag.GetCompound(FrontTag), graph), second, tag.GetInt(SpacingTag))
        {
            Contraption = contraption,
            HasFrontDriver = tag.GetBoolean(FrontDriverTag),
            HasBackDriver = tag.GetBoolean(BackDriverTag),
            IsStalled = tag.GetBoolean(StalledTag)
        };
        carriage.Riders.Load(tag);
        ListTag presences = tag.GetList(PresencesTag, Tag.TagCompound);
        for (int i = 0; i < presences.Size(); i++)
        {
            CarriagePresence presence = CarriagePresence.Load(carriage, presences.GetCompound(i));
            carriage._presences[presence.Dimension] = presence;
        }

        return carriage;
    }

    private double Travel(TrainBogey bogey, double distance, double correction, TravellingPoint ahead,
        TravellingPoint behind, bool isFirst, bool isLast)
    {
        double stretch = Train.IsDerailed ? 0.0 : bogey.Stretch;
        double forLeading = (correction + stretch) * Half;
        double forTrailing = (correction - stretch) * Half;
        Wheel front = isFirst ? Wheel.Front : Wheel.Inner;
        Wheel back = isLast ? Wheel.Back : Wheel.Inner;
        if (distance < 0.0)
        {
            distance = Move(bogey.Trailing, distance + forTrailing, bogey.Leading, behind, back);
            return Move(bogey.Leading, distance + forLeading, ahead, bogey.Trailing, front);
        }

        distance = Move(bogey.Leading, distance + forLeading, ahead, bogey.Trailing, front);
        return Move(bogey.Trailing, distance + forTrailing, bogey.Leading, behind, back);
    }

    private double Move(TravellingPoint point, double distance, TravellingPoint ahead, TravellingPoint behind,
        Wheel wheel)
    {
        double moved = _guide.Move(point, distance, ahead, behind, wheel);
        IsBlocked |= point.IsBlocked;
        return moved;
    }

    private bool IsCrossing(int dimension)
    {
        bool isKnown = false;
        return IsCrossing(LeadingBogey.Leading, dimension, ref isKnown) ||
               IsCrossing(LeadingBogey.Trailing, dimension, ref isKnown) ||
               IsCrossing(TrailingBogey.Leading, dimension, ref isKnown) ||
               IsCrossing(TrailingBogey.Trailing, dimension, ref isKnown) || !isKnown;
    }

    private static bool IsCrossing(TravellingPoint point, int dimension, ref bool isKnown)
    {
        if (point.Edge == null)
            return false;
        isKnown = true;
        return point.From.Location.Dimension == dimension;
    }
}

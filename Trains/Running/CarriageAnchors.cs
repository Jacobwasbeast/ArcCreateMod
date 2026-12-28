using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Travel;

namespace ArcCreate.Trains.Running;

internal static class CarriageAnchors
{
    private const double HalfWheels = TrainBogey.WheelSpacing / 2.0;

    internal static void Update(Carriage carriage)
    {
        if (!carriage.LeadingBogey.IsOnTrack || !carriage.TrailingBogey.IsOnTrack)
            return;
        int leading = carriage.LeadingPoint.From.Location.Dimension;
        int trailing = carriage.TrailingPoint.From.Location.Dimension;
        if (leading == trailing)
            carriage.GetPresence(leading).ForgetPivot();
        else
            Update(carriage, carriage.GetPresence(leading), true, false);
        Update(carriage, carriage.GetPresence(trailing), false, leading == trailing);
    }

    private static void Update(Carriage carriage, CarriagePresence presence, bool isLeading, bool isWhole)
    {
        TrainBogey front = carriage.LeadingBogey;
        TrainBogey back = carriage.TrailingBogey;
        double toFront = isLeading ? HalfWheels : carriage.Spacing + HalfWheels;
        double toBack = isLeading ? HalfWheels + carriage.Spacing : HalfWheels;
        presence.Place = Find(carriage, presence, front, isLeading, toFront);
        if (carriage.HasTwoBogeys)
        {
            presence.FrontAnchor = presence.Place;
            presence.BackAnchor = Find(carriage, presence, back, isLeading, toBack);
        }
        else
        {
            presence.FrontAnchor = isWhole || isLeading ? front.Leading.Place : FindAtPortal(carriage, presence,
                isLeading, TrainBogey.WheelSpacing);
            presence.BackAnchor = isWhole || !isLeading ? front.Trailing.Place : FindAtPortal(carriage, presence,
                isLeading, TrainBogey.WheelSpacing);
        }

        presence.UpdateCutoff(isLeading);
    }

    private static Vector3d? Find(Carriage carriage, CarriagePresence presence, TrainBogey bogey, bool isLeading,
        double offset)
    {
        return bogey.Dimension == presence.Dimension
            ? bogey.Place
            : FindAtPortal(carriage, presence, isLeading, offset);
    }

    private static Vector3d? FindAtPortal(Carriage carriage, CarriagePresence presence, bool isLeading,
        double offset)
    {
        if (carriage.Train.Graph == null)
            return presence.Pivot?.Position;
        if (presence.FindPivot(isLeading) == null || presence.GetPortalPlace() is not { } portal)
            return null;
        TravellingPoint start = isLeading ? carriage.LeadingPoint : carriage.TrailingPoint;
        Vector3d from = start.Place;
        double distance = (from - portal).Length;
        return distance == 0.0 ? portal : CurveMath.Lerp(offset / distance, from, portal);
    }
}

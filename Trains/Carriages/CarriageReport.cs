using System;
using System.Collections.Generic;
using Arc.Api.Networking;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Travel;

namespace ArcCreate.Trains.Carriages;

internal sealed class CarriageReport
{
    private readonly WheelPlace[] _wheels;

    private CarriageReport(long graph, bool isLeading, float distance, LoosePlace? loose, WheelPlace[] wheels)
    {
        Graph = graph;
        IsLeading = isLeading;
        Distance = distance;
        Loose = loose;
        _wheels = wheels;
    }

    internal long Graph { get; }
    internal bool IsLeading { get; }
    internal float Distance { get; }
    internal LoosePlace? Loose { get; }
    internal IReadOnlyList<WheelPlace> Wheels => _wheels;

    internal static CarriageReport Of(Carriage carriage, CarriagePresence presence)
    {
        Train train = carriage.Train;
        long graph = train.Graph?.Id ?? 0L;
        if (graph == 0L || !carriage.LeadingBogey.IsOnTrack || !carriage.TrailingBogey.IsOnTrack)
            return presence.Place is { } place && presence.FrontAnchor is { } front && presence.BackAnchor is { } back
                ? new CarriageReport(graph, false, 0.0f, new LoosePlace(place, front, back), Array.Empty<WheelPlace>())
                : null;
        int leader = train.Engine.Speed >= 0.0 ? 0 : train.Carriages.Count - 1;
        var wheels = new WheelPlace[carriage.HasTwoBogeys ? 4 : 2];
        Fill(wheels, 0, carriage.LeadingBogey);
        if (carriage.HasTwoBogeys)
            Fill(wheels, 2, carriage.TrailingBogey);
        return new CarriageReport(graph, train.Carriages[leader] == carriage, (float)train.Navigation.Distance, null,
            wheels);
    }

    internal bool IsSameAs(CarriageReport other)
    {
        return other != null && Graph == other.Graph && IsLeading == other.IsLeading && Distance == other.Distance &&
               Loose == other.Loose && _wheels.AsSpan().SequenceEqual(other._wheels);
    }

    internal void Write(PacketByteBuf buffer)
    {
        buffer.WriteLong(Graph).WriteBoolean(Loose != null);
        if (Loose is { } loose)
        {
            CurveData.Write(buffer, loose.Place);
            CurveData.Write(buffer, loose.Front);
            CurveData.Write(buffer, loose.Back);
            return;
        }
        buffer.WriteBoolean(IsLeading).WriteFloat(Distance).WriteByte(_wheels.Length);
        foreach (WheelPlace wheel in _wheels)
            buffer.WriteVarInt(wheel.From).WriteVarInt(wheel.To).WriteFloat(wheel.Position);
    }

    internal static CarriageReport Read(PacketByteBuf buffer)
    {
        long graph = buffer.ReadLong();
        if (buffer.ReadBoolean())
        {
            var loose = new LoosePlace(CurveData.ReadVector(buffer), CurveData.ReadVector(buffer),
                CurveData.ReadVector(buffer));
            return new CarriageReport(graph, false, 0.0f, loose, Array.Empty<WheelPlace>());
        }
        bool isLeading = buffer.ReadBoolean();
        float distance = buffer.ReadFloat();
        var wheels = new WheelPlace[buffer.ReadUnsignedByte()];
        for (int i = 0; i < wheels.Length; i++)
            wheels[i] = new WheelPlace(buffer.ReadVarInt(), buffer.ReadVarInt(), buffer.ReadFloat());
        return new CarriageReport(graph, isLeading, distance, null, wheels);
    }

    private static void Fill(WheelPlace[] wheels, int first, TrainBogey bogey)
    {
        wheels[first] = Describe(bogey.Leading);
        wheels[first + 1] = Describe(bogey.Trailing);
    }

    private static WheelPlace Describe(TravellingPoint wheel)
    {
        return new WheelPlace(wheel.From.Id, wheel.To.Id, (float)wheel.Position);
    }
}

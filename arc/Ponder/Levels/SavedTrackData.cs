using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Signals;
using ArcCreate.Trains.Targets;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Ponder.Levels;

internal static class SavedTrackData
{
    private const string CurvesTag = "Connections";
    private const string PlacesTag = "Positions";
    private const string StartsTag = "Starts";
    private const string AxesTag = "Axes";
    private const string NormalsTag = "Normals";
    private const string PrimaryTag = "Primary";
    private const string GirderTag = "Girder";
    private const string VectorTag = "V";
    private const string TargetTag = "TargetTrack";
    private const string DirectionTag = "TargetDirection";
    private const string PickTag = "Track";
    private const string StateTag = "State";
    private const string MarkerTag = "Overlay";
    private const string RedName = "RED";
    private const string GreenName = "GREEN";
    private const string SingleName = "RENDER";
    private const string DoubleName = "DUAL";

    internal static void ReadJoint(CompoundTag saved, CompoundTag data)
    {
        ListTag curves = saved.GetList(CurvesTag, Tag.TagCompound);
        var read = new ListTag();
        for (int i = 0; i < curves.Size(); i++)
        {
            CompoundTag curve = curves.GetCompound(i);
            read.Add(CurveData.Write(new Curve(ReadEnd(curve, 0), ReadEnd(curve, 1), curve.GetBoolean(PrimaryTag),
                curve.GetBoolean(GirderTag)), BlockPos.Zero));
        }

        data.Put(CurvesTag, read);
    }

    internal static void ReadSignal(CompoundTag saved, CompoundTag data)
    {
        ReadTarget(saved, data);
        data.PutByte(StateTag, (byte)(saved.GetString(StateTag) switch
        {
            RedName => SignalState.Red,
            GreenName => SignalState.Green,
            _ => SignalState.Invalid
        }));
        data.PutByte(MarkerTag, (byte)(saved.GetString(MarkerTag) switch
        {
            SingleName => SignalMarker.Single,
            DoubleName => SignalMarker.Double,
            _ => SignalMarker.None
        }));
    }

    internal static void ReadTarget(CompoundTag saved, CompoundTag data)
    {
        BlockPos track = NbtUtils.ReadBlockPos(saved.GetCompound(TargetTag));
        data.Put(PickTag, new TrackPick(track, saved.GetInt(DirectionTag) == 0).Save());
    }

    private static CurveEnd ReadEnd(CompoundTag curve, int index)
    {
        return new CurveEnd(NbtUtils.ReadBlockPos(curve.GetList(PlacesTag, Tag.TagCompound).GetCompound(index)),
            ReadVector(curve, StartsTag, index), ReadVector(curve, AxesTag, index),
            ReadVector(curve, NormalsTag, index));
    }

    private static Vector3d ReadVector(CompoundTag curve, string name, int index)
    {
        return CurveData.ReadVector(curve.GetList(name, Tag.TagCompound).GetCompound(index), VectorTag);
    }
}

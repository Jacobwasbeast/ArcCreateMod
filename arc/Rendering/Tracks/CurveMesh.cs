using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ArcCreate.Trains.Curves;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Tracks;

internal sealed class CurveMesh
{
    private const int NoList = -1;
    private const int LightInterval = 10;
    private const double RailReach = 0.965;
    private const double TrackDrop = -2.0 / 16.0 - 1.0 / 256.0;
    private const double Overlap = -1.0 / 32.0;
    private const double RailStretch = 2.1;
    private const double GirderStretch = 2.2;
    private const double EndStretch = 0.1;
    private const double GirderTop = -8.0 / 16.0;
    private const double GirderHeight = 10.0 / 16.0;
    private const double GirderLift = 2.0 / 16.0;
    private const double BeamGap = 1.0 / 1024.0;
    private const double Stagger = 1.0 / 2048.0;

    private static readonly Vector3d s_tieOffset = new(-0.5, TrackDrop, 0.0);

    private readonly Curve _curve;
    private readonly CurvePoint[] _points;
    private readonly BlockPos[] _cells;
    private readonly int[] _lights;

    private int _list = NoList;
    private int _loads;
    private long _checked;

    internal CurveMesh(Curve curve)
    {
        _curve = curve;
        CurveShape shape = curve.Shape;
        Vector3d origin = Vector3d.CornerOf(curve.First.Block) - new Vector3d(0.0, CurveShape.RailLift, 0.0);
        _points = new CurvePoint[shape.Segments + 1];
        _cells = new BlockPos[_points.Length];
        _lights = new int[_points.Length];
        for (int i = 0; i < _points.Length; i++)
        {
            CurvePoint point = shape.GetPoint(shape.GetSegmentStart(i));
            _cells[i] = point.Position.ToBlockPos();
            _points[i] = point with { Position = point.Position - origin };
        }
    }

    internal bool Shows(Curve curve) => _curve == curve;

    internal void Draw(Level level, float x, float y, float z)
    {
        long time = RotationClock.Ticks;
        bool isStale = _list == NoList || _loads != TrackModels.Loads;
        if (isStale || time - _checked >= LightInterval)
        {
            _checked = time;
            if (UpdateLights(level) || isStale)
                Record();
        }

        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x, y, z);
        GlStateManager.CallList(_list);
        GlStateManager.PopMatrix();
    }

    internal void Release()
    {
        if (_list != NoList)
            GlStateManager.DeleteLists(_list, 1);
        _list = NoList;
    }

    private bool UpdateLights(Level level)
    {
        bool hasChanged = false;
        for (int i = 1; i < _cells.Length; i++)
        {
            int light = level.GetLightColor(_cells[i], 0, -1);
            hasChanged |= light != _lights[i];
            _lights[i] = light;
        }

        return hasChanged;
    }

    private void Record()
    {
        Release();
        _loads = TrackModels.Loads;
        _list = GlStateManager.GenLists(1);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        GlStateManager.NewList(_list, 0);
        builder.Begin();
        for (int i = 1; i < _points.Length; i++)
        {
            builder.Tex2(_lights[i]);
            bool isEnd = i == _points.Length - 1;
            AddTrack(builder, _points[i - 1], _points[i], isEnd);
            if (_curve.HasGirder)
                AddGirders(builder, i, isEnd);
        }

        builder.End();
        GlStateManager.EndList(_list);
    }

    private static void AddTrack(BufferBuilder builder, CurvePoint from, CurvePoint to, bool isEnd)
    {
        new PlacedModel(from.Position, to.Position, to.Across, s_tieOffset, 0.0).Record(builder, TrackModels.Tie);
        var offset = new Vector3d(0.0, TrackDrop, Overlap);
        for (int side = -1; side <= 1; side += 2)
            new PlacedModel(GetBeside(from, side * RailReach, 0.0), GetBeside(to, side * RailReach, 0.0), to.Across,
                    offset, isEnd ? RailStretch + EndStretch : RailStretch)
                .Record(builder, side > 0 ? TrackModels.Left : TrackModels.Right);
    }

    private void AddGirders(BufferBuilder builder, int index, bool isEnd)
    {
        CurvePoint from = _points[index - 1];
        CurvePoint to = _points[index];
        double stretch = isEnd ? GirderStretch + EndStretch : GirderStretch;
        double stagger = index % 2 == 0 ? Stagger : -Stagger;
        var beam = new Vector3d(0.0, GirderLift + stagger - BeamGap, Overlap);
        var cap = new Vector3d(0.0, GirderLift + stagger, Overlap);
        for (int side = -1; side <= 1; side += 2)
        {
            Place(GirderTop - GirderHeight / 2.0, beam).Record(builder, TrackModels.Beam);
            Place(GirderTop, cap).Record(builder, TrackModels.Top);
            Place(GirderTop - GirderHeight, cap).Record(builder, TrackModels.Bottom);

            PlacedModel Place(double height, Vector3d offset)
            {
                return new PlacedModel(GetBeside(from, side, height), GetBeside(to, side, height), to.Across, offset,
                    stretch);
            }
        }
    }

    private static Vector3d GetBeside(CurvePoint point, double across, double up)
    {
        return point.Position + point.Across * across + point.Up * up;
    }
}

using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ArcCreate.Ponder.Levels;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Playback;

internal sealed class SceneStage
{
    private const double InterestPace = 0.25;

    private readonly Dictionary<BlockPos, ScenePose> _poses = new();
    private Vector3d? _interest;
    private Vector3d _nextInterest;

    internal SceneStage(SceneWorld world, SceneCamera camera)
    {
        World = world;
        Camera = camera;
        Base = new SectionElement(Selection.Nothing);
        Sections.Add(Base);
    }

    internal SceneWorld World { get; }
    internal SceneCamera Camera { get; }
    internal SectionElement Base { get; }
    internal List<SectionElement> Sections { get; } = new();
    internal List<ModelElement> Models { get; } = new();
    internal List<WindowElement> Windows { get; } = new();
    internal SceneOutlines Outlines { get; } = new();
    internal Vector3d PointOfInterest => _interest ?? Vector3d.Zero;
    internal long Ticks { get; private set; }

    internal void LookAt(Vector3d at)
    {
        _interest ??= at;
        _nextInterest = at;
    }

    internal ScenePose GetPose(BlockPos pos)
    {
        if (!_poses.TryGetValue(pos, out ScenePose pose))
        {
            pose = new ScenePose(World, pos);
            _poses.Add(pos, pose);
        }

        return pose;
    }

    internal void ShowPoses(float partialTicks)
    {
        foreach (ScenePose pose in _poses.Values)
            pose.Show(partialTicks);
    }

    internal void ShowOutline(object slot, Selection selection, Palette colour)
    {
        if (!selection.IsBox)
        {
            Outlines.Get(slot).ShowCluster(selection, colour);
            return;
        }

        BoundingBox bounds = selection.Bounds;
        Outlines.Get(slot).ShowBox(new Vector3d(bounds.X0, bounds.Y0, bounds.Z0),
            new Vector3d(bounds.X1 + 1, bounds.Y1 + 1, bounds.Z1 + 1), colour);
    }

    internal void Tick(bool isSkipping)
    {
        long before = RotationClock.Set(++Ticks);
        World.Particles.IsMuted = isSkipping;
        Outlines.Tick();
        World.TickEntities();
        World.Particles.Tick();
        Camera.Tick();
        if (_interest is { } interest)
            _interest = interest + (_nextInterest - interest) * InterestPace;
        foreach (ScenePose pose in _poses.Values)
            pose.Remember();
        for (int i = 0; i < Sections.Count; i++)
            Sections[i].Tick(this);
        for (int i = 0; i < Models.Count; i++)
            Models[i].Tick(this);
        for (int i = 0; i < Windows.Count; i++)
            Windows[i].Tick(this);
        RotationClock.Set(before);
    }
}

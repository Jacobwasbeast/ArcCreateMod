using System;
using System.Collections.Generic;
using System.Diagnostics;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Drawing;
using ArcCreate.Ponder.Levels;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Levels;

namespace ArcCreate.Ponder.Playback;

internal sealed class ScenePlayer : IDisposable
{
    internal const int KeyframeSlack = 20;
    private const long SeeksPerSecond = 125;

    private readonly PonderEntry _entry;
    private readonly SceneWorld _world;
    private SceneTimeline _timeline;
    private SceneBuilder _builder;
    private ScenePainter _painter;
    private int _goal;

    internal ScenePlayer(Level real, SceneStructure structure, PonderEntry entry)
    {
        _entry = entry;
        _world = new SceneWorld(real, structure);
        Start();
    }

    internal SceneStage Stage { get; private set; }
    internal string Id => _builder.Id;
    internal int TextCount => _builder.TextCount;
    internal bool HasNext => _builder.HasNext;
    internal int Time => Math.Max(_timeline.Time, _goal);
    internal int Length => _timeline.Length;
    internal bool IsFinished => _timeline.IsFinished;
    internal bool IsSeeking => _timeline.Time < _goal && !_timeline.IsFinished;
    internal bool IsOver => !IsSeeking && _timeline.Time >= _timeline.Length;
    internal IReadOnlyList<int> Keyframes => _timeline.Keyframes;

    public void Dispose()
    {
        _painter.Dispose();
        _world.Dispose();
    }

    internal void Tick()
    {
        if (IsSeeking)
            Seek();
        else
            Advance(false);
    }

    internal void SeekTo(int time)
    {
        time = Math.Clamp(time, 0, Length);
        if (time < _timeline.Time)
        {
            _painter.Dispose();
            _world.Restore();
            Start();
        }

        _goal = time;
        Seek();
    }

    internal void Draw(MenuPainter painter, float middleX, float middleY, float scale, float partialTicks)
    {
        _painter.Draw(painter, middleX, middleY, scale, partialTicks);
    }

    private void Start()
    {
        var camera = new SceneCamera();
        Stage = new SceneStage(_world, camera);
        _timeline = new SceneTimeline();
        _builder = new SceneBuilder(_timeline, camera, _world.Size);
        _painter = new ScenePainter(Stage);
        _goal = 0;
        _entry.Storyboard(_builder);
    }

    private void Seek()
    {
        long end = Stopwatch.GetTimestamp() + Stopwatch.Frequency / SeeksPerSecond;
        while (IsSeeking && Stopwatch.GetTimestamp() < end)
            Advance(true);
    }

    private void Advance(bool isSkipping)
    {
        Stage.Tick(isSkipping);
        _timeline.Tick(Stage);
    }
}

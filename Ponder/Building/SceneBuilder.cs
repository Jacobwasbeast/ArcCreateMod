using System;
using ArcCreate.Ponder.Playback;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Building;

internal sealed class SceneBuilder
{
    private const string KeyStart = "create.ponder.";
    private const string NeutralStart = "arccreate.neutral.";
    private const int LazyDelay = 6;

    private readonly SceneTimeline _timeline;
    private readonly SceneCamera _camera;
    private string _id = "";
    private int _texts;

    internal SceneBuilder(SceneTimeline timeline, SceneCamera camera, BlockPos size)
    {
        _timeline = timeline;
        _camera = camera;
        Select = new SelectionTools(size);
        World = new WorldSteps(this);
        Machines = new MachineSteps(this);
        Processing = new ProcessingSteps(this);
        Fluids = new FluidSteps(this);
        Packages = new PackageSteps(this);
        Gauges = new GaugeSteps(this);
        Trains = new TrainSteps(this);
        Overlay = new OverlaySteps(this);
        Effects = new EffectSteps(this);
        Special = new SpecialSteps(this);
    }

    internal string Id => _id;
    internal int TextCount => _texts;
    internal bool HasNext { get; private set; } = true;
    internal SelectionTools Select { get; }
    internal WorldSteps World { get; }
    internal MachineSteps Machines { get; }
    internal ProcessingSteps Processing { get; }
    internal FluidSteps Fluids { get; }
    internal PackageSteps Packages { get; }
    internal GaugeSteps Gauges { get; }
    internal TrainSteps Trains { get; }
    internal OverlaySteps Overlay { get; }
    internal EffectSteps Effects { get; }
    internal SpecialSteps Special { get; }

    internal static string TitleKey(string id) => KeyStart + id + ".header";

    internal static string SharedKey(string name) => KeyStart + "shared." + name;

    internal static string NeutralKey(string key) => NeutralStart + key.Substring(KeyStart.Length);

    internal void Title(string id) => _id = id;

    internal string NextTextKey() => KeyStart + _id + ".text_" + ++_texts;

    internal void ConfigureBasePlate(int x, int z, int size)
    {
        _camera.PlateX = x;
        _camera.PlateZ = z;
        _camera.PlateSize = size;
    }

    internal void ScaleSceneView(float scale) => _camera.Scale = scale;

    internal void SetSceneOffsetY(float height) => _camera.Height = height;

    internal void SetNextUpEnabled(bool isEnabled) => HasNext = isEnabled;

    internal void ShowBasePlate()
    {
        World.ShowSection(Select.Cuboid(new BlockPos(_camera.PlateX, 0, _camera.PlateZ),
            new BlockPos(_camera.PlateSize - 1, 0, _camera.PlateSize - 1)), Direction.UP);
    }

    internal void Idle(int ticks) => Add(new IdleStep(ticks));

    internal void IdleSeconds(int seconds) => Idle(seconds * 20);

    internal void MarkAsFinished() => Add(new FinishStep());

    internal void AddKeyframe() => Add(new KeyframeStep(0));

    internal void AddLazyKeyframe() => Add(new KeyframeStep(LazyDelay));

    internal void RotateCameraY(float degrees) => Run(stage => stage.Camera.Turn(degrees));

    internal void Add(SceneStep step) => _timeline.Add(step);

    internal void Run(Action<SceneStage> action) => Add(new ActionStep(action));
}

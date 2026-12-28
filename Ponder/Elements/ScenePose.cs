using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ArcCreate.Ponder.Levels;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Elements;

internal sealed class ScenePose
{
    private readonly SceneWorld _world;
    private readonly BlockPos _pos;
    private Eased _value;

    internal ScenePose(SceneWorld world, BlockPos pos)
    {
        _world = world;
        _pos = pos;
        if (world.Stage.GetBlockEntity(pos) is IPosed posed)
            _value.Jump(new Vector3d(posed.Pose, 0.0, 0.0));
    }

    internal float Value => (float)_value.Value.X;

    internal void Set(float value)
    {
        _value.Move(new Vector3d(value, 0.0, 0.0));
        if (_world.Backstage.GetBlockEntity(_pos) is IPosed posed)
            posed.Pose = value;
    }

    internal void Remember() => _value.Remember();

    internal void Show(float partialTicks)
    {
        if (_world.Stage.GetBlockEntity(_pos) is IPosed posed)
            posed.Pose = (float)_value.Get(partialTicks).X;
    }
}

using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Playback;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Levels;

namespace ArcCreate.Ponder.Elements;

internal sealed class CartElement : EntityElement
{
    private readonly MinecartType _type;

    internal CartElement(Vector3d place, float yaw, MinecartType type) : base(place)
    {
        _type = type;
        TurnTo(new Vector3d(0.0, yaw, 0.0), true);
    }

    protected override Entity Create(Level level) => Minecart.CreateMinecart(level, 0.0, 0.0, 0.0, _type);

    protected override void Act(SceneStage stage)
    {
    }
}

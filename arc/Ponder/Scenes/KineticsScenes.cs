using ArcCreate.Ponder.Building;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes;

internal static class KineticsScenes
{
    internal static void ShaftAsRelay(SceneBuilder scene)
    {
        scene.Title("shaft");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        var gaugePos = new BlockPos(0, 1, 2);
        Selection gauge = scene.Select.Position(gaugePos);
        scene.World.ShowSection(gauge, Direction.UP);
        scene.World.SetKineticSpeed(gauge, 0);

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(5, 1, 2), Direction.Down);
        scene.Idle(10);

        for (int i = 4; i >= 1; i--)
        {
            if (i == 2)
                scene.RotateCameraY(70);
            scene.Idle(5);
            scene.World.ShowSection(scene.Select.Position(i, 1, 2), Direction.Down);
        }

        scene.World.SetKineticSpeed(gauge, 64);
        scene.Effects.IndicateSuccess(gaugePos);
        scene.Idle(10);
        scene.Overlay.ShowText(1000)
            .PlaceNearTarget()
            .Text()
            .PointAt(Points.At(3, 1.5, 2.5));

        scene.Idle(20);
        scene.MarkAsFinished();
    }
}

using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Fluids;

internal static class DrainScenes
{
    internal static void Emptying(SceneBuilder scene)
    {
        scene.Title("item_drain");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(5);

        Selection drain = scene.Select.Position(3, 1, 2);
        var drainPos = new BlockPos(3, 1, 2);
        Selection pipes = scene.Select.FromTo(3, 1, 3, 3, 1, 4).Add(scene.Select.FromTo(3, 2, 4, 2, 2, 4));
        Selection tank = scene.Select.FromTo(1, 1, 4, 1, 3, 4);
        Selection largeCog = scene.Select.Position(1, 0, 5);
        Selection kinetics = scene.Select.FromTo(2, 1, 3, 2, 1, 5);
        Selection belt = scene.Select.FromTo(2, 1, 2, 1, 1, 2);
        var beltPos = new BlockPos(1, 1, 2);

        SectionElement drainLink = scene.World.ShowIndependentSection(drain, Direction.Down);
        scene.World.MoveSection(drainLink, Points.At(-1, 0, 0), 0);
        scene.Idle(10);

        scene.Overlay.ShowText(40)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(drainPos.West(), Direction.UP));
        scene.Idle(50);

        ItemInstance lavaBucket = Named.VanillaItem("lava_bucket");
        scene.Overlay.ShowControls(Points.BlockSurface(drainPos.West(), Direction.UP), PointFrom.Down, 40)
            .RightClick()
            .WithItem(lavaBucket);
        scene.Idle(7);
        scene.Fluids.Fill(drainPos, Named.VanillaFluid("lava"), 1000);
        scene.Idle(10);

        scene.Overlay.ShowText(50)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(drainPos.West(), Direction.West));
        scene.Idle(60);

        scene.Fluids.Drain(drainPos, 500);

        scene.World.MoveSection(drainLink, Points.At(1, 0, 0), 7);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.Idle(3);
        scene.World.ShowSection(kinetics, Direction.North);
        scene.Idle(4);
        scene.World.ShowSection(belt, Direction.South);
        scene.Idle(10);

        scene.Overlay.ShowText(40)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(new BlockPos(2, 1, 2)));
        scene.Idle(40);

        scene.Overlay.ShowControls(Points.TopOf(beltPos), PointFrom.Down, 20).WithItem(lavaBucket);
        scene.Idle(7);
        scene.World.CreateItemOnBelt(beltPos, Direction.North, lavaBucket);
        scene.Idle(30);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(drainPos));
        scene.Idle(40);

        scene.World.ShowSection(tank, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(pipes, Direction.North);
        scene.Idle(20);

        scene.Overlay.ShowText(90)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(new BlockPos(3, 1, 3)));
        scene.Idle(50);
        scene.MarkAsFinished();
        scene.Idle(50);

        for (int i = 0; i < 5; i++)
        {
            scene.World.CreateItemOnBelt(beltPos, Direction.North, lavaBucket);
            scene.Idle(30);
        }
    }
}

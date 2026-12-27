using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Trains;

internal static class TrackObserverScenes
{
    private const int FirstTravel = 16;
    private const int FirstTicks = 80;
    private const int SecondTravel = 14;
    private const int SecondTicks = 70;

    private static readonly BlockPos s_observer = new(5, 1, 4);

    internal static void Observe(SceneBuilder scene)
    {
        scene.Title("track_observer");
        scene.ConfigureBasePlate(1, 1, 9);
        scene.ScaleSceneView(0.65f);
        scene.SetSceneOffsetY(-1);
        scene.ShowBasePlate();

        scene.Machines.ToggleControls(new BlockPos(5, 3, 7));
        scene.Special.MovePointOfInterest(new BlockPos(-10, 2, 7));

        Selection observer = scene.Select.Position(s_observer);
        Selection redstone = scene.Select.FromTo(5, 1, 3, 5, 1, 2);
        Selection powered = redstone.Add(observer);

        for (int i = 10; i >= 0; i--)
        {
            scene.World.ShowSection(scene.Select.Position(i, 1, 7), Direction.Down);
            scene.Idle(1);
        }

        scene.Idle(10);
        PlaceObserver(scene, observer);

        scene.Overlay.ShowText(70)
            .PointAt(Points.BlockSurface(s_observer, Direction.West))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(20);
        scene.World.ShowSection(redstone, Direction.South);
        scene.Idle(30);

        PassTrains(scene, scene.Select.FromTo(11, 2, 6, 8, 3, 8), 7, powered);
        scene.Idle(20);

        scene.Overlay.ShowCenteredScrollInput(s_observer, Direction.UP, 60);
        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(s_observer))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(40);

        ItemInstance water = Named.VanillaItem("water_bucket");
        scene.Overlay.ShowControls(Points.TopOf(s_observer), PointFrom.Down, 30).WithItem(water);
        scene.Idle(6);
        scene.Machines.SetFilter(s_observer, water);
        scene.Idle(50);

        PassTrains(scene, scene.Select.FromTo(11, 2, 0, 8, 3, 2), 1, null);
        scene.Idle(20);
        PassTrains(scene, scene.Select.FromTo(11, 2, 3, 8, 3, 5), 4, powered);
    }

    private static void PlaceObserver(SceneBuilder scene, Selection observer)
    {
        Vector3d target = Points.TopOf(5, 0, 7);
        SceneBox marker = SceneBox.At(target).Move(0, 2 / 16.0f, 0);

        scene.Overlay.ShowControls(target, PointFrom.Down, 40)
            .RightClick()
            .WithItem(Named.Item("track_observer"));
        scene.Idle(6);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, marker, marker, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, marker, marker.Inflate(0.45f, 1 / 16.0f, 0.45f), 60);
        scene.Idle(10);

        scene.Overlay.ShowText(50)
            .PointAt(target)
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .Text();
        scene.Idle(20);

        scene.World.ShowSection(observer, Direction.Down);
        scene.Idle(15);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, marker, SceneBox.Of(s_observer), 20);
        scene.Idle(25);
    }

    private static void PassTrains(SceneBuilder scene, Selection wagon, int wagonTrack, Selection powered)
    {
        SectionElement engine = scene.World.ShowIndependentSection(scene.Select.FromTo(7, 2, 6, 3, 3, 8),
            Direction.West);
        scene.World.MoveSection(engine, Points.At(6, 0, 0), 0);
        scene.World.MoveSection(engine, Points.At(-FirstTravel, 0, 0), FirstTicks);
        scene.Machines.AnimateBogey(new BlockPos(5, 2, 7), FirstTravel, FirstTicks);
        ParrotElement driver = scene.Special.CreateBirb(Points.CenterOf(new BlockPos(12, 3, 7)),
            ParrotPose.FacePointOfInterest);
        scene.Special.MoveParrot(driver, Points.At(-FirstTravel, 0, 0), FirstTicks);
        scene.Idle(10);

        SectionElement cargo = scene.World.ShowIndependentSection(wagon, Direction.West);
        scene.World.MoveSection(cargo, Points.At(4, 0, 7 - wagonTrack), 0);
        scene.World.MoveSection(cargo, Points.At(-SecondTravel, 0, 0), SecondTicks);
        scene.Machines.AnimateBogey(new BlockPos(9, 2, wagonTrack), SecondTravel, SecondTicks);
        scene.Idle(13);
        Toggle(scene, powered);
        if (powered != null)
            scene.Effects.IndicateRedstone(s_observer);
        scene.Idle(20);

        scene.World.HideIndependentSection(engine, Direction.West);
        scene.Special.HideElement(driver, Direction.West);
        scene.Idle(10);
        Toggle(scene, powered);
        scene.Idle(5);
        scene.World.HideIndependentSection(cargo, Direction.West);
    }

    private static void Toggle(SceneBuilder scene, Selection powered)
    {
        if (powered != null)
            scene.World.ToggleRedstonePower(powered);
    }
}

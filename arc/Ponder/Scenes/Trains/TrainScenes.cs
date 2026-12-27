using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes.Trains;

internal static class TrainScenes
{
    internal static void Controls(SceneBuilder scene)
    {
        scene.Title("train_controls");
        scene.ConfigureBasePlate(1, 0, 9);
        scene.ScaleSceneView(0.75f);
        scene.SetSceneOffsetY(-1);
        scene.ShowBasePlate();

        for (int i = 10; i >= 0; i--)
        {
            scene.World.ShowSection(scene.Select.Position(i, 1, 4), Direction.Down);
            scene.Idle(1);
        }

        var stationPos = new BlockPos(4, 1, 1);
        Selection station = scene.Select.Position(stationPos);
        Selection whistle = scene.Select.FromTo(4, 3, 4, 4, 4, 4);
        Selection train = scene.Select.FromTo(5, 2, 3, 1, 3, 5).Subtract(whistle);

        scene.World.ShowSection(station, Direction.Down);
        scene.Idle(20);

        SectionElement trainElement = scene.World.ShowIndependentSection(train, Direction.Down);
        scene.World.CycleProperty(stationPos, "assembling");
        scene.Idle(15);

        var initialControlsPos = new BlockPos(3, 3, 4);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, train,
            SceneBox.Of(initialControlsPos).Contract(-6 / 16.0f, 2 / 16.0f, 0), 85);
        scene.Idle(15);

        scene.Overlay.ShowText(70)
            .PointAt(Points.At(3.35f, 3.75f, 5))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(60);

        scene.World.CycleProperty(stationPos, "assembling");
        scene.Effects.IndicateSuccess(stationPos);
        scene.Trains.RaiseFlag(stationPos, true);
        scene.Machines.ToggleControls(initialControlsPos);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.TopOf(initialControlsPos), PointFrom.Down, 70).RightClick();
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .PointAt(Points.At(3.35f, 3.75f, 5))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(60);

        scene.World.MoveSection(trainElement, Points.At(4, 0, 0), 20);
        scene.Machines.AnimateBogey(new BlockPos(3, 2, 4), -4.0f, 20);
        scene.Trains.RaiseFlag(stationPos, false);
        scene.Idle(30);

        scene.Overlay.ShowText(60)
            .PointAt(Points.At(7.35f, 3.75f, 5))
            .PlaceNearTarget()
            .Text();
        scene.Idle(60);

        scene.World.MoveSection(trainElement, Points.At(-4, 0, 0), 30);
        scene.Machines.AnimateBogey(new BlockPos(3, 2, 4), 4.0f, 30);
        scene.Idle(40);

        scene.Overlay.ShowControls(Points.TopOf(initialControlsPos), PointFrom.Down, 70).Scroll();
        scene.Idle(20);

        scene.Overlay.ShowText(90)
            .PointAt(Points.At(3.35f, 3.75f, 5))
            .PlaceNearTarget()
            .Text();
        scene.Idle(90);

        scene.World.MoveSection(trainElement, Points.At(2, 0, 0), 30);
        scene.Machines.AnimateBogey(new BlockPos(3, 2, 4), -2.0f, 30);
        scene.Idle(40);

        scene.World.MoveSection(trainElement, Points.At(-3, 0, 0), 60);
        scene.Machines.AnimateBogey(new BlockPos(3, 2, 4), 3.0f, 60);
        scene.Idle(70);

        scene.Overlay.ShowText(50)
            .PointAt(Points.At(2.35f, 3.75f, 5))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(40);

        scene.World.MoveSection(trainElement, Points.At(1, 0, 0), 20);
        scene.Machines.AnimateBogey(new BlockPos(3, 2, 4), -1.0f, 20);
        scene.Idle(20);
        scene.Effects.IndicateSuccess(stationPos);
        scene.Trains.RaiseFlag(stationPos, true);
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(stationPos))
            .PlaceNearTarget()
            .Text();
        scene.Idle(40);
        scene.World.CycleProperty(stationPos, "assembling");
        scene.Machines.ToggleControls(initialControlsPos);
        scene.Idle(20);
        scene.World.ShowSectionAndMerge(whistle, Direction.Down, trainElement);
        scene.Idle(20);
        scene.World.CycleProperty(stationPos, "assembling");
        scene.Effects.IndicateSuccess(stationPos);
        scene.Machines.ToggleControls(initialControlsPos);
        scene.Idle(20);

        scene.Overlay.ShowText(70)
            .PointAt(Points.At(4.95f, 3.75f, 5))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();

        scene.Idle(40);
        scene.World.ToggleRedstonePower(whistle);
        scene.Idle(20);
        scene.World.ToggleRedstonePower(whistle);
        scene.Idle(20);

        scene.Overlay.ShowText(70)
            .PointAt(Points.At(3.35f, 3.75f, 5))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(60);
    }

    internal static void Schedule(SceneBuilder scene)
    {
        scene.Title("train_schedule");
        scene.ConfigureBasePlate(1, 0, 9);
        scene.ScaleSceneView(0.75f);
        scene.SetSceneOffsetY(-1);
        scene.ShowBasePlate();

        scene.World.CycleProperty(new BlockPos(3, 3, 4), "blaze");

        for (int i = 10; i >= 0; i--)
        {
            scene.World.ShowSection(scene.Select.Position(i, 1, 4), Direction.Down);
            scene.Idle(1);
        }

        scene.Machines.ToggleControls(new BlockPos(4, 3, 4));
        scene.Machines.ToggleControls(new BlockPos(4, 3, 7));

        var stationPos = new BlockPos(5, 1, 1);
        Selection train1 = scene.Select.FromTo(6, 2, 3, 2, 3, 5);
        Selection train2 = scene.Select.FromTo(6, 2, 6, 2, 3, 8);

        scene.Idle(10);

        scene.World.ShowSection(scene.Select.Position(stationPos), Direction.Down);
        scene.Idle(5);
        SectionElement trainElement1 = scene.World.ShowIndependentSection(train1, Direction.Down);
        scene.Idle(10);
        scene.Trains.RaiseFlag(stationPos, true);
        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .PointAt(Points.BlockSurface(new BlockPos(3, 3, 4), Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(80);

        Vector3d target = Points.TopOf(new BlockPos(4, 0, 2));
        scene.Overlay.ShowControls(target, PointFrom.Right, 80)
            .RightClick()
            .WithItem(Named.Item("schedule"));
        scene.Overlay.ShowText(80)
            .PointAt(target)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .Text();
        scene.Idle(100);

        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(3, 3, 4)), PointFrom.Down, 80)
            .RightClick()
            .WithItem(Named.Item("schedule"));
        scene.Idle(6);
        scene.Overlay.ShowText(70)
            .PointAt(Points.BlockSurface(new BlockPos(3, 3, 4), Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(80);

        scene.World.MoveSection(trainElement1, Points.At(12, 0, 0), 60);
        scene.Machines.AnimateBogey(new BlockPos(4, 2, 4), -12.0f, 60);
        scene.Trains.RaiseFlag(stationPos, false);
        scene.Idle(20);
        scene.World.HideIndependentSection(trainElement1, null);
        scene.Idle(25);

        SectionElement trainElement2 = scene.World.ShowIndependentSection(train2, Direction.Down);
        scene.World.MoveSection(trainElement2, Points.At(0, 0, -3), 0);
        scene.Idle(10);
        Vector3d birbVec = Points.TopOf(new BlockPos(3, 0, 7));
        ParrotElement birb = scene.Special.CreateBirb(birbVec, ParrotPose.FacePointOfInterest);
        scene.Trains.RaiseFlag(stationPos, true);

        scene.Overlay.ShowText(110)
            .PointAt(birbVec)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(80);

        scene.Overlay.ShowControls(Points.CenterOf(new BlockPos(3, 1, 7)), PointFrom.Down, 30)
            .WithItem(Named.VanillaItem("lead"));
        scene.Idle(40);
        target = Points.CenterOf(new BlockPos(3, 3, 4));
        scene.Overlay.ShowControls(target + Points.At(0.5, 0, 0), PointFrom.Right, 30)
            .RightClick()
            .WithItem(Named.VanillaItem("lead"));
        scene.Idle(6);
        scene.Special.MoveParrot(birb, target - birbVec, 5);
        scene.Effects.IndicateSuccess(new BlockPos(3, 3, 4));
        scene.Idle(15);

        scene.Overlay.ShowText(70)
            .PointAt(target)
            .PlaceNearTarget()
            .ColorCode(Palette.Blue)
            .AttachKeyFrame()
            .Text();
        scene.Idle(80);

        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(3, 3, 4)), PointFrom.Down, 15)
            .WithItem(Named.Item("schedule"));
        scene.Idle(6);
        scene.Special.MovePointOfInterest(new BlockPos(16, 4, 4));
        scene.Idle(14);

        scene.World.MoveSection(trainElement2, Points.At(3, 0, 0), 30);
        scene.Machines.AnimateBogey(new BlockPos(4, 2, 7), -3.0f, 30);
        scene.Special.MoveParrot(birb, Points.At(3, 0, 0), 30);
        scene.Idle(40);

        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(6, 3, 4)), PointFrom.Down, 70).RightClick();
        scene.Idle(6);
        scene.Special.MovePointOfInterest(new BlockPos(3, 4, 1));
        scene.Idle(19);
        scene.Overlay.ShowText(70)
            .PointAt(target + Points.At(3, 0, 0))
            .PlaceNearTarget()
            .ColorCode(Palette.Blue)
            .AttachKeyFrame()
            .Text();
        scene.Idle(80);
    }
}

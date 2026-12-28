using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ArcCreate.Trains.Signals;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes.Trains;

internal static class TrainSignalScenes
{
    internal static void Placement(SceneBuilder scene)
    {
        scene.Title("train_signal_placement");
        scene.ConfigureBasePlate(1, 0, 12);
        scene.ScaleSceneView(0.65f);
        scene.SetSceneOffsetY(-1);
        scene.ShowBasePlate();

        for (int i = 13; i >= 0; i--)
        {
            scene.World.ShowSection(scene.Select.Position(i, 1, 6), Direction.Down);
            scene.Idle(1);
        }

        scene.Idle(10);

        var stationPos = new BlockPos(11, 1, 3);
        Selection station = scene.Select.Position(stationPos);
        var signalPos = new BlockPos(8, 1, 3);
        Selection firstSignal = scene.Select.Position(signalPos);
        Selection fakeSignal = scene.Select.Position(7, 1, 3);
        Selection secondSignal = scene.Select.Position(8, 1, 9);
        Selection thirdSignal = scene.Select.FromTo(9, 1, 9, 9, 4, 9);
        Selection firstNixie = scene.Select.Position(8, 2, 3);
        Selection secondNixie = scene.Select.Position(8, 2, 9);
        Selection thirdNixie = scene.Select.Position(9, 4, 8);
        Selection train = scene.Select.FromTo(5, 2, 5, 1, 3, 7);

        scene.Machines.ToggleControls(new BlockPos(3, 3, 6));

        Vector3d marker = Points.TopOf(8, 0, 6) + Points.At(0, 3 / 16.0f, 0);

        var bb = SceneBox.At(marker);
        SceneBox bb3 = bb.Move(3, 0, 0);

        scene.Overlay.ShowControls(marker, PointFrom.Down, 40)
            .RightClick()
            .WithItem(Named.Item("track_signal"));
        scene.Idle(6);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb, bb.Move(0, -1 / 16.0f, 0), 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb,
            bb.Move(0, -1 / 16.0f, 0).Inflate(0.45f, 1 / 16.0f, 0.45f), 100);
        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .PointAt(marker)
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .Text();
        scene.Idle(60);

        SectionElement signalElement = scene.World.ShowIndependentSection(fakeSignal, Direction.Down);
        scene.World.MoveSection(signalElement, Points.At(1, 0, 0), 0);
        scene.Idle(15);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb, SceneBox.Of(signalPos), 20);
        scene.Idle(25);

        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(signalPos, Direction.West))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        SectionElement trainElement = scene.World.ShowIndependentSection(train, Direction.Down);
        Vector3d birbVec = Points.CenterOf(new BlockPos(2, 3, 6));
        ParrotElement birb = scene.Special.CreateBirb(birbVec, ParrotPose.FacePointOfInterest);

        scene.Idle(10);
        scene.World.ShowSection(station, Direction.Down);

        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .PointAt(marker + Points.At(-0.45, 0, 0))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .ColorCode(Palette.Red)
            .Text();
        scene.Idle(90);

        scene.Overlay.ShowControls(birbVec + Points.At(0, 0.5, 0), PointFrom.Down, 40).WithItem(Named.Item("schedule"));
        scene.Idle(6);
        scene.Special.MovePointOfInterest(new BlockPos(19, 4, 6));

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb3, bb3, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb3, bb3.Inflate(0.45f, 0, 0.45f), 40);
        scene.Idle(15);

        var bb2 = SceneBox.At(marker).Move(-0.45, 0, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb2, bb2.Move(-4, 0, 0), 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb2, bb2.ExpandTowards(-4, 0, 0), 20);
        scene.Idle(15);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb, bb, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb, bb.Inflate(0.45f, 0, 0.45f), 40);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb3, bb3.Inflate(0.45f, 0, 0.45f), 45);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb2, bb2.ExpandTowards(-4, 0, 0), 45);
        scene.Idle(20);
        scene.Special.MovePointOfInterest(new BlockPos(5, 1, 4));
        scene.Idle(20);

        scene.Overlay.ShowControls(marker, PointFrom.Down, 40)
            .RightClick()
            .WithItem(Named.Item("track_signal"));
        scene.Idle(6);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb, bb.Move(0, -1 / 16.0f, 0), 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb,
            bb.Move(0, -1 / 16.0f, 0).Inflate(0.45f, 1 / 16.0f, 0.45f), 70);
        scene.Idle(30);
        scene.World.ShowSection(secondSignal, Direction.Down);
        scene.Idle(10);
        scene.World.MoveSection(signalElement, Points.At(0, -1000, 0), 0);
        scene.World.ShowIndependentSectionImmediately(firstSignal);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb, SceneBox.Of(new BlockPos(8, 1, 9)), 40);

        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(new BlockPos(8, 1, 9), Direction.West))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(90);
        scene.World.HideIndependentSection(signalElement, null);

        scene.Overlay.ShowControls(birbVec + Points.At(0, 0.5, 0), PointFrom.Down, 40).WithItem(Named.Item("schedule"));
        scene.Idle(6);
        scene.Special.MovePointOfInterest(new BlockPos(19, 4, 6));

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb3, bb3, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb3, bb3.Inflate(0.45f, 0, 0.45f), 40);
        scene.Idle(15);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb2, bb2.Move(-4, 0, 0), 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb2, bb2.ExpandTowards(-4, 0, 0), 40);
        scene.Idle(5);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb, bb, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb, bb.Inflate(0.45f, 0, 0.45f), 30);
        scene.Idle(5);

        var bb4 = SceneBox.At(marker).Move(0.45, 0, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb4, bb4, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb4, bb4.ExpandTowards(2, 0, 0), 20);
        scene.Idle(15);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb4, bb4.ExpandTowards(2, 0, 0), 25);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb3, bb3.Inflate(0.45f, 0, 0.45f), 25);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb2, bb2.ExpandTowards(-4, 0, 0), 25);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb, bb.Inflate(0.45f, 0, 0.45f), 25);
        scene.Idle(20);

        scene.World.MoveSection(trainElement, Points.At(7, 0, 0), 25);
        scene.Machines.AnimateBogey(new BlockPos(3, 2, 6), -7.0f, 25);
        scene.Special.MoveParrot(birb, Points.At(7, 0, 0), 25);
        scene.Idle(25);

        scene.Trains.RaiseFlag(stationPos, true);
        scene.Trains.Signal(new BlockPos(8, 1, 9), SignalState.Red);
        scene.Trains.Signal(new BlockPos(9, 4, 9), SignalState.Red);
        scene.Idle(25);

        scene.World.ShowSection(thirdSignal, Direction.Down);
        scene.RotateCameraY(-90);
        scene.Special.MovePointOfInterest(new BlockPos(8, 2, 9));
        scene.Idle(5);
        scene.World.ShowSection(firstNixie, Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(secondNixie, Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(thirdNixie, Direction.South);
        scene.Idle(15);

        scene.Overlay.ShowText(100)
            .PointAt(Points.BlockSurface(new BlockPos(8, 2, 9), Direction.South))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);
    }

    internal static void Signaling(SceneBuilder scene)
    {
        scene.Title("train_signal_signaling");
        scene.ConfigureBasePlate(1, 0, 15);
        scene.ScaleSceneView(0.5f);
        scene.ShowBasePlate();
        scene.RotateCameraY(55);

        for (int i = 16; i >= 0; i--)
        {
            scene.World.ShowSection(scene.Select.Position(i, 1, 7), Direction.Down);
            scene.World.ShowSection(scene.Select.Position(i, 1, 15 - i), Direction.Down);
            scene.Idle(1);
        }

        scene.Machines.ToggleControls(new BlockPos(13, 3, 7));
        scene.Machines.ToggleControls(new BlockPos(13, 3, 1));
        scene.Machines.ToggleControls(new BlockPos(13, 3, 4));

        Selection train1 = scene.Select.FromTo(11, 2, 6, 15, 3, 8);
        Selection train2a = scene.Select.FromTo(15, 2, 3, 11, 3, 5);
        Selection train2b = scene.Select.FromTo(19, 2, 3, 16, 3, 5);
        Selection train3 = scene.Select.FromTo(11, 2, 0, 15, 3, 2);
        var s1Pos = new BlockPos(11, 3, 9);
        Selection s1 = scene.Select.FromTo(11, 1, 9, 11, 4, 9);
        var s2Pos = new BlockPos(5, 1, 5);
        Selection s2 = scene.Select.FromTo(5, 1, 5, 5, 2, 5);
        var s3Pos = new BlockPos(9, 1, 2);
        Selection s3 = scene.Select.FromTo(9, 1, 2, 10, 1, 2);
        var s4Pos = new BlockPos(7, 1, 12);
        Selection s4 = scene.Select.FromTo(7, 1, 12, 6, 1, 12);

        float pY = 3 / 16.0f;
        Vector3d m1 = Points.TopOf(11, 0, 7) + Points.At(0, pY, 0);
        Vector3d m2 = Points.TopOf(5, 0, 7) + Points.At(0, pY, 0);
        Vector3d m3 = Points.TopOf(12, 0, 3) + Points.At(0, pY, 0);
        Vector3d m4 = Points.TopOf(4, 0, 11) + Points.At(0, pY, 0);

        scene.Idle(10);

        scene.World.ShowSection(s1, Direction.Down);
        scene.Idle(8);

        Vector3d x1 = Points.At(17, 1 + pY, 7.5);
        Vector3d x2 = Points.At(0, 1 + pY, 7.5);
        Vector3d xz1 = Points.At(1, 1 + pY, 15);
        Vector3d xz2 = Points.At(16, 1 + pY, 0);

        scene.Overlay.ShowBigLine(Palette.Output, x1, m1 + Points.At(0.45, 0, 0), 100);
        scene.Overlay.ShowBigLine(Palette.Red, x2, m1 + Points.At(-0.45, 0, 0), 100);
        scene.Overlay.ShowBigLine(Palette.Red, xz1, xz2, 100);
        scene.Idle(35);

        scene.Overlay.ShowText(60)
            .PointAt(m1 + Points.At(-0.45, 0, 0))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(50);

        scene.World.ShowSection(s2, Direction.Down);
        scene.Idle(8);

        scene.Overlay.ShowBigLine(Palette.Output, x1, m1 + Points.At(0.45, 0, 0), 80);
        scene.Overlay.ShowBigLine(Palette.Blue, x2, m2 + Points.At(-0.45, 0, 0), 75);
        scene.Overlay.ShowBigLine(Palette.Red, m2 + Points.At(0.45, 0, 0), m1 + Points.At(-0.45, 0, 0), 75);
        scene.Overlay.ShowBigLine(Palette.Red, xz1, xz2, 75);
        scene.Idle(25);

        scene.World.ShowSection(s3, Direction.Down);
        scene.World.ShowSection(s4, Direction.Down);
        scene.Idle(8);

        scene.Overlay.ShowBigLine(Palette.Output, x1, m1 + Points.At(0.45, 0, 0), 50);
        scene.Overlay.ShowBigLine(Palette.Blue, m2 + Points.At(-0.45, 0, 0), x2, 50);
        scene.Overlay.ShowBigLine(Palette.Fast, xz1, m4 + Points.At(-0.45, 0, 0.45), 50);
        scene.Overlay.ShowBigLine(Palette.Red, m2 + Points.At(0.45, 0, 0), m1 + Points.At(-0.45, 0, 0), 50);
        scene.Overlay.ShowBigLine(Palette.Red, m4 + Points.At(0.45, 0, -0.45), m3 + Points.At(-0.45, 0, 0.45), 50);
        scene.Overlay.ShowBigLine(Palette.Green, m3 + Points.At(0.45, 0, -0.45), xz2, 50);
        scene.Idle(40);

        SectionElement trainElement = scene.World.ShowIndependentSection(train1, null);
        ParrotElement birb1 = scene.Special.CreateBirb(Points.CenterOf(18, 3, 7),
            ParrotPose.FacePointOfInterest);
        scene.World.MoveSection(trainElement, Points.At(4, 0, 0), 0);
        scene.World.MoveSection(trainElement, Points.At(-9, 0, 0), 45);
        scene.Machines.AnimateBogey(new BlockPos(13, 2, 7), 9.0f, 45);
        scene.Special.MoveParrot(birb1, Points.At(-9, 0, 0), 45);
        scene.Idle(20);

        scene.Trains.Signal(s1Pos, SignalState.Red);
        scene.Effects.IndicateRedstone(s1Pos.Above());
        scene.Trains.Signal(s3Pos, SignalState.Red);
        scene.Effects.IndicateRedstone(s3Pos.East());
        scene.Overlay.ShowBigLine(Palette.Red, m2 + Points.At(0.45, 0, 0), m1 + Points.At(-0.45, 0, 0), 220);
        scene.Overlay.ShowBigLine(Palette.Red, m4 + Points.At(0.45, 0, -0.45), m3 + Points.At(-0.45, 0, 0.45), 220);
        scene.Idle(25);

        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(s1Pos.Above(), Direction.West))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .ColorCode(Palette.Red)
            .Text();
        scene.Idle(50);

        SectionElement trainElement2 = scene.World.ShowIndependentSection(train3, null);
        ParrotElement birb2 = scene.Special.CreateBirb(Points.CenterOf(18, 3, 7),
            ParrotPose.FacePointOfInterest);
        scene.World.MoveSection(trainElement2, Points.At(4, 0, 6), 0);
        scene.World.MoveSection(trainElement2, Points.At(-4.5, 0, 0), 35);
        scene.Machines.AnimateBogey(new BlockPos(13, 2, 1), 4.5f, 35);
        scene.Special.MoveParrot(birb2, Points.At(-4.5, 0, 0), 35);
        scene.Idle(40);
        scene.Special.MovePointOfInterest(s1Pos.Above(2));
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(new BlockPos(9, 0, 6)))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .ColorCode(Palette.Red)
            .Text();
        scene.Idle(90);

        scene.World.HideIndependentSection(trainElement, Direction.UP);
        scene.Special.HideElement(birb1, Direction.UP);
        scene.Idle(3);
        scene.World.HideIndependentSection(trainElement2, Direction.UP);
        scene.Special.HideElement(birb2, Direction.UP);
        scene.Idle(3);
        scene.Trains.Signal(s1Pos, SignalState.Green);
        scene.Trains.Signal(s3Pos, SignalState.Green);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.BlockSurface(s1Pos, Direction.East), PointFrom.Right, 80)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(6);
        scene.World.CycleProperty(s1Pos, "type");
        scene.Idle(15);

        scene.Overlay.ShowText(60)
            .PointAt(Points.BlockSurface(s1Pos, Direction.West))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        var bb = SceneBox.At(m1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb, bb, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb, bb.Inflate(0.45f, 0, 0.45f), 140);
        scene.Idle(10);

        SceneBox bb2 = bb.Move(-0.45, 0, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb2, bb2, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb2, bb2.ExpandTowards(-5, 0, 0), 130);
        scene.Idle(10);

        SceneBox bb3 = bb.Move(-6, 0, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb3, bb3, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb3, bb3.Inflate(0.45f, 0, 0.45f), 120);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .PointAt(Points.BlockSurface(s2Pos, Direction.West))
            .PlaceNearTarget()
            .ColorCode(Palette.Blue)
            .Text();
        scene.Idle(70);

        scene.Overlay.ShowText(60)
            .PointAt(Points.BlockSurface(s1Pos, Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(60);

        trainElement = scene.World.ShowIndependentSection(train1, Direction.Down);
        scene.World.MoveSection(trainElement, Points.At(-10.5, 0, 0), 0);
        birb1 = scene.Special.CreateBirb(Points.CenterOf(3, 3, 7) + Points.At(0.5, 0, 0), ParrotPose.Dance);
        scene.Idle(10);
        scene.Trains.Signal(s2Pos, SignalState.Red);
        scene.Effects.IndicateRedstone(s2Pos.Above());
        scene.Overlay.ShowBigLine(Palette.Red, m2 + Points.At(-0.45, 0, 0), x2, 220);
        scene.Idle(15);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb, bb, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb, bb.Inflate(0.45f, 0, 0.45f), 140);
        scene.Idle(10);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb2, bb2, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb2, bb2.ExpandTowards(-5, 0, 0), 130);
        scene.Idle(10);

        trainElement2 = scene.World.ShowIndependentSection(train3, null);
        birb2 = scene.Special.CreateBirb(Points.CenterOf(18, 3, 7), ParrotPose.FacePointOfInterest);

        scene.World.MoveSection(trainElement2, Points.At(4, 0, 6), 0);
        scene.World.MoveSection(trainElement2, Points.At(-4.5, 0, 0), 35);
        scene.Machines.AnimateBogey(new BlockPos(13, 2, 1), 4.5f, 35);
        scene.Special.MoveParrot(birb2, Points.At(-4.5, 0, 0), 35);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb, bb.Inflate(0.45f, 0, 0.45f), 140);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb2, bb2.ExpandTowards(-5, 0, 0), 130);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb3, bb3, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb3, bb3.Inflate(0.45f, 0, 0.45f), 120);
        scene.Idle(5);
        scene.Trains.Signal(s1Pos, SignalState.Red);
        scene.Effects.IndicateRedstone(s1Pos.Above());
        scene.Idle(15);

        scene.Overlay.ShowText(50)
            .PointAt(Points.BlockSurface(s1Pos, Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(50);

        var trainBB = SceneBox.Of(new BlockPos(13, 2, 7)).Inflate(1, 1, 0.25f);
        for (int i = 1; i < 14; i++)
        {
            scene.Idle(2);
            scene.Overlay.ChaseBoundingBoxOutline(i == 13 ? Palette.Red : Palette.Output, trainBB,
                trainBB.Move(-i * 0.5, 0, 0), i == 13 ? 100 : 5);
        }

        scene.Special.MovePointOfInterest(new BlockPos(5, 3, 7));
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .PointAt(Points.At(7, 4, 7))
            .PlaceNearTarget()
            .ColorCode(Palette.Red)
            .Text();
        scene.Idle(40);
        scene.Idle(50);

        SectionElement trainElement3a = scene.World.ShowIndependentSection(train2a, null);
        scene.World.RotateSection(trainElement3a, 0, 45, 0, 0);
        scene.World.MoveSection(trainElement3a, Points.At(4, 0, -6), 0);
        scene.World.MoveSection(trainElement3a, Points.At(-20, 0, 20), 40);
        scene.Machines.AnimateBogey(new BlockPos(13, 2, 4), -20.0f, 40);
        ParrotElement birb3 = scene.Special.CreateBirb(Points.At(18, 3.5, -2),
            ParrotPose.FacePointOfInterest);
        scene.Special.MoveParrot(birb3, Points.At(-20, 0, 20), 40);
        scene.Idle(5);

        scene.Effects.IndicateRedstone(s3Pos.East());
        scene.Trains.Signal(s3Pos, SignalState.Red);

        SectionElement trainElement3b = scene.World.ShowIndependentSection(train2b, null);
        scene.World.RotateSection(trainElement3b, 0, 45, 0, 0);
        scene.World.MoveSection(trainElement3b, Points.At(0.5, 0, -7), 0);
        scene.World.MoveSection(trainElement3b, Points.At(-20, 0, 20), 40);
        scene.Machines.AnimateBogey(new BlockPos(17, 2, 4), -20.0f, 40);
        scene.Idle(10);

        scene.Effects.IndicateRedstone(s4Pos.West());
        scene.Trains.Signal(s4Pos, SignalState.Red);

        scene.Idle(5);
        scene.Trains.Signal(s3Pos, SignalState.Green);
        scene.World.HideIndependentSection(trainElement3a, null);
        scene.Special.HideElement(birb3, null);
        scene.Idle(5);
        scene.World.HideIndependentSection(trainElement3b, null);
        scene.Idle(15);
        scene.Trains.Signal(s4Pos, SignalState.Green);
        scene.Idle(15);

        scene.Overlay.ShowBigLine(Palette.Green, m2 + Points.At(0.45, 0, 0), m1 + Points.At(-0.45, 0, 0), 100);
        scene.Overlay.ShowBigLine(Palette.Green, m4 + Points.At(0.45, 0, -0.45), m3 + Points.At(-0.45, 0, 0.45), 100);
        scene.Idle(15);
        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(new BlockPos(9, 0, 6)))
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .Text();
        scene.Idle(60);
    }

    internal static void Redstone(SceneBuilder scene)
    {
        scene.Title("train_signal_redstone");
        scene.ConfigureBasePlate(0, 0, 9);
        scene.ScaleSceneView(0.75f);
        scene.SetSceneOffsetY(-1);
        scene.ShowBasePlate();

        for (int i = 1; i <= 7; i++)
        {
            scene.World.ShowSection(scene.Select.Position(6, 1, i), Direction.Down);
            scene.Idle(2);
        }

        scene.Idle(10);

        Selection train = scene.Select.FromTo(5, 2, 3, 7, 3, 7);
        Selection lever = scene.Select.FromTo(2, 1, 3, 1, 1, 3);
        Selection comparator = scene.Select.FromTo(2, 1, 1, 1, 1, 1);
        Selection signal = scene.Select.FromTo(3, 1, 3, 3, 2, 3);
        var signalPos = new BlockPos(3, 1, 3);

        scene.World.ShowSection(signal, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(lever, Direction.East);
        scene.Idle(15);

        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 3), Direction.West))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(40);

        scene.World.ToggleRedstonePower(lever);
        scene.Effects.IndicateRedstone(new BlockPos(1, 1, 3));
        scene.Trains.Signal(signalPos, SignalState.Red);
        scene.Idle(40);

        scene.World.ToggleRedstonePower(lever);
        scene.Effects.IndicateRedstone(new BlockPos(1, 1, 3));
        scene.Trains.Signal(signalPos, SignalState.Green);
        scene.Idle(40);

        scene.World.HideSection(lever, Direction.South);
        scene.Idle(15);
        SectionElement comparatorElement = scene.World.ShowIndependentSection(comparator, Direction.South);
        scene.World.MoveSection(comparatorElement, Points.At(0, 0, 2), 0);
        scene.Idle(15);

        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 3), Direction.West))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(40);

        scene.Machines.ToggleControls(new BlockPos(6, 3, 5));
        scene.World.ShowSection(train, Direction.Down);
        scene.Special.CreateBirb(Points.CenterOf(new BlockPos(6, 3, 4)), ParrotPose.Dance);
        scene.Idle(10);
        scene.World.ToggleRedstonePower(comparator);
        scene.Effects.IndicateRedstone(signalPos);
        scene.Trains.Signal(signalPos, SignalState.Red);
    }
}

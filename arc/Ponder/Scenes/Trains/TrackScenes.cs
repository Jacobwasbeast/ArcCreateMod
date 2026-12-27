using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Trains;

internal static class TrackScenes
{
    internal static void Placement(SceneBuilder scene)
    {
        scene.Title("track_placement");
        scene.ConfigureBasePlate(0, 0, 15);
        scene.ScaleSceneView(0.5f);
        scene.ShowBasePlate();
        scene.Idle(10);

        SectionElement bgTrack = scene.World.ShowIndependentSection(scene.Select.Position(11, 4, 9), Direction.Down);
        scene.World.MoveSection(bgTrack, Points.At(0, -2, 0), 0);

        for (int i = 11; i >= 2; i--)
        {
            scene.World.ShowSectionAndMerge(scene.Select.Position(i, 3, 9), Direction.Down, bgTrack);
            if (i == 5)
                scene.World.ShowSectionAndMerge(scene.Select.Position(7, 4, 9), Direction.Down, bgTrack);
            scene.Idle(2);
        }

        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(5, 0, 9))
            .PlaceNearTarget()
            .Text();
        scene.Idle(50);

        SectionElement fgTrack = scene.World.ShowIndependentSection(scene.Select.Position(3, 3, 5), Direction.Down);
        scene.World.MoveSection(fgTrack, Points.At(0, -2, 0), 0);
        scene.Idle(20);

        Vector3d startTrack = Points.TopOf(3, 0, 5);
        scene.Overlay.ShowText(70)
            .PointAt(startTrack)
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .AttachKeyFrame()
            .Text();
        scene.Idle(30);

        ItemInstance trackStack = Named.Item("track");

        scene.Overlay.ShowControls(startTrack, PointFrom.Down, 40)
            .RightClick()
            .WithItem(trackStack);

        scene.Overlay.ShowControls(startTrack, PointFrom.Down, 40)
            .RightClick()
            .WithItem(trackStack);
        scene.Idle(6);
        var bb = SceneBox.Of(new BlockPos(3, 1, 5)).Contract(0, 0.75f, 0).Inflate(0, 0, 0.85f);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, startTrack, bb, 32);
        scene.Idle(45);

        scene.Overlay.ShowControls(startTrack + Points.At(9, 0, 0), PointFrom.Down, 40)
            .RightClick()
            .WithItem(trackStack);
        scene.Idle(6);
        scene.Overlay.ShowText(40)
            .PointAt(Points.TopOf(12, 0, 5))
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .Text();
        scene.Idle(20);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, startTrack, bb.ExpandTowards(9, 0, 0), 30);

        scene.World.ShowSectionAndMerge(scene.Select.FromTo(12, 3, 5, 4, 3, 5), Direction.West, fgTrack);
        scene.Idle(55);

        scene.World.HideIndependentSection(bgTrack, Direction.UP);
        scene.Idle(7);
        scene.World.HideIndependentSection(fgTrack, Direction.UP);
        scene.Idle(25);

        scene.World.ShowSection(scene.Select.Position(8, 1, 2), Direction.South);
        scene.Idle(10);
        scene.AddKeyframe();

        scene.Overlay.ShowControls(Points.TopOf(8, 0, 2), PointFrom.Down, 15)
            .RightClick()
            .WithItem(trackStack);
        scene.Idle(15);
        scene.Overlay.ShowControls(Points.TopOf(2, 0, 8), PointFrom.Down, 15)
            .RightClick()
            .WithItem(trackStack);
        scene.Idle(7);
        scene.World.ShowSection(scene.Select.Position(2, 1, 8), Direction.Down);
        scene.Idle(25);

        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(7, 0, 7))
            .PlaceNearTarget()
            .Text();
        scene.Idle(40);

        scene.World.ShowSection(scene.Select.Position(12, 1, 2), Direction.South);
        scene.Idle(10);

        scene.Overlay.ShowControls(Points.TopOf(12, 0, 2), PointFrom.Down, 10)
            .RightClick()
            .WithItem(trackStack);
        scene.Idle(15);
        scene.Overlay.ShowControls(Points.TopOf(2, 0, 12), PointFrom.Down, 10)
            .RightClick()
            .WithItem(trackStack);
        scene.Idle(7);
        scene.World.ShowSection(scene.Select.FromTo(12, 1, 3, 12, 1, 5), Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(12, 1, 6, 6, 1, 12), Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(5, 1, 12, 2, 1, 12), Direction.Down);
        scene.Idle(25);

        scene.Overlay.ShowText(70)
            .PointAt(Points.TopOf(11, 0, 11))
            .ColorCode(Palette.Green)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.World.HideSection(scene.Select.FromTo(12, 1, 2, 12, 1, 5), Direction.North);
        scene.World.HideSection(scene.Select.FromTo(5, 1, 12, 2, 1, 12), Direction.West);

        bb = SceneBox.Of(new BlockPos(5, 1, 5)).Contract(0, 0.75f, 0).Inflate(3, 0, 3).ExpandTowards(0.85f, 0, 0.85f);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, startTrack, bb, 32);
        scene.Idle(20);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, startTrack, bb.Move(4, 0, 4), 32);
        scene.Idle(30);

        scene.World.HideSection(scene.Select.FromTo(12, 1, 6, 6, 1, 12), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(12, 1, 2), Direction.South);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.TopOf(12, 0, 2), PointFrom.Down, 10)
            .RightClick()
            .WithItem(trackStack);
        scene.Idle(10);

        scene.Overlay.ShowControls(Points.TopOf(2, 0, 12), PointFrom.Down, 60)
            .RightClick()
            .WithItem(trackStack)
            .WhileControl();
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(2, 0, 12))
            .ColorCode(Palette.Green)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(50);

        SectionElement longBend = scene.World.ShowIndependentSection(scene.Select.Position(2, 2, 12), Direction.Down);
        scene.World.MoveSection(longBend, Points.At(0, -1, 0), 0);
        scene.Idle(30);

        scene.Overlay.ShowText(60)
            .PointAt(Points.CenterOf(9, 1, 9))
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.World.HideIndependentSection(longBend, Direction.UP);
        scene.World.HideSection(scene.Select.Position(12, 1, 2), Direction.UP);
        scene.Idle(5);
        scene.World.HideSection(scene.Select.FromTo(8, 1, 2, 2, 1, 8), Direction.UP);
        scene.Idle(25);

        SectionElement slopeStart = scene.World.ShowIndependentSection(scene.Select.FromTo(12, 6, 2, 12, 9, 12),
            Direction.Down);
        scene.World.MoveSection(slopeStart, Points.At(0, -5, 0), 0);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(2, 6, 2, 2, 7, 4), Direction.Down, slopeStart);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(2, 6, 6, 2, 9, 8), Direction.Down, slopeStart);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(2, 6, 10, 2, 11, 12), Direction.Down, slopeStart);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.TopOf(12, 3, 11), PointFrom.Left, 30).WithItem(trackStack);
        scene.Idle(4);
        ItemInstance smoothStone = Named.VanillaItem("smooth_stone");
        scene.Overlay.ShowControls(Points.TopOf(12, 3, 11), PointFrom.Right, 26).WithItem(smoothStone);
        scene.Idle(30);

        scene.Overlay.ShowControls(Points.TopOf(2, 6, 11), PointFrom.Left, 30).WithItem(trackStack);
        scene.Idle(4);
        scene.Overlay.ShowControls(Points.TopOf(2, 6, 11), PointFrom.Right, 26).WithItem(smoothStone);
        scene.Idle(10);

        scene.World.ShowSectionAndMerge(scene.Select.Position(2, 12, 11), Direction.Down, slopeStart);
        scene.Idle(2);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(11, 8, 10, 3, 11, 12), Direction.UP, slopeStart);
        scene.Idle(20);

        scene.Overlay.ShowText(100)
            .PointAt(Points.BlockSurface(new BlockPos(9, 3, 10), Direction.North))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(80);

        scene.Overlay.ShowControls(Points.TopOf(12, 2, 7), PointFrom.Left, 30).WithItem(trackStack);
        scene.Idle(4);
        smoothStone = Named.VanillaItem("smooth_stone_slab");
        scene.Overlay.ShowControls(Points.TopOf(12, 2, 7), PointFrom.Right, 26).WithItem(smoothStone);
        scene.Idle(30);

        scene.Overlay.ShowControls(Points.TopOf(2, 4, 7), PointFrom.Left, 30).WithItem(trackStack);
        scene.Idle(4);
        scene.Overlay.ShowControls(Points.TopOf(2, 4, 7), PointFrom.Right, 26).WithItem(smoothStone);
        scene.Idle(10);

        scene.World.ShowSectionAndMerge(scene.Select.Position(2, 10, 7), Direction.Down, slopeStart);
        scene.Idle(2);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(11, 7, 6, 3, 11, 8), Direction.UP, slopeStart);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.TopOf(12, 1, 3), PointFrom.Left, 30).WithItem(trackStack);
        scene.Idle(4);
        smoothStone = Named.Item("metal_girder");
        scene.Overlay.ShowControls(Points.TopOf(12, 1, 3), PointFrom.Right, 26).WithItem(smoothStone);
        scene.Idle(30);

        scene.Overlay.ShowControls(Points.TopOf(2, 2, 3), PointFrom.Left, 30).WithItem(trackStack);
        scene.Idle(4);
        scene.Overlay.ShowControls(Points.TopOf(2, 2, 3), PointFrom.Right, 26).WithItem(smoothStone);
        scene.Idle(10);

        scene.World.ShowSectionAndMerge(scene.Select.Position(2, 8, 3), Direction.Down, slopeStart);
    }

    internal static void Portal(SceneBuilder scene)
    {
        scene.Title("track_portal");
        scene.ConfigureBasePlate(0, 0, 9);
        scene.ScaleSceneView(0.65f);
        scene.SetSceneOffsetY(-1);
        scene.ShowBasePlate();
        scene.World.ShowSection(scene.Select.FromTo(2, 1, 7, 6, 6, 7), Direction.UP);
        scene.Idle(10);

        for (int i = 1; i <= 5; i++)
        {
            scene.World.ShowSection(scene.Select.Position(4, 1, i), Direction.Down);
            scene.Idle(2);
        }

        scene.Machines.ToggleControls(new BlockPos(4, 3, 3));

        scene.Idle(15);
        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(4, 0, 6))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(50);

        scene.World.ShowSection(scene.Select.Position(4, 1, 6), Direction.Down);

        scene.Idle(20);
        scene.Overlay.ShowText(70)
            .PointAt(Points.TopOf(4, 0, 6))
            .PlaceNearTarget()
            .Text();
        scene.Idle(40);

        SectionElement t1 = scene.World.ShowIndependentSection(scene.Select.FromTo(5, 2, 1, 3, 3, 2), Direction.Down);
        SectionElement t2 = scene.World.ShowIndependentSection(scene.Select.FromTo(5, 2, 3, 3, 3, 3), Direction.Down);
        SectionElement t3 = scene.World.ShowIndependentSection(scene.Select.FromTo(5, 2, 4, 3, 3, 5), Direction.Down);

        ParrotElement birb = scene.Special.CreateBirb(Points.CenterOf(4, 3, 2),
            ParrotPose.FacePointOfInterest);
        scene.Special.MovePointOfInterest(new BlockPos(4, 4, 10));

        scene.AddKeyframe();
        scene.Idle(30);

        foreach (SectionElement e in new[] { t1, t2, t3 })
            scene.World.MoveSection(e, Points.At(0, 0, 6), 30);
        scene.Special.MoveParrot(birb, Points.At(0, 0, 5.6), 28);
        scene.Machines.AnimateBogey(new BlockPos(4, 2, 3), -6, 30);

        foreach (SectionElement e in new[] { t3, t2, t1 })
        {
            scene.Idle(2);
            scene.World.HideIndependentSection(e, Direction.South);
        }

        scene.World.HideSection(scene.Select.Layers(0, 1), Direction.UP);
        scene.RotateCameraY(360);
        scene.Idle(15);
        scene.Special.MovePointOfInterest(new BlockPos(4, 4, 0));
        SectionElement nether = scene.World.ShowIndependentSection(scene.Select.Layers(7, 1), Direction.UP);
        scene.World.MoveSection(nether, Points.At(0, -7, 0), 0);
        scene.Special.MoveParrot(birb, Points.At(0, 0, -0.1f), 1);
        scene.Idle(25);

        SectionElement s1 = scene.World.ShowIndependentSection(scene.Select.FromTo(5, 2, 1, 3, 3, 5), null);
        scene.World.RotateSection(s1, 0, 180, 0, 0);
        scene.World.MoveSection(s1, Points.At(0, 0, 3.5f), 0);
        scene.World.MoveSection(s1, Points.At(0, 0, -3.5f), 18);
        scene.Special.MoveParrot(birb, Points.At(0, 0, -3.5f), 18);
        scene.Machines.AnimateBogey(new BlockPos(4, 2, 3), -3.5f, 18);
        scene.Idle(30);

        scene.Overlay.ShowText(70)
            .PointAt(Points.TopOf(new BlockPos(3, 2, 3)))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(40);
    }

    internal static void Chunks(SceneBuilder scene)
    {
        scene.Title("track_chunks");
        scene.ConfigureBasePlate(0, 0, 9);
        scene.ScaleSceneView(0.65f);
        scene.SetSceneOffsetY(-1);

        scene.World.CycleProperty(new BlockPos(5, 3, 4), "blaze");

        SectionElement stationElement = scene.World.ShowIndependentSection(scene.Select.FromTo(0, 0, 0, 8, 0, 8),
            Direction.UP);
        SectionElement stationTrackElement = scene.World.ShowIndependentSection(scene.Select.Position(0, 2, 0),
            Direction.UP);
        scene.World.ShowSection(scene.Select.Position(0, 3, 0), Direction.Down);
        scene.Idle(10);

        Selection vPlatform = scene.Select.FromTo(7, 1, 6, 1, 2, 8);
        Selection vStation = scene.Select.Position(7, 1, 1);
        Selection dPlatform = scene.Select.FromTo(7, 3, 6, 1, 4, 8);
        Selection dStation = scene.Select.Position(1, 1, 1);
        Selection train = scene.Select.FromTo(6, 2, 3, 2, 3, 5);
        Selection track = scene.Select.FromTo(7, 1, 4, 37, 1, 4);

        scene.Trains.RaiseFlag(new BlockPos(7, 1, 1), true);
        scene.Machines.ToggleControls(new BlockPos(4, 3, 4));

        for (int i = 6; i >= 2; i--)
        {
            scene.World.ShowSectionAndMerge(scene.Select.Position(i, 1, 4), Direction.Down, stationTrackElement);
            scene.Idle(2);
        }

        scene.World.ShowSectionAndMerge(vPlatform, Direction.North, stationElement);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(vStation, Direction.Down, stationElement);
        ParrotElement birb = scene.Special.CreateBirb(Points.CenterOf(2, 2, 7),
            ParrotPose.FacePointOfInterest);
        scene.Special.MovePointOfInterest(new BlockPos(4, 3, 4));
        scene.Idle(5);
        SectionElement trainElement = scene.World.ShowIndependentSection(train, Direction.Down);

        scene.Idle(10);
        SectionElement trackElement = scene.World.ShowIndependentSection(track, Direction.East);
        scene.World.MoveSection(trackElement, Points.At(-36, 0, 0), 0);

        scene.Idle(15);
        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(1, 0, 4))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(60);

        scene.Idle(30);
        scene.Trains.RaiseFlag(new BlockPos(7, 1, 1), false);
        scene.World.MoveSection(trackElement, Points.At(12, 0, 0), 120);
        scene.World.MoveSection(stationElement, Points.At(12, 0, 0), 120);
        scene.World.MoveSection(stationTrackElement, Points.At(12, 0, 0), 120);
        scene.Machines.AnimateBogey(new BlockPos(4, 2, 4), 12.0f, 120);
        scene.Special.MoveParrot(birb, Points.At(12, 0, 0), 120);
        scene.Idle(15);
        scene.World.HideIndependentSection(stationElement, null);
        scene.Special.HideElement(birb, null);
        scene.Idle(10);
        scene.World.HideIndependentSection(trainElement, null);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, trainElement,
            SceneBox.Of(new BlockPos(4, 2, 4)).Inflate(1, 0.75f, 0.5f), 280);

        scene.Idle(15);
        scene.Overlay.ShowText(60)
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 4), Direction.West))
            .PlaceNearTarget()
            .ColorCode(Palette.Blue)
            .AttachKeyFrame()
            .Text();
        scene.Idle(70);

        scene.Overlay.ShowText(60)
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 4), Direction.West))
            .PlaceNearTarget()
            .ColorCode(Palette.Blue)
            .AttachKeyFrame()
            .Text();
        scene.Idle(50);

        scene.World.MoveSection(trackElement, Points.At(19, 0, 0), 190);
        scene.World.MoveSection(stationTrackElement, Points.At(19, 0, 0), 190);
        scene.Machines.AnimateBogey(new BlockPos(4, 2, 4), 19.0f, 190);

        scene.Idle(30);
        scene.Overlay.ShowText(90)
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 4), Direction.West))
            .PlaceNearTarget()
            .ColorCode(Palette.Red)
            .AttachKeyFrame()
            .Text();
        scene.Idle(80);

        stationElement = scene.World.ShowIndependentSection(scene.Select.FromTo(0, 0, 0, 8, 0, 8).Add(dStation), null);
        SectionElement dPlatformElement = scene.World.ShowIndependentSection(dPlatform, null);
        birb = scene.Special.CreateBirb(Points.CenterOf(-2, 2, 7), ParrotPose.FacePointOfInterest);
        scene.World.MoveSection(dPlatformElement, Points.At(-8, -2, 0), 0);
        scene.World.MoveSection(stationElement, Points.At(-8, 0, 0), 0);
        scene.World.MoveSection(stationElement, Points.At(8, 0, 0), 80);
        scene.World.MoveSection(dPlatformElement, Points.At(8, 0, 0), 80);
        scene.Special.MoveParrot(birb, Points.At(8, 0, 0), 80);

        scene.Idle(30);
        trainElement = scene.World.ShowIndependentSection(train, null);
        scene.Idle(20);

        scene.Overlay.ShowText(90)
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 4), Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(30);
        scene.Trains.RaiseFlag(new BlockPos(1, 1, 1), true);
        scene.Idle(30);
    }
}

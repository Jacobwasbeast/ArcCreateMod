using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Logistics;

internal static class PostboxScenes
{
    internal static void Postbox(SceneBuilder scene)
    {
        scene.Title("postbox");
        scene.ConfigureBasePlate(0, 1, 9);
        scene.ScaleSceneView(0.875f);
        scene.SetSceneOffsetY(-0.5f);

        var station = new BlockPos(1, 1, 8);
        Selection stationS = scene.Select.Position(1, 1, 8);
        var box2 = new BlockPos(3, 1, 8);
        Selection box2S = scene.Select.Position(3, 1, 8);
        Selection glass = scene.Select.FromTo(3, 1, 9, 1, 1, 9);
        var box = new BlockPos(1, 2, 2);
        Selection boxS = scene.Select.Position(1, 2, 2);
        Selection girder = scene.Select.Position(1, 1, 2);
        Selection belt = scene.Select.FromTo(4, 1, 2, 2, 1, 2);
        Selection cog = scene.Select.FromTo(4, 1, 1, 4, 1, 0);
        Selection largeCog = scene.Select.Position(5, 0, 0);
        Selection train1 = scene.Select.FromTo(0, 2, 4, 3, 3, 6);
        Selection train2 = scene.Select.FromTo(4, 2, 4, 8, 3, 6);
        var controls = new BlockPos(2, 3, 5);
        Selection tracks = scene.Select.FromTo(9, 1, 5, 30, 1, 5);
        var funnel = new BlockPos(2, 2, 2);

        ItemInstance boxItem2 = PackageSteps.MakeAddressed("Peter");
        scene.World.CreateItemOnBeltLike(new BlockPos(6, 2, 4), Direction.Down, boxItem2);

        scene.Machines.ToggleControls(controls);
        SectionElement floor = scene.World.ShowIndependentSection(scene.Select.FromTo(0, 0, 1, 8, 0, 9), Direction.UP);
        scene.Idle(10);

        SectionElement tracksL = scene.World.ShowIndependentSection(scene.Select.Position(8, 1, 5), Direction.Down);
        scene.Idle(1);
        for (int i = 7; i >= 0; i--)
        {
            scene.World.ShowSectionAndMerge(scene.Select.Position(i, 1, 5), Direction.Down, tracksL);
            scene.Idle(1);
        }
        scene.Idle(5);

        scene.World.ShowSectionAndMerge(stationS, Direction.Down, floor);
        scene.Idle(15);

        Vector3d fromTarget = Points.TopOf(station);

        ItemInstance postboxItem = Named.Item("white_postbox");
        scene.Overlay.ShowControls(fromTarget, PointFrom.Down, 50)
            .RightClick()
            .WithItem(postboxItem);
        scene.Idle(5);

        var bb1 = SceneBox.At(fromTarget);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, box, bb1, 10);
        scene.Idle(1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, box, bb1.Inflate(0.025, 0.025, 0.025), 50);
        scene.Idle(26);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(fromTarget);

        scene.Idle(40);

        SectionElement postboxE = scene.World.ShowIndependentSection(boxS, Direction.Down);
        scene.World.MoveSection(postboxE, Points.At(0, -1, 0), 0);

        scene.Idle(15);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, box, bb1.Inflate(0.025, 0.025, 0.025), 50);

        var bb2 = SceneBox.Of(box.Below()).Deflate(0.125, 0, 0).Contract(0, 0.125, 0);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, box2, bb2, 50);
        scene.Idle(10);
        scene.Overlay.ShowLine(Palette.Green, Points.TopOf(box.Below()), fromTarget, 40);
        scene.Idle(45);

        scene.Overlay.ShowControls(Points.TopOf(box.Below()), PointFrom.Down, 40).RightClick();
        scene.Idle(7);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, funnel, bb2, 70);
        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(Points.TopOf(box.Below()))
            .PlaceNearTarget();
        scene.Idle(80);

        scene.World.MoveSection(postboxE, Points.At(0, 1, 0), 10);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(girder, Direction.North, floor);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(largeCog, Direction.UP, floor);
        scene.World.ShowSectionAndMerge(cog, Direction.Down, floor);
        scene.World.ShowSectionAndMerge(belt, Direction.West, floor);
        scene.Idle(5);

        scene.World.ShowSectionAndMerge(scene.Select.Position(funnel), Direction.Down, floor);
        scene.Idle(10);

        ItemInstance boxItem = PackageSteps.MakeAddressed("Peter");

        scene.World.CreateItemOnBelt(new BlockPos(3, 1, 2), Direction.East, boxItem);
        scene.Idle(5);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 32.0f);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.CenterOf(3, 2, 2))
            .PlaceNearTarget();

        scene.Idle(70);

        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(Points.BlockSurface(box, Direction.North) + Points.At(-0.5, 0, 0))
            .PlaceNearTarget();
        scene.Idle(5);
        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Output)
            .Text()
            .PointAt(Points.CenterOf(3, 2, 2))
            .PlaceNearTarget();

        scene.Idle(50);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 32.0f);
        scene.Idle(17);
        scene.World.RemoveItemsFromBelt(new BlockPos(2, 1, 2));
        scene.Packages.RaiseFlag(box, true);
        scene.World.FlapFunnel(funnel, false);
        scene.Idle(15);

        SectionElement train1L = scene.World.ShowIndependentSection(train1, null);
        ParrotElement birbL = scene.Special.CreateBirb(Points.At(9.5, 3.5, 5.5), ParrotPose.FacePointOfInterest);
        scene.Special.MovePointOfInterest(new BlockPos(-5, 4, 5));
        scene.World.MoveSection(train1L, Points.At(6, 0, 0), 0);
        scene.Idle(1);
        scene.Special.MoveParrot(birbL, Points.At(-5, 0, 0), 25);
        scene.World.MoveSection(train1L, Points.At(-5, 0, 0), 25);
        scene.Machines.AnimateBogey(new BlockPos(2, 2, 5), 6, 25);
        scene.Idle(14);
        SectionElement train2L = scene.World.ShowIndependentSection(train2, null);
        scene.World.MoveSection(train2L, Points.At(3, 0, 0), 0);
        scene.Idle(1);
        scene.World.MoveSection(train2L, Points.At(-2, 0, 0), 10);
        scene.Machines.AnimateBogey(new BlockPos(6, 2, 5), 2, 10);

        scene.Idle(10);
        scene.Special.MoveParrot(birbL, Points.At(-1, 0, 0), 10);
        scene.World.MoveSection(train1L, Points.At(-1, 0, 0), 10);
        scene.Machines.AnimateBogey(new BlockPos(2, 2, 5), 1, 10);
        scene.World.MoveSection(train2L, Points.At(-1, 0, 0), 10);
        scene.Machines.AnimateBogey(new BlockPos(6, 2, 5), 1, 10);
        scene.Idle(10);
        scene.Machines.AnimateTrainStation(station, true);
        scene.Idle(10);
        scene.Effects.IndicateSuccess(box);
        scene.Effects.IndicateSuccess(new BlockPos(5, 3, 4));
        scene.World.CreateItemOnBeltLike(new BlockPos(5, 2, 4), Direction.Down, boxItem);

        scene.Idle(15);
        scene.Packages.RaiseFlag(box, false);
        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(5, 2, 4))
            .PlaceNearTarget();
        scene.Idle(95);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(6, 2, 4))
            .PlaceNearTarget();
        scene.Idle(50);

        scene.World.RemoveItemsFromBelt(new BlockPos(6, 2, 4));
        scene.Effects.IndicateSuccess(box);
        scene.Effects.IndicateSuccess(new BlockPos(6, 2, 4));
        scene.Packages.RaiseFlag(box, true);
        scene.Idle(60);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(box, Direction.North))
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), -1);
        scene.World.CreateItemOnBelt(new BlockPos(2, 1, 2), Direction.West, boxItem2);
        scene.Packages.RaiseFlag(box, false);
        scene.Idle(25);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 0);

        scene.Idle(25);
        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(Points.BlockSurface(box, Direction.North) + Points.At(-0.5, 0, 0))
            .PlaceNearTarget();
        scene.Idle(5);
        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Output)
            .Text()
            .PointAt(Points.CenterOf(3, 2, 2) + Points.At(0, -0.25, 0))
            .PlaceNearTarget();

        scene.Idle(50);

        SectionElement tracksL2 = scene.World.ShowIndependentSection(tracks, Direction.East);
        scene.World.MoveSection(tracksL2, Points.At(-31, 0, 0), 0);

        scene.Idle(15);
        scene.Machines.AnimateTrainStation(station, false);
        scene.World.MoveSection(tracksL, Points.At(12, 0, 0), 120);
        scene.World.MoveSection(tracksL2, Points.At(12, 0, 0), 120);
        scene.World.MoveSection(postboxE, Points.At(12, 0, 0), 120);
        scene.World.MoveSection(floor, Points.At(12, 0, 0), 120);
        scene.Machines.AnimateBogey(new BlockPos(2, 2, 5), 12.0f, 120);
        scene.Machines.AnimateBogey(new BlockPos(6, 2, 5), 12.0f, 120);
        scene.Idle(15);
        scene.World.HideIndependentSection(floor, null);
        scene.World.HideIndependentSection(postboxE, null);
        scene.Idle(40);
        scene.Special.HideElement(birbL, null);
        scene.World.HideIndependentSection(train1L, null);
        scene.World.HideIndependentSection(train2L, null);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, train1L,
            SceneBox.Of(new BlockPos(1, 3, 4)).Inflate(1, 0.75f, 0.5f), 280);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, train2L,
            SceneBox.Of(new BlockPos(5, 3, 4)).Inflate(1, 0.75f, 0.5f), 280);
        scene.Idle(19);

        SectionElement outpostL = scene.World.ShowIndependentSection(glass, Direction.UP);
        scene.World.MoveSection(outpostL, Points.At(-4, -1, -1), 0);
        scene.Idle(1);
        scene.World.MoveSection(outpostL, Points.At(4, 0, 0), 40);
        scene.Idle(9);
        SectionElement stationL = scene.World.ShowIndependentSection(stationS.Add(box2S), Direction.Down);
        scene.World.MoveSection(stationL, Points.At(-3, 0, 0), 0);
        scene.Idle(1);
        scene.World.MoveSection(stationL, Points.At(3, 0, 0), 30);
        scene.Idle(30);
        scene.Machines.AnimateTrainStation(new BlockPos(1, 1, 8), true);
        scene.Idle(10);

        scene.Overlay.ShowText(90)
            .Text()
            .ColorCode(Palette.Blue)
            .AttachKeyFrame()
            .Independent(30);
        scene.Idle(100);
        scene.Effects.IndicateSuccess(new BlockPos(3, 1, 8));
        scene.Packages.RaiseFlag(new BlockPos(3, 1, 8), true);

        scene.Overlay.ShowText(90)
            .Text()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 8), Direction.North));
        scene.Idle(80);
    }
}

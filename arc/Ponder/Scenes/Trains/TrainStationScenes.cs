using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Trains;

internal static class TrainStationScenes
{
    internal static void Assembly(SceneBuilder scene)
    {
        scene.Title("train_assembly");
        scene.ConfigureBasePlate(1, 0, 12);
        scene.ScaleSceneView(0.65f);
        scene.SetSceneOffsetY(-1);
        scene.ShowBasePlate();

        for (int i = 13; i >= 0; i--)
        {
            scene.World.ShowSection(scene.Select.Position(i, 1, 6), Direction.Down);
            scene.Idle(1);
        }

        BlockState air = Named.VanillaBlock("air");
        scene.World.SetBlock(new BlockPos(10, 2, 6), air, false);
        scene.World.SetBlock(new BlockPos(6, 2, 6), air, false);
        scene.World.SetBlock(new BlockPos(3, 2, 6), air, false);

        scene.Idle(10);

        Selection station = scene.Select.Position(11, 1, 3);
        Selection controls = scene.Select.FromTo(9, 3, 6, 10, 3, 6);
        Selection train1 = scene.Select.FromTo(12, 2, 5, 8, 2, 7).Subtract(scene.Select.Position(10, 2, 6));
        Selection train2 = scene.Select.FromTo(7, 2, 5, 2, 2,
            7).Subtract(scene.Select.Position(6, 2, 6)).Subtract(scene.Select.Position(3, 2, 6));
        Selection train3 = scene.Select.FromTo(7, 2, 1, 3, 3, 3);

        var stationPos = new BlockPos(11, 1, 3);
        Vector3d marker = Points.TopOf(11, 0, 6) + Points.At(0, 3 / 16.0f, 0);
        Vector3d stationTop = Points.TopOf(stationPos);

        var bb = SceneBox.At(Points.TopOf(11, 0, 6)).Move(0, 2 / 16.0f, 0);

        scene.Overlay.ShowControls(marker, PointFrom.Down, 40)
            .RightClick()
            .WithItem(Named.Item("track_station"));
        scene.Idle(6);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb, bb, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb, bb.Inflate(0.45f, 1 / 16.0f, 0.45f), 100);
        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .PointAt(marker)
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .Text();
        scene.Idle(60);

        scene.World.ShowSection(station, Direction.Down);
        scene.Idle(15);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb,
            SceneBox.Of(stationPos).Contract(1 / 16.0f, 2 / 16.0f, 1 / 16.0f), 20);
        scene.Idle(25);

        scene.Overlay.ShowText(80)
            .PointAt(marker)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(90);

        scene.Overlay.ShowControls(stationTop, PointFrom.Down, 50).RightClick();
        scene.Idle(16);
        scene.Overlay.ShowText(70)
            .PointAt(stationTop)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(50);

        scene.World.CycleProperty(stationPos, "assembling");
        scene.Effects.IndicateSuccess(stationPos);

        scene.Idle(20);
        scene.Overlay.ShowControls(marker, PointFrom.Down, 60).WithItem(Named.VanillaItem("barrier"));
        scene.Idle(6);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb, bb, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb, bb.Inflate(0.45f, 1 / 16.0f, 0.45f), 80);
        scene.Idle(10);
        scene.Overlay.ShowText(70)
            .PointAt(marker)
            .PlaceNearTarget()
            .ColorCode(Palette.Red)
            .Text();
        scene.Idle(85);

        ItemInstance casing = Named.Item("railway_casing");
        scene.Overlay.ShowControls(Points.TopOf(11, 0, 6), PointFrom.Right, 80)
            .RightClick()
            .WithItem(casing);
        scene.Idle(6);
        scene.World.RestoreBlocks(scene.Select.Position(10, 2, 6));
        SectionElement trainElement1 = scene.World.ShowIndependentSection(scene.Select.Position(10, 2, 6),
            Direction.Down);
        scene.Idle(20);
        scene.Overlay.ShowText(70)
            .PointAt(Points.BlockSurface(new BlockPos(10, 2, 6), Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .Text();
        scene.Idle(55);

        scene.Overlay.ShowControls(Points.TopOf(4, 0, 6), PointFrom.Right, 15)
            .RightClick()
            .WithItem(casing);
        scene.Idle(6);
        scene.World.SetBlock(new BlockPos(3, 2, 6), Named.Block("small_bogey"), false);
        SectionElement trainElement2 = scene.World.ShowIndependentSection(scene.Select.Position(3, 2, 6),
            Direction.Down);
        scene.Idle(20);
        scene.Overlay.ShowControls(Points.TopOf(7, 0, 6), PointFrom.Right, 15)
            .RightClick()
            .WithItem(casing);
        scene.Idle(6);
        scene.World.SetBlock(new BlockPos(6, 2, 6), Named.Block("small_bogey"), false);
        scene.World.ShowSectionAndMerge(scene.Select.Position(6, 2, 6), Direction.Down, trainElement2);
        scene.Idle(30);

        scene.Overlay.ShowText(50)
            .PointAt(Points.TopOf(3, 0, 6))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .Text();
        scene.Idle(35);

        scene.Overlay.ShowControls(Points.TopOf(4, 0, 6), PointFrom.Right, 15).RightClick();
        scene.Idle(6);
        scene.World.RestoreBlocks(scene.Select.Position(3, 2, 6));
        scene.Idle(20);
        scene.Overlay.ShowControls(Points.TopOf(7, 0, 6), PointFrom.Right, 15).RightClick();
        scene.Idle(6);
        scene.World.RestoreBlocks(scene.Select.Position(6, 2, 6));
        scene.Idle(30);

        scene.Overlay.ShowOutline(Palette.Green, casing,
            scene.Select.Position(10, 2, 6).Add(scene.Select.Position(6, 2, 6)).Add(scene.Select.Position(3, 2, 6)),
            40);

        scene.Overlay.ShowText(70)
            .PointAt(Points.TopOf(3, 2, 6))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .Text();
        scene.Idle(35);

        scene.World.ShowSectionAndMerge(train1, Direction.Down, trainElement1);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(train2, Direction.Down, trainElement2);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(6, 4, 5, 6, 3, 7), Direction.West, trainElement2);
        scene.Idle(3);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(5, 3, 6, 4, 4, 7), Direction.North, trainElement2);
        scene.Idle(3);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(3, 3, 6, 3, 5, 6), Direction.Down, trainElement2);
        scene.Idle(3);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(3, 5, 5, 3, 6, 5), Direction.South, trainElement2);
        scene.Idle(3);
        scene.World.ShowSectionAndMerge(scene.Select.Position(3, 3, 5), Direction.East, trainElement2);
        scene.Idle(3);
        scene.World.ShowSectionAndMerge(scene.Select.Position(5, 3, 5), Direction.South, trainElement2);
        scene.Idle(10);

        var glue1 = SceneBox.Of(new BlockPos(10, 2, 6));
        var glue2 = SceneBox.Of(new BlockPos(4, 2, 6));
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, glue2, glue2, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, glue2, glue2.Inflate(2, 0, 1).ExpandTowards(1, 3, 0), 60);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, glue1, glue1, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, glue1,
            glue1.Inflate(1.25, 0, 0.25).ExpandTowards(0, 1, 0), 60);
        scene.Idle(15);
        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(4, 2, 6)), PointFrom.Up, 40)
            .WithItem(Named.Item("super_glue"));
        scene.Idle(5);
        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(10, 2, 6)), PointFrom.Up, 40)
            .WithItem(Named.Item("super_glue"));
        scene.Idle(55);

        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(5, 3, 5)), PointFrom.Down, 40)
            .WithItem(Named.VanillaItem("charcoal"));
        scene.Idle(10);
        scene.Overlay.ShowText(90)
            .PointAt(Points.BlockSurface(new BlockPos(5, 3, 5), Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .Text();
        scene.Idle(100);
        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(4, 3, 6, 5, 4, 7), 60)
            .PointAt(Points.BlockSurface(new BlockPos(5, 4, 6), Direction.UP))
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .Text();
        scene.Idle(75);

        SectionElement controlsElement = scene.World.ShowIndependentSection(controls, Direction.Down);
        scene.Idle(15);
        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(10, 3, 6))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(55);
        scene.World.ShowSectionAndMerge(scene.Select.Position(8, 3, 6), Direction.Down, controlsElement);
        scene.Idle(15);
        scene.World.MoveSection(controlsElement, Points.At(1, 0, 0), 10);
        scene.Idle(15);

        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(9, 3, 6))
            .PlaceNearTarget()
            .Text();
        scene.Idle(75);

        scene.Overlay.ShowControls(stationTop, PointFrom.Down, 50).RightClick();
        scene.Idle(16);
        scene.Overlay.ShowText(60)
            .PointAt(stationTop)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(50);

        scene.Machines.ToggleControls(new BlockPos(10, 3, 6));
        scene.Machines.ToggleControls(new BlockPos(8, 3, 6));
        scene.World.CycleProperty(stationPos, "assembling");
        scene.Effects.IndicateSuccess(stationPos);
        scene.Trains.RaiseFlag(stationPos, true);
        scene.Idle(20);

        ParrotElement birb = scene.Special.CreateBirb(Points.CenterOf(10, 3, 6),
            ParrotPose.FacePointOfInterest);
        scene.Idle(15);
        scene.Special.MovePointOfInterest(new BlockPos(18, 3, 6));
        scene.Idle(15);
        scene.Trains.RaiseFlag(stationPos, false);
        scene.World.MoveSection(controlsElement, Points.At(18, 0, 0), 70);
        scene.World.MoveSection(trainElement1, Points.At(18, 0, 0), 70);
        scene.World.MoveSection(trainElement2, Points.At(18, 0, 0), 70);
        scene.Machines.AnimateBogey(new BlockPos(10, 2, 6), -18.0f, 70);
        scene.Machines.AnimateBogey(new BlockPos(6, 2, 6), -18.0f, 70);
        scene.Machines.AnimateBogey(new BlockPos(3, 2, 6), -18.0f, 70);
        scene.Special.MoveParrot(birb, Points.At(18, 0, 0), 70);

        scene.Idle(10);
        scene.World.HideIndependentSection(controlsElement, null);
        scene.World.HideIndependentSection(trainElement1, null);
        scene.Special.HideElement(birb, null);
        scene.Idle(20);
        scene.World.HideIndependentSection(trainElement2, null);
        scene.Idle(20);

        scene.Overlay.ShowText(70)
            .PointAt(stationTop)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(85);

        scene.Overlay.ShowControls(stationTop, PointFrom.Down, 75)
            .RightClick()
            .WithItem(Named.VanillaItem("filled_map"));
        scene.Idle(15);
        scene.Overlay.ShowText(70)
            .PointAt(stationTop)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .Text();
        scene.Idle(70);

        for (int i = 8; i >= 3; i--)
        {
            scene.World.ShowSection(scene.Select.Position(i, 1, 2), Direction.Down);
            scene.Idle(1);
        }

        scene.Machines.ToggleControls(new BlockPos(5, 3, 2));
        scene.Idle(10);
        SectionElement trainElement3 = scene.World.ShowIndependentSection(train3, Direction.Down);
        scene.World.MoveSection(trainElement3, Points.At(0, 0, 4), 0);
        scene.Idle(15);

        Vector3d target = Points.TopOf(new BlockPos(5, 3, 6));
        scene.Overlay.ShowControls(target, PointFrom.Down, 75)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(15);

        scene.Overlay.ShowText(70)
            .PointAt(target)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .Text();
        scene.Idle(60);

        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(6, 0, 2)), PointFrom.Down, 15)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(15);
        scene.World.MoveSection(trainElement3, Points.At(0, 0, -4), 5);
    }

    internal static void AutoSchedule(SceneBuilder scene)
    {
        scene.Title("auto_schedule");
        scene.ConfigureBasePlate(1, 0, 12);
        scene.ScaleSceneView(0.65f);
        scene.SetSceneOffsetY(-1);
        scene.ShowBasePlate();

        for (int i = 13; i >= 0; i--)
        {
            scene.World.ShowSection(scene.Select.Position(i, 1, 6), Direction.Down);
            scene.Idle(1);
        }

        scene.Machines.ToggleControls(new BlockPos(7, 3, 6));

        scene.Idle(4);
        Selection redstone = scene.Select.FromTo(8, 1, 2, 8, 1, 1);
        Selection belt = scene.Select.FromTo(9, 1, 3, 12, 1, 3);
        Selection largeCog = scene.Select.Position(13, 0, 4);
        Selection cog = scene.Select.Position(12, 1, 4);
        var stationPos = new BlockPos(8, 1, 3);
        Selection train = scene.Select.FromTo(9, 2, 5, 5, 3, 7);
        Selection station = scene.Select.Position(stationPos);

        scene.World.ShowSection(station, Direction.Down);
        scene.Idle(10);

        SectionElement trainElement = scene.World.ShowIndependentSection(train, Direction.Down);
        scene.World.MoveSection(trainElement, Points.At(-4, 0, 0), 0);
        Vector3d target = Points.CenterOf(2, 3, 6);
        ParrotElement birb = scene.Special.CreateBirb(target, ParrotPose.FacePointOfInterest);
        scene.Idle(10);

        scene.Overlay.ShowText(90)
            .PointAt(target)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(70);
        scene.Overlay.ShowControls(target + Points.At(0, 0.5, 0), PointFrom.Down, 40).WithItem(Named.Item("schedule"));
        scene.Idle(6);
        scene.Special.MovePointOfInterest(new BlockPos(9, 4, 6));

        Vector3d marker = Points.TopOf(8, 0, 6) + Points.At(0, 3 / 16.0f, 0);
        var bb = SceneBox.At(marker);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb, bb, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb, bb.Inflate(0.45f, 0, 0.45f), 40);
        scene.Idle(15);

        var bb2 = SceneBox.At(marker).Move(-0.45, 0, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb2, bb2.Move(-4, 0, 0), 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb2, bb2.ExpandTowards(-4, 0, 0), 20);
        scene.Idle(15);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb, bb.Inflate(0.45f, 0, 0.45f), 25);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb2, bb2.ExpandTowards(-4, 0, 0), 25);
        scene.Idle(20);

        scene.World.ShowSection(redstone, Direction.South);

        scene.World.MoveSection(trainElement, Points.At(4, 0, 0), 20);
        scene.Machines.AnimateBogey(new BlockPos(7, 2, 6), -4.0f, 20);
        scene.Special.MoveParrot(birb, Points.At(4, 0, 0), 20);
        scene.Idle(20);

        scene.Trains.RaiseFlag(stationPos, true);
        scene.World.ToggleRedstonePower(redstone);
        scene.Effects.IndicateRedstone(stationPos);
        scene.Idle(25);
        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(stationPos.North()) - Points.At(0, 14 / 16.0f, 0))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(90);

        scene.World.HideSection(redstone, Direction.North);
        scene.Trains.RaiseFlag(stationPos, false);
        scene.World.MoveSection(trainElement, Points.At(0, 1, 0), 5);
        scene.Special.MoveParrot(birb, Points.At(0, 2, 0), 5);
        scene.Idle(7);
        scene.World.MoveSection(trainElement, Points.At(4, 0, 0), 10);
        scene.World.RotateSection(trainElement, 0, 180, 0, 10);
        scene.Special.MoveParrot(birb, Points.At(6, 0, 0), 10);
        scene.Idle(12);
        scene.World.MoveSection(trainElement, Points.At(0, -1, 0), 5);
        scene.Special.MoveParrot(birb, Points.At(0, -2, 0), 5);
        scene.Idle(25);

        target = target + Points.At(10, 0, 0);
        scene.Overlay.ShowText(90)
            .PointAt(marker + Points.At(-0.45, 0, 0))
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(70);
        scene.Overlay.ShowControls(target + Points.At(0, 0.5, 0), PointFrom.Down, 40).WithItem(Named.Item("schedule"));
        scene.Idle(6);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb, bb, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb, bb.Inflate(0.45f, 0, 0.45f), 40);
        scene.Idle(15);

        bb2 = SceneBox.At(marker).Move(0.45, 0, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb2, bb2.Move(4, 0, 0), 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, bb2, bb2.ExpandTowards(4, 0, 0), 20);
        scene.Idle(15);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb, bb.Inflate(0.45f, 0, 0.45f), 45);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb2, bb2.ExpandTowards(4, 0, 0), 45);
        scene.Idle(20);

        scene.Special.MovePointOfInterest(new BlockPos(11, 2, 5));
        scene.Idle(25);

        scene.World.HideIndependentSection(trainElement, Direction.East);
        scene.Special.HideElement(birb, Direction.East);
        scene.Idle(20);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 0.75f);

        scene.World.ShowSection(largeCog, Direction.UP);
        scene.World.ShowSection(cog, Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(belt, Direction.South);
        scene.Idle(15);

        scene.Overlay.ShowText(70)
            .PointAt(Points.TopOf(stationPos) + Points.At(-0.5, 0, 0))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(40);

        trainElement = scene.World.ShowIndependentSection(train, Direction.Down);
        scene.World.MoveSection(trainElement, Points.At(-4, 0, 0), 0);
        target = Points.CenterOf(2, 3, 6);
        birb = scene.Special.CreateBirb(target, ParrotPose.FacePointOfInterest);
        scene.Idle(10);
        scene.World.MoveSection(trainElement, Points.At(4, 0, 0), 20);
        scene.Machines.AnimateBogey(new BlockPos(7, 2, 6), -4.0f, 20);
        scene.Special.MoveParrot(birb, Points.At(4, 0, 0), 20);
        scene.Idle(10);

        scene.World.CreateItemOnBelt(new BlockPos(11, 1, 3), Direction.Down, Named.Item("schedule"));
        scene.Idle(10);
        scene.Trains.RaiseFlag(stationPos, true);
        scene.Idle(10);
        scene.Overlay.ShowControls(Points.TopOf(stationPos), PointFrom.Down, 20).WithItem(Named.Item("schedule"));
        scene.Idle(30);
        scene.Effects.IndicateSuccess(stationPos);
        scene.Idle(10);
        target = Points.CenterOf(6, 3, 6);
        scene.Overlay.ShowLine(Palette.Green, Points.TopOf(stationPos) + Points.At(0, -0.125, 0.45),
            target + Points.At(0, 0, -0.5), 40);
        scene.Idle(10);
        scene.Effects.IndicateSuccess(new BlockPos(6, 3, 6));
        scene.Special.MovePointOfInterest(new BlockPos(18, 4, 6));
        scene.Idle(25);

        scene.Overlay.ShowText(80)
            .PointAt(target)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(90);

        scene.World.MoveSection(trainElement, Points.At(8, 0, 0), 30);
        scene.Special.MoveParrot(birb, Points.At(8, 0, 0), 30);
        scene.Machines.AnimateBogey(new BlockPos(7, 2, 6), -8.0f, 30);
        scene.Trains.RaiseFlag(stationPos, false);
        scene.Idle(10);
        scene.World.HideIndependentSection(trainElement, null);
        scene.Special.HideElement(birb, null);
        scene.Idle(25);

        scene.Overlay.ShowText(100)
            .PointAt(Points.TopOf(stationPos) + Points.At(-0.5, 0, 0))
            .PlaceNearTarget()
            .ColorCode(Palette.Blue)
            .Text();
        scene.Idle(60);
    }
}

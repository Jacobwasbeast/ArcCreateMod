using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Logistics;

internal static class FactoryGaugeScenes
{
    internal static void Restocker(SceneBuilder scene)
    {
        scene.Title("factory_gauge_restocker");
        scene.ConfigureBasePlate(0, 0, 7);
        scene.ScaleSceneView(0.925f);
        scene.SetSceneOffsetY(-0.5f);
        scene.ShowBasePlate();

        Selection vault = scene.Select.FromTo(5, 1, 4, 6, 3, 6);
        Selection packager = scene.Select.FromTo(4, 1, 5, 4, 2, 5);
        var pack = new BlockPos(4, 2, 5);
        var link = new BlockPos(4, 3, 5);
        Selection linkS = scene.Select.Position(4, 3, 5);
        Selection funnel = scene.Select.Position(3, 2, 5);
        Selection funnel2 = scene.Select.Position(1, 2, 2);
        Selection belt1 = scene.Select.FromTo(1, 1, 2, 1, 1, 6).Add(scene.Select.FromTo(2, 1, 6, 2, 1, 7));
        Selection largeCog = scene.Select.Position(1, 0, 7);
        Selection belt2 = scene.Select.FromTo(3, 1, 5, 2, 1, 5);
        Selection chest = scene.Select.FromTo(3, 2, 1, 2, 2, 1);
        Selection chestScaff = scene.Select.FromTo(3, 1, 1, 2, 1, 1);
        Selection packScaff = scene.Select.Position(1, 1, 1);
        var pack2 = new BlockPos(1, 2, 1);
        Selection pack2S = scene.Select.Position(1, 2, 1);
        var gauge = new BlockPos(1, 2, 0);
        Selection gaugeS = scene.Select.Position(1, 2, 0);

        scene.Idle(10);

        SectionElement linkL = scene.World.ShowIndependentSection(linkS, Direction.Down);
        scene.World.MoveSection(linkL, Points.At(0, -2, 0), 0);

        SectionElement chestL = scene.World.ShowIndependentSection(chest, Direction.Down);
        scene.World.MoveSection(chestL, Points.At(0, -1, 0), 0);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(pack2S, Direction.East, chestL);

        scene.Idle(15);

        ItemInstance linkItem = Named.Item("factory_gauge");
        scene.Overlay.ShowControls(Points.TopOf(link.Below(2)), PointFrom.Down, 50)
            .RightClick()
            .WithItem(linkItem);
        scene.Idle(5);

        var bb1 = SceneBox.Of(link.Below(2));
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, link, bb1.Deflate(0.45), 10);
        scene.Idle(1);
        bb1 = bb1.Deflate(1 / 16.0f).Contract(0, 8 / 16.0f, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, link, bb1, 50);
        scene.Idle(26);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(link.Below(2)));

        scene.Idle(60);
        scene.World.ShowSectionAndMerge(gaugeS, Direction.South, chestL);
        scene.Idle(50);

        Vector3d gaugeMiddle = Points.At(1.25, 1.75, 1);
        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(gaugeMiddle);
        scene.Idle(30);

        scene.Overlay.ShowOutline(Palette.Blue, gauge, scene.Select.FromTo(3, 1, 1, 2, 1, 1), 70);
        scene.Idle(80);

        ItemInstance monitorItem = Named.VanillaItem("charcoal");
        scene.Overlay.ShowControls(gaugeMiddle, PointFrom.Down, 50)
            .WithItem(monitorItem)
            .RightClick();
        scene.Idle(7);
        scene.Gauges.SetItem(GaugeSteps.TopRight(gauge), monitorItem);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(gaugeMiddle);
        scene.Idle(90);

        scene.Overlay.ShowOutline(Palette.Blue, gauge, scene.Select.FromTo(3, 1, 1, 2, 1, 1), 70);
        scene.Overlay.ShowText(70)
            .Text()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(gaugeMiddle);

        scene.Idle(80);

        scene.World.MoveSection(linkL, Points.At(0, 2.25, 0), 15);
        scene.Idle(5);
        scene.Idle(8);
        scene.World.ShowSection(vault, Direction.North);
        scene.Idle(5);
        scene.World.ShowSection(packager, Direction.East);
        scene.Idle(2);
        scene.World.MoveSection(linkL, Points.At(0, -0.25, 0), 10);
        scene.Idle(10);

        scene.Overlay.ShowText(90)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.At(3, 2, 1.5));
        scene.Idle(100);

        scene.Overlay.ShowControls(gaugeMiddle, PointFrom.Down, 50).RightClick();
        scene.Idle(7);
        var boundingBox = SceneBox.At(gaugeMiddle).Inflate(0.19, 0.19, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, gauge, boundingBox, 150);
        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(gaugeMiddle);
        scene.Idle(80);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(gaugeMiddle);
        scene.Idle(80);

        scene.World.MoveSection(chestL, Points.At(0, 1, 0), 10);
        scene.Idle(10);
        scene.World.ShowSection(chestScaff, Direction.North);
        scene.World.ShowSection(packScaff, Direction.North);
        scene.Idle(10);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.World.ShowSection(belt1, Direction.East);
        scene.Idle(5);
        scene.World.ShowSection(belt2, Direction.South);
        scene.Idle(15);

        gaugeMiddle = gaugeMiddle + Points.At(0, 1, 0);

        scene.Overlay.ShowControls(gaugeMiddle, PointFrom.Down, 100).RightClick();
        scene.Idle(7);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, gauge, boundingBox.Move(0, 1, 0), 100);
        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .PointAt(gaugeMiddle);
        scene.Idle(40);

        scene.Gauges.Lack(GaugeSteps.TopRight(gauge));

        scene.Idle(70);
        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.At(3, 3, 1.5));
        scene.Idle(50);

        scene.Packages.Signal(link);
        ItemInstance box = PackageSteps.MakeBox();
        scene.Packages.Pack(pack, box);
        scene.Idle(30);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.At(4, 2.5, 5.5));
        scene.Idle(50);

        scene.World.ShowSection(funnel, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(funnel2, Direction.Down);
        scene.Idle(5);
        scene.World.CreateItemOnBelt(new BlockPos(3, 1, 5), Direction.East, box);
        scene.Packages.Clear(pack);
        scene.Idle(40);

        scene.Overlay.ShowText(70)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.At(1, 2.5, 3.5));

        scene.Idle(30);
        scene.World.RemoveItemsFromBelt(new BlockPos(1, 1, 2));
        scene.Packages.Unpack(pack2, box);
        scene.Idle(15);

        scene.Gauges.Satisfy(GaugeSteps.TopRight(gauge));
    }

    internal static void Recipe(SceneBuilder scene)
    {
        scene.Title("factory_gauge_recipe");
        scene.ConfigureBasePlate(0, 0, 9);
        scene.ScaleSceneView(0.925f);
        scene.SetSceneOffsetY(-0.5f);

        Selection fakeFloor = scene.Select.FromTo(8, 6, 0, 0, 6, 8);
        Selection belt1 = scene.Select.FromTo(1, 0, 7, 1, 0, 2);
        Selection belt2 = scene.Select.FromTo(1, 0, 1, 3, 0, 1);
        Selection saw = scene.Select.Position(4, 0, 1);
        Selection belt3 = scene.Select.FromTo(5, 0, 1, 6, 0, 1);
        Selection belt4 = scene.Select.FromTo(7, 0, 7, 7, 0, 5);
        Selection funnel1 = scene.Select.Position(1, 1, 7);
        Selection funnel2 = scene.Select.Position(6, 1, 1);
        Selection funnel3 = scene.Select.Position(7, 1, 5);
        Selection pack2S = scene.Select.FromTo(7, 1, 7, 6, 1, 7);
        Selection basin = scene.Select.Position(7, 1, 1);
        Selection mixer = scene.Select.FromTo(7, 3, 1, 9, 3, 1).Add(scene.Select.FromTo(9, 2, 1, 9, 0, 1));
        Selection basinOut = scene.Select.FromTo(7, 0, 2, 7, 1, 2);
        Selection barrelAndPackager = scene.Select.FromTo(7, 2, 4, 7, 1, 3);
        var pack = new BlockPos(2, 1, 7);
        Selection packS = scene.Select.FromTo(2, 1, 7, 2, 2, 7);
        var link = new BlockPos(2, 2, 7);
        Selection vault = scene.Select.FromTo(5, 2, 7, 3, 1, 6);
        Selection scaff1 = scene.Select.FromTo(5, 1, 4, 3, 1, 4);
        Selection scaff2 = scene.Select.Position(2, 1, 4);
        Selection board1 = scene.Select.FromTo(5, 2, 4, 3, 3, 4);
        Selection board2 = scene.Select.FromTo(6, 5, 4, 2, 2, 4).Subtract(board1);

        var alloyG = new BlockPos(3, 3, 3);
        var andeG = new BlockPos(4, 3, 3);
        var nuggG = new BlockPos(4, 2, 3);
        var ironG = new BlockPos(5, 2, 3);
        var rawIronG = new BlockPos(6, 3, 3);
        var dioriteG = new BlockPos(5, 3, 3);
        var planksG = new BlockPos(3, 4, 3);
        var logsG = new BlockPos(4, 4, 3);
        var cogG = new BlockPos(2, 2, 3);
        var quartzG = new BlockPos(6, 4, 3);
        var cobbleG = new BlockPos(5, 4, 3);

        SectionElement floorL = scene.World.ShowIndependentSection(fakeFloor, Direction.UP);
        scene.World.MoveSection(floorL, Points.At(0, -6, 0), 0);
        scene.Idle(10);

        scene.Gauges.Hide(GaugeSteps.TopRight(alloyG));
        scene.Gauges.Rest(GaugeSteps.BottomLeft(alloyG));
        scene.Gauges.Disconnect(GaugeSteps.BottomLeft(alloyG));
        scene.Gauges.SetItem(GaugeSteps.BottomLeft(alloyG), ItemInstance.Empty);

        scene.World.ShowSection(scaff1, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(board1, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(alloyG), Direction.South);
        scene.Idle(25);

        Vector3d panelM = Points.At(3.75, 3.25, 4);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(panelM);
        scene.Idle(50);

        scene.World.ShowSection(vault, Direction.North);
        scene.Idle(5);
        scene.World.ShowSection(packS, Direction.East);
        scene.Idle(15);

        scene.Overlay.ShowOutlineWithText(vault, 100)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.At(4, 3, 7));
        scene.Idle(110);

        ItemInstance monitorItem = Named.Item("andesite_alloy");
        scene.Overlay.ShowControls(panelM, PointFrom.Down, 50)
            .WithItem(monitorItem)
            .RightClick();
        scene.Idle(7);

        scene.Gauges.SetItem(GaugeSteps.BottomLeft(alloyG), monitorItem);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(panelM);
        scene.Idle(90);

        scene.Overlay.ShowOutlineWithText(vault, 100)
            .Text()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(panelM);

        scene.Idle(100);

        scene.World.ShowSection(mixer, Direction.West);
        scene.World.ShowSection(basin, Direction.West);
        scene.Idle(20);

        scene.Overlay.ShowText(110)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(7, 1, 1), Direction.West));
        scene.Idle(120);

        scene.Gauges.Rest(GaugeSteps.BottomLeft(andeG));
        scene.Gauges.Disconnect(GaugeSteps.BottomLeft(andeG));
        scene.Gauges.Rest(GaugeSteps.TopLeft(nuggG));
        scene.Gauges.Disconnect(GaugeSteps.TopLeft(nuggG));

        scene.World.ShowSection(scene.Select.Position(andeG), Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(nuggG), Direction.South);
        scene.Idle(20);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(panelM + Points.At(1, -0.5, 0));
        scene.Idle(80);

        scene.World.MultiplyKineticSpeed(scene.Select.FromTo(6, 0, 1, 1, 0, 7), 2);

        scene.Overlay.ShowControls(panelM, PointFrom.Down, 40).RightClick();
        scene.Idle(7);
        var boundingBox = SceneBox.At(panelM).Inflate(0.19, 0.19, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, alloyG, boundingBox, 100);
        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(panelM);
        scene.Idle(40);
        scene.Overlay.ShowControls(panelM, PointFrom.Down, 40).Showing(SceneIcon.Add);
        scene.Idle(50);

        scene.Overlay.ShowControls(panelM + Points.At(1, -0.5, 0), PointFrom.Down, 50).RightClick();
        scene.Idle(7);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, nuggG, boundingBox.Move(1, -0.5, 0), 40);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, alloyG, boundingBox, 40);
        scene.Idle(10);

        scene.Gauges.Connect(GaugeSteps.BottomLeft(alloyG), GaugeSteps.TopLeft(nuggG));
        scene.Gauges.Bend(GaugeSteps.BottomLeft(alloyG), GaugeSteps.TopLeft(nuggG), 1);
        scene.Idle(45);

        scene.Overlay.ShowControls(panelM, PointFrom.Down, 40).Showing(SceneIcon.Add);
        scene.Idle(50);
        scene.Overlay.ShowControls(panelM + Points.At(1, 0, 0), PointFrom.Down, 50).RightClick();
        scene.Idle(7);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, andeG, boundingBox.Move(1, 0, 0), 40);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, alloyG, boundingBox, 40);
        scene.Idle(10);

        scene.Gauges.Connect(GaugeSteps.BottomLeft(alloyG), GaugeSteps.BottomLeft(andeG));
        scene.Idle(45);

        scene.Overlay.ShowText(70)
            .Text()
            .ColorCode(Palette.Blue)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(panelM + Points.At(1, -0.5, 0));
        scene.Idle(80);

        scene.Overlay.ShowControls(panelM + Points.At(1.125, -0.5, 0), PointFrom.Right, 50)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.Gauges.Bend(GaugeSteps.BottomLeft(alloyG), GaugeSteps.TopLeft(nuggG), 2);
        scene.Idle(60);

        scene.Overlay.ShowControls(panelM, PointFrom.Down, 100).RightClick();
        scene.Idle(7);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, alloyG, boundingBox, 100);
        scene.Overlay.ShowText(110)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(panelM);
        scene.Idle(120);
        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(panelM);
        scene.Idle(70);

        scene.World.ShowSection(belt1, Direction.Down);
        scene.Idle(1);
        scene.World.SetBlocks(scene.Select.FromTo(1, 6, 7, 1, 6, 2), Named.VanillaBlock("air"), false);
        scene.Idle(3);
        scene.World.ShowSection(belt2, Direction.Down);
        scene.Idle(1);
        scene.World.SetBlocks(scene.Select.FromTo(1, 6, 1, 3, 6, 1), Named.VanillaBlock("air"), false);
        scene.Idle(3);
        scene.World.ShowSection(saw, Direction.Down);
        scene.Idle(1);
        scene.World.SetBlocks(scene.Select.Position(4, 6, 1), Named.VanillaBlock("air"), false);
        scene.Idle(3);
        scene.World.ShowSection(belt3, Direction.Down);
        scene.Idle(1);
        scene.World.SetBlocks(scene.Select.FromTo(5, 6, 1, 6, 6, 1), Named.VanillaBlock("air"), false);
        scene.Idle(20);

        scene.Overlay.ShowControls(panelM, PointFrom.Down, 100).RightClick();
        scene.Idle(7);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, alloyG, boundingBox, 100);
        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .PointAt(panelM);
        scene.Idle(110);

        scene.Gauges.Lack(GaugeSteps.BottomLeft(alloyG));
        scene.Idle(20);

        scene.Overlay.ShowOutlineWithText(vault, 80)
            .Text()
            .ColorCode(Palette.Blue)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.At(4, 3, 7));

        scene.Idle(90);
        scene.Packages.Signal(link);
        ItemInstance andesiteItem = Named.VanillaItem("andesite");
        ItemInstance nuggetItem = Named.VanillaItem("iron_nugget");
        ItemInstance box = PackageSteps.MakeBox(andesiteItem, nuggetItem);
        scene.Packages.Pack(pack, box);
        scene.Gauges.Flash(GaugeSteps.BottomLeft(alloyG));
        scene.Idle(20);

        scene.Overlay.ShowText(70)
            .Text()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(pack, Direction.West));
        scene.Idle(80);

        scene.World.ShowSection(funnel1, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(funnel2, Direction.Down);
        scene.Idle(10);

        scene.World.CreateItemOnBelt(new BlockPos(1, 0, 7), Direction.East, box);
        scene.Packages.Clear(pack);
        scene.Idle(75);
        scene.World.RemoveItemsFromBelt(new BlockPos(6, 0, 1));
        scene.World.FlapFunnel(new BlockPos(6, 1, 1), false);
        scene.Idle(8);
        scene.World.RemoveItemsFromBelt(new BlockPos(6, 0, 1));
        scene.World.FlapFunnel(new BlockPos(6, 1, 1), false);

        scene.Idle(5);
        scene.Processing.WorkBasin(new BlockPos(7, 3, 1));
        scene.World.CreateItemOnBeltLike(new BlockPos(7, 1, 1), Direction.UP, andesiteItem);
        scene.World.CreateItemOnBeltLike(new BlockPos(7, 1, 1), Direction.UP, nuggetItem);
        scene.Idle(20);

        scene.World.ShowSection(basinOut, Direction.Down);
        scene.Idle(1);
        scene.World.SetBlocks(scene.Select.FromTo(7, 6, 2, 7, 6, 3), Named.VanillaBlock("air"), false);
        scene.World.ShowSection(barrelAndPackager, Direction.Down);

        scene.Idle(20);
        scene.Idle(4);
        scene.RotateCameraY(90);
        scene.Idle(40);

        scene.Overlay.ShowText(90)
            .Text()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(7, 1, 3), Direction.UP));
        scene.Idle(70);

        scene.World.ShowSection(belt4, Direction.Down);
        scene.Idle(1);
        scene.World.SetBlocks(scene.Select.FromTo(7, 6, 5, 7, 6, 7), Named.VanillaBlock("air"), false);
        scene.World.ShowSection(pack2S, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(funnel3, Direction.Down);
        scene.Idle(10);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(7, 1, 4, 7, 2, 4));
        scene.Effects.IndicateRedstone(new BlockPos(7, 2, 4));
        ItemInstance box2 = PackageSteps.MakeBox();
        scene.Packages.Pack(new BlockPos(7, 1, 4), box2);
        scene.Idle(20);
        scene.Packages.Clear(new BlockPos(7, 1, 4));
        scene.World.CreateItemOnBelt(new BlockPos(7, 0, 5), Direction.North, box2);
        scene.Idle(35);
        scene.World.RemoveItemsFromBelt(new BlockPos(7, 0, 7));
        scene.World.FlapFunnel(new BlockPos(7, 1, 7), false);
        scene.Packages.Unpack(new BlockPos(6, 1, 7), box2);
        scene.Idle(20);
        scene.Gauges.Satisfy(GaugeSteps.BottomLeft(alloyG));

        scene.RotateCameraY(-90);
        scene.Idle(40);

        scene.Overlay.ShowText(110)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .PointAt(panelM + Points.At(0.5, 0, 0));
        scene.Idle(120);

        scene.World.HideSection(mixer, Direction.East);
        scene.World.HideSection(basin, Direction.East);
        scene.World.HideSection(basinOut, Direction.UP);
        scene.Idle(3);
        scene.World.HideSection(barrelAndPackager, Direction.East);
        scene.World.HideSection(funnel1, Direction.UP);
        scene.World.HideSection(scene.Select.Position(6, 1, 1), Direction.UP);
        scene.World.HideSection(scene.Select.Position(7, 1, 5), Direction.UP);
        scene.World.HideSection(scene.Select.FromTo(6, 0, 1, 1, 0, 1), Direction.Down);
        scene.World.HideSection(scene.Select.FromTo(1, 0, 7, 1, 0, 2), Direction.Down);
        scene.Idle(5);
        scene.World.RestoreBlocks(scene.Select.FromTo(6, 6, 1, 1, 6, 1));
        scene.World.RestoreBlocks(scene.Select.FromTo(1, 6, 7, 1, 6, 2));
        scene.World.RestoreBlocks(scene.Select.FromTo(7, 6, 4, 7, 6, 1));
        scene.Idle(15);

        scene.World.ShowSection(scaff2, Direction.Down);
        SectionElement scaffL = scene.World.ShowIndependentSection(scaff2, Direction.Down);
        scene.World.MoveSection(scaffL, Points.At(4, 0, 0), 0);
        scene.Idle(10);
        scene.World.ShowSection(board2, Direction.Down);
        scene.Idle(10);

        scene.Gauges.Rest(GaugeSteps.TopLeft(ironG));
        scene.Gauges.Disconnect(GaugeSteps.TopLeft(ironG));
        scene.World.ShowSection(scene.Select.Position(ironG), Direction.South);
        scene.Idle(15);

        scene.Gauges.Connect(GaugeSteps.TopLeft(nuggG), GaugeSteps.TopLeft(ironG));
        scene.Gauges.Lack(GaugeSteps.TopLeft(nuggG));
        scene.Idle(15);

        scene.Overlay.ShowText(110)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(panelM + Points.At(1, -0.5, 0));
        scene.Idle(120);

        scene.Gauges.Rest(GaugeSteps.TopLeft(dioriteG));
        scene.Gauges.Disconnect(GaugeSteps.TopLeft(dioriteG));
        scene.World.ShowSection(scene.Select.Position(dioriteG), Direction.South);
        scene.Idle(5);
        scene.Gauges.Rest(GaugeSteps.TopLeft(cobbleG));
        scene.Gauges.Disconnect(GaugeSteps.TopLeft(cobbleG));
        scene.World.ShowSection(scene.Select.Position(cobbleG), Direction.South);
        scene.Idle(10);

        scene.Gauges.Connect(GaugeSteps.BottomLeft(andeG), GaugeSteps.TopLeft(dioriteG));
        scene.Gauges.Lack(GaugeSteps.BottomLeft(andeG));
        scene.Idle(5);
        scene.Gauges.Connect(GaugeSteps.BottomLeft(andeG), GaugeSteps.TopLeft(cobbleG));
        scene.Gauges.Bend(GaugeSteps.BottomLeft(andeG), GaugeSteps.TopLeft(cobbleG), 2);
        scene.Gauges.Lack(GaugeSteps.BottomLeft(andeG));
        scene.Idle(15);

        scene.Gauges.Disconnect(GaugeSteps.BottomRight(quartzG));
        scene.Gauges.Disconnect(GaugeSteps.TopLeft(logsG));
        scene.Gauges.Disconnect(GaugeSteps.TopRight(alloyG));
        scene.Gauges.Disconnect(GaugeSteps.BottomRight(logsG));
        scene.Gauges.Disconnect(GaugeSteps.BottomRight(planksG));
        scene.Gauges.Disconnect(GaugeSteps.BottomRight(rawIronG));
        scene.Gauges.Disconnect(GaugeSteps.TopLeft(cogG));

        scene.Overlay.ShowText(110)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(panelM + Points.At(1, 0, 0));
        scene.Idle(120);

        scene.Gauges.Rest(GaugeSteps.BottomRight(quartzG));
        scene.World.ShowSection(scene.Select.Position(quartzG), Direction.South);
        scene.Idle(15);

        scene.Gauges.Connect(GaugeSteps.TopLeft(dioriteG), GaugeSteps.BottomRight(quartzG));
        scene.Gauges.Connect(GaugeSteps.TopLeft(dioriteG), GaugeSteps.TopLeft(cobbleG));
        scene.Gauges.Lack(GaugeSteps.TopLeft(dioriteG));
        scene.Idle(5);

        scene.World.ShowSection(scene.Select.Position(logsG), Direction.South);
        scene.Idle(10);

        scene.World.ShowSection(scene.Select.Position(rawIronG), Direction.South);

        scene.Idle(4);
        scene.Gauges.Show(GaugeSteps.TopRight(alloyG));
        scene.Idle(1);
        scene.Gauges.Connect(GaugeSteps.BottomRight(logsG), GaugeSteps.TopLeft(logsG));
        scene.Gauges.Lack(GaugeSteps.BottomRight(logsG));
        scene.World.ShowSection(scene.Select.Position(planksG), Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(cogG), Direction.South);
        scene.Gauges.Connect(GaugeSteps.TopRight(alloyG), GaugeSteps.BottomLeft(alloyG));
        scene.Gauges.Lack(GaugeSteps.TopRight(alloyG));
        scene.Idle(5);
        scene.Gauges.Connect(GaugeSteps.TopLeft(ironG), GaugeSteps.BottomRight(rawIronG));
        scene.Gauges.Lack(GaugeSteps.TopLeft(ironG));
        scene.Idle(5);
        scene.Gauges.Connect(GaugeSteps.BottomRight(planksG), GaugeSteps.BottomRight(logsG));
        scene.Gauges.Lack(GaugeSteps.BottomRight(planksG));
        scene.Idle(5);
        scene.Gauges.Connect(GaugeSteps.TopLeft(cogG), GaugeSteps.BottomRight(planksG));
        scene.Gauges.Connect(GaugeSteps.TopLeft(cogG), GaugeSteps.TopRight(alloyG));
        scene.Gauges.Lack(GaugeSteps.TopLeft(cogG));
    }

    internal static void Crafting(SceneBuilder scene)
    {
        scene.Title("factory_gauge_crafting");
        scene.ConfigureBasePlate(0, 0, 9);
        scene.ScaleSceneView(0.925f);
        scene.SetSceneOffsetY(-0.5f);
        scene.ShowBasePlate();

        Selection scaff = scene.Select.FromTo(3, 1, 5, 1, 1, 5);
        Selection board = scene.Select.FromTo(3, 2, 5, 1, 3, 5);
        GaugePlace pickG = GaugeSteps.BottomLeft(new BlockPos(1, 3, 4));
        GaugePlace stickG = GaugeSteps.TopLeft(new BlockPos(2, 2, 4));
        GaugePlace diaG = GaugeSteps.BottomRight(new BlockPos(3, 3, 4));

        var funnelToDelete = new BlockPos(1, 2, 1);
        scene.World.SetBlock(funnelToDelete, Named.VanillaBlock("air"), false);

        Selection belt1 = scene.Select.FromTo(0, 1, 1, 7, 1, 1);
        Selection belt2 = scene.Select.FromTo(7, 1, 7, 0, 1, 7);
        Selection repacker = scene.Select.FromTo(1, 2, 1, 4, 3, 1);
        Selection crafterBits = scene.Select.FromTo(6, 1, 3, 7, 1, 3);
        Selection crafter = scene.Select.FromTo(6, 1, 2, 6, 4, 4).Subtract(crafterBits);
        var pack = new BlockPos(6, 2, 1);
        Selection packS = scene.Select.Position(6, 2, 1);
        Selection cogs1 = scene.Select.FromTo(7, 1, 2, 8, 1, 2);
        Selection cogs2 = scene.Select.FromTo(7, 1, 6, 8, 1, 6);
        Selection largeCog1 = scene.Select.Position(9, 0, 2);
        Selection largeCog2 = scene.Select.Position(9, 0, 6);
        Selection barrel = scene.Select.FromTo(6, 1, 5, 6, 2, 5);
        Selection outPacker = scene.Select.FromTo(6, 1, 6, 6, 3, 6).Add(scene.Select.Position(5, 2, 6));
        Selection outFunnel = scene.Select.Position(6, 2, 7);

        scene.Idle(10);
        scene.World.ShowSection(scaff, Direction.North);
        scene.World.ShowSection(board, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(crafterBits, Direction.West);
        scene.World.ShowSection(largeCog1, Direction.UP);
        scene.World.ShowSection(cogs1, Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(crafter, Direction.Down);
        scene.Idle(15);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(6, 3, 3), Direction.West));
        scene.Idle(110);

        scene.Gauges.Disconnect(pickG);
        scene.Gauges.Rest(pickG);

        scene.World.ShowSection(scene.Select.Position(diaG.Pos), Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(stickG.Pos), Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(pickG.Pos), Direction.South);
        scene.Idle(15);
        scene.Gauges.Connect(pickG, diaG);
        scene.Idle(5);
        scene.Gauges.Connect(pickG, stickG);
        scene.Idle(5);

        Vector3d midl = Points.At(1.75, 3.25, 5);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(midl);
        scene.Idle(80);

        scene.Overlay.ShowControls(midl, PointFrom.Down, 120).Showing(SceneIcon.Grid);
        scene.Idle(7);
        var boundingBox = SceneBox.At(midl).Inflate(0.19, 0.19, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, pickG, boundingBox, 100);
        scene.Idle(10);
        scene.Overlay.ShowText(90)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(midl);
        scene.Idle(100);

        scene.World.ShowSection(belt1, Direction.South);
        scene.World.ShowSection(packS, Direction.Down);
        scene.Idle(30);

        scene.Overlay.ShowText(120)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(6, 2, 1), Direction.West));
        scene.Idle(130);
        scene.RotateCameraY(90);
        scene.Idle(40);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(6, 3, 4), Direction.East), PointFrom.Right, 120)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);

        scene.Processing.ConnectCrafters(new BlockPos(6, 4, 4), new BlockPos(6, 4, 3));
        scene.Processing.ConnectCrafters(new BlockPos(6, 4, 3), new BlockPos(6, 4, 2));
        scene.Processing.ConnectCrafters(new BlockPos(6, 4, 4), new BlockPos(6, 3, 4));
        scene.Processing.ConnectCrafters(new BlockPos(6, 4, 3), new BlockPos(6, 3, 3));
        scene.Processing.ConnectCrafters(new BlockPos(6, 4, 2), new BlockPos(6, 3, 2));
        scene.Processing.ConnectCrafters(new BlockPos(6, 3, 4), new BlockPos(6, 2, 4));
        scene.Processing.ConnectCrafters(new BlockPos(6, 3, 3), new BlockPos(6, 2, 3));
        scene.Processing.ConnectCrafters(new BlockPos(6, 3, 2), new BlockPos(6, 2, 2));
        for (int y = 0; y < 3; y++)
            for (int z = 0; z < 3; z++)
            scene.Effects.IndicateSuccess(new BlockPos(6, 2 + y, 2 + z));
        scene.Idle(20);

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(6, 2, 2, 6, 4, 4), 100)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(6, 3, 2), Direction.North));

        scene.Idle(100);
        scene.RotateCameraY(-90);
        scene.Idle(20);
        scene.World.ShowSection(scene.Select.Position(5, 2, 1), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(barrel, Direction.North);
        scene.Idle(20);

        scene.Overlay.ShowControls(midl, PointFrom.Down, 60).RightClick();
        scene.Idle(7);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, pickG, boundingBox, 100);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .PointAt(midl);

        scene.Idle(70);
        scene.Gauges.Lack(pickG);
        scene.Idle(10);
        ItemInstance box = PackageSteps.MakeBox();
        scene.World.CreateItemOnBelt(new BlockPos(0, 1, 1), Direction.West, box);
        scene.Idle(40);
        scene.World.RemoveItemsFromBelt(new BlockPos(5, 1, 1));
        scene.World.FlapFunnel(new BlockPos(5, 2, 1), false);
        scene.Packages.Unpack(pack, box);
        scene.RotateCameraY(-15);
        scene.Idle(15);

        scene.Processing.FillCrafter(new BlockPos(6, 4, 2), Named.VanillaItem("diamond"));
        scene.Processing.FillCrafter(new BlockPos(6, 4, 3), Named.VanillaItem("diamond"));
        scene.Processing.FillCrafter(new BlockPos(6, 4, 4), Named.VanillaItem("diamond"));
        scene.Processing.FillCrafter(new BlockPos(6, 3, 3), Named.VanillaItem("stick"));
        scene.Processing.FillCrafter(new BlockPos(6, 2, 3), Named.VanillaItem("stick"));
        scene.Processing.StartCrafters(new BlockPos(6, 3, 2));

        scene.Idle(60);
        scene.Overlay.ShowText(120)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(6, 3, 4), Direction.West));

        scene.Idle(120);

        scene.World.ShowSection(outPacker, Direction.North);
        scene.Idle(20);
        scene.RotateCameraY(15);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(6, 2, 6, 6, 3, 6));
        scene.Effects.IndicateRedstone(new BlockPos(6, 3, 6));
        scene.World.ShowSection(belt2, Direction.North);
        scene.World.ShowSection(outFunnel, Direction.Down);
        scene.World.ShowSection(largeCog2, Direction.UP);
        scene.World.ShowSection(cogs2, Direction.West);
        scene.World.RestoreBlocks(scene.Select.Position(funnelToDelete));
        scene.Idle(15);
        ItemInstance box2 = PackageSteps.MakeBox();
        scene.Packages.Pack(new BlockPos(6, 2, 6), box2);
        scene.Idle(20);
        scene.Packages.Clear(new BlockPos(6, 2, 6));
        scene.World.CreateItemOnBelt(new BlockPos(6, 1, 7), Direction.North, box2);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(6, 2, 6), Direction.West));

        scene.Idle(45);
        scene.Packages.HopOffBelt(new BlockPos(0, 1, 7), Direction.West, box2);
        scene.Idle(50);

        scene.World.ShowSection(repacker, Direction.Down);
        scene.Idle(20);

        scene.Overlay.ShowText(120)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 1), Direction.North));
        scene.Idle(120);
    }

    internal static void Links(SceneBuilder scene)
    {
        scene.Title("factory_gauge_links");
        scene.SetSceneOffsetY(-1.0f);
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();

        Selection scaff = scene.Select.FromTo(3, 1, 2, 1, 1, 2);
        Selection board = scene.Select.FromTo(3, 3, 2, 1, 2, 2);
        var link = new BlockPos(3, 2, 1);
        var display = new BlockPos(1, 2, 1);
        var gauge = new BlockPos(2, 3, 1);
        Selection linkS = scene.Select.Position(3, 2, 1);
        Selection displayS = scene.Select.Position(1, 2, 1);
        Selection gaugeS = scene.Select.Position(2, 3, 1);
        GaugePlace panel = GaugeSteps.TopLeft(gauge);

        scene.Gauges.Disconnect(panel);
        scene.Idle(10);
        scene.World.ShowSection(scaff, Direction.North);
        scene.World.ShowSection(board, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(gaugeS, Direction.South);
        scene.Idle(20);

        Vector3d midl = Points.At(2.75, 3.75, 2);
        var boundingBox = SceneBox.At(midl).Inflate(0.19, 0.19, 0);
        scene.Overlay.ShowControls(midl, PointFrom.Down, 60).Showing(SceneIcon.Add);
        scene.Idle(7);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, gauge, boundingBox, 100);
        scene.Idle(10);
        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(midl);
        scene.Idle(50);

        scene.World.ShowSection(linkS, Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(displayS, Direction.South);

        scene.Idle(30);
        scene.Overlay.ShowControls(Points.At(4, 2.5, 2), PointFrom.Right, 60).RightClick();

        scene.Idle(7);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, link,
            boundingBox.Move(0.75, -1.25, 0).Inflate(0.15, 0.25, 0), 40);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, gauge, boundingBox, 40);

        scene.Gauges.Connect(panel, GaugeSteps.TopRight(link));
        scene.Gauges.Bend(panel, GaugeSteps.TopRight(link), 0);
        scene.Idle(20);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(midl + Points.At(0.5, -1.5, 0));
        scene.Idle(80);

        scene.Gauges.Satisfy(panel);
        scene.World.ToggleRedstonePower(scene.Select.Position(3, 2, 1));
        scene.Effects.IndicateRedstone(new BlockPos(3, 2, 1));
        scene.Idle(40);

        scene.Overlay.ShowText(120)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(midl);
        scene.Idle(130);

        scene.World.ToggleRedstonePower(scene.Select.Position(3, 2, 1));
        scene.Gauges.Lack(panel);

        scene.Idle(30);
        scene.Overlay.ShowControls(Points.At(4, 2.5, 2), PointFrom.Right, 60)
            .WithItem(Named.Item("wrench"))
            .RightClick();
        scene.Idle(7);
        scene.World.CycleProperty(new BlockPos(3, 2, 1), "receiver");
        scene.Idle(30);

        scene.World.ToggleRedstonePower(scene.Select.Position(3, 2, 1));
        scene.Effects.IndicateRedstone(new BlockPos(3, 2, 1));
        scene.Gauges.Pause(panel);
        scene.Idle(30);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(midl);
        scene.Idle(130);

        scene.Gauges.Connect(panel, GaugeSteps.TopLeft(display));
        scene.Gauges.Bend(panel, GaugeSteps.TopLeft(display), 2);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.At(1, 3, 1));
        scene.Idle(100);
    }
}

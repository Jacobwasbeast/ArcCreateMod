using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Logistics;

internal static class TableClothScenes
{
    internal static void TableCloth(SceneBuilder scene)
    {
        scene.Title("table_cloth");
        scene.ConfigureBasePlate(0, 0, 7);
        scene.ScaleSceneView(0.925f);
        scene.SetSceneOffsetY(-0.5f);
        scene.ShowBasePlate();

        Selection initialCloth = scene.Select.FromTo(3, 1, 3, 3, 2, 3);
        Selection scaff1 = scene.Select.Position(5, 1, 1);
        Selection cloth1 = scene.Select.Position(5, 2, 1);
        Selection vault = scene.Select.FromTo(4, 1, 4, 3, 3, 5);
        Selection packScaff = scene.Select.Position(2, 1, 4);
        var pack = new BlockPos(2, 2, 4);
        Selection packager = scene.Select.Position(2, 2, 4);
        var link = new BlockPos(2, 3, 4);
        Selection linkS = scene.Select.Position(2, 3, 4);
        Selection funnel = scene.Select.Position(1, 2, 4);
        Selection belt = scene.Select.FromTo(1, 1, 5, 1, 1, 0);
        Selection largeCog = scene.Select.Position(2, 0, 7);
        Selection cogs = scene.Select.FromTo(2, 1, 5, 2, 1, 6);
        Selection ticker = scene.Select.Position(3, 1, 1);
        Selection seat = scene.Select.Position(3, 1, 2);

        scene.Idle(10);

        scene.World.ShowSection(initialCloth, Direction.Down);
        scene.Idle(15);

        ItemInstance grass = Named.VanillaItem("oak_log");
        scene.Overlay.ShowControls(Points.CenterOf(3, 2, 3), PointFrom.Down, 50)
            .RightClick()
            .WithItem(grass);

        scene.Idle(7);
        scene.Effects.IndicateSuccess(new BlockPos(3, 2, 3));
        scene.Packages.Lay(new BlockPos(3, 2, 3), grass);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(3, 1, 3))
            .PlaceNearTarget();
        scene.Idle(70);

        scene.Effects.IndicateSuccess(new BlockPos(3, 2, 3));
        scene.Packages.OpenShop(new BlockPos(3, 2, 3), grass, Named.VanillaItem("diamond"));

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.At(3, 1.75, 3))
            .PlaceNearTarget();
        scene.Idle(110);

        scene.World.HideSection(initialCloth, Direction.UP);
        scene.Idle(20);
        scene.World.ShowSection(vault, Direction.North);
        scene.World.ShowSection(packScaff, Direction.North);
        scene.Idle(10);
        scene.World.ShowSection(packager, Direction.East);
        scene.Idle(10);
        scene.World.ShowSection(linkS, Direction.Down);

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(3, 2, 4, 4, 3, 5), 100)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PointAt(Points.At(2, 3, 4))
            .PlaceNearTarget();
        scene.Idle(110);

        ItemInstance tickerItem = Named.Item("stock_ticker");
        scene.Overlay.ShowControls(Points.CenterOf(2, 3, 4), PointFrom.Down, 80)
            .RightClick()
            .WithItem(tickerItem);
        scene.Idle(5);

        var bb1 = SceneBox.Of(link);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, link, bb1.Deflate(0.45), 10);
        scene.Idle(1);
        bb1 = bb1.Deflate(1 / 16.0f).Contract(0, 8 / 16.0f, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, link, bb1, 50);
        scene.Idle(26);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PointAt(Points.CenterOf(link))
            .PlaceNearTarget();
        scene.Idle(70);

        scene.World.ShowSection(ticker, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(seat, Direction.North);
        scene.Idle(10);
        scene.Special.CreateBirb(Points.CenterOf(new BlockPos(3, 1, 2)), ParrotPose.FacePointOfInterest);
        scene.Idle(20);

        scene.Overlay.ShowText(90)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.At(2.5, 2.75, 1.5))
            .PlaceNearTarget();
        scene.Idle(100);

        ItemInstance logItem1 = Named.VanillaItem("oak_log");
        ItemInstance logItem2 = Named.VanillaItem("birch_log");
        scene.Overlay.ShowControls(Points.At(5, 3.5, 4), PointFrom.Right, 80).WithItem(logItem1);
        scene.Overlay.ShowControls(Points.At(5, 2, 4), PointFrom.Right, 80).WithItem(logItem2);
        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.At(4, 3, 4))
            .PlaceNearTarget();
        scene.Idle(80);

        ItemInstance clothItem = Named.Item("light_gray_table_cloth");
        scene.Overlay.ShowControls(Points.At(3, 3, 1.75), PointFrom.Down, 120)
            .RightClick()
            .WithItem(clothItem);
        scene.Idle(30);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.At(2.5, 2.75, 1.5))
            .PlaceNearTarget();
        scene.Idle(100);

        scene.Packages.OpenShop(new BlockPos(5, 2, 1), logItem1, ItemInstance.Empty);

        scene.World.ShowSection(scaff1, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(cloth1, Direction.Down);
        scene.Idle(20);

        ItemInstance diamondItem = Named.VanillaItem("diamond");
        Vector3d filterSlot = Points.At(5.25, 1.825, 1);
        scene.Overlay.ShowControls(filterSlot, PointFrom.Down, 120)
            .RightClick()
            .WithItem(diamondItem);
        scene.Idle(5);
        scene.Machines.SetFilter(new BlockPos(5, 2, 1), diamondItem);
        scene.Idle(15);

        scene.Overlay.ShowText(90)
            .Text()
            .AttachKeyFrame()
            .PointAt(filterSlot)
            .PlaceNearTarget();
        scene.Idle(120);

        scene.Overlay.ShowControls(Points.CenterOf(new BlockPos(5, 2, 1)), PointFrom.Down, 90).RightClick();
        scene.Idle(10);

        scene.Overlay.ShowText(90)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.At(5, 2, 1.5))
            .PlaceNearTarget();
        scene.Idle(100);

        ItemInstance listItem = Named.Item("shopping_list");
        scene.Overlay.ShowControls(Points.At(3, 3, 1.75), PointFrom.Down, 90)
            .RightClick()
            .WithItem(listItem);
        scene.Idle(5);
        scene.Effects.IndicateSuccess(new BlockPos(3, 1, 1));
        scene.Packages.Signal(link);
        ItemInstance box = PackageSteps.MakeBox();
        scene.Packages.Pack(pack, box);
        scene.Idle(30);

        scene.Overlay.ShowText(120)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.At(2.5, 2.5, 4))
            .PlaceNearTarget();
        scene.Idle(100);

        scene.World.ShowSection(largeCog, Direction.UP);
        scene.Idle(3);
        scene.World.ShowSection(cogs, Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(belt, Direction.East);
        scene.Idle(5);
        scene.World.ShowSection(funnel, Direction.Down);
        scene.Idle(15);
        scene.World.CreateItemOnBelt(new BlockPos(1, 1, 4), Direction.East, box);
        scene.Packages.Clear(pack);
        scene.Idle(45);

        scene.Overlay.ShowText(90)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.At(1, 2.5, 1.5))
            .PlaceNearTarget();
        scene.Idle(100);

        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(3, 1, 1)), PointFrom.Down, 100)
            .RightClick()
            .WithItem(diamondItem);
        scene.Idle(10);

        scene.Overlay.ShowText(90)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.CenterOf(new BlockPos(3, 1, 1)))
            .PlaceNearTarget();
        scene.Idle(100);
    }
}

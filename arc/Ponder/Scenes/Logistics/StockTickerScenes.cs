using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Logistics;

internal static class StockTickerScenes
{
    internal static void StockTicker(SceneBuilder scene)
    {
        scene.Title("stock_ticker");
        scene.ConfigureBasePlate(0, 0, 7);
        scene.ScaleSceneView(0.925f);
        scene.SetSceneOffsetY(-0.5f);
        scene.ShowBasePlate();

        var link1 = new BlockPos(3, 3, 5);
        var link2 = new BlockPos(5, 3, 5);
        var pack1 = new BlockPos(3, 2, 5);
        var pack2 = new BlockPos(5, 2, 5);
        var fun1 = new BlockPos(3, 2, 4);
        var fun2 = new BlockPos(5, 2, 4);
        Selection link1S = scene.Select.Position(link1);
        Selection link2S = scene.Select.Position(link2);
        Selection pack1S = scene.Select.Position(pack1);
        Selection pack2S = scene.Select.Position(pack2);
        Selection fun1S = scene.Select.Position(fun1);
        Selection fun2S = scene.Select.Position(fun2);
        Selection vault = scene.Select.FromTo(4, 1, 6, 5, 3, 6);
        Selection chest = scene.Select.FromTo(3, 1, 6, 3, 2, 6);
        Selection scaff2 = scene.Select.Position(5, 1, 5);
        Selection scaff1 = scene.Select.Position(3, 1, 5);
        Selection belt1 = scene.Select.FromTo(6, 1, 4, 2, 1, 4);
        Selection cog1 = scene.Select.Position(6, 1, 3);
        Selection largeCog1 = scene.Select.Position(7, 0, 3);
        Selection cog2 = scene.Select.Position(2, 1, 6);
        Selection largeCog2 = scene.Select.Position(2, 0, 7);
        Selection belt2 = scene.Select.FromTo(1, 1, 6, 1, 1, 1);
        Selection trapdoor = scene.Select.Position(1, 1, 0);
        Selection cannon = scene.Select.Position(2, 1, 3);
        var ticker = new BlockPos(3, 1, 1);
        Selection tickerS = scene.Select.Position(3, 1, 1);
        Selection seat = scene.Select.Position(4, 1, 1);

        scene.Idle(10);

        SectionElement linkL = scene.World.ShowIndependentSection(link1S, Direction.Down);
        scene.World.MoveSection(linkL, Points.At(0, -2, 0), 0);
        scene.Idle(15);

        ItemInstance linkItem = Named.Item("stock_ticker");
        scene.Overlay.ShowControls(Points.TopOf(link1.Below(2)), PointFrom.Down, 50)
            .RightClick()
            .WithItem(linkItem);
        scene.Idle(5);

        var bb1 = SceneBox.Of(link1.Below(2));
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, link1, bb1.Deflate(0.45), 10);
        scene.Idle(1);
        bb1 = bb1.Deflate(1 / 16.0f).Contract(0, 8 / 16.0f, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, link1, bb1, 50);
        scene.Idle(26);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(link1.Below(2)));

        scene.Idle(40);

        scene.World.ShowSection(tickerS, Direction.Down);
        scene.Idle(20);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, ticker, SceneBox.Of(ticker), 40);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, link1, bb1, 40);
        scene.Overlay.ShowLine(Palette.Green, Points.CenterOf(ticker) - Points.At(0, 1 / 4.0f, 0),
            Points.CenterOf(link1.Below(2)) - Points.At(0, 1 / 4.0f, 0), 40);
        scene.Idle(60);

        scene.World.CycleProperty(pack1, "linked");
        scene.World.CycleProperty(pack2, "linked");

        scene.World.MoveSection(linkL, Points.At(0, 2.25, 0), 15);
        scene.Idle(5);
        scene.World.ShowSection(scaff1, Direction.North);
        scene.World.ShowSection(scaff2, Direction.North);
        scene.Idle(8);
        scene.World.ShowSection(pack1S, Direction.North);
        scene.Idle(2);
        scene.World.ShowSection(pack2S, Direction.North);
        scene.World.ShowSection(link2S, Direction.Down);
        scene.Idle(2);
        scene.World.MoveSection(linkL, Points.At(0, -0.25, 0), 10);
        scene.Idle(10);
        scene.World.CycleProperty(pack1, "linked");
        scene.World.CycleProperty(pack2, "linked");
        scene.Effects.IndicateSuccess(pack1);
        scene.Effects.IndicateSuccess(pack2);
        scene.Idle(15);
        scene.World.ShowSection(chest, Direction.North);
        scene.Idle(2);
        scene.World.ShowSection(vault, Direction.North);
        scene.Idle(10);

        scene.Overlay.ShowOutline(Palette.Blue, link1, scene.Select.Position(3, 2, 6), 120);
        scene.Overlay.ShowOutline(Palette.Blue, link2, scene.Select.FromTo(4, 2, 6, 5, 3, 6), 120);
        scene.Idle(30);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 5), Direction.West));
        scene.Idle(110);

        scene.Overlay.ShowOutline(Palette.Blue, ticker, tickerS, 40);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(ticker));
        scene.Idle(90);

        scene.World.ShowSection(seat, Direction.West);
        scene.Idle(10);
        scene.Special.CreateBirb(Points.CenterOf(ticker.East()), ParrotPose.FacePointOfInterest);

        Vector3d keeper = Points.BlockSurface(ticker.East(), Direction.West) + Points.At(0, 0.5, 0);
        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(keeper);
        scene.Idle(90);

        scene.Overlay.ShowControls(Points.TopOf(ticker.East()), PointFrom.Down, 50).RightClick();
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(keeper);
        scene.Idle(60);

        scene.Effects.IndicateSuccess(ticker);
        scene.Idle(5);
        scene.Packages.Signal(link1);
        ItemInstance box1 = PackageSteps.MakeBox();
        ItemInstance box2 = PackageSteps.MakeBox();
        scene.Packages.Pack(pack1, box1);
        scene.Idle(3);
        scene.Packages.Signal(link2);
        scene.Packages.Pack(pack2, box2);
        scene.Idle(30);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(new BlockPos(3, 2, 5)));
        scene.Idle(80);

        scene.World.ShowSection(largeCog1, Direction.UP);
        scene.World.ShowSection(largeCog2, Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(cog1, Direction.Down);
        scene.World.ShowSection(cog2, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(belt1, Direction.Down);
        scene.World.ShowSection(belt2, Direction.East);
        scene.Idle(10);
        scene.World.ShowSection(trapdoor, Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(fun1S, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(fun2S, Direction.Down);
        scene.Idle(10);

        scene.World.CreateItemOnBelt(new BlockPos(3, 1, 4), Direction.South, box1);
        scene.Packages.Clear(pack1);
        scene.Idle(5);
        scene.World.CreateItemOnBelt(new BlockPos(5, 1, 4), Direction.South, box2);
        scene.Packages.Clear(pack2);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(new BlockPos(1, 1, 3)));
        scene.Idle(110);

        scene.World.HideSection(largeCog2, Direction.Down);
        scene.World.HideSection(largeCog1, Direction.Down);
        scene.Idle(2);
        scene.World.HideSection(belt1, Direction.North);
        scene.World.HideSection(belt2, Direction.West);
        scene.World.HideSection(cog2, Direction.West);
        scene.World.HideSection(cog1, Direction.North);
        scene.World.HideSection(trapdoor, Direction.West);
        scene.World.HideSection(fun1S, Direction.North);
        scene.World.HideSection(fun2S, Direction.North);
        scene.Idle(30);

        ItemInstance filterItem = Named.Item("attribute_filter");
        scene.Overlay.ShowControls(Points.TopOf(ticker), PointFrom.Down, 100)
            .RightClick()
            .WithItem(filterItem);
        scene.Idle(10);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(ticker));
        scene.Idle(110);

        scene.Overlay.ShowText(80)
            .Text()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(ticker));
        scene.Idle(100);

        scene.World.ShowSection(cannon, Direction.Down);

        scene.Overlay.ShowText(80)
            .Text()
            .ColorCode(Palette.Blue)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(new BlockPos(2, 1, 3)));
        scene.Idle(100);

        ItemInstance clipboardItem = Named.Item("clipboard");
        scene.Overlay.ShowControls(keeper, PointFrom.Down, 100)
            .RightClick()
            .WithItem(clipboardItem);
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .Text()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(keeper);
        scene.Idle(50);
    }

    internal static void StockTickerAddress(SceneBuilder scene)
    {
        scene.Title("stock_ticker_address");
        scene.ConfigureBasePlate(0, 0, 9);
        scene.ScaleSceneView(0.875f);
        scene.SetSceneOffsetY(-1);
        scene.ShowBasePlate();

        Selection vault = scene.Select.FromTo(6, 1, 6, 8, 3, 8);
        var pack = new BlockPos(7, 2, 5);
        var link = new BlockPos(7, 3, 5);
        Selection belt1 = scene.Select.FromTo(8, 1, 4, 2, 1, 4).Add(scene.Select.Position(4, 2, 4));
        Selection belt2 = scene.Select.FromTo(4, 1, 0, 3, 1, 3);
        Selection largeCog = scene.Select.Position(2, 0, 9);
        Selection cog = scene.Select.FromTo(3, 1, 5, 3, 1, 9);
        Selection frog = scene.Select.Position(7, 1, 1);
        Selection postBox = scene.Select.FromTo(6, 1, 2, 6, 2, 2);
        var seat = new BlockPos(1, 1, 6);
        Selection tickerS = scene.Select.FromTo(2, 1, 6, 2, 2, 6);
        var ticker = new BlockPos(2, 2, 6);
        Selection funnel = scene.Select.Position(7, 2, 4);
        Selection linkAndPackager = scene.Select.FromTo(7, 1, 5, 7, 3, 5);
        Selection seatS = scene.Select.Position(1, 1, 6);

        scene.Idle(10);
        scene.World.ShowSection(vault, Direction.Down);
        scene.World.ShowSection(linkAndPackager, Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(tickerS, Direction.Down);
        scene.World.ShowSection(seatS, Direction.East);
        scene.Idle(10);
        scene.Special.CreateBirb(Points.CenterOf(seat), ParrotPose.FacePointOfInterest);

        scene.Idle(20);

        scene.Overlay.ShowText(90)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(ticker));
        scene.Idle(100);

        scene.Effects.IndicateSuccess(ticker);
        scene.Packages.Signal(link);

        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Green)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(ticker));

        scene.Idle(10);
        ItemInstance box1 = PackageSteps.MakeAddressed("Workshop");
        scene.Packages.Pack(pack, box1);
        scene.Idle(50);
        scene.Overlay.ShowText(90)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(pack, Direction.West));
        scene.Idle(50);

        scene.World.ShowSection(belt1, Direction.West);
        scene.World.ShowSection(cog, Direction.West);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(belt2, Direction.South);
        scene.Idle(45);
        scene.RotateCameraY(-15);
        scene.Idle(15);

        scene.Overlay.ShowControls(Points.At(4, 2.825, 4.5), PointFrom.Down, 60).WithItem(Named.Item("package_filter"));
        scene.Idle(10);
        scene.Overlay.ShowFilterSlotInput(Points.At(4.1, 2.825, 4.5), 50);
        scene.Idle(30);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.At(4, 2.825, 4.5));
        scene.Idle(60);
        scene.World.ShowSection(funnel, Direction.Down);
        scene.Idle(15);

        scene.World.CreateItemOnBelt(new BlockPos(7, 1, 4), Direction.South, box1);
        scene.Packages.Clear(pack);
        scene.Idle(15);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 32.0f);
        scene.Idle(10);

        scene.Overlay.ShowText(50)
            .Text()
            .ColorCode(Palette.Output)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(6, 2, 4), Direction.West));
        scene.Overlay.ShowText(50)
            .ColorCode(Palette.Blue)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.At(4, 2.825, 4.5));
        scene.Idle(60);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 32.0f);

        scene.Idle(60);
        scene.Packages.HopOffBelt(new BlockPos(2, 1, 4), Direction.West, box1);
        scene.Idle(40);

        scene.Effects.IndicateSuccess(ticker);
        scene.Packages.Signal(link);

        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Green)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(ticker));

        scene.Idle(10);
        ItemInstance box2 = PackageSteps.MakeAddressed("Factory");
        scene.Packages.Pack(pack, box2);
        scene.Idle(20);

        scene.World.CreateItemOnBelt(new BlockPos(7, 1, 4), Direction.South, box2);
        scene.Packages.Clear(pack);
        scene.Idle(15);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 32.0f);
        scene.Idle(10);

        scene.Overlay.ShowText(30)
            .Text()
            .ColorCode(Palette.Output)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(6, 2, 4), Direction.West));
        scene.Overlay.ShowText(30)
            .ColorCode(Palette.Blue)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.At(4, 2.825, 4.5));
        scene.Idle(40);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 32.0f);

        scene.Idle(90);
        scene.Packages.HopOffBelt(new BlockPos(4, 1, 0), Direction.North, box2);
        scene.Idle(5);
        scene.World.HideSection(belt1, Direction.West);
        scene.World.HideSection(cog, Direction.West);
        scene.World.HideSection(largeCog, Direction.Down);
        scene.World.HideSection(funnel, Direction.UP);
        scene.Idle(5);
        scene.World.HideSection(belt2, Direction.North);
        scene.RotateCameraY(15);
        scene.Idle(15);

        SectionElement extrasL = scene.World.ShowIndependentSection(postBox, Direction.Down);
        scene.World.MoveSection(extrasL, Points.At(-3, 0, 2), 0);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(frog, Direction.Down, extrasL);
        scene.Idle(20);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 4), Direction.North));
        scene.Idle(110);

        scene.Overlay.ShowText(80)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 4), Direction.North));
        scene.Idle(90);
    }
}

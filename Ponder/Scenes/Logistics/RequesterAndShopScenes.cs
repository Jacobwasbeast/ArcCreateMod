using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Logistics;

internal static class RequesterAndShopScenes
{
    internal static void Requester(SceneBuilder scene)
    {
        scene.Title("redstone_requester");
        scene.ConfigureBasePlate(0, 0, 7);
        scene.ShowBasePlate();

        Selection vault = scene.Select.FromTo(4, 1, 3, 5, 2, 5);
        Selection packS = scene.Select.FromTo(3, 1, 4, 3, 2, 4);
        var pack = new BlockPos(3, 2, 4);
        var link = new BlockPos(3, 3, 4);
        Selection linkS = scene.Select.Position(3, 3, 4);
        Selection funnel = scene.Select.Position(2, 2, 4);
        Selection belt = scene.Select.FromTo(2, 1, 5, 2, 1, 2);
        Selection cogs = scene.Select.FromTo(3, 1, 6, 3, 1, 5);
        Selection largeCog = scene.Select.Position(3, 0, 7);
        var req = new BlockPos(3, 1, 1);
        Selection reqS = scene.Select.Position(3, 1, 1);
        Selection buttonAndRedstone = scene.Select.FromTo(1, 1, 1, 2, 1, 1);
        Selection ticker = scene.Select.FromTo(3, 1, 0, 4, 1, 0);

        scene.Idle(10);

        SectionElement linkL = scene.World.ShowIndependentSection(linkS, Direction.Down);
        scene.World.MoveSection(linkL, Points.At(0, -2, 0), 0);
        scene.Idle(15);

        ItemInstance linkItem = Named.Item("redstone_requester");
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

        scene.Idle(40);

        scene.World.ShowSection(reqS, Direction.Down);
        scene.Idle(20);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, ticker, SceneBox.Of(req), 40);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, link, bb1, 40);
        scene.Overlay.ShowLine(Palette.Green, Points.CenterOf(req) - Points.At(0, 1 / 4.0f, 0),
            Points.CenterOf(link.Below(2)) - Points.At(0, 1 / 4.0f, 0), 40);
        scene.Idle(60);

        scene.World.CycleProperty(pack, "linked");

        scene.World.MoveSection(linkL, Points.At(0, 2.25, 0), 10);
        scene.Idle(8);
        scene.World.ShowSection(packS, Direction.North);
        scene.Idle(3);
        scene.World.MoveSection(linkL, Points.At(0, -0.25, 0), 10);
        scene.Idle(10);
        scene.World.CycleProperty(pack, "linked");
        scene.Effects.IndicateSuccess(pack);
        scene.Idle(5);
        scene.World.ShowSection(vault, Direction.West);
        scene.Idle(30);

        scene.Overlay.ShowText(110)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(req, Direction.West));
        scene.Idle(120);

        scene.Overlay.ShowControls(Points.TopOf(req), PointFrom.Down, 80).RightClick();
        scene.Idle(10);

        scene.Overlay.ShowOutlineWithText(reqS, 80)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(req, Direction.West));

        scene.Idle(90);
        scene.World.ShowSection(buttonAndRedstone, Direction.East);
        scene.Idle(5);
        scene.World.ShowSection(belt, Direction.East);
        scene.World.ShowSection(cogs, Direction.North);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.World.ShowSection(funnel, Direction.Down);
        scene.Idle(30);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 1, 3, 1, 1));
        scene.Effects.IndicateRedstone(new BlockPos(1, 1, 1));
        scene.Packages.Signal(req);
        scene.Idle(5);
        ItemInstance box = PackageSteps.MakeBox();
        scene.Packages.Pack(pack, box);
        scene.Packages.Signal(link);
        scene.Idle(20);

        scene.Packages.Clear(pack);
        scene.World.CreateItemOnBelt(new BlockPos(2, 1, 4), Direction.East, box);
        scene.Idle(15);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 1, 3, 1, 1));

        scene.Overlay.ShowText(120)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 4), Direction.West));
        scene.Idle(60);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 1, 3, 1, 1));
        scene.Effects.IndicateRedstone(new BlockPos(1, 1, 1));
        scene.Packages.Signal(req);
        scene.Idle(5);
        ItemInstance box2 = box.Copy();
        scene.Packages.Pack(pack, box2);
        scene.Packages.Signal(link);
        scene.Idle(20);

        scene.Packages.Clear(pack);
        scene.World.CreateItemOnBelt(new BlockPos(2, 1, 4), Direction.East, box2);
        scene.Idle(15);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 1, 3, 1, 1));
        scene.Idle(60);

        scene.World.HideSection(reqS, Direction.UP);
        scene.World.HideSection(buttonAndRedstone, Direction.West);
        scene.Idle(15);
        SectionElement tickerL = scene.World.ShowIndependentSection(ticker, Direction.Down);
        scene.World.MoveSection(tickerL, Points.At(0, 0, 1), 0);
        scene.Idle(5);
        scene.Special.CreateBirb(Points.CenterOf(new BlockPos(4, 1, 1)), ParrotPose.FacePointOfInterest);
        scene.Idle(20);

        Vector3d keeper = Points.BlockSurface(new BlockPos(4, 1, 1), Direction.West) + Points.At(0, 0.5, 0);
        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(4, 1, 1)), PointFrom.Down, 50)
            .RightClick()
            .WithItem(linkItem);
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(keeper);
        scene.Idle(90);

        scene.Overlay.ShowText(100)
            .Text()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(keeper);
        scene.Idle(90);
    }
}

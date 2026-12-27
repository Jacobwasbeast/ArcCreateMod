using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Logistics;

internal static class StockLinkScenes
{
    internal static void StockLink(SceneBuilder scene)
    {
        scene.Title("stock_link");
        scene.ConfigureBasePlate(0, 0, 7);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        Selection vault = scene.Select.FromTo(4, 1, 4, 5, 2, 5);
        Selection chest = scene.Select.FromTo(2, 1, 4, 2, 1, 5);
        var packager1 = new BlockPos(4, 1, 3);
        var packager2 = new BlockPos(2, 1, 3);
        var link1 = new BlockPos(4, 2, 3);
        var link2 = new BlockPos(2, 2, 3);
        var lever = new BlockPos(1, 2, 2);
        var analog = new BlockPos(1, 2, 3);
        Selection casing = scene.Select.Position(1, 1, 3);
        Selection requester = scene.Select.FromTo(5, 1, 1, 4, 1, 1);
        var seat = new BlockPos(5, 1, 1);
        var ticker = new BlockPos(4, 1, 1);
        Selection packager1S = scene.Select.Position(packager1);
        Selection packager2S = scene.Select.Position(packager2);
        Selection link1S = scene.Select.Position(link1);
        Selection link2S = scene.Select.Position(link2);

        scene.Idle(10);
        SectionElement linkL = scene.World.ShowIndependentSection(link2S, Direction.Down);
        scene.World.MoveSection(linkL, Points.At(0, -1, 0), 0);
        scene.Idle(25);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.CenterOf(link2.Below()))
            .PlaceNearTarget();
        scene.Idle(80);

        ItemInstance linkItem = Named.Item("stock_link");
        scene.Overlay.ShowControls(Points.TopOf(link2.Below()), PointFrom.Down, 50)
            .RightClick()
            .WithItem(linkItem);
        scene.Idle(5);

        var bb1 = SceneBox.Of(link2.Below());
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, link2, bb1.Deflate(0.45), 10);
        scene.Idle(1);
        bb1 = bb1.Deflate(1 / 16.0f).Contract(0, 8 / 16.0f, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Blue, link2, bb1, 50);
        scene.Idle(26);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(link2.Below()));

        scene.Idle(40);

        scene.World.ShowSectionAndMerge(link1S, Direction.Down, linkL);
        scene.Idle(20);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, link1, bb1.Move(Points.At(2, 0, 0)), 40);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, link2, bb1, 40);
        scene.Overlay.ShowLine(Palette.Green, Points.CenterOf(link1.Below()) - Points.At(0, 1 / 4.0f, 0),
            Points.CenterOf(link2.Below()) - Points.At(0, 1 / 4.0f, 0), 40);
        scene.Idle(60);

        scene.World.CycleProperty(packager1, "linked");
        scene.World.CycleProperty(packager2, "linked");

        scene.World.MoveSection(linkL, Points.At(0, 1.25, 0), 15);
        scene.Idle(10);
        scene.World.ShowSection(packager1S, Direction.North);
        scene.Idle(2);
        scene.World.ShowSection(packager2S, Direction.North);
        scene.Idle(5);
        scene.World.MoveSection(linkL, Points.At(0, -0.25, 0), 10);
        scene.Idle(10);
        scene.World.CycleProperty(packager1, "linked");
        scene.World.CycleProperty(packager2, "linked");
        scene.Effects.IndicateSuccess(packager1);
        scene.Effects.IndicateSuccess(packager2);
        scene.Idle(40);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.At(2, 1.5, 3));
        scene.Idle(40);

        scene.World.ShowSection(chest, Direction.North);
        scene.Idle(5);
        scene.World.ShowSection(vault, Direction.North);
        scene.Idle(20);

        scene.Overlay.ShowOutline(Palette.Blue, link1, chest, 120);
        scene.Overlay.ShowOutline(Palette.Blue, link2, vault, 120);
        scene.Idle(30);

        scene.World.ShowSection(requester, Direction.Down);
        scene.Idle(3);
        scene.Special.CreateBirb(Points.CenterOf(seat), ParrotPose.FacePointOfInterest);
        scene.Idle(20);

        scene.Overlay.ShowOutline(Palette.Blue, seat, scene.Select.Position(4, 1, 1), 100);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(new BlockPos(4, 1, 1)));
        scene.Idle(110);

        scene.Effects.IndicateSuccess(ticker);
        scene.Idle(5);
        scene.Packages.Signal(link1);
        scene.Packages.Pack(packager1, PackageSteps.MakeBox());
        scene.Idle(3);
        scene.Packages.Signal(link2);
        scene.Packages.Pack(packager2, PackageSteps.MakeBox());
        scene.Idle(30);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.At(2, 1.5, 3));
        scene.Idle(120);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(new BlockPos(2, 2, 3)));
        scene.Idle(110);

        scene.World.ShowSection(casing, Direction.East);
        scene.Idle(10);
        SectionElement leverL = scene.World.ShowIndependentSection(scene.Select.Position(lever), Direction.Down);
        scene.World.MoveSection(leverL, Points.At(0, 0, 1), 0);
        scene.Idle(20);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 2, 2, 2, 2, 3));
        scene.Effects.IndicateRedstone(link2.West());
        scene.Idle(10);
        scene.Overlay.ShowControls(Points.CenterOf(link2), PointFrom.Down, 40).WithItem(Named.VanillaItem("barrier"));

        scene.Idle(20);
        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(new BlockPos(2, 2, 3)) + Points.At(-0.25, 0, 0));
        scene.Idle(70);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 2, 2, 2, 2, 3));
        scene.Idle(10);
        scene.World.HideIndependentSection(leverL, Direction.South);

        scene.Idle(10);
        Selection leverSelection = scene.Select.Position(analog);
        scene.World.ShowSection(leverSelection, Direction.Down);

        scene.Idle(20);
        scene.Effects.IndicateRedstone(analog);
        scene.World.ToggleRedstonePower(scene.Select.Position(2, 2, 3));
        for (int i = 0; i < 10; i++)
        {
            int state = i + 1;
            scene.Machines.SetLever(leverSelection, state);
            scene.Idle(2);
        }
        scene.Idle(20);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(new BlockPos(2, 2, 3)) + Points.At(-0.25, 0, 0));
        scene.Idle(80);
    }
}

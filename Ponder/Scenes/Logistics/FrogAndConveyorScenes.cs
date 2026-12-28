using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Logistics;

internal static class FrogAndConveyorScenes
{
    internal static void Conveyor(SceneBuilder scene)
    {
        scene.Title("chain_conveyor");
        scene.ConfigureBasePlate(0, 0, 9);
        scene.ScaleSceneView(0.75f);
        scene.SetSceneOffsetY(-1);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        Selection pole = scene.Select.FromTo(1, 1, 6, 1, 3, 6);
        Selection cogs = scene.Select.Position(8, 1, 2);
        Selection cogs2 = scene.Select.FromTo(7, 1, 1, 7, 3, 1);

        var conv1 = new BlockPos(7, 4, 1);
        var conv2 = new BlockPos(1, 4, 7);
        var conv3 = new BlockPos(1, 2, 4);
        var conv4 = new BlockPos(7, 4, 7);

        scene.Packages.ShowChain(conv1, conv2, false);
        scene.Packages.ShowChain(conv1, conv3, false);
        scene.Packages.ShowChain(conv1, conv4, false);

        Selection pole3 = scene.Select.Position(1, 1, 4);
        Selection pole4 = scene.Select.FromTo(7, 1, 7, 7, 3, 7);
        Selection cogsBelow = scene.Select.FromTo(1, 2, 7, 1, 3, 7);
        Selection cogsAbove = scene.Select.Position(1, 5, 7);

        Selection conv1S = scene.Select.Position(conv1);
        Selection conv2S = scene.Select.Position(conv2);
        Selection conv3S = scene.Select.Position(conv3);
        Selection conv4S = scene.Select.Position(conv4);

        scene.World.SetKineticSpeed(conv2S, 0);

        scene.Idle(5);
        scene.World.ShowSection(cogs, Direction.East);
        scene.Idle(5);
        scene.World.ShowSection(cogs2, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(conv1S, Direction.Down);
        SectionElement poleE = scene.World.ShowIndependentSection(pole, Direction.Down);
        scene.World.MoveSection(poleE, Points.At(0, 0, 1), 0);
        scene.Idle(5);
        scene.World.ShowSection(conv2S, Direction.Down);
        scene.Idle(20);

        ItemInstance chainItem = Named.VanillaItem("chain");
        scene.Overlay.ShowControls(Points.TopOf(conv1), PointFrom.Down, 117)
            .RightClick()
            .WithItem(chainItem);

        Vector3d c1 = Points.CenterOf(conv1);
        var bb1 = SceneBox.At(c1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, conv1, bb1, 10);
        scene.Idle(1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, conv1, bb1.Inflate(1, 0.5, 1), 117);
        scene.Idle(16);

        scene.Overlay.ShowControls(Points.TopOf(conv2), PointFrom.Down, 100)
            .RightClick()
            .WithItem(chainItem);

        Vector3d c2 = Points.CenterOf(conv2);
        var bb2 = SceneBox.At(c2);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, conv2, bb2, 10);
        scene.Idle(1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, conv2, bb2.Inflate(1, 0.5, 1), 100);
        scene.Idle(10);

        scene.Packages.ShowChain(conv1, conv2, true);
        scene.World.SetKineticSpeed(conv2S, -32);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(conv1.Offset(-1, 0, -1)));
        scene.Idle(90);

        scene.World.ShowSection(pole3, Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(pole4, Direction.Down);
        scene.Idle(6);
        scene.World.ShowSection(conv3S, Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(conv4S, Direction.Down);
        scene.Idle(12);
        scene.Packages.ShowChain(conv1, conv3, true);
        scene.Idle(3);
        scene.Packages.ShowChain(conv1, conv4, true);
        scene.Idle(20);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(conv3.Offset(-1, 0, -1)));
        scene.Idle(60);

        scene.World.HideIndependentSection(poleE, Direction.South);
        scene.Idle(20);
        scene.World.ShowSection(cogsAbove, Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(cogsBelow, Direction.UP);
        scene.Idle(12);

        scene.Effects.RotationDirectionIndicator(conv2.Above());
        scene.Idle(3);
        scene.Effects.RotationDirectionIndicator(conv2.Below(2));
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(new BlockPos(1, 2, 7)));
        scene.Idle(60);
        scene.World.HideSection(cogsBelow, Direction.South);
        scene.Idle(15);
        SectionElement poleE2 = scene.World.ShowIndependentSection(pole, Direction.East);
        scene.World.MoveSection(poleE2, Points.At(0, 0, 1), 0);
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .Independent(30);

        scene.Idle(40);
        Vector3d parrotStart = Points.CenterOf(conv2) + Points.At(0, -1.45, 1);
        ParrotElement parrot = scene.Special.HangBirb(parrotStart, ParrotPose.FacePointOfInterest);
        scene.Special.MovePointOfInterest(new BlockPos(0, 3, 2));

        scene.Idle(20);
        scene.Special.MoveParrot(parrot, Points.At(-1, 0, -1), 14);
        scene.Idle(14);
        scene.Special.MovePointOfInterest(new BlockPos(7, 3, 0));
        scene.Special.MoveParrot(parrot, Points.At(5.75, 0, -5.75), 90);
        scene.Idle(65);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(conv1));

        scene.Idle(25);
        scene.Special.MovePointOfInterest(new BlockPos(9, 3, 1));
        scene.Special.MoveParrot(parrot, Points.At(1, 0, -1), 14);
        scene.Idle(14);
        scene.Special.MovePointOfInterest(new BlockPos(9, 3, 3));
        scene.Special.MoveParrot(parrot, Points.At(0.5, 0, 0), 6);
        scene.Idle(6);
        scene.Special.MovePointOfInterest(new BlockPos(8, 3, 10));
        scene.Special.MoveParrot(parrot, Points.At(0.5, 0, 0.5), 14);
        scene.Idle(14);
        scene.Special.MoveParrot(parrot, Points.At(0, 0, 7), 78);
        scene.Idle(78);
        scene.Special.HideElement(parrot, Direction.South);
    }

    internal static void FrogPort(SceneBuilder scene)
    {
        scene.Title("package_frogport");
        scene.ConfigureBasePlate(0, 0, 9);
        scene.ScaleSceneView(0.75f);
        scene.SetSceneOffsetY(-1);

        var conv1 = new BlockPos(1, 4, 7);
        var conv2 = new BlockPos(7, 4, 7);
        var conv3 = new BlockPos(7, 4, 1);
        Selection conv1S = scene.Select.Position(conv1);
        Selection conv2S = scene.Select.Position(conv2);
        Selection conv3S = scene.Select.Position(conv3);
        Selection largeCog = scene.Select.Position(2, 1, 8);
        Selection shaftPole = scene.Select.FromTo(1, 1, 7, 1, 3, 7);
        Selection pole2 = scene.Select.FromTo(7, 1, 7, 7, 3, 7);
        Selection pole3 = scene.Select.FromTo(7, 1, 1, 7, 3, 1);
        Selection largeCog2 = scene.Select.Position(9, 0, 1);
        Selection fromBelt = scene.Select.FromTo(9, 1, 0, 6, 1, 0).Add(scene.Select.FromTo(5, 1, 0, 5, 1, 1));
        var fromFunnel = new BlockPos(5, 2, 1);
        Selection logistics = scene.Select.FromTo(2, 1, 2, 1, 1, 2);
        Selection toBelt = scene.Select.FromTo(1, 1, 9, 0, 1,
            9).Add(scene.Select.FromTo(0, 1, 8, 0, 1, 6)).Add(scene.Select.FromTo(1, 1, 5, 0, 1, 5));
        var toFunnel = new BlockPos(1, 2, 5);

        var fromFrog = new BlockPos(5, 2, 2);
        var toFrog = new BlockPos(2, 2, 5);
        Selection fromFrogS = scene.Select.Position(fromFrog);
        Selection toFrogS = scene.Select.Position(toFrog);

        Selection casing = scene.Select.Position(5, 1, 4);
        Selection fromBarrel = scene.Select.Position(5, 1, 3);
        Selection toBarrel = scene.Select.Position(3, 1, 5);
        Selection fromPackager = scene.Select.FromTo(7, 1, 2, 5, 1, 2);
        Selection sign = scene.Select.Position(4, 1, 2);
        var lever = new BlockPos(6, 1, 1);
        Selection toPackager = scene.Select.FromTo(2, 1, 4, 0, 1, 4);

        scene.World.ShowSection(scene.Select.Layer(0).Subtract(largeCog2), Direction.UP);
        scene.Idle(10);
        scene.World.ShowSection(largeCog, Direction.South);
        scene.Idle(2);
        scene.World.ShowSection(shaftPole, Direction.Down);
        scene.Idle(2);
        scene.World.ShowSection(pole2, Direction.Down);
        scene.Idle(2);
        scene.World.ShowSection(pole3, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(conv1S, Direction.Down);
        scene.World.ShowSection(conv2S, Direction.Down);
        scene.World.ShowSection(conv3S, Direction.Down);
        scene.Idle(25);

        Vector3d fromTarget = Points.At(6.78, 4.37, 3.5);

        ItemInstance frogItem = Named.Item("package_frogport");
        scene.Overlay.ShowControls(fromTarget, PointFrom.Up, 50)
            .RightClick()
            .WithItem(frogItem);
        scene.Idle(5);

        var bb1 = SceneBox.At(fromTarget);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, conv1, bb1, 10);
        scene.Idle(1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, conv1, bb1.Inflate(0.025, 0.025, 0.025), 50);
        scene.Idle(26);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(fromTarget);

        scene.Idle(40);

        SectionElement fromFrogE = scene.World.ShowIndependentSection(fromFrogS, Direction.Down);
        scene.World.MoveSection(fromFrogE, Points.At(0, -1, 0), 0);

        scene.Idle(15);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, conv1, bb1.Inflate(0.025, 0.025, 0.025), 50);

        var bb2 = SceneBox.Of(fromFrog.Below()).Contract(0, 0.75, 0);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, conv2, bb2, 50);
        scene.Idle(10);
        scene.Overlay.ShowLine(Palette.Green, Points.TopOf(fromFrog.Below()), fromTarget, 40);
        scene.Idle(45);

        scene.Overlay.ShowControls(Points.TopOf(fromFrog.Below()), PointFrom.Down, 40).RightClick();
        scene.Idle(7);
        scene.Overlay.ShowOutlineWithText(scene.Select.Position(fromFrog.Below()), 70)
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(Points.TopOf(fromFrog.Below()))
            .PlaceNearTarget();
        scene.Idle(80);

        scene.World.MoveSection(fromFrogE, Points.At(0, 1, 0), 10);
        scene.Idle(10);
        SectionElement casingE = scene.World.ShowIndependentSection(casing, Direction.North);
        scene.World.MoveSection(casingE, Points.At(0, 0, -2), 0);
        scene.Idle(5);
        scene.World.ShowSection(largeCog2, Direction.UP);
        scene.World.ShowSection(fromBelt, Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(fromFunnel), Direction.Down);
        scene.Idle(10);

        ItemInstance box = PackageSteps.MakeAddressed("Peter");

        scene.World.CreateItemOnBelt(new BlockPos(5, 1, 0), Direction.North, box);
        scene.Idle(5);

        scene.World.MultiplyKineticSpeed(scene.Select.FromTo(9, 0, 1, 5, 1, 0), 1 / 32.0f);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.TopOf(5, 0, 3))
            .PlaceNearTarget();

        scene.Idle(70);

        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(Points.TopOf(fromFrog))
            .PlaceNearTarget();
        scene.Idle(5);
        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Output)
            .Text()
            .PointAt(Points.CenterOf(new BlockPos(5, 2, 0)))
            .PlaceNearTarget();

        scene.Idle(50);

        scene.World.MultiplyKineticSpeed(scene.Select.FromTo(9, 0, 1, 5, 1, 0), 32.0f);
        scene.Idle(13);
        scene.World.RemoveItemsFromBelt(new BlockPos(5, 1, 1));
        scene.World.FlapFunnel(fromFunnel, false);
        scene.Idle(15);
        scene.Packages.Throw(fromFrog, box);
        scene.Idle(15);

        scene.Overlay.ShowText(60)
            .Text()
            .PointAt(fromTarget + Points.At(0, 0, 1.5))
            .PlaceNearTarget();
        scene.Idle(95);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .Text()
            .PointAt(Points.At(6.5, 4.25, 7.5))
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.ShowSection(scene.Select.Position(toFrog.Below()), Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(toFrogS, Direction.Down);
        scene.Idle(15);

        Vector3d toTarget = Points.At(3.5, 4.37, 6.78);
        var bb3 = SceneBox.At(toTarget);
        var bb4 = SceneBox.Of(toFrog).Contract(0, 0.75, 0);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, conv3, bb3.Inflate(0.025, 0.025, 0.025), 80);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, lever, bb4, 80);
        scene.Overlay.ShowLine(Palette.Green, Points.TopOf(toFrog), toTarget, 80);

        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(toTarget);

        scene.Idle(75);

        scene.Overlay.ShowText(70)
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(Points.TopOf(toFrog))
            .PlaceNearTarget();
        scene.Idle(30);

        scene.Packages.SendAlong(conv2, conv1);

        scene.Idle(50);
        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.TopOf(toFrog))
            .PlaceNearTarget();
        scene.Idle(40);

        scene.World.ShowSection(toBelt, Direction.South);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(toFunnel), Direction.Down);
        scene.Idle(15);

        scene.World.CreateItemOnBelt(new BlockPos(1, 1, 5), Direction.East, box);
        scene.Idle(20);
        scene.World.HideSection(scene.Select.FromTo(0, 1, 6, 0, 1, 9).Add(scene.Select.Position(1, 1, 9)),
            Direction.South);
        scene.World.SetKineticSpeed(scene.Select.FromTo(1, 1, 5, 0, 1, 5), 0);

        scene.Overlay.ShowText(50)
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(Points.TopOf(toFrog))
            .PlaceNearTarget();
        scene.Idle(5);
        scene.Overlay.ShowText(55)
            .ColorCode(Palette.Output)
            .Text()
            .PointAt(Points.CenterOf(new BlockPos(0, 2, 5)))
            .PlaceNearTarget();

        scene.Idle(60);

        scene.World.HideSection(scene.Select.FromTo(1, 2, 5, 0, 1, 5), Direction.West);
        scene.World.HideSection(scene.Select.FromTo(5, 2, 1, 5, 1, 0).Add(scene.Select.FromTo(6, 1, 0, 9, 1, 0)),
            Direction.North);
        scene.World.HideSection(scene.Select.Position(9, 0, 1), Direction.Down);

        scene.Idle(15);

        scene.World.HideIndependentSection(casingE, Direction.West);
        scene.World.HideSection(scene.Select.Position(2, 1, 5), Direction.West);
        scene.Idle(15);
        SectionElement fromBarrelE = scene.World.ShowIndependentSection(fromBarrel, Direction.West);
        scene.World.MoveSection(fromBarrelE, Points.At(0, 0, -1), 0);
        SectionElement toBarrelE = scene.World.ShowIndependentSection(toBarrel, Direction.West);
        scene.World.MoveSection(toBarrelE, Points.At(-1, 0, 0), 0);
        scene.Idle(20);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(fromFrog.Below()).Add(fromFrogS), 70)
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(Points.TopOf(fromFrog.Below()))
            .PlaceNearTarget();

        scene.Idle(70);

        scene.World.HideIndependentSection(fromBarrelE, Direction.West);
        scene.World.HideIndependentSection(toBarrelE, Direction.East);
        scene.Idle(15);

        scene.World.ShowIndependentSection(fromPackager, Direction.West);
        SectionElement toPackagerE = scene.World.ShowIndependentSection(toPackager, Direction.East);
        scene.World.MoveSection(toPackagerE, Points.At(0, 0, 1), 0);
        SectionElement leverE = scene.World.ShowIndependentSection(scene.Select.Position(lever), Direction.Down);
        scene.World.MoveSection(leverE, Points.At(-1, 0, 0), 0);
        scene.Idle(15);

        scene.Overlay.ShowText(90)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(fromFrog.Below(), Direction.West))
            .PlaceNearTarget();
        scene.Idle(100);

        scene.World.ShowSection(sign, Direction.East);
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(Points.TopOf(fromFrog))
            .PlaceNearTarget();
        scene.Overlay.ShowText(80)
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(Points.TopOf(toFrog))
            .PlaceNearTarget();
        scene.Idle(20);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(fromFrog.Below())
                .Add(scene.Select.Position(fromFrog.Below().West())), 70)
            .ColorCode(Palette.Output)
            .Text()
            .PointAt(Points.BlockSurface(fromFrog.Below().West(), Direction.North))
            .PlaceNearTarget();
        scene.Idle(80);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(6, 1, 2), Direction.UP) + Points.At(0.5, 0, 0),
            PointFrom.Down, 40)
            .WithItem(Named.VanillaItem("diamond"));
        scene.Idle(25);

        scene.AddKeyframe();

        scene.Effects.IndicateRedstone(new BlockPos(5, 1, 1));
        scene.World.ToggleRedstonePower(scene.Select.FromTo(5, 1, 2, 6, 1, 1));
        scene.Idle(5);

        scene.Packages.Pack(new BlockPos(5, 1, 2), box);
        scene.Idle(30);

        scene.Packages.Clear(new BlockPos(5, 1, 2));
        scene.Packages.Throw(fromFrog, box);

        scene.Idle(40);

        scene.Packages.SendAlong(conv2, conv1);
        scene.Idle(50);

        scene.Packages.Unpack(new BlockPos(2, 1, 4), box);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(0, 1, 5), Direction.UP) + Points.At(0.5, 0, 0),
            PointFrom.Down, 40)
            .WithItem(Named.VanillaItem("diamond"));
        scene.Idle(60);

        scene.Overlay.ShowControls(Points.CenterOf(new BlockPos(2, 2, 5)), PointFrom.Right, 40)
            .RightClick()
            .WithItem(Named.Item("clipboard"));
        scene.Idle(10);

        scene.Overlay.ShowText(90)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(toFrog, Direction.West))
            .PlaceNearTarget();
        scene.Idle(70);

        scene.World.ShowSection(logistics, Direction.Down);
        scene.Idle(30);

        scene.Overlay.ShowText(120)
            .Text()
            .PointAt(Points.TopOf(new BlockPos(2, 1, 2)))
            .PlaceNearTarget();
        scene.Idle(70);
    }
}

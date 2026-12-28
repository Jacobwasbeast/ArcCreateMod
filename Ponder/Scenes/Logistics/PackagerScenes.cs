using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Logistics;

internal static class PackagerScenes
{
    internal static void Packager(SceneBuilder scene)
    {
        scene.Title("packager");
        scene.ConfigureBasePlate(0, 0, 7);
        scene.ShowBasePlate();

        Selection chest1 = scene.Select.FromTo(5, 2, 3, 5, 2, 4);
        var funnel1 = new BlockPos(4, 2, 2);
        var funnel2 = new BlockPos(1, 2, 2);
        Selection funnel1S = scene.Select.Position(funnel1);
        Selection funnel2S = scene.Select.Position(funnel2);
        var packager1 = new BlockPos(5, 2, 2);
        var packager2 = new BlockPos(1, 2, 3);
        Selection packager1S = scene.Select.Position(packager1);
        Selection packager2S = scene.Select.Position(packager2);
        Selection largeCog = scene.Select.Position(7, 0, 3);
        Selection cogNBelt = scene.Select.FromTo(6, 1, 2, 0, 1, 2).Add(scene.Select.Position(6, 1, 3));
        var lever = new BlockPos(5, 3, 2);
        Selection scaff1 = scene.Select.FromTo(5, 1, 3, 5, 1, 4);
        Selection scaff2 = scene.Select.FromTo(1, 1, 3, 1, 1, 4);
        scene.Idle(5);

        SectionElement chestL = scene.World.ShowIndependentSection(chest1, Direction.Down);
        scene.World.MoveSection(chestL, Points.At(-2, -1, 0), 0);
        scene.Idle(10);
        SectionElement packagerL = scene.World.ShowIndependentSection(packager1S, Direction.South);
        scene.World.MoveSection(packagerL, Points.At(-2, -1, 0), 0);
        scene.Idle(20);

        ItemInstance dirt = Named.VanillaItem("dirt");
        scene.Overlay.ShowControls(Points.At(2.5, 3, 2.5), PointFrom.Down, 40).WithItem(dirt);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.At(2, 2.5, 2.5));
        scene.Idle(60);

        SectionElement leverL = scene.World.ShowIndependentSection(scene.Select.Position(lever), Direction.Down);
        scene.World.MoveSection(leverL, Points.At(-2, -1, 0), 0);
        scene.Idle(30);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(lever, packager1));
        scene.Effects.IndicateRedstone(lever.West(2).Below());

        scene.Idle(10);
        ItemInstance box = PackageSteps.MakeAddressed("Warehouse");
        scene.Packages.Pack(packager1, box);
        scene.Idle(30);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 2), Direction.UP));
        scene.Idle(30);

        scene.Idle(80);

        scene.World.MoveSection(leverL, Points.At(2, 1, 0), 10);
        scene.World.MoveSection(packagerL, Points.At(2, 1, 0), 10);
        scene.World.MoveSection(chestL, Points.At(2, 1, 0), 10);
        scene.World.ShowSection(scaff1, Direction.UP);
        scene.Idle(10);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.World.ShowSection(cogNBelt, Direction.South);
        scene.Idle(10);
        scene.World.ShowSection(funnel1S, Direction.Down);
        scene.Idle(15);
        scene.World.CreateItemOnBelt(new BlockPos(4, 1, 2), Direction.East, box);
        scene.Packages.Clear(packager1);
        scene.Idle(20);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(5, 2, 2, 5, 3, 2));
        scene.Idle(10);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 16.0f);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 2), Direction.East));

        scene.Idle(80);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 16.0f);
        scene.Idle(10);

        scene.World.ShowSection(scaff2, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(packager2S, Direction.Down);
        scene.World.ShowSection(scene.Select.Position(1, 2, 4), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(funnel2S, Direction.South);
        scene.RotateCameraY(-15);
        scene.Idle(40);

        scene.World.RemoveItemsFromBelt(new BlockPos(1, 1, 2));
        scene.World.FlapFunnel(new BlockPos(1, 2, 2), false);
        scene.Packages.Unpack(packager2, box);

        scene.Idle(20);
        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(1, 2, 4)), PointFrom.Down, 40).WithItem(dirt);
        scene.Idle(20);

        scene.Overlay.ShowText(90)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 3), Direction.West));
        scene.Idle(100);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(5, 2, 2, 5, 3, 2));
        scene.Effects.IndicateRedstone(new BlockPos(5, 3, 2));
        scene.Packages.Pack(packager1, box);
        scene.Idle(25);

        scene.World.CreateItemOnBelt(new BlockPos(4, 1, 2), Direction.East, box);
        scene.Packages.Clear(packager1);
        scene.Idle(30);

        scene.Overlay.ShowText(60)
            .Text()
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(new BlockPos(1, 2, 4)));
        scene.Idle(80);

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(1, 2, 3, 1, 2, 4), 90)
            .Text()
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 3), Direction.West));
        scene.Idle(40);

        scene.Packages.HopOffBelt(new BlockPos(0, 1, 2), Direction.West, box);
        scene.Idle(40);
    }

    internal static void PackagerAddress(SceneBuilder scene)
    {
        scene.Title("packager_address");
        scene.ConfigureBasePlate(0, 0, 9);
        scene.ScaleSceneView(0.875f);
        scene.ShowBasePlate();

        Selection frogport = scene.Select.Position(7, 1, 1);
        Selection postbox = scene.Select.FromTo(6, 1, 2, 6, 2, 2);
        Selection northBelt = scene.Select.FromTo(3, 1, 3, 4, 1, 0);
        Selection initialKinetics = scene.Select.FromTo(3, 1, 5, 3, 1, 9);
        Selection largeCog = scene.Select.Position(2, 0, 9);
        Selection saw = scene.Select.FromTo(2, 1, 5, 0, 1, 4);
        Selection eastBelt = scene.Select.FromTo(3, 1, 4, 8, 1, 4);
        Selection tunnelS = scene.Select.Position(4, 2, 4);
        Selection chest = scene.Select.FromTo(7, 2, 8, 7, 2, 7);
        Selection scaffold = scene.Select.FromTo(7, 1, 8, 7, 1, 7);
        var packager = new BlockPos(7, 2, 6);
        Selection packagerAndLever = scene.Select.FromTo(7, 2, 6, 7, 3, 6);
        Selection packagerBelt = scene.Select.FromTo(7, 1, 6, 4, 1, 6);
        var funnel = new BlockPos(6, 2, 6);
        Selection signS = scene.Select.Position(7, 2, 5);

        scene.Idle(10);
        SectionElement chestL = scene.World.ShowIndependentSection(chest, Direction.Down);
        scene.World.MoveSection(chestL, Points.At(-2, -1, -2), 0);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(packagerAndLever, Direction.South, chestL);
        scene.Idle(20);

        scene.World.ShowSectionAndMerge(signS, Direction.South, chestL);
        scene.Idle(15);

        scene.Overlay.ShowText(40)
            .Text()
            .ColorCode(Palette.Output)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(5, 1, 4), Direction.North) + Points.At(-0.5, 0, 0));
        scene.Idle(50);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(5, 1, 4), Direction.North) + Points.At(-0.5, 0, 0));
        scene.Idle(50);

        scene.World.ToggleRedstonePower(packagerAndLever);
        scene.Effects.IndicateRedstone(new BlockPos(5, 1, 4));
        ItemInstance box = PackageSteps.MakeAddressed("");
        scene.Packages.Pack(packager, box);

        scene.Idle(20);
        scene.World.MoveSection(chestL, Points.At(0, 1, 0), 10);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(scaffold, Direction.North, chestL);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.World.ShowSection(initialKinetics, Direction.North);
        scene.World.ShowSectionAndMerge(packagerBelt, Direction.South, chestL);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(funnel), Direction.Down, chestL);
        scene.Idle(15);

        scene.Packages.Clear(packager);
        scene.World.CreateItemOnBelt(new BlockPos(6, 1, 6), Direction.East, box);
        scene.Idle(20);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 32.0f);
        scene.Overlay.ShowText(40)
            .Text()
            .ColorCode(Palette.Output)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 4), Direction.North));
        scene.Idle(50);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 4), Direction.North) + Points.At(-0.5, 0, 0));
        scene.Idle(120);

        scene.World.HideIndependentSection(chestL, Direction.North);
        scene.Idle(15);
        scene.World.RemoveItemsFromBelt(new BlockPos(5, 1, 6));
        scene.World.RemoveItemsFromBelt(new BlockPos(4, 1, 6));
        scene.Idle(15);

        scene.World.ShowSection(eastBelt, Direction.West);
        scene.Idle(5);
        scene.World.ShowSection(tunnelS, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(saw, Direction.East);
        scene.Idle(5);
        scene.World.ShowSection(northBelt, Direction.South);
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
        scene.Idle(70);

        ItemInstance warehouseBox = PackageSteps.MakeAddressed("Warehouse");
        ItemInstance factoryBox = PackageSteps.MakeAddressed("Factory");

        scene.World.CreateItemOnBelt(new BlockPos(6, 1, 4), Direction.East, warehouseBox);
        scene.Idle(10);

        scene.Overlay.ShowText(50)
            .Text()
            .ColorCode(Palette.Output)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(7, 2, 4), Direction.West));
        scene.Overlay.ShowText(50)
            .ColorCode(Palette.Blue)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.At(4, 2.825, 4.5));
        scene.Idle(60);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 32.0f);

        scene.Idle(60);

        scene.World.CreateItemOnBelt(new BlockPos(6, 1, 4), Direction.East, factoryBox);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 32.0f);
        scene.Idle(10);

        scene.Overlay.ShowText(50)
            .Text()
            .ColorCode(Palette.Output)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(7, 2, 4), Direction.West));
        scene.Overlay.ShowText(50)
            .ColorCode(Palette.Blue)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.At(4, 2.825, 4.5));
        scene.Idle(60);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 32.0f);

        scene.Idle(40);
        scene.Packages.HopOffBelt(new BlockPos(4, 1, 0), Direction.North, warehouseBox);
        scene.Idle(40);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 32.0f);
        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(new BlockPos(2, 1, 4)));
        scene.Idle(110);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 32.0f);

        scene.Idle(20);
        scene.World.HideSection(eastBelt, Direction.East);
        scene.Idle(5);
        scene.World.HideSection(tunnelS, Direction.UP);
        scene.Idle(5);
        scene.World.HideSection(saw, Direction.West);
        scene.Idle(5);
        scene.World.HideSection(initialKinetics, Direction.UP);
        scene.World.HideSection(largeCog, Direction.Down);
        scene.World.HideSection(northBelt, Direction.North);
        scene.RotateCameraY(15);
        scene.Idle(15);

        SectionElement extrasL = scene.World.ShowIndependentSection(postbox, Direction.Down);
        scene.World.MoveSection(extrasL, Points.At(-3, 0, 2), 0);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(frogport, Direction.Down, extrasL);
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

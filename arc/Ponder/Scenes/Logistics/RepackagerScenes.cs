using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Logistics;

internal static class RepackagerScenes
{
    internal static void Repackager(SceneBuilder scene)
    {
        scene.Title("repackager");
        scene.ConfigureBasePlate(1, 0, 7);
        scene.SetSceneOffsetY(-0.5f);
        scene.ShowBasePlate();

        Selection belt2 = scene.Select.FromTo(7, 1, 2, 6, 1, 1);
        Selection belt1 = scene.Select.FromTo(1, 1, 2, 4, 1, 1);
        Selection belt3 = scene.Select.FromTo(5, 1, 1, 5, 1, 6).Add(scene.Select.FromTo(6, 1, 5, 6, 1, 6));
        Selection crafterCogs = scene.Select.FromTo(1, 1, 6, 0, 2,
            6).Add(scene.Select.Position(0, 2, 5)).Add(scene.Select.FromTo(1, 1, 7, 2, 0, 7));
        Selection crafter = scene.Select.FromTo(1, 2, 5, 3, 4, 5);
        Selection crafterScaff = scene.Select.FromTo(3, 1, 5, 1, 1, 5);
        Selection packager = scene.Select.FromTo(4, 1, 5, 4, 2, 5);
        var pack = new BlockPos(4, 2, 5);
        Selection packFunnel = scene.Select.Position(5, 2, 5);
        Selection largeCog1 = scene.Select.Position(0, 0, 2);
        Selection largeCog2 = scene.Select.Position(8, 0, 2);
        var funnel1 = new BlockPos(4, 2, 1);
        var funnel2 = new BlockPos(6, 2, 1);
        Selection f3s = scene.Select.Position(5, 2, 3);
        Selection f2s = scene.Select.Position(funnel2);
        Selection f1s = scene.Select.Position(funnel1);
        Selection barrel = scene.Select.Position(5, 2, 1);
        var repack = new BlockPos(5, 2, 2);
        Selection repackS = scene.Select.FromTo(5, 2, 2, 5, 3, 2);
        Selection largeCog3 = scene.Select.Position(6, 0, 7);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 2.0f);

        scene.Idle(10);

        scene.World.ShowSection(crafterScaff, Direction.North);
        scene.Idle(3);
        scene.World.ShowSection(crafter, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(packager, Direction.West);
        scene.World.ShowSection(crafterCogs, Direction.East);
        scene.Idle(5);

        scene.Overlay.ShowText(120)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Independent(130);

        scene.Idle(90);
        scene.World.ShowSection(belt3, Direction.West);
        scene.World.ShowSection(largeCog3, Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(belt2, Direction.West);
        scene.World.ShowSection(largeCog2, Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(belt1, Direction.East);
        scene.World.ShowSection(largeCog1, Direction.UP);
        scene.World.ShowSection(packFunnel, Direction.Down);
        scene.Idle(20);

        scene.World.SetBlock(new BlockPos(4, 2, 1), Named.VanillaBlock("air"), false);
        scene.World.SetBlock(new BlockPos(6, 2, 1), Named.VanillaBlock("air"), false);

        ItemInstance box1 = PackageSteps.MakeBox();
        ItemInstance box2 = PackageSteps.MakeBox();
        ItemInstance box3 = PackageSteps.MakeBox();
        scene.World.CreateItemOnBelt(new BlockPos(3, 1, 1), Direction.Down, box1);
        scene.World.CreateItemOnBelt(new BlockPos(2, 1, 1), Direction.Down, box2);
        scene.Idle(13);
        scene.World.CreateItemOnBelt(new BlockPos(7, 1, 1), Direction.Down, box3);
        scene.Idle(3);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 16.0f);

        var bb1 = SceneBox.Of(new BlockPos(2, 2, 1)).Deflate(0.125, 0.5, 0.125).Inflate(0.65, 0, 0).Move(1.05, -0.5, 0);
        var bb2 = SceneBox.Of(new BlockPos(7, 2, 1)).Deflate(0.125, 0.5, 0.125).Move(-0.25, -0.5, 0);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, pack, SceneBox.At(bb1.Centre), 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, repack, SceneBox.At(bb2.Centre), 1);
        scene.Idle(1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, pack, bb1, 60);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, repack, bb2, 60);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Input)
            .PointAt(Points.At(3, 2, 1.5))
            .PlaceNearTarget();

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Output)
            .PointAt(Points.At(7, 2, 1.5))
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 24.0f);
        scene.Idle(60);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 24.0f);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .PointAt(Points.At(5.5, 2, 3))
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 16.0f);
        scene.Idle(40);
        scene.World.RemoveItemsFromBelt(new BlockPos(5, 1, 5));
        scene.Packages.Unpack(pack, box1);
        scene.Idle(15);
        scene.Processing.FillCrafters(new BlockPos(3, 2, 5), Named.VanillaItem("iron_ingot", 4));
        scene.Idle(15);
        scene.World.RemoveItemsFromBelt(new BlockPos(5, 1, 5));
        scene.Packages.Unpack(pack, box2);
        scene.Idle(15);
        scene.Processing.FillCrafters(new BlockPos(3, 2, 5), Named.VanillaItem("oak_planks", 3));
        scene.Idle(15);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 5), Direction.North), PointFrom.Down, 40)
            .WithItem(Named.VanillaItem("barrier"));

        scene.Idle(20);
        scene.Processing.EjectCrafters(new BlockPos(2, 2, 5));
        scene.World.RemoveItemsFromBelt(new BlockPos(5, 1, 5));

        scene.Idle(40);
        scene.World.ShowSection(barrel, Direction.Down);
        scene.World.ShowSection(repackS, Direction.North);
        scene.RotateCameraY(-15);
        scene.Idle(15);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(5, 2, 1), Direction.West))
            .PlaceNearTarget();
        scene.Idle(90);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(5, 2, 2), Direction.West))
            .PlaceNearTarget();
        scene.Idle(40);

        scene.World.ToggleRedstonePower(repackS);
        scene.Effects.IndicateRedstone(new BlockPos(5, 3, 2));
        scene.Idle(40);

        scene.World.RestoreBlocks(f1s);
        scene.World.RestoreBlocks(f2s);
        scene.World.ShowSection(f1s, Direction.Down);
        scene.World.ShowSection(f2s, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(f3s, Direction.Down);
        scene.Idle(20);

        scene.World.CreateItemOnBelt(new BlockPos(3, 1, 1), Direction.Down, box1);
        scene.World.CreateItemOnBelt(new BlockPos(1, 1, 1), Direction.Down, box2);
        scene.World.CreateItemOnBelt(new BlockPos(7, 1, 1), Direction.Down, box3);
        scene.Idle(23);
        scene.World.RemoveItemsFromBelt(new BlockPos(4, 1, 1));
        scene.World.RemoveItemsFromBelt(new BlockPos(6, 1, 1));
        scene.World.FlapFunnel(new BlockPos(4, 2, 1), false);
        scene.Idle(63);
        scene.World.RemoveItemsFromBelt(new BlockPos(4, 1, 1));
        scene.World.FlapFunnel(new BlockPos(4, 2, 1), false);
        scene.Idle(3);

        scene.Packages.Pack(repack, box3);
        scene.Effects.IndicateSuccess(repack);
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PointAt(Points.At(5.5, 2, 3))
            .PlaceNearTarget();
        scene.Idle(60);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 2.0f);
        scene.RotateCameraY(15);
        scene.World.CreateItemOnBelt(new BlockPos(5, 1, 3), Direction.North, box3);
        scene.Packages.Clear(repack);
        scene.Idle(20);
        scene.Packages.Pack(repack, box3);
        scene.Idle(20);
        scene.World.CreateItemOnBelt(new BlockPos(5, 1, 3), Direction.North, box3);
        scene.Packages.Clear(repack);
        scene.World.RemoveItemsFromBelt(new BlockPos(5, 1, 5));
        scene.Packages.Unpack(pack, box3);
        scene.Idle(15);
        scene.Processing.FillCrafters(new BlockPos(3, 2, 5), Named.VanillaItem("iron_ingot", 9));
        scene.Idle(15);

        scene.Overlay.ShowText(120)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PointAt(Points.BlockSurface(new BlockPos(2, 3, 5), Direction.North))
            .PlaceNearTarget();

        scene.Idle(75);
        scene.World.RemoveItemsFromBelt(new BlockPos(5, 1, 5));
        scene.Packages.Unpack(pack, box3);
        scene.Idle(15);
        scene.Processing.FillCrafters(new BlockPos(3, 2, 5), Named.VanillaItem("oak_planks", 3));
        scene.Idle(20);
        scene.Processing.StartCrafters(new BlockPos(2, 2, 5));
    }
}

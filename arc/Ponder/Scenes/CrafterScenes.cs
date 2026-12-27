using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class CrafterScenes
{
    internal static void Setup(SceneBuilder scene)
    {
        scene.Title("mechanical_crafter");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => 1.5f * f);

        Selection redstone = scene.Select.FromTo(3, 1, 0, 3, 1, 1);
        Selection kinetics = scene.Select.FromTo(4, 1, 2, 4, 1, 5);
        var depotPos = new BlockPos(0, 1, 2);
        Selection crafters = scene.Select.FromTo(1, 1, 2, 3, 3, 2);

        scene.World.ModifyBlocks(crafters, s => s.With("pointing", "down"), false);
        scene.World.SetKineticSpeed(crafters, 0);

        for (int y = 0; y < 3; y++)
        {
            for (int x = 0; x < 3; x++)
            {
                scene.World.ShowSection(scene.Select.Position(y == 1 ? x + 1 : 3 - x, y + 1, 2), Direction.Down);
                scene.Idle(2);
            }
        }

        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 2), Direction.West))
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(80);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 2), Direction.North), PointFrom.Right, 40)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.World.ModifyBlock(new BlockPos(2, 3, 2), s => s.With("pointing", "right"), false);
        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(2, 3, 2), Direction.North))
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(60);

        BlockPos[] positions =
        { new BlockPos(3, 1, 2), new BlockPos(2, 1, 2), new BlockPos(1, 1, 2) };

        foreach (BlockPos pos in positions)
        {
            scene.Overlay.ShowControls(Points.BlockSurface(pos, Direction.North), PointFrom.Right, 10)
                .RightClick()
                .WithItem(Named.Item("wrench"));
            scene.Idle(7);
            scene.World.ModifyBlock(pos, s => s.With("pointing", "right"), false);
            scene.Idle(15);
        }

        scene.Overlay.ShowText(100)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.West) + Points.At(0, 0, -0.5f))
            .ColorCode(Palette.Green)
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(60);

        (BlockPos From, BlockPos To)[] steps =
        {
            (new BlockPos(3, 3, 2), new BlockPos(3, 2, 2)), (new BlockPos(3, 2, 2), new BlockPos(3, 1, 2)),
            (new BlockPos(2, 3, 2), new BlockPos(1, 3, 2)), (new BlockPos(3, 1, 2), new BlockPos(2, 1, 2)),
            (new BlockPos(1, 3, 2), new BlockPos(1, 2, 2)), (new BlockPos(2, 2, 2), new BlockPos(2, 1, 2)),
            (new BlockPos(1, 2, 2), new BlockPos(1, 1, 2)), (new BlockPos(2, 1, 2), new BlockPos(1, 1, 2)),
            (new BlockPos(1, 1, 2), new BlockPos(0, 1, 2))
        };

        foreach ((BlockPos from, BlockPos to) in steps)
        {
            scene.Idle(5);
            Vector3d p1 = Points.BlockSurface(from, Direction.North) + Points.At(0, 0, -0.125);
            Vector3d p2 = Points.BlockSurface(to, Direction.North) + Points.At(0, 0, -0.125);
            var point = SceneBox.At(p1);
            var line = new SceneBox(p1, p2);
            scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, p1, point, 2);
            scene.Idle(1);
            scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, p1, line, 30);
        }

        scene.World.ShowSection(scene.Select.Position(depotPos), Direction.East);
        scene.Idle(20);
        scene.Overlay.ShowText(60)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(0, 1, 2), Direction.North))
            .PlaceNearTarget();
        scene.Idle(70);

        scene.RotateCameraY(60);
        scene.Idle(20);
        scene.World.ShowSection(kinetics, Direction.North);
        scene.Overlay.ShowText(60)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(4, 1, 2), Direction.North))
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(8);
        scene.World.SetKineticSpeed(crafters, -48);
        scene.World.MultiplyKineticSpeed(scene.Select.Position(3, 2,
            2).Add(scene.Select.Position(2, 3, 2)).Add(scene.Select.Position(1, 2, 2)).Add(scene.Select.Position(2, 1,
            2)), -1);
        scene.Idle(55);
        scene.RotateCameraY(-60);

        scene.Idle(40);
        ItemInstance planks = Named.VanillaItem("oak_planks");
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(1, 3, 2), Direction.North), PointFrom.Right, 40)
            .RightClick()
            .WithItem(planks);
        scene.Idle(7);
        scene.Processing.FillCrafter(new BlockPos(1, 3, 2), planks);

        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(1, 3, 2), Direction.North))
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(60);

        ItemInstance redstoneDust = Named.VanillaItem("redstone");
        ItemInstance iron = Named.VanillaItem("iron_ingot");
        ItemInstance cobble = Named.VanillaItem("cobblestone");


        scene.Processing.FillCrafter(new BlockPos(2, 3, 2), planks);
        scene.Idle(5);
        scene.Processing.FillCrafter(new BlockPos(3, 3, 2), planks);
        scene.Idle(5);
        scene.Processing.FillCrafter(new BlockPos(3, 2, 2), cobble);
        scene.Idle(5);
        scene.Processing.FillCrafter(new BlockPos(2, 2, 2), iron);
        scene.Idle(5);
        scene.Processing.FillCrafter(new BlockPos(1, 2, 2), cobble);
        scene.Idle(5);
        scene.Processing.FillCrafter(new BlockPos(1, 1, 2), cobble);
        scene.Idle(5);
        scene.Processing.FillCrafter(new BlockPos(2, 1, 2), redstoneDust);
        scene.Idle(5);
        scene.Processing.FillCrafter(new BlockPos(3, 1, 2), cobble);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(1, 3, 2), Direction.West))
            .PlaceNearTarget();
        scene.Idle(180);

        scene.World.RemoveItemsFromBelt(depotPos);

        ItemInstance stick = Named.VanillaItem("stick");


        scene.Processing.FillCrafter(new BlockPos(1, 3, 2), iron);
        scene.Idle(2);
        scene.Processing.FillCrafter(new BlockPos(2, 3, 2), iron);
        scene.Idle(2);
        scene.Processing.FillCrafter(new BlockPos(3, 3, 2), iron);
        scene.Idle(2);
        scene.Processing.FillCrafter(new BlockPos(2, 2, 2), stick);
        scene.Idle(2);
        scene.Processing.FillCrafter(new BlockPos(2, 1, 2), stick);
        scene.World.ShowSection(redstone, Direction.South);
        scene.Idle(10);

        scene.Overlay.ShowText(90)
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 2), Direction.North))
            .PlaceNearTarget();
        scene.Idle(100);
        scene.Effects.IndicateRedstone(new BlockPos(3, 1, 0));
        scene.World.ToggleRedstonePower(redstone);
        scene.Idle(20);
        scene.World.ToggleRedstonePower(redstone);
    }

    internal static void Connect(SceneBuilder scene)
    {
        scene.Title("mechanical_crafter_connect");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        for (int y = 0; y < 3; y++)
        {
            for (int x = 0; x < 2; x++)
            {
                scene.World.ShowSection(scene.Select.Position(y == 1 ? x + 1 : 2 - x, y + 1, 2), Direction.Down);
                scene.Idle(2);
            }
        }

        var depotPos = new BlockPos(0, 1, 2);
        Selection funnel = scene.Select.FromTo(4, 1, 5, 4, 1, 2).Add(scene.Select.FromTo(3, 2, 2, 3, 1, 2));
        Selection kinetics = scene.Select.Position(3, 3, 2).Add(scene.Select.FromTo(3, 3, 3, 3, 1, 3));
        scene.Idle(5);

        scene.World.ShowSection(kinetics, Direction.North);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(depotPos), Direction.East);
        scene.Idle(10);
        scene.World.ShowSection(funnel, Direction.West);
        scene.RotateCameraY(60);
        ItemInstance planks = Named.VanillaItem("oak_planks");
        scene.World.CreateItemOnBelt(new BlockPos(4, 1, 2), Direction.East, planks.Copy());
        scene.Idle(22);

        scene.Processing.FillCrafter(new BlockPos(2, 2, 2), planks);
        scene.World.RemoveItemsFromBelt(new BlockPos(3, 1, 2));
        scene.World.FlapFunnel(new BlockPos(3, 2, 2), false);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(2, 2, 2), 70)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.North))
            .Text();
        scene.Idle(80);

        scene.RotateCameraY(-60 - 90 - 30);
        scene.Idle(40);

        Vector3d v = Points.BlockSurface(new BlockPos(2, 2, 2), Direction.West);
        var bb = SceneBox.At(v).Inflate(0.125f, 0.5, 0.5);
        v = v + Points.At(0, 0, 0.5);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, new object(), bb, 45);
        scene.Overlay.ShowControls(v, PointFrom.Left, 40)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.Processing.ConnectCrafters(new BlockPos(2, 2, 2), new BlockPos(1, 2, 2));
        scene.Idle(40);
        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(2, 2, 2, 1, 2, 2), 70)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(v)
            .Text();
        scene.Idle(80);
        scene.Overlay.ShowControls(v + Points.At(0, 1, 0), PointFrom.Left, 20)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.Processing.ConnectCrafters(new BlockPos(2, 3, 2), new BlockPos(1, 3, 2));
        scene.Idle(20);
        scene.Overlay.ShowControls(v + Points.At(0, -1, 0), PointFrom.Left, 20)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.Processing.ConnectCrafters(new BlockPos(2, 1, 2), new BlockPos(1, 1, 2));
        scene.Idle(20);
        scene.Overlay.ShowControls(v + Points.At(0.5, -0.5, 0), PointFrom.Left, 20)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.Processing.ConnectCrafters(new BlockPos(2, 1, 2), new BlockPos(2, 2, 2));
        scene.Idle(10);
        scene.Overlay.ShowControls(v + Points.At(0.5, 0.5, 0), PointFrom.Left, 20)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.Processing.ConnectCrafters(new BlockPos(2, 2, 2), new BlockPos(2, 3, 2));
        scene.Idle(20);

        scene.RotateCameraY(90 + 30);
        scene.Idle(40);
        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(1, 1, 2, 2, 3, 2), 70)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(60);
        scene.Overlay.ShowControls(Points.CenterOf(new BlockPos(4, 2, 2)), PointFrom.Down, 40).WithItem(planks);
        scene.Idle(7);
        scene.World.CreateItemOnBelt(new BlockPos(4, 1, 2), Direction.East, Named.VanillaItem("oak_planks", 16));
        scene.Idle(22);

        scene.World.RemoveItemsFromBelt(new BlockPos(3, 1, 2));
        BlockPos[] positions =
        { new BlockPos(2, 3, 2), new BlockPos(1, 3, 2), new BlockPos(1, 2, 2),
            new BlockPos(2, 1, 2), new BlockPos(1, 1, 2) };

        foreach (BlockPos pos in positions)
        {
            scene.Processing.FillCrafter(pos, planks);
            scene.Idle(1);
        }
    }

    internal static void Covers(SceneBuilder scene)
    {
        scene.Title("mechanical_crafter_covers");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        scene.World.SetBlock(new BlockPos(2, 2, 2), Named.VanillaBlock("air"), false);

        Selection kinetics = scene.Select.FromTo(3, 1, 2, 3, 1, 5);
        scene.World.SetKineticSpeed(scene.Select.FromTo(1, 2, 2, 3, 1, 2), 0);

        scene.World.ShowSection(scene.Select.Position(3, 2, 2), Direction.East);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(2, 1, 2), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(1, 2, 2), Direction.West);
        scene.Idle(5);

        ItemInstance iron = Named.VanillaItem("iron_ingot");

        scene.Processing.FillCrafter(new BlockPos(3, 2, 2), iron);
        scene.Idle(5);
        scene.Processing.FillCrafter(new BlockPos(2, 1, 2), iron);
        scene.Idle(5);
        scene.Processing.FillCrafter(new BlockPos(1, 2, 2), iron);
        scene.Idle(5);

        Selection emptyCrafter = scene.Select.Position(2, 2, 2);
        scene.Overlay.ShowOutlineWithText(emptyCrafter, 90)
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .Text()
            .PlaceNearTarget();
        scene.Idle(70);
        scene.World.RestoreBlocks(emptyCrafter);
        scene.World.ShowSection(emptyCrafter, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(2, 3, 2), Direction.Down);
        scene.World.ShowSection(kinetics, Direction.North);
        scene.Idle(5);
        scene.World.SetKineticSpeed(scene.Select.FromTo(3, 1, 2, 1, 2, 2), -32);
        scene.World.SetKineticSpeed(scene.Select.Position(3, 1, 2).Add(emptyCrafter), 32);

        scene.Idle(20);

        scene.Overlay.ShowText(90)
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PointAt(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.North))
            .Text()
            .PlaceNearTarget();
        scene.Idle(100);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.North) + Points.At(0.5, 0, 0),
            PointFrom.Right, 50)
            .WithItem(Named.Item("crafter_slot_cover"))
            .RightClick();
        scene.Idle(7);
        scene.World.ModifyBlockEntityTag(emptyCrafter, compound => compound.PutBoolean("Cover", true));
        scene.Idle(130);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 2), Direction.West), PointFrom.Left, 40)
            .WithItem(Named.VanillaItem("bucket"));
        scene.Idle(50);
        scene.World.ShowSection(scene.Select.Position(4, 2, 2), Direction.Down);

        scene.Processing.ConnectCrafters(new BlockPos(3, 2, 2), new BlockPos(2, 2, 2));
        scene.Idle(5);
        scene.Processing.ConnectCrafters(new BlockPos(2, 1, 2), new BlockPos(2, 2, 2));
        scene.Idle(5);
        scene.Processing.ConnectCrafters(new BlockPos(1, 2, 2), new BlockPos(2, 2, 2));
        scene.Idle(10);

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(3, 2, 2, 1, 2, 2).Add(scene.Select.Position(2, 1, 2)), 80)
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.North))
            .Text()
            .PlaceNearTarget();
        scene.Idle(60);

        SceneActor ingot = scene.World.CreateItemEntity(Points.CenterOf(4, 4, 2), Points.At(0, 0.2, 0), iron);
        scene.Idle(17);
        scene.World.RemoveEntity(ingot);
        scene.Processing.FillCrafter(new BlockPos(3, 2, 2), iron);
        ingot = scene.World.CreateItemEntity(Points.CenterOf(4, 4, 2), Points.At(0, 0.2, 0), iron);
        scene.Idle(17);
        scene.World.RemoveEntity(ingot);
        scene.Processing.FillCrafter(new BlockPos(2, 1, 2), iron);
        ingot = scene.World.CreateItemEntity(Points.CenterOf(4, 4, 2), Points.At(0, 0.2, 0), iron);
        scene.Idle(17);
        scene.World.RemoveEntity(ingot);
        scene.Processing.FillCrafter(new BlockPos(1, 2, 2), iron);
    }
}

using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class MechanicalSawScenes
{
    internal static void Processing(SceneBuilder scene)
    {
        scene.Title("mechanical_saw_processing");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        var shaftPos = new BlockPos(2, 1, 3);
        scene.World.SetBlock(shaftPos, Named.Block("shaft").With("axis", "z"), false);

        var sawPos = new BlockPos(2, 1, 2);
        Selection sawSelect = scene.Select.Position(sawPos);
        scene.World.ModifyBlockEntityTag(sawSelect, nbt => nbt.PutInt("RecipeIndex", 0));

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(2, 1, 3, 2, 1, 5), Direction.Down);
        scene.Idle(10);
        scene.Effects.RotationDirectionIndicator(shaftPos);
        scene.World.ShowSection(sawSelect, Direction.Down);
        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(sawPos, Direction.West))
            .PlaceNearTarget();
        scene.Idle(45);

        ItemInstance log = Named.VanillaItem("oak_log");
        ItemInstance strippedLog = Named.VanillaItem("stripped_oak_log");
        ItemInstance planks = Named.VanillaItem("oak_planks");

        Vector3d itemSpawn = Points.CenterOf(sawPos.Above().West());
        SceneActor logItem = scene.World.CreateItemEntity(itemSpawn, Points.At(0, 0, 0), log);
        scene.Idle(12);

        scene.Overlay.ShowControls(itemSpawn, PointFrom.Down, 20).WithItem(log);
        scene.Idle(10);

        scene.World.PushEntity(logItem, Points.At(0.05, 0.2, 0));
        scene.Idle(12);

        scene.World.RemoveEntity(logItem);
        scene.World.CreateItemOnBeltLike(sawPos, Direction.West, log);
        scene.Idle(50);

        logItem = scene.World.CreateItemEntity(Points.TopOf(sawPos) + Points.At(0.5, -0.1, 0),
            Points.At(0.05, 0.18, 0), strippedLog);
        scene.Idle(12);
        scene.Overlay.ShowControls(itemSpawn + Points.At(2, 0, 0), PointFrom.Down, 20).WithItem(strippedLog);
        scene.Idle(30);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(sawPos, Direction.UP))
            .PlaceNearTarget();
        scene.Idle(70);

        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -2 * f);
        scene.Effects.RotationDirectionIndicator(shaftPos);
        scene.World.PushEntity(logItem, Points.At(-0.05, 0.2, 0));
        scene.Idle(12);

        scene.World.RemoveEntity(logItem);
        scene.World.CreateItemOnBeltLike(sawPos, Direction.East, strippedLog);
        scene.Idle(25);

        logItem = scene.World.CreateItemEntity(Points.TopOf(sawPos) + Points.At(-0.5, -0.1, 0),
            Points.At(-0.05, 0.18, 0), planks);
        scene.Idle(22);

        Selection otherBelt = scene.Select.FromTo(3, 1, 3, 4, 1, 2);
        Selection belt = scene.Select.FromTo(0, 1, 2, 1, 1, 3);

        scene.World.SetKineticSpeed(otherBelt, 0);
        scene.World.SetKineticSpeed(belt, 0);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);
        scene.World.RemoveEntity(logItem);
        scene.World.SetBlock(shaftPos, Named.Block("cogwheel").With("axis", "z"), true);
        scene.Idle(3);
        scene.AddKeyframe();

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 0.5f);

        SectionElement beltSection = scene.World.ShowIndependentSection(belt, Direction.East);
        scene.World.MoveSection(beltSection, Points.At(0, 100, 0), 0);
        scene.Idle(1);
        scene.World.RemoveItemsFromBelt(new BlockPos(1, 1, 2));
        scene.Idle(1);
        scene.World.SetKineticSpeed(belt, -64);
        scene.Idle(1);
        scene.World.MoveSection(beltSection, Points.At(0, -100, 0), 0);
        scene.Idle(3);

        SectionElement otherBeltSection = scene.World.ShowIndependentSection(otherBelt, Direction.West);
        scene.World.MoveSection(otherBeltSection, Points.At(0, 100, 0), 0);
        scene.Idle(1);
        scene.World.RemoveItemsFromBelt(new BlockPos(3, 1, 2));
        scene.Idle(1);
        scene.World.SetKineticSpeed(otherBelt, -64);
        scene.Idle(1);
        scene.World.MoveSection(otherBeltSection, Points.At(0, -100, 0), 0);
        scene.Idle(3);

        ItemInstance stone = Named.VanillaItem("stone");
        var firstBelt = new BlockPos(0, 1, 2);
        scene.Overlay.ShowText(60)
            .Text()
            .PointAt(Points.BlockSurface(firstBelt, Direction.West))
            .PlaceNearTarget();
        scene.Idle(40);
        scene.World.CreateItemOnBelt(firstBelt, Direction.West, stone);

        scene.Idle(40);
        Vector3d filter = Points.At(2.5, 1 + 13 / 16.0f, 2 + 5 / 16.0f);
        scene.Overlay.ShowFilterSlotInput(filter, Direction.UP, 80);
        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(filter)
            .PlaceNearTarget();
        scene.Idle(90);

        ItemInstance bricks = Named.VanillaItem("stone_bricks");
        scene.Overlay.ShowControls(filter, PointFrom.Down, 30).WithItem(bricks);
        scene.World.RemoveItemEntities();
        scene.Idle(7);
        scene.Machines.SetFilter(sawPos, bricks);
        scene.Idle(10);
        scene.World.CreateItemOnBelt(firstBelt, Direction.West, stone);
        scene.Idle(50);

        scene.MarkAsFinished();
        scene.Overlay.ShowText(100)
            .Text()
            .ColorCode(Palette.Red)
            .PointAt(filter)
            .PlaceNearTarget();
        scene.Idle(65);
        scene.World.RemoveItemEntities();
    }

    internal static void TreeCutting(SceneBuilder scene)
    {
        scene.Title("mechanical_saw_breaker");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ScaleSceneView(0.9f);
        scene.World.SetBlock(new BlockPos(2, 0, 2), Named.VanillaBlock("grass_block"), false);
        scene.World.ShowSection(scene.Select.Layer(0).Add(scene.Select.Position(3, 1, 1)).Add(scene.Select.Position(1,
            1, 2)), Direction.UP);

        scene.World.SetKineticSpeed(scene.Select.Position(5, 0, 1), -8);
        scene.World.SetKineticSpeed(scene.Select.FromTo(3, 1, 2, 5, 1, 2), 16);

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 2, 5, 1, 2), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(3, 1, 2), Direction.Down);

        scene.Idle(20);
        scene.World.ShowSection(scene.Select.FromTo(2, 1, 2, 2, 3, 2), Direction.UP);
        scene.World.ShowSection(scene.Select.LayersFrom(4), Direction.UP);

        var breakingPos = new BlockPos(2, 1, 2);
        scene.Idle(5);
        for (int i = 0; i < 10; i++)
        {
            scene.Idle(10);
            scene.World.IncrementBlockBreakingProgress(breakingPos);
            if (i == 1)
            {
                scene.Overlay.ShowText(80)
                    .AttachKeyFrame()
                    .PlaceNearTarget()
                    .PointAt(Points.BlockSurface(breakingPos, Direction.West))
                    .Text();
            }
        }

        scene.World.ReplaceBlocks(scene.Select.FromTo(2, 2, 2, 2, 6, 2), Named.VanillaBlock("air"), true);

        scene.World.DestroyBlock(new BlockPos(3, 5, 0));
        scene.World.DestroyBlock(new BlockPos(0, 4, 1));
        scene.World.DestroyBlock(new BlockPos(2, 6, 1));
        scene.World.DestroyBlock(new BlockPos(1, 4, 0));
        scene.World.DestroyBlock(new BlockPos(1, 6, 2));
        scene.World.DestroyBlock(new BlockPos(1, 5, 3));
        scene.World.DestroyBlock(new BlockPos(0, 4, 3));

        scene.World.ReplaceBlocks(scene.Select.LayersFrom(4), Named.VanillaBlock("air"), false);

        for (int i = 0; i < 5; i++)
        {
            Vector3d dropPos = Points.CenterOf(breakingPos.Above(i));
            float distance = (float)(dropPos - Points.CenterOf(breakingPos)).Length;
            scene.World.CreateItemEntity(dropPos, Points.At(-distance / 20, 0, 0), Named.VanillaItem("oak_log"));
        }

        scene.Idle(35);
        scene.World.DestroyBlock(new BlockPos(1, 1, 2));
        scene.World.HideSection(scene.Select.LayersFrom(2).Add(scene.Select.FromTo(2, 1, 2, 1, 1, 3)), Direction.UP);
        scene.World.RemoveItemEntities();
        scene.Idle(15);
        scene.World.SetBlocks(scene.Select.FromTo(2, 1, 2, 1, 20, 3), Named.VanillaBlock("jungle_log"), false);
        scene.World.ShowSection(scene.Select.LayersFrom(2).Add(scene.Select.FromTo(2, 1, 2, 1, 1, 3)), Direction.UP);
        scene.Idle(15);

        scene.World.HideSection(scene.Select.FromTo(2, 1, 2, 1, 1, 3).Subtract(scene.Select.Position(breakingPos)),
            Direction.West);
        scene.Idle(10);
        scene.Overlay.ShowOutlineWithText(scene.Select.Position(breakingPos), 90)
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .Text();

        scene.Idle(25);
        for (int i = 0; i < 10; i++)
        {
            scene.Idle(10);
            scene.World.IncrementBlockBreakingProgress(breakingPos);
        }

        for (int i = 0; i < 30; i++)
        {
            scene.World.ReplaceBlocks(scene.Select.FromTo(2, i + 1, 2, 1, i + 1, 3), Named.VanillaBlock("air"), true);
            for (int x = 1; x <= 2; x++)
            {
                for (int z = 2; z <= 3; z++)
                {
                    Vector3d dropPos = Points.CenterOf(x, i + 1, z);
                    float distance = (float)(dropPos - Points.CenterOf(breakingPos)).Length;
                    scene.World.CreateItemEntity(dropPos, Points.At(-distance / 20, 0, 0),
                        Named.VanillaItem("jungle_log"));
                }
            }
            scene.Idle(1);
        }
    }

    internal static void Contraption(SceneBuilder scene)
    {
        scene.Title("mechanical_saw_contraption");
        scene.ConfigureBasePlate(1, 0, 6);
        scene.ScaleSceneView(0.9f);
        scene.World.SetBlock(new BlockPos(2, 0, 3), Named.VanillaBlock("grass_block"), false);
        scene.World.ShowSection(scene.Select.Layer(0).Add(scene.Select.Position(3, 1, 1)).Add(scene.Select.Position(1,
            1, 2)).Add(scene.Select.Position(2, 1, 4)), Direction.UP);

        Selection kinetics = scene.Select.FromTo(6, 1, 2, 6, 1, 6);

        scene.Idle(5);
        SectionElement pistonHead = scene.World.ShowIndependentSection(scene.Select.FromTo(6, 1, 1, 8, 1, 1),
            Direction.Down);
        scene.World.MoveSection(pistonHead, Points.At(0, 0, 1), 0);
        scene.World.ShowSection(kinetics, Direction.Down);
        scene.Idle(5);
        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.FromTo(5, 1, 3, 5, 1, 2),
            Direction.Down);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(4, 1, 3), Direction.East, contraption);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(4, 1, 2), Direction.East, contraption);
        scene.Idle(5);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(new BlockPos(4, 1, 3)))
            .Text();
        scene.Idle(70);

        Selection saws = scene.Select.FromTo(4, 1, 2, 4, 1, 3);

        Selection tree = scene.Select.FromTo(2, 1, 3, 2, 7, 3).Add(scene.Select.LayersFrom(3));
        scene.World.ShowSection(tree, Direction.UP);
        scene.World.SetKineticSpeed(scene.Select.Position(5, 0, 6), -8);
        scene.World.SetKineticSpeed(kinetics, 16);
        scene.World.SetKineticSpeed(saws, 16);
        scene.World.MoveSection(pistonHead, Points.At(-1, 0, 0), 20);
        scene.World.MoveSection(contraption, Points.At(-1, 0, 0), 20);
        scene.Idle(20);

        var breakingPos = new BlockPos(2, 1, 3);

        for (int i = 0; i < 10; i++)
        {
            scene.Idle(3);
            scene.World.IncrementBlockBreakingProgress(breakingPos);
            if (i == 2)
            {
                scene.Overlay.ShowText(80)
                    .PlaceNearTarget()
                    .PointAt(Points.BlockSurface(breakingPos, Direction.West))
                    .Text();
            }
        }

        scene.World.ReplaceBlocks(scene.Select.FromTo(2, 2, 3, 2, 6, 3), Named.VanillaBlock("air"), true);
        scene.World.DestroyBlock(new BlockPos(4, 5, 1));
        scene.World.DestroyBlock(new BlockPos(1, 4, 2));
        scene.World.DestroyBlock(new BlockPos(3, 6, 2));
        scene.World.DestroyBlock(new BlockPos(2, 4, 1));
        scene.World.DestroyBlock(new BlockPos(2, 6, 3));
        scene.World.DestroyBlock(new BlockPos(2, 5, 2));
        scene.World.DestroyBlock(new BlockPos(1, 4, 2));
        scene.World.ReplaceBlocks(scene.Select.LayersFrom(4), Named.VanillaBlock("air"), false);

        for (int i = 0; i < 5; i++)
        {
            Vector3d dropPos = Points.CenterOf(breakingPos.Above(i));
            float distance = (float)(dropPos - Points.CenterOf(breakingPos)).Length;
            scene.World.CreateItemEntity(dropPos, Points.At(-distance / 20, 0, 0), Named.VanillaItem("oak_log"));
        }

        scene.World.MoveSection(pistonHead, Points.At(-1, 0, 0), 20);
        scene.World.MoveSection(contraption, Points.At(-1, 0, 0), 20);
        scene.Idle(20);
        scene.World.SetKineticSpeed(saws, 0);
        scene.Idle(20);

        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);
        scene.World.MoveSection(pistonHead, Points.At(2, 0, 0), 40);
        scene.World.MoveSection(contraption, Points.At(2, 0, 0), 40);
        scene.World.HideSection(tree, Direction.UP);
        scene.Idle(40);

        scene.World.RestoreBlocks(tree);
        scene.World.RemoveItemEntities();
        scene.World.GlueBlockOnto(new BlockPos(5, 2, 2), Direction.Down, contraption);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(5, 2, 2), Direction.West))
            .SharedText("storage_on_contraption");
        scene.Idle(70);

        scene.World.ShowSection(tree, Direction.Down);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);
        scene.World.SetKineticSpeed(saws, 16);
        scene.World.MoveSection(pistonHead, Points.At(-1, 0, 0), 20);
        scene.World.MoveSection(contraption, Points.At(-1, 0, 0), 20);
        scene.Idle(20);

        for (int i = 0; i < 10; i++)
        {
            scene.Idle(3);
            scene.World.IncrementBlockBreakingProgress(breakingPos);
        }

        scene.World.ReplaceBlocks(scene.Select.FromTo(2, 2, 3, 2, 6, 3), Named.VanillaBlock("air"), true);
        scene.World.DestroyBlock(new BlockPos(4, 5, 1));
        scene.World.DestroyBlock(new BlockPos(1, 4, 2));
        scene.World.DestroyBlock(new BlockPos(3, 6, 2));
        scene.World.DestroyBlock(new BlockPos(2, 4, 1));
        scene.World.DestroyBlock(new BlockPos(2, 6, 3));
        scene.World.DestroyBlock(new BlockPos(2, 5, 2));
        scene.World.DestroyBlock(new BlockPos(1, 4, 2));
        scene.World.ReplaceBlocks(scene.Select.LayersFrom(4), Named.VanillaBlock("air"), false);

        scene.World.MoveSection(pistonHead, Points.At(-1, 0, 0), 20);
        scene.World.MoveSection(contraption, Points.At(-1, 0, 0), 20);
        scene.Idle(20);
        scene.World.SetKineticSpeed(saws, 0);
        scene.Idle(10);
        scene.Overlay.ShowControls(Points.TopOf(3, 2, 2), PointFrom.Down, 60).WithItem(Named.VanillaItem("oak_log"));
        scene.Idle(20);
    }
}

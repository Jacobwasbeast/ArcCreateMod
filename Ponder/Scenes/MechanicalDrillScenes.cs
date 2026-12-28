using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class MechanicalDrillScenes
{
    internal static void Breaker(SceneBuilder scene)
    {
        scene.Title("mechanical_drill");
        scene.ConfigureBasePlate(0, 0, 5);

        scene.World.SetKineticSpeed(scene.Select.Layer(0), -8);
        scene.World.SetKineticSpeed(scene.Select.Layer(1), 16);

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 2, 5, 1, 2), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(3, 1, 2), Direction.East);
        scene.Idle(20);

        var breakingPos = new BlockPos(2, 1, 2);

        scene.World.ShowSection(scene.Select.Position(2, 1, 2), Direction.Down);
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
                    .PointAt(Points.TopOf(breakingPos))
                    .Text();
            }
        }

        scene.World.HideSection(scene.Select.Position(breakingPos), Direction.UP);
        SceneActor plankEntity = scene.World.CreateItemEntity(Points.CenterOf(breakingPos), Points.At(0, 0.1f, 0),
            Named.VanillaItem("oak_planks"));
        scene.Idle(20);
        scene.Idle(15);

        scene.World.RemoveEntity(plankEntity);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => 4 * f);
        scene.Effects.RotationSpeedIndicator(breakingPos.East(3));
        scene.Idle(5);
        scene.World.SetBlock(breakingPos, Named.VanillaBlock("oak_planks"), false);
        scene.World.ShowSection(scene.Select.Position(breakingPos), Direction.Down);

        scene.Idle(5);
        for (int i = 0; i < 10; i++)
        {
            scene.Idle(3);
            scene.World.IncrementBlockBreakingProgress(breakingPos);
            if (i == 2)
            {
                scene.Overlay.ShowText(80)
                    .AttachKeyFrame()
                    .PlaceNearTarget()
                    .PointAt(Points.TopOf(breakingPos.East()))
                    .Text();
            }
        }

        scene.World.CreateItemEntity(Points.CenterOf(breakingPos), Points.At(0, 0.1f, 0),
            Named.VanillaItem("oak_planks"));
        scene.Idle(50);
    }

    internal static void Contraption(SceneBuilder scene)
    {
        scene.Title("mechanical_drill_contraption");
        scene.ConfigureBasePlate(0, 0, 6);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        Selection kinetics = scene.Select.FromTo(5, 1, 2, 5, 1, 6);

        scene.Idle(5);
        SectionElement pistonHead = scene.World.ShowIndependentSection(scene.Select.FromTo(5, 1, 1, 7, 1, 1),
            Direction.Down);
        scene.World.MoveSection(pistonHead, Points.At(0, 0, 1), 0);
        scene.World.ShowSection(kinetics, Direction.Down);
        scene.Idle(5);
        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.FromTo(4, 2, 3, 4, 1, 2),
            Direction.Down);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(3, 1, 3), Direction.East, contraption);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(3, 1, 2), Direction.East, contraption);
        scene.World.ShowSectionAndMerge(scene.Select.Position(3, 2, 3), Direction.East, contraption);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(3, 2, 2), Direction.East, contraption);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(new BlockPos(3, 2, 3)))
            .Text();
        scene.Idle(70);

        Selection drills = scene.Select.FromTo(3, 1, 2, 3, 2, 3);

        Selection planks = scene.Select.FromTo(1, 1, 2, 1, 2, 3);
        scene.World.ShowSection(planks, Direction.Down);
        scene.World.SetKineticSpeed(scene.Select.Position(4, 0, 6), -8);
        scene.World.SetKineticSpeed(kinetics, 16);
        scene.World.SetKineticSpeed(drills, 16);
        scene.World.MoveSection(pistonHead, Points.At(-1, 0, 0), 20);
        scene.World.MoveSection(contraption, Points.At(-1, 0, 0), 20);
        scene.Idle(20);
        scene.World.SetKineticSpeed(drills, 64);

        var p1 = new BlockPos(1, 1, 2);
        var p2 = new BlockPos(1, 1, 3);
        var p3 = new BlockPos(1, 2, 2);
        var p4 = new BlockPos(1, 2, 3);

        for (int i = 0; i < 10; i++)
        {
            scene.Idle(3);
            scene.World.IncrementBlockBreakingProgress(p1);
            scene.World.IncrementBlockBreakingProgress(p2);
            scene.World.IncrementBlockBreakingProgress(p3);
            scene.World.IncrementBlockBreakingProgress(p4);
            if (i == 2)
            {
                scene.Overlay.ShowText(80)
                    .PlaceNearTarget()
                    .PointAt(Points.TopOf(p3))
                    .Text();
            }
        }

        Vector3d m = Points.At(-0.1, 0, 0);
        ItemInstance item = Named.VanillaItem("oak_planks");
        scene.World.CreateItemEntity(Points.CenterOf(p1), m, item);
        scene.World.CreateItemEntity(Points.CenterOf(p2), m, item);
        scene.World.CreateItemEntity(Points.CenterOf(p3), m, item);
        scene.World.CreateItemEntity(Points.CenterOf(p4), m, item);

        scene.World.SetKineticSpeed(drills, 16);
        scene.World.MoveSection(pistonHead, Points.At(-1, 0, 0), 20);
        scene.World.MoveSection(contraption, Points.At(-1, 0, 0), 20);
        scene.Idle(20);
        scene.World.SetKineticSpeed(drills, 0);
        scene.Idle(20);

        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);
        scene.World.MoveSection(pistonHead, Points.At(2, 0, 0), 40);
        scene.World.MoveSection(contraption, Points.At(2, 0, 0), 40);
        scene.World.HideSection(planks, Direction.UP);
        scene.Idle(40);

        scene.World.SetBlocks(planks, Named.VanillaBlock("oak_planks"), false);
        scene.World.RemoveItemEntities();
        scene.World.GlueBlockOnto(new BlockPos(4, 3, 2), Direction.Down, contraption);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(4, 3, 2), Direction.West))
            .SharedText("storage_on_contraption");
        scene.Idle(70);

        scene.World.ShowSection(planks, Direction.Down);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);
        scene.World.SetKineticSpeed(drills, 16);
        scene.World.MoveSection(pistonHead, Points.At(-1, 0, 0), 20);
        scene.World.MoveSection(contraption, Points.At(-1, 0, 0), 20);

        scene.Idle(20);
        scene.World.SetKineticSpeed(drills, 64);

        for (int i = 0; i < 10; i++)
        {
            scene.Idle(3);
            scene.World.IncrementBlockBreakingProgress(p1);
            scene.World.IncrementBlockBreakingProgress(p2);
            scene.World.IncrementBlockBreakingProgress(p3);
            scene.World.IncrementBlockBreakingProgress(p4);
        }

        scene.World.SetKineticSpeed(drills, 16);
        scene.World.MoveSection(pistonHead, Points.At(-1, 0, 0), 20);
        scene.World.MoveSection(contraption, Points.At(-1, 0, 0), 20);
        scene.Idle(20);
        scene.World.SetKineticSpeed(drills, 0);
        scene.Idle(10);
        scene.Overlay.ShowControls(Points.TopOf(2, 3, 2), PointFrom.Down, 60).WithItem(Named.VanillaItem("oak_planks"));
        scene.Idle(20);
    }
}

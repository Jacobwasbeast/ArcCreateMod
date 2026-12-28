using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class RollerScenes
{
    internal static void ClearAndPave(SceneBuilder scene)
    {
        scene.Title("mechanical_roller_pave");
        scene.ConfigureBasePlate(0, 0, 9);
        scene.ScaleSceneView(0.75f);
        scene.SetSceneOffsetY(-1);
        scene.ShowBasePlate();
        scene.Idle(5);

        var stationPos = new BlockPos(7, 1, 1);
        Selection gantryPole = scene.Select.FromTo(9, 5, 4, 1, 5, 4);
        Selection cogs = scene.Select.FromTo(9, 0, 4, 9, 4, 4);
        Selection gantryCar = scene.Select.FromTo(7, 2, 8, 7, 4, 8);
        var bogeyPos = new BlockPos(7, 2, 4);
        Selection someRubble = scene.Select.FromTo(2, 1, 3, 3, 2, 5).Subtract(scene.Select.FromTo(3, 1, 4, 2, 1, 4));
        Selection chest = scene.Select.FromTo(7, 2, 5, 8, 3, 5);
        Selection rollers = scene.Select.FromTo(6, 2, 3, 6, 2, 5);
        Selection train = scene.Select.FromTo(8, 3, 4, 7, 2, 4);
        var controlsPos = new BlockPos(7, 3, 4);

        for (int i = 8; i >= 0; i--)
        {
            scene.World.ShowSection(scene.Select.Position(i, 1, 4), Direction.Down);
            scene.Idle(1);
        }

        scene.Special.MovePointOfInterest(new BlockPos(0, 3, 4));
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(stationPos), Direction.Down);
        scene.Idle(5);
        ParrotElement birbLink = scene.Special.CreateBirb(Points.CenterOf(8, 3, 4),
            ParrotPose.FacePointOfInterest);
        SectionElement trainLink = scene.World.ShowIndependentSection(train, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(rollers, Direction.East, trainLink);
        scene.Idle(15);
        scene.World.CycleProperty(stationPos, "assembling");
        scene.Machines.AnimateTrainStation(stationPos, true);

        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(new BlockPos(6, 2, 4)))
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget();
        scene.Idle(70);

        scene.World.CycleProperty(stationPos, "assembling");
        scene.Machines.AnimateTrainStation(stationPos, false);
        scene.World.ShowSection(someRubble, Direction.Down);
        scene.Machines.ToggleControls(controlsPos);

        scene.World.MoveSection(trainLink, Points.At(-1.5, 0, 0), 30);
        scene.Special.MoveParrot(birbLink, Points.At(-1.5, 0, 0), 30);
        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), -100);
        scene.Machines.AnimateBogey(bogeyPos, 1.5f, 30);
        scene.Idle(30);
        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), 0);

        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(2, 2, 4)), PointFrom.Down, 70).Showing(SceneIcon.Pave);

        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(new BlockPos(2, 2, 4)))
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget();

        for (int i = 0; i < 10; i++)
        {
            scene.Idle(3);
            scene.World.IncrementBlockBreakingProgress(new BlockPos(3, 1, 5));
            scene.World.IncrementBlockBreakingProgress(new BlockPos(3, 1, 3));
            scene.World.IncrementBlockBreakingProgress(new BlockPos(3, 2, 5));
        }

        scene.World.MoveSection(trainLink, Points.At(-1, 0, 0), 20);
        scene.Special.MoveParrot(birbLink, Points.At(-1, 0, 0), 20);
        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), -100);
        scene.Machines.AnimateBogey(bogeyPos, 1.0f, 20);
        scene.Idle(20);
        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), 0);

        for (int i = 0; i < 10; i++)
        {
            scene.Idle(3);
            scene.World.IncrementBlockBreakingProgress(new BlockPos(2, 2, 4));
            scene.World.IncrementBlockBreakingProgress(new BlockPos(2, 1, 3));
        }

        scene.World.MoveSection(trainLink, Points.At(-2, 0, 0), 40);
        scene.Special.MoveParrot(birbLink, Points.At(-2, 0, 0), 40);
        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), -100);
        scene.Machines.AnimateBogey(bogeyPos, 2.0f, 40);
        scene.Idle(40);
        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), 0);

        scene.Special.HideElement(birbLink, Direction.UP);
        scene.World.HideIndependentSection(trainLink, Direction.UP);
        scene.Idle(15);

        birbLink = scene.Special.CreateBirb(Points.CenterOf(8, 3, 4), ParrotPose.FacePointOfInterest);
        trainLink = scene.World.ShowIndependentSection(train, Direction.Down);
        scene.Machines.ToggleControls(controlsPos);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(rollers, Direction.East, trainLink);
        scene.Idle(15);
        scene.World.CycleProperty(stationPos, "assembling");
        scene.Machines.AnimateTrainStation(stationPos, true);
        scene.World.HideSection(someRubble, Direction.Down);

        Vector3d filterSlot = Points.At(6.75 - 1 / 16.0f, 3, 3.25 + 1 / 16.0f);
        scene.Overlay.ShowFilterSlotInput(filterSlot, Direction.UP, 60);
        scene.Overlay.ShowText(60)
            .PointAt(filterSlot + Points.At(-0.125, 0, 0))
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget();
        scene.Idle(50);

        BlockState paveMaterial = Named.VanillaBlock("andesite");
        ItemInstance paveItem = new ItemInstance(paveMaterial.GetBlock());
        scene.Overlay.ShowControls(filterSlot, PointFrom.Down, 40).WithItem(paveItem);
        scene.Idle(7);
        scene.Machines.SetFilter(rollers, paveItem);
        scene.Idle(20);

        scene.World.ShowSectionAndMerge(chest, Direction.Down, trainLink);
        scene.Idle(15);
        scene.Overlay.ShowText(70)
            .PointAt(Points.TopOf(new BlockPos(7, 3, 5)))
            .Text()
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.RestoreBlocks(someRubble);
        scene.World.CycleProperty(stationPos, "assembling");
        scene.Machines.AnimateTrainStation(stationPos, false);
        scene.World.ShowSection(someRubble, Direction.Down);
        scene.Machines.ToggleControls(controlsPos);
        scene.World.ShowSection(someRubble, Direction.Down);

        scene.World.MoveSection(trainLink, Points.At(-1.5, 0, 0), 30);
        scene.Special.MoveParrot(birbLink, Points.At(-1.5, 0, 0), 30);
        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), -100);
        scene.Machines.AnimateBogey(bogeyPos, 1.5f, 30);

        scene.World.ReplaceBlocks(scene.Select.FromTo(5, 0, 3, 5, 0, 5), paveMaterial, true);
        scene.Idle(20);
        scene.World.ReplaceBlocks(scene.Select.FromTo(4, 0, 3, 4, 0, 5), paveMaterial, true);
        scene.Idle(10);

        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), 0);

        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(new BlockPos(5, 0, 3)))
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget();

        for (int i = 0; i < 10; i++)
        {
            scene.Idle(3);
            scene.World.IncrementBlockBreakingProgress(new BlockPos(3, 1, 5));
            scene.World.IncrementBlockBreakingProgress(new BlockPos(3, 1, 3));
            scene.World.IncrementBlockBreakingProgress(new BlockPos(3, 2, 5));
        }

        scene.World.MoveSection(trainLink, Points.At(-1, 0, 0), 20);
        scene.Special.MoveParrot(birbLink, Points.At(-1, 0, 0), 20);
        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), -100);
        scene.Machines.AnimateBogey(bogeyPos, 1.0f, 20);
        scene.Idle(10);
        scene.World.ReplaceBlocks(scene.Select.FromTo(3, 0, 3, 3, 0, 5), paveMaterial, true);
        scene.Idle(10);
        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), 0);

        for (int i = 0; i < 10; i++)
        {
            scene.Idle(3);
            scene.World.IncrementBlockBreakingProgress(new BlockPos(2, 2, 4));
            scene.World.IncrementBlockBreakingProgress(new BlockPos(2, 1, 3));
        }

        scene.World.MoveSection(trainLink, Points.At(-3, 0, 0), 60);
        scene.Special.MoveParrot(birbLink, Points.At(-3, 0, 0), 60);
        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), -100);
        scene.Machines.AnimateBogey(bogeyPos, 3.0f, 60);
        scene.Idle(10);
        scene.World.ReplaceBlocks(scene.Select.FromTo(2, 0, 3, 2, 0, 5), paveMaterial, true);
        scene.Idle(20);
        scene.World.ReplaceBlocks(scene.Select.FromTo(1, 0, 3, 1, 0, 5), paveMaterial, true);
        scene.Idle(20);
        scene.World.ReplaceBlocks(scene.Select.FromTo(0, 0, 3, 0, 0, 5), paveMaterial, true);
        scene.Idle(10);
        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), 0);

        scene.Special.HideElement(birbLink, Direction.UP);
        scene.World.HideIndependentSection(trainLink, Direction.UP);
        scene.Idle(5);
        scene.World.HideSection(scene.Select.FromTo(8, 1, 4, 0, 1, 4), Direction.South);
        scene.World.HideSection(scene.Select.Position(stationPos), Direction.UP);
        scene.Idle(10);

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(5, 0, 3, 0, 0, 5), 90)
            .PointAt(Points.TopOf(new BlockPos(3, 0, 4)))
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .Text()
            .PlaceNearTarget();
        scene.Idle(100);

        scene.World.ShowSection(gantryPole, Direction.Down);
        scene.World.ShowSection(cogs, Direction.West);
        scene.Idle(10);
        SectionElement gantryLink = scene.World.ShowIndependentSection(gantryCar, Direction.UP);
        scene.World.MoveSection(gantryLink, Points.At(0, 0, -4), 0);
        scene.Idle(10);
        SectionElement gantryLink2 = scene.World.ShowIndependentSection(rollers, Direction.East);
        scene.Idle(5);
        SectionElement gantryLink3 = scene.World.ShowIndependentSection(chest, Direction.South);
        scene.World.MoveSection(gantryLink3, Points.At(0, 0, -2), 0);
        scene.Idle(15);

        paveMaterial = Named.VanillaBlock("grass_block");
        paveItem = new ItemInstance(paveMaterial.GetBlock());
        scene.Overlay.ShowControls(filterSlot, PointFrom.Down, 40).WithItem(paveItem);
        scene.Idle(7);
        scene.Machines.SetFilter(rollers, paveItem);
        scene.Idle(20);

        scene.Overlay.ShowText(110)
            .Independent()
            .AttachKeyFrame()
            .Text();
        scene.Idle(20);

        scene.World.MoveSection(gantryLink, Points.At(-5.5, 0, 0), 110);
        scene.World.MoveSection(gantryLink2, Points.At(-5.5, 0, 0), 110);
        scene.World.MoveSection(gantryLink3, Points.At(-5.5, 0, 0), 110);
        scene.World.SetKineticSpeed(gantryPole, 48);

        for (int i = 0; i < 5; i++)
            scene.World.SetKineticSpeed(scene.Select.Position(9, i, 4), i % 2 == 0 ? -48 : 48);
        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), -100);
        for (int i = 0; i < 5; i++)
        {
            scene.World.ReplaceBlocks(scene.Select.FromTo(5 - i, 0, 3, 5 - i, 0, 5), paveMaterial,
                true);
            scene.Idle(20);
        }
        scene.World.ReplaceBlocks(scene.Select.FromTo(0, 0, 3, 0, 0, 5), paveMaterial, true);
        scene.Idle(10);

        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 2, 3 + i), 0);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);
    }

    internal static void Fill(SceneBuilder scene)
    {
        scene.Title("mechanical_roller_fill");
        scene.ConfigureBasePlate(0, 0, 9);
        scene.ScaleSceneView(0.625f);
        scene.SetSceneOffsetY(-3);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        var stationPos = new BlockPos(7, 5, 1);
        var controlsPos = new BlockPos(7, 7, 4);
        var bogeyPos = new BlockPos(7, 6, 4);
        Selection train = scene.Select.FromTo(8, 6, 4, 7, 7, 5);
        Selection rollers = scene.Select.FromTo(6, 6, 3, 6, 6, 5);

        scene.Special.MovePointOfInterest(new BlockPos(0, 7, 4));

        for (int i = 8; i >= 0; i--)
        {
            scene.World.ShowSection(scene.Select.FromTo(i, 4, 3, i, 5, 5), Direction.Down);
            scene.Idle(1);
        }

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(8, 1, 2, 6, 4, 2), Direction.Down);
        scene.World.ShowSection(scene.Select.FromTo(8, 1, 6, 6, 4, 6), Direction.Down);
        scene.Idle(5);

        scene.World.ShowSection(scene.Select.FromTo(7, 4, 1, 7, 5, 1), Direction.South);
        scene.Idle(5);

        SectionElement trainLink = scene.World.ShowIndependentSection(train, Direction.Down);
        ParrotElement birbLink = scene.Special.CreateBirb(Points.CenterOf(8, 7, 4),
            ParrotPose.FacePointOfInterest);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(rollers, Direction.East, trainLink);
        scene.Idle(15);

        Vector3d filterSlot = Points.At(6.75 - 1 / 16.0f, 7, 3.75 - 1 / 16.0f);
        scene.Overlay.ShowFilterSlotInput(filterSlot, Direction.UP, 60);
        scene.Overlay.ShowText(60)
            .PointAt(filterSlot + Points.At(-0.125, 0, 0))
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget();
        scene.Idle(70);

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(5, 3, 3, 0, 1, 5), 90)
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .Text()
            .PlaceNearTarget();
        scene.Idle(100);

        scene.Overlay.ShowControls(filterSlot, PointFrom.Down, 50).Showing(SceneIcon.Fill);
        scene.Idle(15);
        BlockState paveMaterial = Named.VanillaBlock("coarse_dirt");
        ItemInstance paveItem = new ItemInstance(paveMaterial.GetBlock());
        scene.Overlay.ShowControls(filterSlot + Points.At(0, 0, -6 / 16.0f), PointFrom.Up, 35).WithItem(paveItem);
        scene.Idle(7);
        scene.Machines.SetFilter(rollers, paveItem);
        scene.Idle(10);
        scene.World.CycleProperty(stationPos, "assembling");
        scene.Machines.AnimateTrainStation(stationPos, false);
        scene.Machines.ToggleControls(controlsPos);
        scene.Idle(20);

        scene.World.MoveSection(trainLink, Points.At(-5.5, 0, 0), 110);
        scene.Special.MoveParrot(birbLink, Points.At(-5.5, 0, 0), 110);
        scene.Machines.AnimateBogey(bogeyPos, 5.5f, 110);

        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 6, 3 + i), -100);

        for (int j = 0; j < 5; j++)
        {
            for (int i = 0; i < 3; i++)
            {
                scene.World.ShowSection(scene.Select.FromTo(5 - j, 3 - i, 3, 5 - j, 3 - i, 5), null);
                scene.Idle(2);
            }

            if (j == 2)
                scene.Overlay.ShowText(90)
                    .AttachKeyFrame()
                    .PointAt(Points.BlockSurface(new BlockPos(3, 2, 3), Direction.North))
                    .Text()
                    .PlaceNearTarget();

            scene.Idle(14);
        }

        for (int i = 0; i < 3; i++)
        {
            scene.World.ShowSection(scene.Select.FromTo(0, 3 - i, 3, 0, 3 - i, 5), null);
            scene.Idle(2);
        }

        scene.Idle(4);

        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 6, 3 + i), 0);

        scene.Idle(15);
        scene.World.HideSection(scene.Select.FromTo(5, 1, 3, 0, 3, 5), Direction.South);
        scene.World.HideIndependentSection(trainLink, Direction.UP);
        scene.Special.HideElement(birbLink, Direction.UP);
        scene.Idle(15);

        scene.Machines.ToggleControls(controlsPos);
        scene.Idle(15);

        scene.World.CycleProperty(stationPos, "assembling");
        scene.Machines.AnimateTrainStation(stationPos, true);
        birbLink = scene.Special.CreateBirb(Points.CenterOf(8, 7, 4), ParrotPose.FacePointOfInterest);
        trainLink = scene.World.ShowIndependentSection(train, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(rollers, Direction.East, trainLink);
        scene.Idle(25);

        scene.Overlay.ShowControls(filterSlot, PointFrom.Down, 40).Showing(SceneIcon.WideFill);
        scene.Idle(45);

        scene.World.CycleProperty(stationPos, "assembling");
        scene.Machines.AnimateTrainStation(stationPos, false);
        scene.Machines.ToggleControls(controlsPos);
        scene.Idle(20);

        scene.World.MoveSection(trainLink, Points.At(-5.5, 0, 0), 110);
        scene.Special.MoveParrot(birbLink, Points.At(-5.5, 0, 0), 110);
        scene.Machines.AnimateBogey(bogeyPos, 5.5f, 110);

        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 6, 3 + i), -100);

        for (int j = 0; j < 5; j++)
        {
            for (int i = 0; i < 3; i++)
            {
                scene.World.ShowSection(scene.Select.FromTo(5 - j, 3 - i, 1, 5 - j, 3 - i, 7), null);
                scene.Idle(2);
            }

            if (j == 2)
                scene.Overlay.ShowText(90)
                    .AttachKeyFrame()
                    .PointAt(Points.BlockSurface(new BlockPos(3, 2, 3), Direction.North))
                    .Text()
                    .PlaceNearTarget();

            scene.Idle(14);
        }

        for (int i = 0; i < 3; i++)
        {
            scene.World.ShowSection(scene.Select.FromTo(0, 3 - i, 1, 0, 3 - i, 7), null);
            scene.Idle(2);
        }

        scene.Idle(4);

        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 6, 3 + i), 0);

        scene.Idle(15);
        scene.World.HideSection(scene.Select.FromTo(5, 1, 1, 0, 3, 7), Direction.South);
        scene.World.HideIndependentSection(trainLink, Direction.UP);
        scene.Special.HideElement(birbLink, Direction.UP);
        scene.Idle(15);

        scene.Machines.ToggleControls(controlsPos);
        scene.World.ReplaceBlocks(scene.Select.FromTo(5, 1, 3, 0, 3, 5), Named.VanillaBlock("cobblestone"), false);
        scene.Idle(15);

        scene.World.CycleProperty(stationPos, "assembling");
        scene.Machines.AnimateTrainStation(stationPos, true);
        scene.World.ShowSection(scene.Select.FromTo(5, 1, 3, 0, 3, 5), Direction.North);
        birbLink = scene.Special.CreateBirb(Points.CenterOf(8, 7, 4), ParrotPose.FacePointOfInterest);
        trainLink = scene.World.ShowIndependentSection(train, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(rollers, Direction.East, trainLink);
        scene.Idle(25);

        scene.World.CycleProperty(stationPos, "assembling");
        scene.Machines.AnimateTrainStation(stationPos, false);
        scene.Machines.ToggleControls(controlsPos);
        scene.Idle(20);

        scene.World.MoveSection(trainLink, Points.At(-5.5, 0, 0), 110);
        scene.Special.MoveParrot(birbLink, Points.At(-5.5, 0, 0), 110);
        scene.Machines.AnimateBogey(bogeyPos, 5.5f, 110);

        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 6, 3 + i), -100);

        scene.Overlay.ShowText(110)
            .AttachKeyFrame()
            .Independent()
            .Text()
            .PlaceNearTarget();

        for (int j = 0; j < 5; j++)
        {
            for (int i = 0; i < 3; i++)
            {
                scene.World.ShowSection(scene.Select.FromTo(5 - j, 3 - i, 1, 5 - j, 3 - i, 7), null);
                scene.Idle(2);
            }

            scene.Idle(14);
        }

        for (int i = 0; i < 3; i++)
        {
            scene.World.ShowSection(scene.Select.FromTo(0, 3 - i, 1, 0, 3 - i, 7), null);
            scene.Idle(2);
        }

        scene.RotateCameraY(-30);

        scene.Idle(4);

        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(6, 6, 3 + i), 0);
    }
}

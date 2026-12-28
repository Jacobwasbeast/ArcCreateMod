using ArcCreate.Arms;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class ArmScenes
{
    internal static void Setup(SceneBuilder scene)
    {
        scene.Title("mechanical_arm");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();

        ItemInstance armItem = Named.Item("mechanical_arm");
        var armPos = new BlockPos(2, 1, 2);
        Selection armSel = scene.Select.Position(armPos);
        var inputDepot = new BlockPos(4, 2, 1);
        Vector3d depotSurface = Points.BlockSurface(inputDepot, Direction.North);
        Vector3d armSurface = Points.BlockSurface(armPos, Direction.West);

        scene.Idle(20);

        scene.World.SetKineticSpeed(armSel, 0);
        scene.World.ShowSection(armSel, Direction.Down);
        scene.Idle(10);
        scene.Effects.IndicateRedstone(armPos);
        scene.Overlay.ShowOutlineWithText(armSel, 70)
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .Text()
            .PointAt(armSurface)
            .PlaceNearTarget();
        scene.Idle(80);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 1, 4, 2, 1), Direction.Down);
        scene.World.ShowSection(scene.Select.FromTo(0, 1, 1, 0, 2, 1), Direction.Down);
        scene.World.HideSection(armSel, Direction.UP);
        scene.Idle(20);
        scene.Overlay.ShowControls(depotSurface, PointFrom.Right, 50)
            .RightClick()
            .WithItem(armItem);
        scene.Idle(7);
        SceneBox depotBounds = SceneBox.Between(0, 0, 0, 1, 13 / 16.0, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, new object(), depotBounds.Move(4, 2, 1), 400);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .ColorCode(Palette.Input)
            .Text()
            .PointAt(Points.BlockSurface(inputDepot, Direction.West))
            .PlaceNearTarget();
        scene.Idle(80);

        var outputDepot = new BlockPos(0, 2, 1);
        scene.Overlay.ShowControls(Points.BlockSurface(outputDepot, Direction.North), PointFrom.Right, 20)
            .RightClick()
            .WithItem(armItem);
        scene.Idle(7);
        var second = new object();
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, second, depotBounds.Move(0, 2, 1), 100);
        scene.Idle(25);
        scene.Overlay.ShowControls(Points.BlockSurface(outputDepot, Direction.North), PointFrom.Right, 30)
            .RightClick()
            .WithItem(armItem);
        scene.Idle(7);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, second, depotBounds.Move(0, 2, 1), 280);
        scene.Overlay.ShowText(70)
            .ColorCode(Palette.Output)
            .Text()
            .PointAt(Points.BlockSurface(outputDepot, Direction.West))
            .PlaceNearTarget();

        scene.Idle(80);
        scene.World.ShowSection(scene.Select.Position(1, 1, 0), Direction.Down);
        scene.Idle(15);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, new object(), depotBounds.Move(1, 1, 0), 43);

        scene.Overlay.ShowText(50)
            .ColorCode(Palette.White)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 0), Direction.West))
            .PlaceNearTarget();

        scene.Idle(35);
        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(1, 1, 0)), PointFrom.Down, 30)
            .LeftClick()
            .WithItem(armItem);
        scene.Idle(50);

        scene.World.ShowSection(armSel, Direction.Down);
        scene.Idle(10);
        Vector3d armTop = armSurface + Points.At(0.5, 1.5, 0);
        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .Text()
            .PointAt(armTop)
            .PlaceNearTarget();
        scene.Idle(80);

        scene.Effects.IndicateSuccess(armPos);
        scene.World.ShowSection(scene.Select.FromTo(2, 1, 5, 2, 1, 3).Add(scene.Select.Position(2, 0, 5)),
            Direction.Down);
        ItemInstance copper = Named.Item("copper_ingot");
        scene.World.CreateItemOnBeltLike(inputDepot, Direction.South, copper);
        scene.Idle(10);

        scene.World.SetKineticSpeed(armSel, -48);
        scene.Idle(20);
        scene.Machines.InstructArm(armPos, ArmPhase.MoveToInput, ItemInstance.Empty, 1);
        scene.Idle(24);
        scene.World.RemoveItemsFromBelt(inputDepot);
        scene.Machines.InstructArm(armPos, ArmPhase.SearchOutputs, copper, -1);
        scene.Idle(20);
        scene.Machines.InstructArm(armPos, ArmPhase.MoveToOutput, copper, 1);
        scene.Idle(24);
        scene.World.CreateItemOnBeltLike(outputDepot, Direction.UP, copper);
        scene.Machines.InstructArm(armPos, ArmPhase.SearchInputs, ItemInstance.Empty, -1);
        scene.Idle(44);

        scene.World.ShowSection(scene.Select.FromTo(1, 1, 4, 1, 3, 4), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(4, 1, 2), Direction.Down);
        scene.Idle(5);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, new object(), depotBounds.Move(0, 2, 1), 60);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, new object(), depotBounds.Move(4, 2, 1), 60);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, new object(), depotBounds.Move(1, 1, 0), 60);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, new object(), depotBounds.Move(1, 3, 4), 60);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, new object(), depotBounds.Move(4, 1, 2), 60);
        scene.Idle(5);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(1, 3, 4), Direction.West))
            .PlaceNearTarget();

        inputDepot = new BlockPos(1, 3, 4);
        outputDepot = new BlockPos(1, 1, 0);
        copper = Named.Item("copper_block");
        scene.World.CreateItemOnBeltLike(inputDepot, Direction.South, copper);
        scene.Idle(20);
        scene.Machines.InstructArm(armPos, ArmPhase.MoveToInput, ItemInstance.Empty, 2);
        scene.Idle(24);
        scene.World.RemoveItemsFromBelt(inputDepot);
        scene.Machines.InstructArm(armPos, ArmPhase.SearchOutputs, copper, -1);
        scene.Idle(20);
        scene.Machines.InstructArm(armPos, ArmPhase.MoveToOutput, copper, 0);
        scene.Idle(24);
        scene.World.CreateItemOnBeltLike(outputDepot, Direction.UP, copper);
        scene.Machines.InstructArm(armPos, ArmPhase.SearchInputs, ItemInstance.Empty, -1);

        scene.World.HideSection(scene.Select.FromTo(4, 2, 1, 4, 1, 1), Direction.UP);
        scene.Idle(2);
        scene.World.HideSection(scene.Select.FromTo(1, 1, 4, 1, 3, 4), Direction.UP);
        scene.Idle(5);
        scene.World.HideSection(scene.Select.FromTo(0, 1, 1, 0, 2, 1), Direction.UP);
        scene.Idle(2);
        scene.World.HideSection(scene.Select.Position(1, 1, 0), Direction.UP);
        scene.Idle(5);
        scene.World.HideSection(scene.Select.Position(4, 1, 2), Direction.UP);
        scene.Idle(15);

        scene.World.ShowSection(scene.Select.FromTo(4, 1, 3, 4, 2, 3), Direction.North);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(0, 1, 3, 0, 2, 3), Direction.North);
        scene.Idle(15);

        var input = new object();
        var output = new object();
        var chestBounds = SceneBox.Between(1 / 16.0f, 0, 1 / 16.0f, 15 / 16.0f, 14 / 16.0f, 15 / 16.0f);
        var funnelBounds = SceneBox.Between(0, 0, 8 / 16.0f, 16 / 16.0f, 16 / 16.0f, 16 / 16.0f);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, input, chestBounds.Move(4, 2, 3), 120);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, output, chestBounds.Move(0, 2, 3), 120);
        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(0, 2, 3), Direction.West));
        scene.Idle(90);

        scene.World.ShowSection(scene.Select.FromTo(4, 1, 2, 4, 2, 2), Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(0, 2, 2), Direction.South);
        scene.Idle(10);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, input, depotBounds.Move(4, 1, 2), 80);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, output, funnelBounds.Move(0, 2, 2), 80);
        scene.Idle(5);

        scene.Overlay.ShowText(60)
            .Text()
            .ColorCode(Palette.Output)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(new BlockPos(0, 2, 2)) + Points.At(0, 0, 0.25));
        scene.Idle(70);
        ItemInstance sword = Named.VanillaItem("golden_sword");
        inputDepot = new BlockPos(4, 1, 2);
        scene.Overlay.ShowControls(Points.TopOf(inputDepot), PointFrom.Right, 30).WithItem(sword);
        scene.World.CreateItemOnBeltLike(inputDepot, Direction.South, sword);

        scene.Idle(20);
        scene.Machines.InstructArm(armPos, ArmPhase.MoveToInput, ItemInstance.Empty, 0);
        scene.Idle(24);
        scene.World.RemoveItemsFromBelt(inputDepot);
        scene.Machines.InstructArm(armPos, ArmPhase.SearchOutputs, sword, -1);
        scene.Idle(20);
        scene.Machines.InstructArm(armPos, ArmPhase.MoveToOutput, sword, 2);
        scene.Idle(24);
        scene.World.FlapFunnel(new BlockPos(0, 2, 2), false);
        scene.Machines.InstructArm(armPos, ArmPhase.SearchInputs, ItemInstance.Empty, -1);
        scene.Idle(5);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(0, 2, 3), Direction.West), PointFrom.Left, 30)
            .WithItem(sword);
    }

    internal static void Filtering(SceneBuilder scene)
    {
        scene.Title("mechanical_arm_filtering");
        scene.ConfigureBasePlate(0, 0, 6);
        scene.ScaleSceneView(0.9f);
        scene.World.SetKineticSpeed(scene.Select.FromTo(4, 1, 4, 6, 0, 5), 0);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 4, 5, 1, 5), Direction.Down);
        scene.Idle(10);

        for (int x = 0; x < 2; x++)
        {
            scene.Idle(3);
            scene.World.ShowSection(scene.Select.Position(x + 1, 1, 4), Direction.Down);
        }

        for (int y = 0; y < 3; y++)
        {
            for (int x = 0; x < 3; x++)
            {
                scene.World.ShowSection(scene.Select.Position(y == 1 ? x + 3 : 5 - x, y + 1, 1), Direction.Down);
                scene.Idle(2);
            }
        }

        scene.World.ShowSection(scene.Select.Position(6, 1, 1), Direction.West);
        scene.World.ShowSection(scene.Select.Position(2, 1, 1), Direction.East);

        ItemInstance sand = Named.VanillaItem("sand", 64);
        ItemInstance sulphur = Named.VanillaItem("gunpowder", 64);
        scene.World.CreateItemOnBeltLike(new BlockPos(2, 1, 4), Direction.South, sand);
        scene.World.CreateItemOnBeltLike(new BlockPos(1, 1, 4), Direction.South, sulphur);

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(2, 1, 4, 1, 1, 4), 60)
            .Text()
            .PlaceNearTarget()
            .ColorCode(Palette.Input);
        scene.Idle(50);
        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(5, 3, 1, 3, 1, 1), 40)
            .Text()
            .PlaceNearTarget()
            .ColorCode(Palette.Output);
        scene.Idle(50);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 3, 1), Direction.West));

        scene.Idle(90);
        scene.RotateCameraY(-90 - 30);
        scene.Idle(20);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(4, 1, 4), 80)
            .ColorCode(Palette.Red)
            .Text()
            .PlaceNearTarget();
        scene.Idle(90);

        for (int y = 0; y < 3; y++)
        {
            scene.World.ShowSection(scene.Select.FromTo(5, y + 1, 2, 3, y + 1, 2), Direction.North);
            scene.Idle(2);
        }

        Vector3d filterSlot = Points.At(3.5, 3.75, 2.6);
        scene.Overlay.ShowFilterSlotInput(filterSlot, Direction.North, 80);
        scene.Idle(10);
        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PointAt(filterSlot)
            .Text()
            .PlaceNearTarget();
        scene.Idle(90);

        for (int y = 0; y < 3; y++)
        {
            for (int x = 0; x < 3; x++)
            {
                ItemInstance item = (x + y) % 2 == 0 ? sulphur : sand;
                scene.Overlay.ShowControls(filterSlot + Points.At(2 - x, -y, 0), PointFrom.Left, 5)
                    .RightClick()
                    .WithItem(item);
                scene.Idle(7);
                scene.Machines.SetFilter(new BlockPos(5 - x, 3 - y, 2), item);
                scene.Idle(4);
            }
        }

        scene.World.SetKineticSpeed(scene.Select.FromTo(4, 1, 4, 6, 0, 5), 24);
        scene.World.MultiplyKineticSpeed(scene.Select.Position(5, 1, 5), -1);
        scene.World.MultiplyKineticSpeed(scene.Select.Position(4, 1, 4), 2);
        scene.Idle(10);

        var armPos = new BlockPos(4, 1, 4);
        scene.Machines.InstructArm(armPos, ArmPhase.MoveToInput, ItemInstance.Empty, 1);
        scene.Idle(24);
        scene.Machines.InstructArm(armPos, ArmPhase.SearchOutputs, sand, -1);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(2, 1, 4))
            .Text()
            .PlaceNearTarget();
        scene.Idle(90);

        for (int i = 0; i < 4; i++)
        {
            int index = i * 2 + 1;
            scene.Machines.InstructArm(armPos, ArmPhase.MoveToOutput, sand, index);
            scene.Idle(24);
            var funnelPos = new BlockPos(5 - index % 3, 1 + index / 3, 2);
            scene.World.FlapFunnel(funnelPos, false);
            scene.Machines.InstructArm(armPos, ArmPhase.SearchInputs, i == 3 ? ItemInstance.Empty : sand, -1);
            scene.Processing.FillCrafter(funnelPos.North(), sand);
            scene.Idle(10);
        }

        scene.Machines.InstructArm(armPos, ArmPhase.MoveToInput, ItemInstance.Empty, 0);
        scene.Idle(24);
        scene.Machines.InstructArm(armPos, ArmPhase.SearchOutputs, sulphur, -1);
        scene.Idle(20);

        scene.RotateCameraY(120);

        for (int i = 0; i < 5; i++)
        {
            int index = i * 2;
            scene.Machines.InstructArm(armPos, ArmPhase.MoveToOutput, sulphur, index);
            scene.Idle(24);
            var funnelPos = new BlockPos(3 + index % 3, 1 + index / 3, 2);
            scene.World.FlapFunnel(funnelPos, false);
            scene.Machines.InstructArm(armPos, ArmPhase.SearchInputs, i == 4 ? ItemInstance.Empty : sulphur, -1);
            scene.Processing.FillCrafter(funnelPos.North(), sulphur);
            scene.Idle(10);
        }

        scene.Idle(120);
    }

    internal static void Modes(SceneBuilder scene)
    {
        scene.Title("mechanical_arm_modes");
        scene.ConfigureBasePlate(0, 1, 5);
        scene.World.SetBlock(new BlockPos(3, 1, 0), Named.VanillaBlock("barrier"), false);

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 4, 4, 1, 5), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(1, 1, 4, 1, 2, 5), Direction.North);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(1, 1, 1, 5, 1, 2), Direction.South);
        scene.Idle(10);

        SceneBox depotBox = SceneBox.Between(0, 0, 0, 1, 13 / 16.0, 1);
        SceneBox beltBox = depotBox.Contract(0, -3 / 16.0f, 0).Inflate(1, 0, 0);
        var depotPos = new BlockPos(1, 1, 4);
        var armPos = new BlockPos(3, 1, 4);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, depotBox, depotBox.Move(1, 1, 4), 60);
        scene.Overlay.ShowText(30)
            .Text()
            .PointAt(Points.BlockSurface(depotPos, Direction.West))
            .PlaceNearTarget()
            .ColorCode(Palette.Input);
        scene.Idle(40);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, depotBox, beltBox.Move(2, 1, 2), 40);
        scene.Overlay.ShowText(40)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.West))
            .PlaceNearTarget()
            .ColorCode(Palette.Output);
        scene.Idle(50);

        ItemInstance item = Named.VanillaItem("snowball");

        scene.World.CreateItemOnBeltLike(depotPos, Direction.South, item);
        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(2, 1, 2), Direction.UP))
            .PlaceNearTarget()
            .ColorCode(Palette.Output);
        scene.Idle(70);

        Vector3d scrollSlot = Points.At(3.5, 1 + 3 / 16.0f, 4);
        scene.Overlay.ShowFilterSlotInput(scrollSlot, Direction.North, 120);
        scene.Overlay.ShowText(50)
            .Text()
            .PointAt(scrollSlot)
            .PlaceNearTarget();
        scene.Idle(60);

        scene.Overlay.ShowControls(scrollSlot, PointFrom.Right, 40).RightClick();
        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .Text()
            .PointAt(scrollSlot)
            .PlaceNearTarget();
        scene.Idle(60);

        SectionElement blockage = scene.World.ShowIndependentSection(scene.Select.Position(4, 1, 0), Direction.UP);
        scene.World.MoveSection(blockage, Points.At(-1, 0, 0), 0);

        for (int i = 0; i < 20; i++)
        {
            if (i == 2)
            {
                scene.Overlay.ShowText(60)
                    .AttachKeyFrame()
                    .Text()
                    .PointAt(Points.BlockSurface(new BlockPos(2, 1, 2), Direction.UP))
                    .PlaceNearTarget()
                    .ColorCode(Palette.Output);
            }
            if (i == 6)
                continue;
            if (i == 7)
            {
                scene.Overlay.ShowText(60)
                    .AttachKeyFrame()
                    .Text()
                    .PointAt(Points.BlockSurface(new BlockPos(3, 1, 2), Direction.UP))
                    .PlaceNearTarget()
                    .ColorCode(Palette.Green);
            }

            if (i == 12)
            {
                scene.World.MoveSection(blockage, Points.At(-1, 0, 0), 10);
                scene.World.SetBlock(new BlockPos(3, 1, 0), Named.VanillaBlock("barrier"), false);
            }

            int index = i % 3;

            if (i == 13)
            {
                scene.World.SetBlock(new BlockPos(2, 1, 0), Named.VanillaBlock("barrier"), false);
                SectionElement blockage2 = scene.World.ShowIndependentSection(scene.Select.Position(4, 1, 0),
                    Direction.UP);
                scene.World.MoveSection(blockage2, Points.At(-2, 0, 0), 0);
                scene.Overlay.ShowText(60)
                    .AttachKeyFrame()
                    .Text()
                    .PointAt(Points.BlockSurface(new BlockPos(3, 1, 2), Direction.UP))
                    .PlaceNearTarget()
                    .ColorCode(Palette.Green);
                index = 0;
            }

            if (i == 14)
                index = 1;
            if (i == 15)
                index = 1;
            if (i >= 16)
                index = 2;

            scene.Idle(5);
            scene.Machines.InstructArm(armPos, ArmPhase.MoveToInput, ItemInstance.Empty, 0);
            scene.Idle(12);
            scene.Machines.InstructArm(armPos, ArmPhase.SearchOutputs, item, -1);
            scene.World.RemoveItemsFromBelt(depotPos);
            scene.Idle(5);

            if (i == 9)
            {
                scene.Overlay.ShowText(80)
                    .AttachKeyFrame()
                    .Text()
                    .PointAt(Points.BlockSurface(new BlockPos(3, 1, 2), Direction.UP))
                    .PlaceNearTarget()
                    .ColorCode(Palette.Red);
                scene.Idle(40);
                scene.World.MoveSection(blockage, Points.At(1, 0, 0), 10);
                scene.World.SetBlock(new BlockPos(3, 1, 0), Named.VanillaBlock("air"), false);
                scene.Idle(50);
                scene.World.MultiplyKineticSpeed(scene.Select.FromTo(1, 1, 1, 5, 0, 3), 2);
            }

            scene.Machines.InstructArm(armPos, ArmPhase.MoveToOutput, item, index);
            scene.World.CreateItemOnBeltLike(depotPos, Direction.South, item);
            scene.Idle(12);
            scene.Machines.InstructArm(armPos, ArmPhase.SearchInputs, ItemInstance.Empty, -1);
            scene.World.CreateItemOnBelt(new BlockPos(3 - index, 1, 2), Direction.UP, item);
        }
    }

    internal static void Redstone(SceneBuilder scene)
    {
        scene.Title("mechanical_arm_redstone");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(1, 1, 3, 2, 1, 4), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 5, 4, 1, 3), Direction.West);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(4, 1, 2), Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(2, 1, 1, 4, 1, 1), Direction.East);
        scene.Idle(10);
        Selection redstone = scene.Select.FromTo(1, 1, 0, 1, 1, 2);
        scene.World.ShowSection(redstone, Direction.South);

        var armPos = new BlockPos(1, 1, 3);
        var leverPos = new BlockPos(1, 1, 0);
        ItemInstance item = Named.VanillaItem("redstone_ore");

        scene.World.CreateItemOnBeltLike(new BlockPos(4, 1, 1), Direction.South, item);

        for (int i = 0; i < 3; i++)
        {
            scene.Idle(12);

            if (i == 1)
            {
                scene.World.ToggleRedstonePower(redstone);
                scene.Effects.IndicateRedstone(leverPos);
                scene.Idle(10);

                scene.Overlay.ShowText(60)
                    .ColorCode(Palette.Red)
                    .AttachKeyFrame()
                    .PointAt(Points.TopOf(armPos))
                    .PlaceNearTarget()
                    .Text();
                scene.Idle(70);
                scene.World.ToggleRedstonePower(redstone);
            }

            if (i == 2)
            {
                scene.Idle(60);
                scene.World.ToggleRedstonePower(redstone);
                scene.Idle(3);
                scene.World.ToggleRedstonePower(redstone);
                scene.Effects.IndicateRedstone(leverPos);
            }

            scene.Machines.InstructArm(armPos, ArmPhase.MoveToInput, ItemInstance.Empty, 0);
            scene.Idle(18);
            scene.Machines.InstructArm(armPos, ArmPhase.SearchOutputs, item, -1);
            scene.World.RemoveItemsFromBelt(new BlockPos(3, 1, 1));
            scene.Idle(5);

            if (i == 1)
            {
                scene.World.ToggleRedstonePower(redstone);
                scene.Effects.IndicateRedstone(leverPos);
                scene.Overlay.ShowText(60)
                    .PointAt(Points.TopOf(armPos))
                    .PlaceNearTarget()
                    .Text();
            }

            scene.Idle(10);

            if (i == 2)
            {
                scene.Overlay.ShowText(100)
                    .ColorCode(Palette.Green)
                    .AttachKeyFrame()
                    .PointAt(Points.TopOf(armPos))
                    .PlaceNearTarget()
                    .Text();
            }

            scene.Machines.InstructArm(armPos, ArmPhase.MoveToOutput, item, 0);
            scene.World.CreateItemOnBeltLike(new BlockPos(4, 1, 1), Direction.South, item);
            scene.Idle(18);
            scene.Machines.InstructArm(armPos, ArmPhase.SearchInputs, ItemInstance.Empty, -1);
            scene.World.CreateItemOnBelt(new BlockPos(3, 1, 3), Direction.UP, item);
        }

        scene.Idle(5);
    }
}

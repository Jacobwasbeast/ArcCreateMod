using System.Collections.Generic;
using ArcCreate.Arms;
using ArcCreate.Belts;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class BeltScenes
{
    internal static void BeltConnector(SceneBuilder scene)
    {
        scene.Title("belt_connector");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.World.ShowSection(scene.Select.Position(3, 0, 5), Direction.UP);
        scene.Idle(5);

        scene.World.ShowSection(scene.Select.FromTo(4, 1, 3, 4, 1, 5), Direction.Down);
        SectionElement shafts = scene.World.ShowIndependentSection(scene.Select.FromTo(0, 1, 3, 4, 1, 3),
            Direction.Down);
        scene.World.MoveSection(shafts, Points.At(0, 0, -1), 0);
        scene.World.SetKineticSpeed(scene.Select.Position(0, 1, 3), 0);
        scene.Idle(20);

        var backEnd = new BlockPos(4, 1, 2);
        var frontEnd = new BlockPos(0, 1, 2);
        ItemInstance beltItem = Named.Item("belt_connector");
        Vector3d backEndCenter = Points.CenterOf(backEnd);
        var connectBB = SceneBox.At(backEndCenter);
        var shaftBB = SceneBox.Between(6 / 16.0, 6 / 16.0, 0, 10 / 16.0, 10 / 16.0, 1);

        scene.Overlay.ShowControls(Points.TopOf(backEnd), PointFrom.Down, 57)
            .RightClick()
            .WithItem(beltItem);
        scene.Idle(7);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, backEnd, shaftBB.Move(Vector3d.CornerOf(backEnd)), 42);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Black, backEndCenter, connectBB, 50);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.TopOf(frontEnd), PointFrom.Down, 37)
            .RightClick()
            .WithItem(beltItem);
        scene.Idle(7);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, frontEnd, shaftBB.Move(Vector3d.CornerOf(frontEnd)), 17);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Black, backEndCenter, connectBB.ExpandTowards(-4, 0, 0), 20);
        scene.Idle(20);

        scene.World.MoveSection(shafts, Points.At(0, -2, 0), 0);
        scene.World.ShowSection(scene.Select.FromTo(0, 1, 2, 4, 1, 2), Direction.South);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(2, 1, 2));
        scene.Idle(90);

        Vector3d falseSelection = Points.TopOf(backEnd.South(1));
        scene.Overlay.ShowControls(falseSelection, PointFrom.Down, 37)
            .RightClick()
            .WithItem(beltItem);
        scene.Idle(7);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, backEnd,
            shaftBB.Move(Vector3d.CornerOf(backEnd.South(1))), 50);

        scene.Overlay.ShowText(80)
            .ColorCode(Palette.Red)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(backEnd.South(1)));
        scene.Idle(43);

        scene.Overlay.ShowControls(falseSelection, PointFrom.Down, 20)
            .RightClick()
            .WithItem(beltItem)
            .WhileSneaking();
        scene.Idle(60);

        BlockPos shaftLocation = frontEnd.East();
        scene.Overlay.ShowControls(Points.TopOf(shaftLocation), PointFrom.Down, 50)
            .RightClick()
            .WithItem(Named.Item("shaft"));
        scene.Idle(7);
        scene.World.ModifyBlock(shaftLocation, s => s.With("part", "pulley"), true);
        scene.Idle(10);

        scene.Overlay.ShowText(43)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(shaftLocation, Direction.North));
        scene.Idle(50);

        Selection attachedShafts = scene.Select.FromTo(0, 1, 1, 1, 1, 1);
        scene.World.ShowSection(attachedShafts, Direction.South);
        scene.World.SetKineticSpeed(attachedShafts, 32);
        scene.Idle(10);
        scene.Effects.RotationDirectionIndicator(new BlockPos(0, 1, 1));
        scene.Effects.RotationDirectionIndicator(new BlockPos(1, 1, 1));
        scene.Idle(20);

        scene.Overlay.ShowText(50)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(0, 1, 1), Direction.North));
        scene.Idle(60);

        scene.World.HideSection(attachedShafts, Direction.North);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.TopOf(shaftLocation), PointFrom.Down, 50)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.World.ModifyBlock(shaftLocation, s => s.With("part", "middle"), true);
        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(shaftLocation, Direction.North));
        scene.Idle(70);

        scene.Overlay.ShowControls(Points.TopOf(shaftLocation.East()), PointFrom.Down, 50)
            .RightClick()
            .WithItem(Named.VanillaItem("blue_dye"));
        scene.Idle(7);
        scene.Machines.DyeBelt(scene.Select.FromTo(0, 1, 2, 4, 1, 2), DyeColor.Blue);
        scene.Idle(20);
        scene.Overlay.ShowText(80)
            .ColorCode(Palette.Blue)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(shaftLocation.East()));
        scene.Idle(50);
    }

    internal static void Directions(SceneBuilder scene)
    {
        scene.Title("belt_directions");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.SetSceneOffsetY(-1);
        scene.ShowBasePlate();
        scene.Idle(5);

        SectionElement leftShaft = scene.World.ShowIndependentSection(scene.Select.Position(4, 1, 0), Direction.Down);
        SectionElement rightShaft = scene.World.ShowIndependentSection(scene.Select.Position(0, 1, 0), Direction.Down);

        scene.World.MoveSection(leftShaft, Points.At(0, 0, 2), 0);
        scene.World.MoveSection(rightShaft, Points.At(0, 0, 2), 0);
        scene.Idle(1);
        scene.World.MoveSection(leftShaft, Points.At(-1, 0, 0), 10);
        scene.World.MoveSection(rightShaft, Points.At(1, 1, 0), 10);

        scene.Idle(20);

        Vector3d from = Points.CenterOf(3, 1, 2);
        Vector3d to = Points.CenterOf(1, 2, 2);

        scene.Overlay.ShowLine(Palette.Red, from, to, 70);
        scene.Idle(10);
        scene.Overlay.ShowLine(Palette.Green, to + Points.At(-1, -1, 0), from, 60);
        scene.Overlay.ShowLine(Palette.Green, from + Points.At(0, 3, 0), from, 60);

        scene.Idle(20);
        scene.Overlay.ShowText(60)
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .PointAt(to)
            .Text();
        scene.Idle(70);

        from = Points.CenterOf(4, 1, 2);
        to = Points.CenterOf(0, 1, 2);

        scene.World.MoveSection(leftShaft, Points.At(1, 0, 0), 10);
        scene.World.MoveSection(rightShaft, Points.At(-1, -1, 0), 10);
        scene.Idle(10);
        scene.Overlay.ShowLine(Palette.Green, from, to, 40);
        scene.Idle(10);
        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .PointAt(to)
            .AttachKeyFrame()
            .Text();

        scene.Idle(20);
        Selection firstBelt = scene.Select.FromTo(4, 1, 1, 0, 1, 1);
        SectionElement belt = scene.World.ShowIndependentSection(firstBelt, Direction.South);
        scene.World.MoveSection(belt, Points.At(0, 0, 1), 0);
        scene.Idle(20);
        scene.World.HideIndependentSection(belt, Direction.South);
        scene.Idle(15);

        from = Points.CenterOf(3, 3, 2);
        to = Points.CenterOf(1, 1, 2);

        scene.World.MoveSection(leftShaft, Points.At(-1, 2, 0), 10);
        scene.World.MoveSection(rightShaft, Points.At(1, 0, 0), 10);
        scene.Idle(10);
        scene.World.RotateSection(leftShaft, 0, 0, 25, 5);
        scene.World.RotateSection(rightShaft, 0, 0, 25, 5);
        scene.Overlay.ShowLine(Palette.Green, from, to, 40);
        scene.Idle(10);
        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .PointAt(to)
            .AttachKeyFrame()
            .Text();

        scene.Idle(20);
        Selection secondBelt = scene.Select.FromTo(3, 3, 2, 1, 1, 2);
        belt = scene.World.ShowIndependentSection(secondBelt, Direction.South);
        scene.Idle(20);
        scene.World.HideIndependentSection(belt, Direction.South);
        scene.Idle(15);

        from = Points.CenterOf(2, 4, 2);
        to = Points.CenterOf(2, 1, 2);

        scene.World.MoveSection(leftShaft, Points.At(-1, 1, 0), 10);
        scene.World.MoveSection(rightShaft, Points.At(1, 0, 0), 10);
        scene.Idle(10);
        scene.World.RotateSection(rightShaft, 0, 0, -25, 5);
        scene.Overlay.ShowLine(Palette.Green, from, to, 40);
        scene.Idle(10);
        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .PointAt(to)
            .AttachKeyFrame()
            .Text();

        scene.Idle(20);
        Selection thirdBelt = scene.Select.FromTo(2, 1, 3, 2, 4, 3);
        belt = scene.World.ShowIndependentSection(thirdBelt, Direction.South);
        scene.World.MoveSection(belt, Points.At(0, 0, -1), 0);
        scene.Idle(20);
        scene.World.HideIndependentSection(belt, Direction.South);
        scene.Idle(15);

        from = Points.CenterOf(4, 1, 2);
        to = Points.CenterOf(0, 1, 2);

        scene.World.MoveSection(leftShaft, Points.At(2, -3, 0), 10);
        scene.World.MoveSection(rightShaft, Points.At(-2, 0, 0), 10);
        scene.Idle(10);
        scene.World.RotateSection(rightShaft, 90, 0, -25, 5);
        scene.World.RotateSection(leftShaft, 90, 0, -50, 5);
        scene.Overlay.ShowLine(Palette.Green, from, to, 60);
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .PointAt(to)
            .AttachKeyFrame()
            .Text();

        scene.Idle(20);
        Selection fourthBelt = scene.Select.FromTo(4, 1, 4, 0, 1, 4);
        belt = scene.World.ShowIndependentSection(fourthBelt, Direction.Down);
        scene.World.MoveSection(belt, Points.At(0, 1 / 512.0f, -2), 0);
        scene.Idle(40);
        scene.World.HideIndependentSection(belt, Direction.UP);
        scene.Idle(15);
        scene.World.HideIndependentSection(leftShaft, Direction.UP);
        scene.World.HideIndependentSection(rightShaft, Direction.UP);
        scene.Idle(15);

        scene.World.ShowSection(firstBelt, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(secondBelt, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(thirdBelt, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(fourthBelt, Direction.Down);
        scene.Idle(10);

        scene.Overlay.ShowText(160).Text();
        scene.MarkAsFinished();
    }

    internal static void Transport(SceneBuilder scene)
    {
        scene.Title("belt_transport");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.SetSceneOffsetY(-1);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -0.6f * f);
        scene.ShowBasePlate();
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(1, 1, 3, 2, 1, 5), Direction.Down);
        scene.Idle(20);
        scene.World.ShowSection(scene.Select.FromTo(2, 1, 2, 4, 3, 2), Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(1, 1, 2, 0, 1, 2), Direction.South);
        scene.Idle(10);
        scene.Special.MovePointOfInterest(new BlockPos(2, 2, 0));

        ItemInstance stack = Named.Item("copper_block");
        SceneActor item = scene.World.CreateItemEntity(Points.CenterOf(0, 4, 2), Points.At(0, 0, 0), stack);
        scene.Idle(13);
        scene.World.RemoveEntity(item);
        var beltEnd = new BlockPos(0, 1, 2);
        scene.World.CreateItemOnBelt(beltEnd, Direction.Down, stack);

        scene.Idle(20);

        ParrotElement parrot = scene.Special.CreateBirb(Points.TopOf(0, 1, 2) + Points.At(0, -3 / 16.0f, 0),
            ParrotPose.FacePointOfInterest);
        scene.Special.MoveParrot(parrot, Points.At(1.78, 0, 0), 40);
        scene.Special.MovePointOfInterest(new BlockPos(1, 1, 3));

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(beltEnd))
            .Text();

        scene.Idle(20);
        item = scene.World.CreateItemEntity(Points.CenterOf(0, 4, 2), Points.At(0, 0, 0), stack);
        scene.Special.MovePointOfInterest(new BlockPos(0, 3, 2));
        scene.Idle(10);
        scene.Special.MovePointOfInterest(beltEnd);
        scene.Idle(3);
        scene.World.RemoveEntity(item);
        scene.World.CreateItemOnBelt(beltEnd, Direction.Down, stack);
        scene.Idle(8);

        scene.Special.MovePointOfInterest(new BlockPos(3, 2, 1));
        scene.Special.MoveParrot(parrot, Points.At(2.1, 2.1, 0), 60);
        scene.Idle(20);
        scene.Special.MovePointOfInterest(new BlockPos(5, 5, 2));
        scene.Idle(30);
        scene.Special.MovePointOfInterest(new BlockPos(2, 1, 5));
        scene.Idle(10);
        scene.Special.MoveParrot(parrot, Points.At(0.23, 0, 0), 5);
        scene.Idle(5);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0.0f);
        scene.Idle(10);
        scene.World.RemoveItemEntities();
        scene.Special.MovePointOfInterest(new BlockPos(2, 5, 4));

        Vector3d topOf = Points.TopOf(new BlockPos(3, 2, 2)) + Points.At(-0.1, 0.3, 0);
        scene.Overlay.ShowControls(topOf, PointFrom.Down, 60).RightClick();
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(topOf - Points.At(0, 0.1, 0))
            .AttachKeyFrame()
            .Text();
        scene.Idle(20);
        scene.World.RemoveItemsFromBelt(new BlockPos(3, 2, 2));
        scene.Effects.IndicateSuccess(new BlockPos(3, 2, 2));
        scene.Idle(20);

        scene.Special.ChangeBirbPose(parrot, ParrotPose.FaceCursor);
    }

    internal static void BeltsCanBeEncased(SceneBuilder scene)
    {
        scene.Title("belt_casing");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.SetSceneOffsetY(-1);
        scene.ShowBasePlate();
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.LayersFrom(1), Direction.Down);
        scene.Idle(20);

        ItemInstance brassCasingItem = Named.Item("brass_casing");
        ItemInstance andesiteCasingItem = Named.Item("andesite_casing");

        var beltPos = new BlockPos(3, 1, 0);
        var beltPos2 = new BlockPos(0, 2, 3);
        var beltPos3 = new BlockPos(1, 4, 4);

        scene.Overlay.ShowControls(Points.TopOf(beltPos), PointFrom.Down, 20)
            .RightClick()
            .WithItem(brassCasingItem);
        scene.Idle(7);
        scene.Machines.EncaseBelt(beltPos, BeltCasing.Brass, true);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.TopOf(beltPos2), PointFrom.Down, 20)
            .RightClick()
            .WithItem(andesiteCasingItem);
        scene.Idle(7);
        scene.Machines.EncaseBelt(beltPos2, BeltCasing.Andesite, true);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.BlockSurface(beltPos3, Direction.East), PointFrom.Right, 20)
            .RightClick()
            .WithItem(brassCasingItem);
        scene.Idle(7);
        scene.Machines.EncaseBelt(beltPos3, BeltCasing.Brass, true);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.CenterOf(beltPos2));

        scene.Idle(40);

        var brassBelts = new List<BlockPos>();
        var andesiteBelts = new List<BlockPos>();

        for (int z = 1; z <= 3; z++)
            brassBelts.Add(beltPos.South(z));
        for (int x = 1; x <= 3; x++)
            brassBelts.Add(beltPos3.East(x).Below(x));
        for (int x = 1; x <= 3; x++)
            andesiteBelts.Add(beltPos2.East(x));


        foreach (BlockPos pos in andesiteBelts)
        {
            scene.Idle(4);
            scene.Machines.EncaseBelt(pos, BeltCasing.Andesite, true);
        }
        foreach (BlockPos pos in brassBelts)
        {
            scene.Idle(4);
            scene.Machines.EncaseBelt(pos, BeltCasing.Brass, true);
        }
        scene.Idle(30);
        scene.AddKeyframe();

        scene.Overlay.ShowControls(Points.TopOf(beltPos.South()), PointFrom.Down, 40)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.Machines.EncaseBelt(beltPos.South(), BeltCasing.None, true);
        scene.Overlay.ShowText(80)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(beltPos.South(), Direction.West));
    }

    internal static void Depot(SceneBuilder scene)
    {
        scene.Title("depot");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(5);
        scene.World.SetBlock(new BlockPos(3, 2, 2), Named.VanillaBlock("water"), false);

        var depotPos = new BlockPos(2, 1, 2);
        scene.World.ShowSection(scene.Select.Position(2, 1, 2), Direction.Down);
        Vector3d topOf = Points.TopOf(depotPos);
        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget()
            .PointAt(topOf);
        scene.Idle(70);

        scene.Overlay.ShowControls(topOf, PointFrom.Down, 20)
            .RightClick()
            .WithItem(Named.Item("copper_block"));
        scene.Idle(7);
        scene.World.CreateItemOnBeltLike(depotPos, Direction.North, Named.Item("copper_block"));
        scene.Idle(10);
        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget()
            .PointAt(topOf);
        scene.Idle(80);

        scene.Overlay.ShowControls(topOf, PointFrom.Down, 20).RightClick();
        scene.Idle(7);
        scene.World.RemoveItemsFromBelt(depotPos);
        scene.Effects.IndicateSuccess(depotPos);
        scene.Idle(20);

        scene.World.ShowSection(scene.Select.Position(depotPos.Above(2)), Direction.South);
        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(depotPos.Above(2), Direction.West));
        ItemInstance bottle = Named.VanillaItem("bucket");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.North, bottle);
        scene.Idle(20);
        scene.World.ModifyBlockEntityTag(depotPos.Above(2), nbt => nbt.PutInt("ProcessingTicks", 20));
        scene.Idle(20);
        scene.World.RemoveItemsFromBelt(depotPos);
        scene.World.CreateItemOnBeltLike(depotPos, Direction.UP, Named.VanillaItem("water_bucket"));
        scene.World.ModifyBlockEntityTag(depotPos.Above(2), nbt => nbt.PutBoolean("Splash", true));
        scene.Idle(30);
        scene.World.RemoveItemsFromBelt(depotPos);
        scene.World.HideSection(scene.Select.Position(depotPos.Above(2)), Direction.South);
        scene.Idle(20);
        SectionElement spout = scene.World.ShowIndependentSection(scene.Select.Position(depotPos.Above(2).West()),
            Direction.South);
        scene.World.MoveSection(spout, Points.At(1, 0, 0), 0);

        BlockPos pressPos = depotPos.Above(2).West();
        ItemInstance copper = Named.Item("copper_ingot");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.North, copper);
        Vector3d depotCenter = Points.CenterOf(depotPos);
        scene.Idle(10);

        scene.Processing.Press(pressPos);
        scene.Idle(15);
        scene.Processing.ThrowPressed(pressPos, copper);
        scene.World.RemoveItemsFromBelt(depotPos);
        ItemInstance sheet = Named.Item("copper_sheet");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.UP, sheet);

        scene.Idle(20);
        scene.World.HideIndependentSection(spout, Direction.South);
        scene.Idle(10);

        Selection fanSelect = scene.Select.FromTo(4, 1, 3, 5, 2,
            2).Add(scene.Select.Position(3, 1, 2)).Add(scene.Select.Position(5, 0, 2));
        scene.World.ShowSection(fanSelect, Direction.South);
        SectionElement water = scene.World.ShowIndependentSection(scene.Select.Position(3, 1, 0), Direction.South);
        scene.World.MoveSection(water, Points.At(0, 1, 2), 0);
        scene.Idle(30);

        scene.World.HideSection(fanSelect, Direction.South);
        scene.World.HideIndependentSection(water, Direction.South);
        scene.Idle(30);

        scene.World.ShowSection(scene.Select.FromTo(2, 1, 4, 2, 1, 5).Add(scene.Select.Position(2, 0, 5)),
            Direction.Down);
        var armPos = new BlockPos(2, 1, 4);
        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(armPos, Direction.West));
        scene.Idle(20);

        scene.Machines.InstructArm(armPos, ArmPhase.MoveToInput, ItemInstance.Empty, 0);
        scene.Idle(37);
        scene.World.RemoveItemsFromBelt(depotPos);
        scene.Machines.InstructArm(armPos, ArmPhase.SearchOutputs, sheet, -1);
    }
}

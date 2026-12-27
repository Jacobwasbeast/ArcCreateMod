using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class MovementActorScenes
{
    internal static void PsiTransfer(SceneBuilder scene)
    {
        scene.Title("portable_storage_interface");
        scene.ConfigureBasePlate(0, 0, 6);
        scene.ScaleSceneView(0.95f);
        scene.SetSceneOffsetY(-1);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        var bearing = new BlockPos(5, 1, 2);
        scene.World.ShowSection(scene.Select.Position(bearing), Direction.Down);
        scene.Idle(5);
        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.FromTo(5, 2, 2, 6, 3, 2),
            Direction.Down);
        scene.World.ConfigureCenterOfRotation(contraption, Points.CenterOf(bearing));
        scene.Idle(10);
        scene.Machines.RotateBearing(bearing, 360, 70);
        scene.World.RotateSection(contraption, 0, 360, 0, 70);
        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(bearing.Above(2)))
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();

        scene.Idle(70);
        var psi = new BlockPos(4, 2, 2);
        scene.World.ShowSectionAndMerge(scene.Select.Position(psi), Direction.East, contraption);
        scene.Idle(13);
        scene.Effects.SuperGlue(psi, Direction.East, true);

        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(psi))
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(90);

        BlockPos psi2 = psi.West(2);
        scene.World.ShowSection(scene.Select.Position(psi2), Direction.Down);
        scene.Overlay.ShowOutlineWithText(scene.Select.Position(psi.West()), 50)
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(55);

        scene.Machines.RotateBearing(bearing, 360, 60);
        scene.World.RotateSection(contraption, 0, 360, 0, 60);
        scene.Idle(20);

        scene.Overlay.ShowText(40)
            .PlaceNearTarget()
            .PointAt(Points.At(3, 3, 2.5))
            .Text();
        scene.Idle(38);

        Selection both = scene.Select.FromTo(2, 2, 2, 4, 2, 2);

        scene.World.ModifyBlockEntityTag(both, nbt =>
        {
            nbt.PutFloat("Distance", 1);
            nbt.PutFloat("Timer", 12);
        });

        scene.Idle(17);
        scene.Overlay.ShowOutline(Palette.Green, psi, scene.Select.FromTo(5, 3, 2, 6, 3, 2), 80);
        scene.Idle(10);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(psi2), 70)
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .AttachKeyFrame()
            .Text();

        scene.Idle(80);

        var hopper = new BlockPos(2, 3, 2);
        scene.World.ShowSection(scene.Select.Position(hopper), Direction.Down);
        scene.Overlay.ShowText(70)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(hopper))
            .AttachKeyFrame()
            .Text();

        ItemInstance itemStack = Named.Item("copper_ingot");
        Vector3d entitySpawn = Points.TopOf(hopper.Above(3));

        SceneActor entity1 = scene.World.CreateItemEntity(entitySpawn, Points.At(0, 0.2, 0), itemStack);
        scene.Idle(10);
        SceneActor entity2 = scene.World.CreateItemEntity(entitySpawn, Points.At(0, 0.2, 0), itemStack);
        scene.Idle(10);
        scene.World.RemoveEntity(entity1);
        scene.Idle(10);
        scene.World.RemoveEntity(entity2);

        scene.Overlay.ShowControls(Points.TopOf(5, 3, 2), PointFrom.Down, 40).WithItem(itemStack);

        scene.Idle(30);
        scene.World.HideSection(scene.Select.Position(hopper), Direction.UP);
        scene.Idle(15);

        var beltPos = new BlockPos(1, 1, 2);
        scene.World.ShowSection(scene.Select.FromTo(0, 1, 0, 1, 2, 6), Direction.Down);
        scene.Idle(10);
        scene.World.CreateItemOnBelt(beltPos, Direction.East, itemStack);
        scene.Overlay.ShowText(40)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(beltPos.Above()))
            .Text();
        scene.Idle(15);
        scene.World.CreateItemOnBelt(beltPos, Direction.East, itemStack);

        scene.Idle(20);
        scene.World.RemoveItemEntities();
        scene.Idle(15);
        scene.World.RemoveItemEntities();

        scene.Overlay.ShowText(120)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(psi2))
            .Text();
        scene.World.ModifyBlockEntityTag(both, nbt => nbt.PutFloat("Timer", 2));

        scene.Idle(15);
        scene.MarkAsFinished();
        scene.Machines.RotateBearing(bearing, 270, 120);
        scene.World.RotateSection(contraption, 0, 270, 0, 120);
    }

    internal static void PsiRedstone(SceneBuilder scene)
    {
        scene.Title("portable_storage_interface_redstone");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.SetSceneOffsetY(-1);

        Selection psis = scene.Select.FromTo(1, 1, 3, 1, 3, 3);
        scene.World.ModifyBlockEntityTag(psis, nbt =>
        {
            nbt.PutFloat("Distance", 1);
            nbt.PutFloat("Timer", 12);
        });

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Layer(1), Direction.Down);
        scene.Idle(5);

        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.LayersFrom(2), Direction.Down);
        var bearing = new BlockPos(3, 1, 3);
        scene.World.ConfigureCenterOfRotation(contraption, Points.TopOf(bearing));
        scene.Idle(20);
        scene.World.ModifyBlockEntityTag(psis, nbt => nbt.PutFloat("Timer", 2));
        scene.Machines.RotateBearing(bearing, 360 * 3 + 270, 240 + 60);
        scene.World.RotateSection(contraption, 0, 360 * 3 + 270, 0, 240 + 60);
        scene.Idle(20);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 1, 1, 1, 2));
        scene.Effects.IndicateRedstone(new BlockPos(1, 1, 1));

        scene.Idle(10);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(1, 1, 3), 120)
            .ColorCode(Palette.Red)
            .Text();

        scene.Idle(20);
        scene.MarkAsFinished();
    }

    internal static void Harvester(SceneBuilder scene)
    {
        scene.Title("mechanical_harvester");
        scene.ConfigureBasePlate(0, 0, 6);
        scene.ScaleSceneView(0.9f);

        Selection crops = scene.Select.FromTo(4, 1, 2, 3, 1,
            2).Add(scene.Select.FromTo(3, 1, 1, 2, 1,
            1).Add(scene.Select.Position(2, 1, 3)).Add(scene.Select.Position(1, 1, 2)));

        scene.World.SetBlocks(crops, Named.VanillaBlock("wheat").With("age", 7), false);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        var bearingPos = new BlockPos(4, 1, 4);

        scene.Idle(5);
        scene.World.ShowSection(crops, Direction.UP);
        scene.World.ShowSection(scene.Select.Position(bearingPos), Direction.Down);
        scene.Idle(5);
        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.FromTo(4, 2, 4, 2, 2,
            5).Add(scene.Select.FromTo(2, 1, 5, 0, 1, 5)), Direction.Down);
        scene.World.ConfigureCenterOfRotation(contraption, Points.CenterOf(bearingPos));
        scene.Idle(10);

        for (int i = 0; i < 3; i++)
        {
            scene.World.ShowSectionAndMerge(scene.Select.Position(i, 1, 4), Direction.South, contraption);
            scene.Idle(5);
        }

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 4), Direction.South))
            .Text();
        scene.Idle(70);

        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(i, 1, 4), -150);
        scene.Machines.RotateBearing(bearingPos, -360, 140);
        scene.World.RotateSection(contraption, 0, -360, 0, 140);

        BlockState harvested = Named.VanillaBlock("wheat");
        ItemInstance wheatItem = Named.VanillaItem("wheat");

        scene.Idle(5);
        var current = new BlockPos(2, 1, 3);
        scene.World.SetBlock(current, harvested, true);
        scene.World.CreateItemEntity(Points.CenterOf(current), Points.At(0, 0.3, -0.2), wheatItem);
        scene.Idle(5);
        current = new BlockPos(1, 1, 2);
        scene.World.SetBlock(current, harvested, true);
        scene.World.CreateItemEntity(Points.CenterOf(current), Points.At(0, 0.3, -0.2), wheatItem);
        scene.Idle(5);
        current = new BlockPos(3, 1, 2);
        scene.World.SetBlock(current, harvested, true);
        scene.World.CreateItemEntity(Points.CenterOf(current), Points.At(0.1, 0.3, -0.1), wheatItem);
        current = new BlockPos(2, 1, 1);
        scene.World.SetBlock(current, harvested, true);
        scene.World.CreateItemEntity(Points.CenterOf(current), Points.At(0.1, 0.3, -0.1), wheatItem);
        scene.Idle(5);
        current = new BlockPos(3, 1, 1);
        scene.World.SetBlock(current, harvested, true);
        scene.World.CreateItemEntity(Points.CenterOf(current), Points.At(0.1, 0.3, -0.1), wheatItem);
        scene.Idle(5);
        current = new BlockPos(4, 1, 2);
        scene.World.SetBlock(current, harvested, true);
        scene.World.CreateItemEntity(Points.CenterOf(current), Points.At(0.2, 0.3, 0), wheatItem);

        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(1, 0, 2))
            .Text()
            .PlaceNearTarget();

        scene.Idle(101);
        scene.World.HideSection(crops, Direction.Down);
        scene.Idle(15);
        scene.World.RemoveItemEntities();
        scene.World.SetBlocks(crops, Named.VanillaBlock("wheat").With("age", 7), false);
        scene.World.ShowSection(crops, Direction.UP);

        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(i, 1, 4), 0);
        scene.Idle(10);

        scene.World.CycleProperty(new BlockPos(1, 1, 5), "sticky_top");
        scene.World.GlueBlockOnto(new BlockPos(1, 2, 5), Direction.Down, contraption);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 5), Direction.West))
            .SharedText("storage_on_contraption");
        scene.Idle(70);

        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(i, 1, 4), -150);
        scene.Machines.RotateBearing(bearingPos, -360, 140);
        scene.World.RotateSection(contraption, 0, -360, 0, 140);

        scene.Idle(5);
        current = new BlockPos(2, 1, 3);
        scene.World.SetBlock(current, harvested, true);
        scene.Idle(5);
        current = new BlockPos(1, 1, 2);
        scene.World.SetBlock(current, harvested, true);
        scene.Idle(5);
        current = new BlockPos(3, 1, 2);
        scene.World.SetBlock(current, harvested, true);
        current = new BlockPos(2, 1, 1);
        scene.World.SetBlock(current, harvested, true);
        scene.Idle(5);
        current = new BlockPos(3, 1, 1);
        scene.World.SetBlock(current, harvested, true);
        scene.Idle(5);
        current = new BlockPos(4, 1, 2);
        scene.World.SetBlock(current, harvested, true);

        scene.Idle(116);
        scene.Overlay.ShowControls(Points.TopOf(1, 2, 5), PointFrom.Down, 50).WithItem(wheatItem);
        for (int i = 0; i < 3; i++)
            scene.Machines.Roll(new BlockPos(i, 1, 4), 0);
    }

    internal static void Plough(SceneBuilder scene)
    {
        scene.Title("mechanical_plough");
        scene.ConfigureBasePlate(0, 0, 6);
        scene.ScaleSceneView(0.9f);

        Selection garbage = scene.Select.FromTo(2, 1, 3, 1, 1, 2);
        Selection kinetics = scene.Select.FromTo(5, 1, 6, 5, 1, 2);
        Selection dynamic = scene.Select.FromTo(4, 0, 6, 5, 1, 6);

        scene.ShowBasePlate();
        SectionElement cogs = scene.World.ShowIndependentSection(scene.Select.FromTo(4, 0, 6, 5, 1, 6), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(kinetics.Subtract(dynamic), Direction.Down);
        SectionElement pistonHead = scene.World.ShowIndependentSection(scene.Select.FromTo(5, 1, 1, 7, 1, 1),
            Direction.Down);
        scene.World.MoveSection(pistonHead, Points.At(0, 0, 1), 0);
        scene.Idle(5);
        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.FromTo(4, 1, 3, 4, 1, 2),
            Direction.Down);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(scene.Select.Position(3, 1, 3), Direction.East, contraption);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(3, 1, 2), Direction.East, contraption);
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 3), Direction.East))
            .Text();
        scene.Idle(50);
        scene.World.ShowSection(garbage, Direction.East);
        scene.Idle(20);

        scene.World.SetKineticSpeed(scene.Select.Position(4, 0, 6), -8);
        scene.World.SetKineticSpeed(kinetics, 16);
        scene.World.MoveSection(pistonHead, Points.At(-2, 0, 0), 60);
        scene.World.MoveSection(contraption, Points.At(-2, 0, 0), 60);
        scene.Idle(15);

        Vector3d m = Points.At(-0.1, 0.2, 0);
        scene.World.DestroyBlock(new BlockPos(2, 1, 3));
        scene.World.CreateItemEntity(Points.CenterOf(2, 1, 3), m, Named.VanillaItem("lever"));
        scene.World.DestroyBlock(new BlockPos(2, 1, 2));
        scene.World.CreateItemEntity(Points.CenterOf(2, 1, 2), m, Named.VanillaItem("torch"));

        scene.Idle(30);

        scene.World.DestroyBlock(new BlockPos(1, 1, 3));
        scene.World.CreateItemEntity(Points.CenterOf(1, 1, 3), m, Named.VanillaItem("rail"));
        scene.World.DestroyBlock(new BlockPos(1, 1, 2));
        scene.World.CreateItemEntity(Points.CenterOf(1, 1, 2), m, Named.VanillaItem("redstone"));

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 3), Direction.East))
            .Text();
        scene.Idle(50);

        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);
        scene.World.MoveSection(pistonHead, Points.At(2, 0, 0), 40);
        scene.World.MoveSection(contraption, Points.At(2, 0, 0), 40);
        scene.World.HideSection(garbage, Direction.UP);
        scene.Idle(40);
        scene.World.SetBlocks(garbage, Named.VanillaBlock("snow"), false);
        scene.World.RemoveItemEntities();
        SectionElement chest = scene.World.ShowIndependentSection(scene.Select.Position(4, 2, 2), Direction.Down);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(4, 2, 2), Direction.West))
            .SharedText("storage_on_contraption");
        scene.Idle(15);
        scene.Effects.SuperGlue(new BlockPos(4, 2, 2), Direction.Down, true);
        scene.Idle(45);
        scene.World.ShowSection(garbage, Direction.East);
        scene.Idle(20);

        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);
        scene.World.MoveSection(pistonHead, Points.At(-2, 0, 0), 60);
        scene.World.MoveSection(contraption, Points.At(-2, 0, 0), 60);
        scene.World.MoveSection(chest, Points.At(-2, 0, 0), 60);
        scene.Idle(15);
        scene.World.DestroyBlock(new BlockPos(2, 1, 3));
        scene.World.DestroyBlock(new BlockPos(2, 1, 2));
        scene.Idle(30);
        scene.World.DestroyBlock(new BlockPos(1, 1, 3));
        scene.World.DestroyBlock(new BlockPos(1, 1, 2));
        scene.Idle(15);

        scene.Overlay.ShowControls(Points.TopOf(2, 2, 2), PointFrom.Down, 40).WithItem(Named.VanillaItem("snowball"));
        scene.Idle(40);
        scene.World.HideIndependentSection(chest, Direction.UP);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);
        scene.World.MoveSection(pistonHead, Points.At(2, 0, 0), 40);
        scene.World.MoveSection(contraption, Points.At(2, 0, 0), 40);
        scene.Idle(40);

        Selection dirt = scene.Select.FromTo(2, 0, 3, 1, 0, 2);
        scene.World.HideSection(dirt, Direction.Down);
        scene.Idle(15);
        scene.World.SetBlocks(dirt, Named.VanillaBlock("grass_block"), false);
        scene.World.ShowSection(dirt, Direction.UP);
        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 3), Direction.East))
            .Text();
        scene.Idle(30);

        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);
        scene.World.MoveSection(pistonHead, Points.At(-2, 0, 0), 60);
        scene.World.MoveSection(contraption, Points.At(-2, 0, 0), 60);
        scene.World.MoveSection(chest, Points.At(-2, 0, 0), 60);
        scene.Idle(15);
        scene.World.SetBlocks(scene.Select.FromTo(2, 0, 2, 2, 0, 3), Named.VanillaBlock("farmland"), true);
        scene.Idle(30);
        scene.World.SetBlocks(scene.Select.FromTo(1, 0, 2, 1, 0, 3), Named.VanillaBlock("farmland"), true);
        scene.Idle(20);

        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);
        scene.World.MoveSection(pistonHead, Points.At(2, 0, 0), 40);
        scene.World.MoveSection(contraption, Points.At(2, 0, 0), 40);

        scene.Idle(50);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);
        scene.World.HideSection(kinetics.Subtract(dynamic), Direction.East);
        scene.World.HideSection(dirt, Direction.Down);
        scene.World.HideIndependentSection(pistonHead, Direction.East);
        scene.World.MoveSection(cogs, Points.At(-1, 0, 0), 15);
        scene.Idle(15);
        scene.World.RestoreBlocks(dirt);
        scene.World.ShowSection(dirt, Direction.UP);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 6, 4, 3, 4), Direction.North);
        scene.Idle(15);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(4, 3, 3, 4, 2, 3), Direction.Down, contraption);
        scene.Idle(15);

        var bearingPos = new BlockPos(4, 3, 4);
        scene.AddKeyframe();

        scene.World.SetKineticSpeed(scene.Select.Position(4, 0, 6), 8);
        scene.World.SetKineticSpeed(scene.Select.Position(5, 1, 6), -16);
        scene.World.SetKineticSpeed(scene.Select.Position(4, 3, 5), -16);
        scene.World.SetKineticSpeed(scene.Select.Position(4, 1, 5), -16);
        scene.World.SetKineticSpeed(scene.Select.Position(4, 2, 5), 16);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -2 * f);
        scene.World.ConfigureCenterOfRotation(contraption, Points.CenterOf(bearingPos));
        scene.World.RotateSection(contraption, 0, 0, 90, 20);
        scene.Machines.RotateBearing(bearingPos, 90, 20);

        scene.Idle(10);
        ParrotElement birb = scene.Special.CreateBirb(Points.TopOf(3, 0, 2) + Points.At(0, 0, 0.5), ParrotPose.Flappy);
        scene.Idle(11);

        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -2 * f);
        scene.World.RotateSection(contraption, 0, 0, -135, 10);
        scene.Machines.RotateBearing(bearingPos, -135, 10);
        scene.Idle(7);
        scene.Special.MoveParrot(birb, Points.At(-20, 15, 0), 20);
        scene.Special.RotateParrot(birb, 0, 360, 0, 20);
        scene.Idle(3);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(new BlockPos(1, 3, 2)))
            .Text();
        scene.Idle(30);
    }

    internal static void ContraptionControls(SceneBuilder scene)
    {
        scene.Title("contraption_controls");
        scene.ConfigureBasePlate(1, 0, 6);
        scene.ScaleSceneView(0.9f);
        scene.ShowBasePlate();

        var cobblePos = new BlockPos(3, 1, 2);
        var wheatPos = new BlockPos(2, 1, 1);
        var bearingPos = new BlockPos(5, 1, 4);
        Selection contraption = scene.Select.FromTo(5, 2, 4, 3, 2, 5).Add(scene.Select.FromTo(3, 1, 5, 1, 1, 4));
        var controlsPos1 = new BlockPos(1, 2, 5);
        var controlsPos2 = new BlockPos(2, 2, 5);
        var drillPos = new BlockPos(2, 1, 4);
        var harvesterPos = new BlockPos(1, 1, 4);
        Selection leverCol = scene.Select.FromTo(0, 0, 5, 0, 2, 5);
        var leverPos = new BlockPos(0, 2, 5);
        scene.Idle(5);

        scene.World.ShowSection(scene.Select.Position(wheatPos), Direction.UP);
        scene.World.ShowSection(scene.Select.Position(cobblePos), Direction.UP);
        scene.Idle(10);

        scene.World.ShowSection(scene.Select.Position(bearingPos), Direction.Down);
        scene.Idle(5);

        SectionElement contraptionLink = scene.World.ShowIndependentSection(contraption, Direction.Down);
        scene.World.ConfigureCenterOfRotation(contraptionLink, Points.CenterOf(bearingPos));
        scene.Idle(10);

        scene.Machines.Roll(harvesterPos, -280);
        scene.World.SetKineticSpeed(scene.Select.Position(drillPos), 64);
        scene.Machines.RotateBearing(bearingPos, -30, 20);
        scene.World.RotateSection(contraptionLink, 0, -30, 0, 20);

        BlockState harvested = Named.VanillaBlock("wheat");

        scene.Idle(20);
        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(cobblePos))
            .Text();

        for (int i = 0; i < 10; i++)
        {
            scene.Idle(3);
            scene.World.IncrementBlockBreakingProgress(cobblePos);
        }

        Vector3d m = Points.At(0.1, 0, -0.1);
        ItemInstance cobbleItem = Named.VanillaItem("cobblestone");
        ItemInstance wheatItem = Named.VanillaItem("wheat");
        SceneActor item1 = scene.World.CreateItemEntity(Points.CenterOf(cobblePos), m, cobbleItem);

        scene.Idle(5);

        scene.Machines.RotateBearing(bearingPos, -60, 40);
        scene.World.RotateSection(contraptionLink, 0, -60, 0, 40);
        scene.Idle(5);

        scene.World.SetBlock(wheatPos, harvested, true);
        SceneActor item2 = scene.World.CreateItemEntity(Points.CenterOf(wheatPos), m, wheatItem);
        scene.Idle(35);

        scene.Machines.Roll(harvesterPos, 0);
        scene.World.SetKineticSpeed(scene.Select.Position(drillPos), 0);
        scene.Idle(5);

        scene.World.RemoveEntity(item1);
        scene.World.RemoveEntity(item2);
        scene.World.HideIndependentSection(contraptionLink, Direction.UP);
        scene.Idle(15);
        contraptionLink = scene.World.ShowIndependentSection(contraption, Direction.Down);
        scene.World.ConfigureCenterOfRotation(contraptionLink, Points.CenterOf(bearingPos));
        scene.World.MoveSection(contraptionLink, Points.At(0, 1 / 512.0f, 0), 0);

        scene.World.RestoreBlocks(scene.Select.Position(wheatPos));
        scene.World.RestoreBlocks(scene.Select.Position(cobblePos));
        scene.Idle(10);

        scene.World.ShowSectionAndMerge(scene.Select.Position(controlsPos1), Direction.Down, contraptionLink);
        scene.Idle(15);
        scene.Effects.SuperGlue(controlsPos1, Direction.Down, true);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(controlsPos1) + Points.At(0, -4 / 16.0f, 0))
            .AttachKeyFrame()
            .Text();
        scene.Idle(55);

        scene.Machines.RotateBearing(bearingPos, -15, 10);
        scene.World.RotateSection(contraptionLink, 0, -15, 0, 10);
        scene.Machines.Roll(harvesterPos, -280);
        scene.World.SetKineticSpeed(scene.Select.Position(drillPos), 64);
        scene.Idle(10);
        scene.Machines.Roll(harvesterPos, 0);
        scene.World.SetKineticSpeed(scene.Select.Position(drillPos), 0);
        scene.Overlay.ShowControls(Points.At(1.5, 2.75, 4.5), PointFrom.Down, 15).RightClick();
        scene.Idle(7);
        scene.Machines.SwitchActors(controlsPos1, true);
        scene.Effects.IndicateRedstone(new BlockPos(1, 2, 4));
        scene.Idle(10);
        scene.Machines.RotateBearing(bearingPos, -60, 40);
        scene.World.RotateSection(contraptionLink, 0, -60, 0, 40);
        scene.Idle(40);

        scene.Overlay.ShowControls(Points.At(3.5, 2.75, 1), PointFrom.Down, 15).RightClick();
        scene.Idle(7);
        scene.Machines.SwitchActors(controlsPos1, false);
        scene.Effects.IndicateRedstone(new BlockPos(3, 2, 0));
        scene.Idle(10);
        scene.Machines.Roll(harvesterPos, -280);
        scene.World.SetKineticSpeed(scene.Select.Position(drillPos), 64);
        scene.Machines.RotateBearing(bearingPos, -15, 10);
        scene.World.RotateSection(contraptionLink, 0, -15, 0, 10);
        scene.Idle(10);
        scene.Machines.Roll(harvesterPos, 0);
        scene.World.SetKineticSpeed(scene.Select.Position(drillPos), 0);
        scene.Idle(5);

        scene.World.HideIndependentSection(contraptionLink, Direction.UP);
        scene.Idle(15);
        contraptionLink = scene.World.ShowIndependentSection(contraption, Direction.Down);
        scene.World.ShowSectionAndMerge(scene.Select.Position(controlsPos1), Direction.Down, contraptionLink);
        scene.World.ConfigureCenterOfRotation(contraptionLink, Points.CenterOf(bearingPos));
        scene.World.MoveSection(contraptionLink, Points.At(0, 1 / 512.0f, 0), 0);

        scene.Idle(15);
        scene.World.ShowSectionAndMerge(scene.Select.Position(controlsPos2), Direction.Down, contraptionLink);
        scene.Idle(15);
        scene.Effects.SuperGlue(controlsPos2, Direction.Down, true);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(controlsPos2) + Points.At(0, -4 / 16.0f, 0))
            .AttachKeyFrame()
            .Text();
        scene.Idle(75);

        scene.Overlay.ShowControls(Points.TopOf(controlsPos2), PointFrom.Down, 30)
            .RightClick()
            .WithItem(Named.Item("mechanical_drill"));
        scene.Idle(5);
        scene.Overlay.ShowControls(Points.CenterOf(controlsPos1), PointFrom.Up, 25)
            .RightClick()
            .WithItem(Named.Item("mechanical_harvester"));
        scene.Idle(2);
        scene.Machines.SetFilter(controlsPos2, Named.Item("mechanical_drill"));
        scene.Idle(5);
        scene.Machines.SetFilter(controlsPos1, Named.Item("mechanical_harvester"));
        scene.Idle(30);

        scene.Overlay.ShowText(90)
            .PlaceNearTarget()
            .Independent(80)
            .AttachKeyFrame()
            .Text();
        scene.Idle(90);

        scene.Overlay.ShowControls(Points.TopOf(controlsPos2), PointFrom.Right, 15).RightClick();
        scene.Idle(7);
        scene.Machines.SwitchActors(controlsPos2, true);
        scene.Effects.IndicateRedstone(controlsPos2);
        scene.Idle(10);

        scene.Machines.Roll(harvesterPos, -280);
        scene.Machines.RotateBearing(bearingPos, -90, 60);
        scene.World.RotateSection(contraptionLink, 0, -90, 0, 60);
        scene.Idle(25);
        scene.World.SetBlock(wheatPos, harvested, true);
        SceneActor item3 = scene.World.CreateItemEntity(Points.CenterOf(wheatPos), m, wheatItem);
        scene.Idle(35);
        scene.Machines.Roll(harvesterPos, 0);
        scene.Idle(5);

        scene.World.RemoveEntity(item3);
        scene.World.HideIndependentSection(contraptionLink, Direction.UP);
        scene.Idle(15);
        scene.Machines.SwitchActors(controlsPos2, false);
        contraptionLink = scene.World.ShowIndependentSection(contraption, Direction.Down);
        scene.World.ShowSectionAndMerge(scene.Select.Position(controlsPos1), Direction.Down, contraptionLink);
        scene.World.ShowSectionAndMerge(scene.Select.Position(controlsPos2), Direction.Down, contraptionLink);
        scene.World.ConfigureCenterOfRotation(contraptionLink, Points.CenterOf(bearingPos));
        scene.World.MoveSection(contraptionLink, Points.At(0, 1 / 512.0f, 0), 0);

        scene.World.RestoreBlocks(scene.Select.Position(wheatPos));
        scene.Idle(30);

        scene.World.ShowSection(leverCol, Direction.East);

        scene.Overlay.ShowText(50)
            .PlaceNearTarget()
            .Independent(100)
            .AttachKeyFrame()
            .Text();
        scene.Idle(30);

        scene.World.ToggleRedstonePower(leverCol);
        scene.Effects.IndicateRedstone(leverPos);
        scene.Machines.SwitchActors(controlsPos1, true);
        scene.Idle(35);

        scene.World.SetKineticSpeed(scene.Select.Position(drillPos), 64);
        scene.Machines.RotateBearing(bearingPos, -30, 20);
        scene.World.RotateSection(contraptionLink, 0, -30, 0, 20);

        scene.Idle(20);
        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(wheatPos))
            .Text();

        for (int i = 0; i < 10; i++)
        {
            scene.Idle(3);
            scene.World.IncrementBlockBreakingProgress(cobblePos);
        }

        SceneActor item4 = scene.World.CreateItemEntity(Points.CenterOf(cobblePos), m, cobbleItem);

        scene.Idle(5);
        scene.Machines.RotateBearing(bearingPos, -60, 40);
        scene.World.RotateSection(contraptionLink, 0, -60, 0, 40);
        scene.Idle(40);
        scene.World.SetKineticSpeed(scene.Select.Position(drillPos), 0);
        scene.Idle(5);
        scene.World.RemoveEntity(item4);
    }
}

using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class FunnelScenes
{
    internal static void Intro(SceneBuilder scene)
    {
        scene.Title("funnel_intro");
        scene.ConfigureBasePlate(0, 1, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => f / 2.0f);

        scene.Idle(10);

        Selection verticalFunnel = scene.Select.FromTo(2, -1, 4, 2, 4, 4).Add(scene.Select.FromTo(1, 1, 4, 1, 4, 4));
        Selection beltFunnels = scene.Select.FromTo(1, 2, 2, 3, 2, 2);
        Selection beltFunnelEnv = scene.Select.FromTo(0, 1, 0, 5, 2, 2).Subtract(beltFunnels);

        scene.World.ShowSection(beltFunnelEnv, Direction.Down);

        scene.Idle(20);
        scene.World.ShowSection(beltFunnels, Direction.Down);

        var entryBeltPos = new BlockPos(3, 1, 2);
        var exitBeltPos = new BlockPos(1, 1, 2);
        ItemInstance itemStack = Named.Item("brass_block");

        for (int i = 0; i < 8; i++)
        {
            scene.Idle(8);
            scene.World.RemoveItemsFromBelt(exitBeltPos);
            scene.World.FlapFunnel(exitBeltPos.Above(), false);
            if (i == 2)
                scene.RotateCameraY(70);
            if (i < 6)
                scene.World.CreateItemOnBelt(entryBeltPos, Direction.East, itemStack);
        }

        scene.RotateCameraY(-70);
        scene.Idle(10);

        Selection outputFunnel = scene.Select.Position(1, 2, 4);
        scene.World.SetBlocks(outputFunnel, Named.VanillaBlock("air"), false);
        scene.World.SetBlocks(scene.Select.FromTo(2, -1, 4, 2, 0, 4), Named.Block("andesite_casing"), true);
        SectionElement independentSection = scene.World.ShowIndependentSection(verticalFunnel, Direction.UP);

        Vector3d topItemSpawn = Points.CenterOf(2, 6, 4);
        Vector3d sideItemSpawn = Points.CenterOf(1, 3, 4) + Points.At(0.15f, -0.45f, 0);
        SceneActor lastItemEntity = null;

        for (int i = 0; i < 4; i++)
        {
            if (lastItemEntity != null)
                scene.World.RemoveEntity(lastItemEntity);
            if (i < 3)
                lastItemEntity = scene.World.CreateItemEntity(topItemSpawn, Points.At(0, -0.4, 0), itemStack);
            scene.Idle(8);
        }

        scene.World.MoveSection(independentSection, Points.At(0, 1, 0), 15);
        scene.Idle(10);
        scene.World.SetBlocks(outputFunnel,
            Named.Block("andesite_funnel").With("facing", "west").With("extracting", "true"), false);

        for (int i = 0; i < 3; i++)
        {
            scene.Idle(8);
            scene.World.FlapFunnel(new BlockPos(1, 2, 4), false);
            scene.World.CreateItemEntity(sideItemSpawn, Points.At(-0.05, 0, 0), itemStack);
        }

        scene.Idle(8);
        scene.Overlay.ShowText(360)
            .Text()
            .Independent();
        scene.MarkAsFinished();
    }

    internal static void Directionality(SceneBuilder scene)
    {
        scene.Title("funnel_direction");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => f / 2.0f);
        scene.World.SetBlocks(scene.Select.Position(3, 1, 1), Named.Block("andesite_casing"), false);

        var topFunnel = new BlockPos(3, 3, 2);
        Selection topFunnelSelection = scene.Select.Position(topFunnel);
        Selection firstShow = scene.Select.FromTo(3, 1, 2, 3, 2, 2);
        scene.Idle(5);

        scene.World.ShowSection(firstShow, Direction.Down);
        scene.Idle(15);

        ItemInstance itemStack = Named.Item("brass_block");
        Vector3d topCenter = Points.CenterOf(topFunnel);
        Vector3d topSide = Points.BlockSurface(topFunnel, Direction.East);

        scene.World.ShowSection(topFunnelSelection, Direction.Down);
        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PointAt(topCenter)
            .PlaceNearTarget();
        scene.Idle(45);

        SceneActor itemLink = scene.World.CreateItemEntity(topCenter, Points.At(0, 4 / 16.0f, 0), itemStack);
        scene.Idle(40);

        scene.World.RemoveEntity(itemLink);
        scene.World.HideSection(topFunnelSelection, Direction.UP);
        scene.Idle(20);

        scene.World.ModifyBlock(topFunnel, s => s.With("extracting", "false"), false);
        scene.Idle(5);

        scene.World.ShowSection(topFunnelSelection, Direction.Down);
        scene.Overlay.ShowControls(topCenter, PointFrom.Down, 35)
            .RightClick()
            .WhileSneaking();
        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PointAt(topCenter)
            .PlaceNearTarget();
        scene.Idle(45);

        itemLink = scene.World.CreateItemEntity(topCenter + Points.At(0, 3, 0), Points.At(0, -0.2, 0), itemStack);
        scene.Idle(10);

        scene.World.RemoveEntity(itemLink);
        scene.Idle(45);

        scene.Overlay.ShowControls(topSide, PointFrom.Right, 40)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(10);
        scene.World.ModifyBlock(topFunnel, s => s.Cycle("extracting"), true);
        scene.Idle(10);
        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PointAt(topCenter)
            .PlaceNearTarget();

        itemLink = scene.World.CreateItemEntity(topCenter, Points.At(0, 4 / 16.0f, 0), itemStack);
        scene.Idle(30);

        scene.Overlay.ShowControls(topSide, PointFrom.Right, 40)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(10);
        scene.World.ModifyBlock(topFunnel, s => s.Cycle("extracting"), true);
        scene.Idle(10);
        scene.World.RemoveEntity(itemLink);

        scene.Idle(20);

        var sideFunnel = new BlockPos(3, 2, 1);
        Selection sideFunnelSelection = scene.Select.FromTo(sideFunnel.Below(), sideFunnel);
        Vector3d sideCenter = Points.CenterOf(sideFunnel);

        scene.World.ModifyBlock(sideFunnel, s => s.Cycle("extracting"), false);
        scene.World.ShowSection(sideFunnelSelection, Direction.Down);
        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(sideCenter)
            .PlaceNearTarget();

        scene.Idle(20);

        scene.World.FlapFunnel(sideFunnel, true);
        itemLink = scene.World.CreateItemEntity(sideCenter - Points.At(0, 0.45, 0), Points.At(0, 0, -0.1), itemStack);
        scene.Idle(60);
        scene.World.HideSection(sideFunnelSelection, Direction.UP);
        scene.World.HideSection(topFunnelSelection, Direction.UP);
        scene.World.RemoveEntity(itemLink);
        scene.Idle(20);

        Selection beltFunnelSetup = scene.Select.FromTo(0, 1, 0, 2, 2, 5);
        Selection gearshiftAndLever = scene.Select.FromTo(1, 1, 4, 1, 2, 4);
        Selection gearshiftedKinetics = scene.Select.FromTo(1, 1, 2, 2, 1, 4);
        Vector3d topOfBeltFunnel = Points.TopOf(2, 2, 2);
        var beltPos = new BlockPos(2, 1, 2);
        var cogPos = new BlockPos(1, 1, 3);

        scene.World.ShowSection(beltFunnelSetup, Direction.Down);
        scene.Overlay.ShowText(140)
            .Text()
            .AttachKeyFrame()
            .PointAt(topOfBeltFunnel);

        scene.Idle(15);

        for (int i = 0; i < 2; i++)
        {
            scene.World.CreateItemOnBelt(beltPos, Direction.East, itemStack);
            scene.Effects.RotationDirectionIndicator(cogPos);
            scene.Idle(50);

            scene.World.ModifyBlocks(gearshiftAndLever, s => s.Cycle("powered"), false);
            scene.World.ModifyKineticSpeed(gearshiftedKinetics, f => -f);
            scene.Effects.IndicateRedstone(new BlockPos(1, 2, 4));
            scene.Effects.RotationDirectionIndicator(cogPos);
            scene.Idle(35);

            scene.World.RemoveItemsFromBelt(beltPos);
            scene.World.FlapFunnel(new BlockPos(2, 2, 2), false);

            if (i == 0)
            {
                scene.Idle(50);
                scene.World.ModifyBlocks(gearshiftAndLever, s => s.Cycle("powered"), false);
                scene.World.ModifyKineticSpeed(gearshiftedKinetics, f => -f);
                scene.Effects.IndicateRedstone(new BlockPos(1, 2, 4));
            }
        }
    }

    internal static void Compat(SceneBuilder scene)
    {
        scene.Title("funnel_compat");
        scene.ConfigureBasePlate(0, 0, 5);

        var sawFunnel = new BlockPos(4, 2, 1);
        var depotFunnel = new BlockPos(2, 2, 2);
        var drainFunnel = new BlockPos(0, 2, 3);

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        Selection firstShow = scene.Select.Layer(1)
            .Add(scene.Select.Position(sawFunnel.South()))
            .Add(scene.Select.Position(depotFunnel.South()))
            .Add(scene.Select.Position(drainFunnel.South()));
        scene.Idle(5);

        scene.World.ShowSection(firstShow, Direction.Down);

        scene.Idle(8);
        scene.Overlay.ShowText(360)
            .Text()
            .AttachKeyFrame()
            .Independent(0);
        scene.Idle(40);

        scene.World.ShowSection(scene.Select.Position(sawFunnel), Direction.Down);
        scene.Overlay.ShowText(40)
            .Text()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(sawFunnel.Below()));
        scene.Idle(8);
        scene.World.CreateItemOnBeltLike(sawFunnel.Below(), Direction.South, Named.VanillaItem("oak_log"));
        scene.Idle(40);

        scene.World.ShowSection(scene.Select.Position(depotFunnel), Direction.Down);
        scene.Overlay.ShowText(40)
            .Text()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(depotFunnel.Below()));
        scene.Idle(8);
        scene.World.CreateItemOnBeltLike(depotFunnel.Below(), Direction.South, Named.VanillaItem("golden_pickaxe"));
        scene.Idle(40);

        scene.World.ShowSection(scene.Select.Position(drainFunnel), Direction.Down);
        scene.Overlay.ShowText(40)
            .Text()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(drainFunnel.Below()));
        scene.Idle(8);
        scene.World.CreateItemOnBeltLike(drainFunnel.Below(), Direction.South, Named.VanillaItem("water_bucket"));
        scene.Idle(40);

        scene.MarkAsFinished();
    }

    internal static void Redstone(SceneBuilder scene)
    {
        scene.Title("funnel_redstone");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.LayersFrom(1), Direction.Down);

        ItemInstance itemStack = Named.Item("brass_block");
        Vector3d topItemSpawn = Points.CenterOf(3, 6, 2);
        SceneActor lastItemEntity = null;

        var lever = new BlockPos(1, 2, 2);
        var redstone = new BlockPos(2, 2, 2);
        var funnel = new BlockPos(3, 2, 2);

        var redstoneBB = SceneBox.Of(funnel).Inflate(-1 / 16.0f, -6 / 16.0f, -1 / 16.0f).Move(0, -5 / 16.0f, 0);

        for (int i = 0; i < 4; i++)
        {
            if (lastItemEntity != null)
                scene.World.RemoveEntity(lastItemEntity);
            lastItemEntity = scene.World.CreateItemEntity(topItemSpawn, Points.At(0, -0.2, 0), itemStack);
            scene.Idle(8);

            if (i == 3)
            {
                scene.World.ModifyBlock(lever, s => s.Cycle("powered"), false);
                scene.World.ModifyBlock(redstone, s => s.With("power", 15), false);
                scene.World.ModifyBlock(funnel, s => s.Cycle("powered"), false);
                scene.Effects.IndicateRedstone(lever);
                scene.Idle(4);
                scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, funnel, redstoneBB, 80);
                scene.Overlay.ShowText(80)
                    .ColorCode(Palette.Red)
                    .Text()
                    .PointAt(Points.BlockSurface(funnel, Direction.Down));
            }
            else
            {
                scene.Idle(4);
            }
        }

        scene.Idle(60);
    }

    internal static void Brass(SceneBuilder scene)
    {
        scene.Title("brass_funnel");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        var firstDepot = new BlockPos(3, 1, 1);
        var secondDepot = new BlockPos(1, 1, 1);
        Selection depots = scene.Select.FromTo(firstDepot, secondDepot);
        Selection beltAndStuff = scene.Select.FromTo(0, 1, 2, 4, 1, 2).Add(scene.Select.FromTo(0, 1, 3, 0, 2, 5));
        Selection withoutBelt = scene.Select.LayersFrom(1).Subtract(beltAndStuff).Subtract(depots);

        scene.World.ShowSection(withoutBelt, Direction.Down);
        SectionElement independentSection = scene.World.ShowIndependentSection(depots, Direction.Down);
        scene.World.MoveSection(independentSection, Points.At(0, 0, 1), 0);

        var andesiteFunnel = new BlockPos(3, 2, 2);
        var brassFunnel = new BlockPos(1, 2, 2);
        ItemInstance itemStack = Named.Item("brass_ingot");
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(andesiteFunnel))
            .PlaceNearTarget();
        scene.Idle(10);
        scene.World.CreateItemOnBeltLike(andesiteFunnel.Below().North(), Direction.South, itemStack);
        scene.World.FlapFunnel(andesiteFunnel, true);
        scene.Idle(60);

        Vector3d filter = Points.TopOf(brassFunnel);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(filter)
            .PlaceNearTarget();
        scene.Idle(10);
        scene.World.CreateItemOnBeltLike(brassFunnel.Below().North(), Direction.South, Named.Item("brass_ingot", 64));
        scene.World.FlapFunnel(brassFunnel, true);
        scene.Idle(60);

        filter = filter + Points.At(0, -5 / 16.0f, -1.5 / 16.0f);
        scene.Overlay.ShowFilterSlotInput(filter, Direction.North, 80);
        scene.Overlay.ShowControls(filter, PointFrom.Down, 60).RightClick();
        scene.Idle(10);
        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PointAt(filter)
            .PlaceNearTarget();
        scene.Idle(90);

        scene.World.HideIndependentSection(independentSection, Direction.North);
        scene.World.HideSection(scene.Select.Position(brassFunnel), Direction.UP);
        scene.Idle(20);

        scene.World.ModifyBlock(brassFunnel, s => s.With("shape", "pulling"), false);
        scene.World.ShowSection(scene.Select.Position(brassFunnel), Direction.Down);
        scene.World.ShowSection(beltAndStuff, Direction.South);
        scene.Idle(10);

        ItemInstance dirt = Named.VanillaItem("dirt");
        ItemInstance gravel = Named.VanillaItem("gravel");
        ItemInstance emerald = Named.VanillaItem("emerald");

        for (int i = 0; i < 14; i++)
        {
            if (i < 12)
                scene.World.CreateItemOnBelt(andesiteFunnel.Below(), Direction.South,
                    i % 3 == 0 ? dirt : i % 3 == 1 ? gravel : emerald);
            scene.Idle(10);

            if (i > 0 && (i < 3 || i % 3 == 0))
            {
                scene.World.RemoveItemsFromBelt(brassFunnel.Below());
                scene.World.FlapFunnel(brassFunnel, false);
            }

            scene.World.ModifyEntities<ItemEntity>(e =>
            {
                if (e.Y < 1)
                    e.Remove();
            });

            if (i == 2)
            {
                scene.Overlay.ShowFilterSlotInput(filter, Direction.North, 40);
                scene.Overlay.ShowControls(filter, PointFrom.Down, 60)
                    .RightClick()
                    .WithItem(emerald);
                scene.Idle(10);
                scene.Overlay.ShowText(80)
                    .Text()
                    .AttachKeyFrame()
                    .PointAt(filter)
                    .PlaceNearTarget();
                scene.Machines.SetFilter(brassFunnel, emerald);
            }
            else
                scene.Idle(10);

            if (i == 8)
                scene.MarkAsFinished();
        }
    }

    internal static void Transposer(SceneBuilder scene)
    {
        scene.Title("funnel_transfer");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        var funnelPos = new BlockPos(2, 2, 2);
        Selection funnelSelect = scene.Select.Position(funnelPos);

        SectionElement rightChest = scene.World.ShowIndependentSection(scene.Select.Position(0, 2, 2), Direction.Down);
        SectionElement leftChest = scene.World.ShowIndependentSection(scene.Select.Position(4, 2, 2), Direction.Down);
        scene.World.MoveSection(rightChest, Points.At(2, 1, 0), 0);
        scene.World.MoveSection(leftChest, Points.At(-2, -1, 0), 0);
        scene.Idle(5);

        scene.World.ShowSection(funnelSelect, Direction.Down);
        scene.Idle(20);

        scene.Overlay.ShowOutlineWithText(funnelSelect, 40)
            .ColorCode(Palette.Red)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(50);

        scene.World.HideSection(funnelSelect, Direction.South);
        scene.Idle(20);

        scene.World.SetBlocks(funnelSelect, Named.Block("chute"), false);
        scene.World.ShowSection(funnelSelect, Direction.North);
        scene.Idle(10);

        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Green)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.CenterOf(funnelPos))
            .PlaceNearTarget();
        scene.Idle(50);

        scene.World.HideSection(funnelSelect, Direction.UP);
        scene.World.HideIndependentSection(leftChest, Direction.UP);
        scene.World.HideIndependentSection(rightChest, Direction.UP);
        scene.Idle(20);

        Selection belt = scene.Select.Layer(1);
        scene.World.SetBlocks(funnelSelect, Named.VanillaBlock("air"), false);
        scene.World.ShowSection(belt, Direction.Down);
        scene.World.ShowSection(scene.Select.FromTo(0, 2, 2, 4, 2, 2), Direction.Down);
        scene.Overlay.ShowText(120)
            .ColorCode(Palette.Green)
            .Text()
            .PointAt(Points.TopOf(1, 2, 2))
            .PlaceNearTarget();

        scene.MarkAsFinished();
    }
}

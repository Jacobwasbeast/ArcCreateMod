using ArcCreate.Contraptions.Geometry;
using ArcCreate.Logistics.Ejectors;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class EjectorScenes
{
    internal static void Ejector(SceneBuilder scene)
    {
        scene.Title("weighted_ejector");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();

        var ejectorPos = new BlockPos(4, 1, 2);
        Selection ejectorS = scene.Select.Position(ejectorPos);
        var targetPos = new BlockPos(0, 1, 2);
        Selection targetS = scene.Select.Position(targetPos);

        scene.World.SetBlock(targetPos, Named.Block("andesite_casing"), false);
        scene.Idle(5);
        scene.World.ShowSection(targetS, Direction.Down);

        scene.Idle(10);
        ItemInstance asStack = Named.Item("weighted_ejector");
        scene.Overlay.ShowControls(Points.TopOf(targetPos), PointFrom.Down, 50)
            .RightClick()
            .WhileSneaking()
            .WithItem(asStack);
        scene.Idle(7);
        var slot = new object();
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, slot, SceneBox.Of(targetPos), 160);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .ColorCode(Palette.Output)
            .Text()
            .PointAt(Points.BlockSurface(targetPos, Direction.West))
            .PlaceNearTarget();
        scene.Idle(80);
        scene.Overlay.ShowControls(Points.TopOf(ejectorPos), PointFrom.Down, 50)
            .RightClick()
            .WithItem(asStack);
        scene.Idle(7);
        scene.World.SetKineticSpeed(ejectorS, 0);
        scene.World.ModifyBlockEntityTag(ejectorS, nbt =>
        {
            nbt.PutByte("State", (byte)EjectorPhase.Retracting);
            nbt.PutFloat("Lid", 1);
        });
        scene.World.ShowSection(ejectorS, Direction.Down);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .ColorCode(Palette.Output)
            .Text()
            .PointAt(Points.BlockSurface(ejectorPos, Direction.West))
            .PlaceNearTarget();
        scene.Idle(70);

        slot = new object();
        var bb = SceneBox.Of(ejectorPos.West());
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, slot, bb, 20);
        scene.Idle(10);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, slot, bb.ExpandTowards(-15, 15, 0), 100);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .Text()
            .PointAt(Points.BlockSurface(targetPos, Direction.West))
            .PlaceNearTarget();
        scene.Idle(70);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, new object(), bb.Move(-2, 0, -1), 60);
        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .ColorCode(Palette.Red)
            .Text()
            .PointAt(Points.BlockSurface(targetPos.North().East(), Direction.West))
            .PlaceNearTarget();
        scene.Idle(70);
        scene.Overlay.ShowOutlineWithText(scene.Select.Position(ejectorPos.West()), 70)
            .ColorCode(Palette.Output)
            .Text()
            .PlaceNearTarget();
        scene.Idle(80);

        scene.World.ShowSection(scene.Select.Position(3, 0, 5), Direction.UP);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 5, 4, 1, 3), Direction.Down);
        scene.Idle(12);
        scene.World.SetKineticSpeed(ejectorS, 32);
        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.TopOf(4, 1, 3))
            .PlaceNearTarget();
        scene.Idle(60);

        ItemInstance copperBlock = Named.Item("copper_block");
        ItemInstance copperIngot = Named.Item("copper_ingot");
        scene.Overlay.ShowControls(Points.TopOf(ejectorPos) + Points.At(0.5, 0, 0), PointFrom.Right, 30)
            .WithItem(copperBlock);
        scene.Idle(7);
        scene.World.CreateItemOnBeltLike(ejectorPos, Direction.North, copperBlock);
        scene.Idle(20);
        scene.Overlay.ShowText(50)
            .Text()
            .PointAt(Points.TopOf(ejectorPos))
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.RemoveItemEntities();
        scene.World.HideSection(targetS, Direction.South);
        scene.Idle(15);
        scene.World.RestoreBlocks(targetS);
        scene.World.ShowSection(targetS, Direction.South);
        scene.Idle(10);
        scene.World.CreateItemOnBeltLike(targetPos, Direction.South, copperIngot);
        scene.Idle(20);
        scene.World.CreateItemOnBeltLike(ejectorPos, Direction.South, copperBlock);
        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.TopOf(targetPos))
            .PlaceNearTarget();
        scene.Idle(70);
        scene.Effects.IndicateSuccess(targetPos);
        scene.World.RemoveItemsFromBelt(targetPos);
        scene.Idle(40);
        scene.World.HideSection(targetS, Direction.North);
        scene.Idle(15);
        scene.World.SetBlock(targetPos, Named.Block("andesite_casing"), false);
        scene.World.ShowSection(targetS, Direction.North);

        Vector3d input = Points.BlockSurface(ejectorPos, Direction.West) + Points.At(0, -2 / 16.0f, 0);
        Vector3d topOfSlot = input + Points.At(0, 2 / 16.0f, 0);
        scene.Overlay.ShowControls(topOfSlot, PointFrom.Down, 60).RightClick();
        scene.Overlay.ShowFilterSlotInput(input, Direction.West, 80);
        scene.Idle(10);
        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(input + Points.At(0, 0, 0.125))
            .PlaceNearTarget();
        scene.World.ModifyBlockEntityTag(ejectorS, nbt =>
        {
            nbt.PutInt("ScrollValue", 10);
        });
        scene.Idle(90);

        scene.World.ShowSection(scene.Select.FromTo(5, 1, 0, 4, 1, 1), Direction.Down);
        scene.World.ShowSection(scene.Select.Position(5, 0, 1), Direction.UP);
        scene.Idle(15);

        var beltPos = new BlockPos(4, 1, 0);
        scene.World.CreateItemOnBeltLike(beltPos, Direction.UP, copperBlock);
        scene.Overlay.ShowText(100)
            .Text()
            .PointAt(Points.TopOf(ejectorPos))
            .PlaceNearTarget();
        for (int i = 0; i < 4; i++)
        {
            scene.Idle(20);
            scene.World.CreateItemOnBeltLike(beltPos, Direction.UP, copperBlock);
        }
        scene.Idle(20);
        scene.World.CreateItemOnBeltLike(beltPos, Direction.UP, Named.Item("copper_block", 15));
        scene.Idle(80);

        scene.World.HideSection(scene.Select.FromTo(5, 1, 0, 4, 1, 1), Direction.UP);
        scene.World.HideSection(scene.Select.Position(5, 0, 1), Direction.Down);
        scene.Idle(30);
        scene.World.RemoveItemEntities();

        scene.AddKeyframe();
        ParrotElement birb = scene.Special.CreateBirb(Points.TopOf(ejectorPos) + Points.At(0, -3 / 16.0f, 0),
            ParrotPose.Flappy);
        scene.Idle(15);
        scene.Processing.Eject(ejectorPos);
        scene.Special.MoveParrot(birb, Points.At(-2, 3, 0), 5);
        scene.Special.RotateParrot(birb, 0, 360 * 2, 0, 21);
        scene.Idle(5);
        scene.Special.MoveParrot(birb, Points.At(-1, 0, 0), 3);
        scene.Idle(3);
        scene.Special.MoveParrot(birb, Points.At(-0.75, -1, 0), 6);
        scene.Idle(6);
        scene.Special.MoveParrot(birb, Points.At(-0.25, -2 + 3 / 16.0f, 0), 12);
        scene.Idle(15);
        scene.Special.ChangeBirbPose(birb, ParrotPose.FaceCursor);
        scene.Overlay.ShowText(80)
            .Text()
            .PointAt(Points.TopOf(targetPos))
            .PlaceNearTarget();
        scene.Idle(50);
    }

    internal static void SplitY(SceneBuilder scene)
    {
        scene.Title("weighted_ejector_tunnel");
        Selection coverbelt = scene.Select.FromTo(3, 1, 1, 2, 1, 0);
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 5, 0, 1, 3), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(2, 2, 3), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(2, 1, 2), Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 2, 3, 1, 2), Direction.South);
        scene.Idle(10);

        var ejectorPos = new BlockPos(2, 1, 2);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.TopOf(ejectorPos))
            .PlaceNearTarget();
        scene.Idle(90);

        var tunnel = new BlockPos(2, 2, 3);
        scene.Overlay.ShowControls(Points.TopOf(tunnel), PointFrom.Down, 80).Showing(SceneIcon.PreferNearest);
        scene.Idle(10);
        scene.Overlay.ShowCenteredScrollInput(tunnel, Direction.UP, 100);
        scene.Idle(10);
        scene.Overlay.ShowText(100)
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(Points.TopOf(tunnel))
            .PlaceNearTarget();
        scene.Idle(110);

        Vector3d input = Points.BlockSurface(ejectorPos, Direction.North) - Points.At(0, 2 / 16.0f, 0);
        Vector3d topOfSlot = input + Points.At(0, 2 / 16.0f, 0);
        scene.Overlay.ShowFilterSlotInput(input, Direction.North, 80);
        scene.Idle(10);
        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(topOfSlot)
            .PlaceNearTarget();
        scene.World.ModifyBlockEntityTag(new BlockPos(2, 1, 2), nbt =>
        {
            nbt.PutInt("ScrollValue", 10);
        });
        scene.Idle(90);

        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(4, 1, 3)), PointFrom.Down, 20)
            .WithItem(Named.Item("copper_ingot"));
        scene.World.ShowSection(coverbelt, Direction.South);
        scene.Idle(7);
        scene.World.CreateItemOnBelt(new BlockPos(4, 1, 3), Direction.UP, Named.Item("copper_ingot", 64));
        scene.Idle(40);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 16.0f);
        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(2, 1, 1), Direction.West))
            .PlaceNearTarget();
        scene.Idle(90);
        scene.Overlay.ShowText(80)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(0, 1, 3), Direction.UP))
            .PlaceNearTarget();
        scene.Idle(90);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 16.0f);
    }

    internal static void Redstone(SceneBuilder scene)
    {
        scene.Title("weighted_ejector_redstone");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 3, 4, 1, 5), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(0, 1, 2, 0, 2, 2), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(4, 1, 2), Direction.South);
        scene.Idle(5);
        Selection redstone = scene.Select.FromTo(3, 1, 2, 2, 1, 2);
        scene.World.ShowSection(redstone, Direction.East);

        var ejectorPos = new BlockPos(4, 1, 2);
        Vector3d topOf = Points.TopOf(ejectorPos.Above(2));
        ItemInstance copper = Named.Item("copper_ingot");

        for (int i = 0; i < 3; i++)
        {
            scene.World.CreateItemEntity(topOf, Points.At(0, 0.1, 0), copper);
            scene.Idle(12);
            scene.World.RemoveItemEntities();
            scene.World.CreateItemOnBeltLike(ejectorPos, Direction.UP, copper);
            scene.Idle(20);
            if (i == 1)
            {
                scene.World.ToggleRedstonePower(redstone);
                scene.Effects.IndicateRedstone(new BlockPos(2, 1, 2));
                scene.World.ModifyBlockEntityTag(new BlockPos(4, 1, 2), nbt => nbt.PutBoolean("Powered", true));
            }
        }

        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .ColorCode(Palette.Red)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(ejectorPos))
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.World.ToggleRedstonePower(redstone);
        scene.Idle(2);
        scene.World.ModifyBlockEntityTag(new BlockPos(4, 1, 2), nbt => nbt.PutBoolean("Powered", false));
        scene.Idle(5);
        scene.World.HideSection(redstone, Direction.West);
        scene.Idle(30);
        SectionElement observer = scene.World.ShowIndependentSection(scene.Select.Position(4, 1, 1), Direction.South);
        scene.World.MoveSection(observer, Points.At(0.5, 1.5, -0.5), 0);
        scene.World.RotateSection(observer, 0, 30 - 180, 0, 0);
        scene.Idle(20);
        scene.World.MoveSection(observer, Points.At(-0.5, -1.5, 0.5), 10);
        scene.World.RotateSection(observer, 0, -30 + 180, 0, 10);
        scene.World.ShowSection(scene.Select.Position(4, 1, 0), Direction.South);

        Selection observerRedstone = scene.Select.FromTo(4, 1, 1, 4, 1, 0);
        for (int i = 0; i < 6; i++)
        {
            scene.World.CreateItemEntity(topOf, Points.At(0, 0.1, 0), copper);
            scene.Idle(12);
            scene.World.RemoveItemEntities();
            scene.World.CreateItemOnBeltLike(ejectorPos, Direction.UP, copper);
            scene.Idle(1);
            scene.World.ToggleRedstonePower(observerRedstone);
            scene.Effects.IndicateRedstone(new BlockPos(4, 1, 1));
            scene.Idle(3);
            scene.World.ToggleRedstonePower(observerRedstone);
            scene.Idle(16);
            if (i == 3)
                scene.MarkAsFinished();
            if (i == 1)
            {
                scene.Overlay.ShowText(60)
                    .AttachKeyFrame()
                    .PointAt(Points.BlockSurface(new BlockPos(4, 1, 1), Direction.North))
                    .PlaceNearTarget()
                    .Text();
            }
        }
    }
}

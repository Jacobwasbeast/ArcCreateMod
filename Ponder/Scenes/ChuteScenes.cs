using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class ChuteScenes
{
    internal static void Downward(SceneBuilder scene)
    {
        scene.Title("chute");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ScaleSceneView(0.9f);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        SectionElement top = scene.World.ShowIndependentSection(scene.Select.FromTo(3, 3, 3, 3, 4, 3), Direction.Down);
        SectionElement bottom = scene.World.ShowIndependentSection(scene.Select.FromTo(3, 2, 3, 3, 1, 3),
            Direction.Down);
        scene.World.MoveSection(bottom, Points.At(-2, 0, -1), 0);
        scene.World.MoveSection(top, Points.At(0, 0, -1), 0);
        scene.Idle(20);

        ItemInstance stack = Named.Item("copper_block");
        scene.World.CreateItemEntity(Points.CenterOf(new BlockPos(3, 3, 2)), Points.At(0, -0.1, 0), stack);
        scene.Idle(20);
        SceneActor remove = scene.World.CreateItemEntity(Points.CenterOf(new BlockPos(1, 5, 2)), Points.At(0, 0.1, 0),
            stack);
        scene.Idle(15);
        scene.World.RemoveEntity(remove);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(new BlockPos(1, 2, 2)))
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);
        scene.World.RemoveItemEntities();
        scene.World.MoveSection(bottom, Points.At(1, 0, 0), 10);
        scene.World.MoveSection(top, Points.At(-1, 0, 0), 10);
        scene.Idle(20);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 2), Direction.North), PointFrom.Right, 40)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.World.ModifyBlock(new BlockPos(3, 3, 3), s => s.With("shape", "window"), false);
        scene.Overlay.ShowText(50)
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(2, 3, 2), Direction.West))
            .PlaceNearTarget()
            .Text();

        scene.Idle(60);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.North), PointFrom.Right, 40)
            .RightClick()
            .WithItem(Named.Item("industrial_iron_block"));
        scene.Idle(7);
        scene.World.ModifyBlock(new BlockPos(3, 2, 3), s => s.With("shape", "encased"), false);
        scene.Overlay.ShowText(50)
            .PointAt(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.West))
            .PlaceNearTarget()
            .Text();

        scene.Idle(10);

        for (int i = 0; i < 8; i++)
        {
            scene.Idle(10);
            scene.World.CreateItemOnBeltLike(new BlockPos(3, 3, 3), Direction.UP, stack);
        }
        scene.Idle(20);
        scene.World.HideIndependentSection(bottom, Direction.East);
        scene.World.HideIndependentSection(top, Direction.East);
        scene.Idle(15);
        scene.AddKeyframe();

        scene.RotateCameraY(-90);
        scene.World.ModifyBlock(new BlockPos(2, 2, 1), s => s.With("shape", "normal"), false);
        scene.World.ModifyBlock(new BlockPos(2, 3, 2), s => s.With("shape", "intersection"), false);
        scene.World.ShowSection(scene.Select.FromTo(2, 1, 1, 2, 2, 1), Direction.Down);
        scene.Idle(30);
        ItemInstance chuteItem = Named.Item("chute");
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 2, 1), Direction.South), PointFrom.Left, 30)
            .RightClick()
            .WithItem(chuteItem);
        scene.Idle(7);
        scene.World.ShowSection(scene.Select.Position(2, 3, 2), Direction.North);
        scene.World.RestoreBlocks(scene.Select.Position(2, 2, 1));
        scene.Idle(15);
        scene.Idle(20);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 2), Direction.South), PointFrom.Left, 30)
            .RightClick()
            .WithItem(chuteItem);
        scene.Idle(7);
        scene.World.ShowSection(scene.Select.Position(2, 4, 3), Direction.North);
        scene.Idle(10);
        scene.World.RestoreBlocks(scene.Select.Position(2, 3, 2));
        scene.Idle(25);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(2, 4, 3), Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(15);
        scene.RotateCameraY(90);

        scene.Idle(35);

        Direction offset = Direction.North;
        for (int i = 0; i < 3; i++)
        {
            remove = scene.World.CreateItemEntity(Points.CenterOf(new BlockPos(2, 6, 3).Relative(offset)),
                Points.At(0, 0.1, 0) + Vector3d.StepOf(offset) * -0.1, stack);
            scene.Idle(12);
            scene.World.CreateItemOnBeltLike(new BlockPos(2, 4, 3), Direction.UP, stack);
            scene.World.RemoveEntity(remove);
            scene.Idle(3);
            offset = offset.GetClockWise();
        }

        scene.Idle(10);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 1, 1), Direction.North), PointFrom.Right, 50)
            .WithItem(stack);
        scene.MarkAsFinished();
    }

    internal static void Upward(SceneBuilder scene)
    {
        scene.Title("chute_upward");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ScaleSceneView(0.9f);
        scene.ShowBasePlate();
        Selection chute = scene.Select.FromTo(1, 2, 2, 1, 4, 2);
        scene.World.SetBlocks(chute, Named.VanillaBlock("air"), false);
        scene.World.ShowSection(scene.Select.Position(1, 1, 2), Direction.UP);
        scene.Idle(20);

        scene.World.RestoreBlocks(chute);
        scene.World.ShowSection(chute, Direction.Down);
        scene.Idle(20);
        scene.World.SetKineticSpeed(scene.Select.Position(1, 1, 2), 0);
        Vector3d surface = Points.BlockSurface(new BlockPos(1, 2, 2), Direction.West);
        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PointAt(surface)
            .PlaceNearTarget();
        scene.Idle(80);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(1, 2, 2), Direction.North), PointFrom.Right, 50)
            .WithItem(Named.Item("goggles"));
        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PointAt(surface)
            .PlaceNearTarget();
        scene.Idle(80);

        scene.World.ShowSection(scene.Select.FromTo(2, 2, 2, 4, 1, 5).Add(scene.Select.Position(3, 0, 5)),
            Direction.Down);
        ItemInstance stack = Named.Item("copper_block");
        scene.World.CreateItemOnBelt(new BlockPos(4, 1, 2), Direction.East, stack);
        scene.Idle(10);
        scene.RotateCameraY(60);
        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.CenterOf(new BlockPos(3, 1, 2)) + Points.At(0, 3 / 16.0f, 0))
            .PlaceNearTarget();
        scene.Idle(32);
        scene.World.FlapFunnel(new BlockPos(2, 2, 2), false);
        scene.World.RemoveItemsFromBelt(new BlockPos(2, 1, 2));
        scene.World.CreateItemOnBeltLike(new BlockPos(1, 2, 2), Direction.East, stack);
    }

    internal static void Smart(SceneBuilder scene)
    {
        scene.Title("smart_chute");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ScaleSceneView(0.9f);

        Selection lever = scene.Select.FromTo(0, 1, 2, 1, 3, 2);
        var smarty = new BlockPos(2, 3, 2);

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(2, 1, 2, 2, 2, 2), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(2, 3, 2), Direction.Down);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(smarty, Direction.West))
            .PlaceNearTarget();
        scene.Idle(70);

        Vector3d filter = Points.BlockSurface(smarty, Direction.North) + Points.At(0, 3 / 16.0f, 0);
        scene.Overlay.ShowFilterSlotInput(filter, Direction.North, 70);
        scene.Idle(10);
        scene.RotateCameraY(20);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(filter + Points.At(0, 0, 0.125))
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.ShowSection(scene.Select.Position(2, 4, 2), Direction.Down);
        scene.Idle(15);

        ItemInstance copper = Named.VanillaItem("iron_ingot");
        scene.Overlay.ShowControls(filter + Points.At(0, 0.125, 0), PointFrom.Down, 40)
            .RightClick()
            .WithItem(copper);
        scene.Idle(7);
        scene.Machines.SetFilter(smarty, copper);

        for (int i = 0; i < 18; i++)
        {
            scene.Idle(10);
            scene.World.CreateItemOnBeltLike(new BlockPos(2, 2, 2), Direction.UP, copper);
            if (i == 8)
            {
                scene.RotateCameraY(-20);
                scene.Overlay.ShowControls(filter + Points.At(0, 0.125, 0), PointFrom.Down, 40).RightClick();
                scene.Overlay.ShowText(50)
                    .Text()
                    .AttachKeyFrame()
                    .PointAt(filter + Points.At(0, 0, 0.125))
                    .PlaceNearTarget();
            }
            if (i == 13)
                scene.World.ShowSection(lever, Direction.North);
        }

        scene.World.ToggleRedstonePower(lever.Add(scene.Select.Position(smarty)));
        scene.Effects.IndicateRedstone(new BlockPos(0, 3, 2));
        scene.Overlay.ShowText(50)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .PointAt(Points.BlockSurface(new BlockPos(0, 2, 2), Direction.UP))
            .PlaceNearTarget();
        scene.Idle(70);

        scene.World.ToggleRedstonePower(lever.Add(scene.Select.Position(smarty)));
        scene.MarkAsFinished();
        for (int i = 0; i < 8; i++)
        {
            scene.Idle(10);
            scene.World.CreateItemOnBeltLike(new BlockPos(2, 2, 2), Direction.UP, copper);
        }
    }
}

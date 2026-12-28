using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcCreate.Ponder.Scenes;

internal static class DisplayScenes
{
    private const string NixieTime = " 6:00 am";

    internal static void Link(SceneBuilder scene)
    {
        scene.Title("display_link");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();

        var depotPos = new BlockPos(3, 1, 1);
        Selection depot = scene.Select.Position(3, 1, 1);
        var linkPos = new BlockPos(2, 1, 1);
        Selection link = scene.Select.Position(linkPos);
        var board = new BlockPos(3, 2, 3);
        Selection fullBoard = scene.Select.FromTo(3, 2, 3, 1, 1, 3);
        Selection largeCog = scene.Select.Position(3, 0, 5);
        Selection smallCog = scene.Select.FromTo(4, 1, 5, 4, 1, 3);

        Selection cuckoo = scene.Select.Position(3, 2, 1);
        Selection stresso = scene.Select.Position(3, 3, 1);
        Selection content = scene.Select.FromTo(4, 4, 1, 3, 4, 1);
        Selection dirt = scene.Select.Position(3, 5, 1);

        Selection lectern = scene.Select.Position(2, 2, 4);
        Selection sign = scene.Select.Position(2, 1, 4);
        Selection nixies = scene.Select.FromTo(3, 3, 4, 1, 3, 4);
        for (int i = 0; i < 3; i++)
            scene.Machines.SetTubeText(new BlockPos(3 - i, 3, 4), NixieTime, i);

        scene.Idle(15);

        scene.World.ShowSection(scene.Select.Position(2, 1, 2), Direction.Down);

        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(2, 1, 2), Direction.West))
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.HideSection(scene.Select.Position(2, 1, 2), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.World.ShowSection(smallCog, Direction.West);
        scene.Idle(5);
        scene.World.ShowSection(fullBoard, Direction.North);
        scene.Idle(25);

        Vector3d target = Points.At(3.5, 2.75, 3.25);
        scene.Overlay.ShowControls(target, PointFrom.Right, 60)
            .WithItem(Named.Item("display_link"))
            .RightClick();
        scene.Idle(6);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, link,
            SceneBox.Of(board).ExpandTowards(-2, -1, 0).Deflate(0, 0, 3 / 16.0f), 60);
        scene.Idle(35);
        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(target + Points.At(-1, 0, 0))
            .ColorCode(Palette.Output)
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.ShowSection(depot, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(link, Direction.East);
        scene.Idle(20);
        scene.Overlay.ShowOutlineWithText(depot, 70)
            .Text()
            .PointAt(Points.CenterOf(linkPos))
            .ColorCode(Palette.Input)
            .PlaceNearTarget();
        scene.Idle(60);

        ItemInstance item = Named.Item("propeller");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.South, item);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.TopOf(linkPos), PointFrom.Down, 60).RightClick();
        scene.Idle(20);
        scene.Overlay.ShowText(80)
            .Text()
            .PointAt(Points.CenterOf(linkPos))
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(80);
        scene.Effects.IndicateSuccess(linkPos);
        scene.Machines.SetDisplayBoardText(board, 1, item.GetHoverName());
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Idle(50);

        scene.World.RemoveItemsFromBelt(depotPos);
        item = Named.Item("blaze_cake");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.South, item);
        scene.Machines.SetDisplayBoardText(board, 1, item.GetHoverName());
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .Text()
            .PointAt(target + Points.At(-2.45f, -0.5f, 0))
            .AttachKeyFrame()
            .PlaceNearTarget();

        scene.Idle(30);
        scene.World.RemoveItemsFromBelt(depotPos);
        item = Named.Item("display_board");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.South, item);
        scene.Machines.SetDisplayBoardText(board, 1, item.GetHoverName());
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Idle(50);

        scene.World.HideSection(depot, Direction.South);
        scene.Idle(5);
        scene.Machines.SetDisplayBoardText(board, 1, "");
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Idle(5);
        SectionElement dirtElement = scene.World.ShowIndependentSection(dirt, Direction.South);
        scene.World.MoveSection(dirtElement, Points.At(0, -4, 0), 0);

        scene.Idle(25);
        scene.Overlay.ShowOutlineWithText(depot, 50)
            .Text()
            .PointAt(Points.TopOf(depotPos))
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .PlaceNearTarget();
        scene.Idle(60);
        scene.World.HideIndependentSection(dirtElement, Direction.South);
        scene.Idle(10);

        SectionElement stressElement = scene.World.ShowIndependentSection(stresso, Direction.South);
        scene.World.MoveSection(stressElement, Points.At(0, -2, 0), 0);
        scene.Idle(10);
        scene.Machines.SetDisplayBoardText(board, 1, "1024 " + L10N.GetString("create.generic.unit.stress"));
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Idle(40);
        scene.World.HideIndependentSection(stressElement, Direction.South);
        scene.Idle(10);

        SectionElement chestElement = scene.World.ShowIndependentSection(content, Direction.South);
        scene.World.MoveSection(chestElement, Points.At(0, -3, 0), 0);
        scene.Idle(10);
        scene.Machines.SetDisplayBoardText(board, 1, "418 " + Named.VanillaItem("blackstone").GetHoverName());
        scene.Machines.SetDisplayBoardText(board, 2, "14 " + Named.Item("cogwheel").GetHoverName());
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Idle(40);
        scene.World.HideIndependentSection(chestElement, Direction.South);
        scene.Idle(10);

        scene.Overlay.ShowText(90)
            .Text()
            .PointAt(Points.TopOf(depotPos))
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PlaceNearTarget();

        SectionElement cuckooElement = scene.World.ShowIndependentSection(cuckoo, Direction.South);
        scene.World.MoveSection(cuckooElement, Points.At(0, -1, 0), 0);
        scene.Idle(10);
        scene.Machines.SetDisplayBoardText(board, 1, "6:00 " + L10N.GetString("create.generic.daytime.pm"));
        scene.Machines.SetDisplayBoardText(board, 2, "");
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Idle(90);

        scene.World.HideSection(fullBoard, Direction.South);
        scene.World.HideSection(largeCog, Direction.Down);
        scene.World.HideSection(smallCog, Direction.East);
        scene.Idle(10);

        SectionElement signElement = scene.World.ShowIndependentSection(sign, Direction.South);
        scene.World.MoveSection(signElement, Points.At(0, 0, -1), 0);
        scene.Idle(10);
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Idle(5);
        scene.World.HideIndependentSection(signElement, Direction.South);
        scene.Idle(10);

        SectionElement lecternElement = scene.World.ShowIndependentSection(lectern, Direction.South);
        scene.World.MoveSection(lecternElement, Points.At(0, -1, -1), 0);
        scene.Idle(10);
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Idle(5);
        scene.World.HideIndependentSection(lecternElement, Direction.South);
        scene.Idle(10);

        scene.Overlay.ShowText(90)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 3), Direction.West))
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PlaceNearTarget();

        SectionElement nixieElement = scene.World.ShowIndependentSection(nixies, Direction.South);
        scene.World.MoveSection(nixieElement, Points.At(0, -2, -1), 0);
        scene.Idle(10);
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Idle(60);
    }

    internal static void Board(SceneBuilder scene)
    {
        scene.Title("display_board");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();

        Selection largeCog = scene.Select.Position(5, 0, 1);
        Selection cogs = scene.Select.FromTo(4, 1, 1, 4, 1, 3);
        var depotPos = new BlockPos(3, 1, 1);
        Selection depot = scene.Select.Position(3, 1, 1);
        var linkPos = new BlockPos(2, 1, 1);
        Selection link = scene.Select.Position(linkPos);
        var board = new BlockPos(3, 2, 3);
        Selection fullBoard = scene.Select.FromTo(3, 2, 3, 1, 1, 3);

        scene.World.SetKineticSpeed(fullBoard, 0);
        scene.Idle(15);

        for (int y = 1; y <= 2; y++)
        {
            for (int x = 3; x >= 1; x--)
            {
                scene.World.ShowSection(scene.Select.Position(x, y, 3), Direction.Down);
                scene.Idle(2);
            }
            scene.Idle(2);
        }

        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 3), Direction.West))
            .PlaceNearTarget();
        scene.Idle(80);

        scene.RotateCameraY(60);
        scene.Idle(20);
        scene.World.ShowSection(cogs, Direction.Down);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.Idle(10);
        scene.World.SetKineticSpeed(fullBoard, 32);
        scene.World.MultiplyKineticSpeed(scene.Select.Position(3, 1, 3), -1);
        scene.World.MultiplyKineticSpeed(scene.Select.Position(2, 2, 3), -1);
        scene.World.MultiplyKineticSpeed(scene.Select.Position(1, 1, 3), -1);

        scene.Overlay.ShowText(50)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 3), Direction.East))
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(40);
        scene.RotateCameraY(-60);
        scene.Idle(20);

        Vector3d target = Points.At(3.95, 2.75, 3.25);
        ItemInstance clipboard = Named.Item("clipboard");
        scene.Overlay.ShowControls(target, PointFrom.Right, 40)
            .WithItem(clipboard)
            .RightClick();
        scene.Idle(6);
        scene.Machines.SetDisplayBoardText(board, 0, "Create");
        scene.Idle(25);

        scene.Overlay.ShowText(50)
            .Text()
            .PointAt(target + Points.At(-2, 0, 0))
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(80);

        scene.World.ShowSection(depot, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(link, Direction.East);
        scene.Idle(15);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, depot, SceneBox.Of(linkPos).Contract(-0.5f, 0, 0), 60);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, link,
            SceneBox.Of(board).ExpandTowards(-2, -1, 0).Deflate(0, 0, 3 / 16.0f), 60);
        scene.Idle(20);

        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(target + Points.At(-2, 0, 0))
            .AttachKeyFrame()
            .ColorCode(Palette.Output)
            .PlaceNearTarget();
        scene.Idle(50);

        ItemInstance item = Named.Item("propeller");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.South, item);
        scene.Machines.SetDisplayBoardText(board, 1, item.GetHoverName());
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Idle(50);

        scene.World.RemoveItemsFromBelt(depotPos);
        item = Named.Item("blaze_cake");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.South, item);
        scene.Machines.SetDisplayBoardText(board, 1, item.GetHoverName());
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Idle(50);

        scene.World.RemoveItemsFromBelt(depotPos);
        item = Named.Item("display_board");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.South, item);
        scene.Machines.SetDisplayBoardText(board, 1, item.GetHoverName());
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Idle(50);

        scene.Overlay.ShowControls(target, PointFrom.Right, 40)
            .WithItem(Named.VanillaItem("pink_dye"))
            .RightClick();
        scene.Idle(6);
        scene.Machines.DyeDisplayBoard(board, 0, DyeColor.Pink);
        scene.Idle(25);

        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(target + Points.At(-2, 0, 0))
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(25);

        scene.Overlay.ShowControls(target + Points.At(0, -0.5f, 0), PointFrom.Right, 40)
            .WithItem(Named.VanillaItem("lime_dye"))
            .RightClick();
        scene.Idle(6);
        scene.Machines.DyeDisplayBoard(board, 1, DyeColor.Lime);
        scene.Idle(55);

        scene.Overlay.ShowControls(target, PointFrom.Right, 40).RightClick();
        scene.Idle(6);
        scene.Machines.SetDisplayBoardText(board, 0, "");
        scene.Idle(25);

        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(target + Points.At(-2, 0, 0))
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(40);
    }

    internal static void Redstone(SceneBuilder scene)
    {
        scene.Title("display_link_redstone");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();

        var depotPos = new BlockPos(3, 1, 1);
        Selection depot = scene.Select.Position(3, 1, 1);
        var linkPos = new BlockPos(2, 1, 1);
        Selection link = scene.Select.Position(linkPos);
        var board = new BlockPos(3, 2, 3);
        Selection fullBoard = scene.Select.FromTo(3, 2, 3, 1, 1, 3);
        Selection largeCog = scene.Select.Position(3, 0, 5);
        Selection smallCog = scene.Select.FromTo(4, 1, 5, 4, 1, 3);
        Selection redstone = scene.Select.FromTo(1, 1, 1, 0, 1, 1);
        var leverPos = new BlockPos(0, 1, 1);

        scene.World.ShowSection(largeCog, Direction.UP);
        scene.World.ShowSection(smallCog, Direction.West);
        scene.Idle(5);
        scene.World.ShowSection(fullBoard, Direction.North);
        scene.Idle(25);

        Vector3d target = Points.At(3.5, 2.75, 3.25);
        scene.World.ShowSection(depot, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(link, Direction.East);
        scene.Idle(10);
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Machines.SetDisplayBoardText(board, 1, Named.VanillaItem("diorite").GetHoverName());
        scene.Idle(10);
        scene.World.ShowSection(redstone, Direction.East);
        scene.Idle(20);
        scene.World.ToggleRedstonePower(redstone);
        scene.World.ToggleRedstonePower(link);
        scene.Effects.IndicateRedstone(leverPos);

        scene.Idle(20);
        scene.Overlay.ShowText(80)
            .ColorCode(Palette.Red)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(linkPos))
            .PlaceNearTarget()
            .Text();

        scene.Idle(50);
        scene.World.RemoveItemsFromBelt(depotPos);
        ItemInstance item = Named.VanillaItem("purpur_block");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.South, item);
        scene.Idle(20);

        scene.Idle(30);
        scene.World.RemoveItemsFromBelt(depotPos);
        item = Named.VanillaItem("gold_block");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.South, item);
        scene.Idle(50);

        scene.World.ToggleRedstonePower(redstone);
        scene.World.ToggleRedstonePower(link);
        scene.Effects.IndicateRedstone(leverPos);
        scene.Idle(1);
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Machines.SetDisplayBoardText(board, 1, item.GetHoverName());

        scene.Idle(15);
        scene.Overlay.ShowText(100)
            .ColorCode(Palette.Green)
            .AttachKeyFrame()
            .PointAt(target + Points.At(-2.45, -0.5, 0))
            .PlaceNearTarget()
            .Text();
        scene.Idle(100);

        scene.World.HideSection(depot, Direction.South);
        scene.World.SetBlock(new BlockPos(4, 1, 0), Named.VanillaBlock("redstone_block"), false);
        scene.Idle(10);
        SectionElement redstoneBlock = scene.World.ShowIndependentSection(scene.Select.Position(4, 1, 0),
            Direction.South);
        scene.World.MoveSection(redstoneBlock, Points.At(-1, 0, 1), 0);
        scene.Idle(10);
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Machines.SetDisplayBoardText(board, 1, "");
        scene.Idle(25);

        scene.Overlay.ShowOutlineWithText(depot, 80)
            .ColorCode(Palette.Red)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(linkPos))
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);
    }
}

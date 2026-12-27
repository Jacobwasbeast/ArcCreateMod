using System.Globalization;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class DetectorScenes
{
    internal static void SmartObserver(SceneBuilder scene)
    {
        scene.Title("smart_observer");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(5);

        Selection chuteObserver = scene.Select.FromTo(0, 1, 4, 0, 2, 4);
        Selection chute = scene.Select.FromTo(1, 1, 4, 1, 3, 4);
        Selection pipe = scene.Select.FromTo(3, 1, 4, 3, 3, 4);
        Selection pipeObserver = scene.Select.FromTo(4, 1, 4, 4, 2, 4);
        Selection redstoneDust = scene.Select.FromTo(1, 1, 2, 0, 1, 2);
        Selection belt = scene.Select.FromTo(1, 1, 1, 3, 1, 1);
        Selection chest = scene.Select.Position(2, 1, 0);
        Selection amethyst = scene.Select.Position(3, 1, 0);
        Selection largeCog = scene.Select.Position(5, 0, 2);
        Selection smallCogs = scene.Select.FromTo(3, 1, 2, 4, 1, 2);
        var observerPos = new BlockPos(2, 1, 2);
        var funnelPos = new BlockPos(3, 2, 1);
        Selection funnelChest = scene.Select.FromTo(4, 1, 1, 4, 2, 1);

        scene.World.ShowSection(scene.Select.Position(observerPos), Direction.Down);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .Text()
            .PointAt(Points.BlockSurface(observerPos, Direction.West))
            .PlaceNearTarget();
        scene.Idle(50);

        scene.World.ShowSection(redstoneDust, Direction.East);
        scene.Idle(5);
        SectionElement chestLink = scene.World.ShowIndependentSection(chest, Direction.South);
        scene.World.MoveSection(chestLink, Points.At(0, 0, 1), 0);
        scene.Idle(15);

        ItemInstance copperIngot = Named.Item("copper_ingot");
        ItemInstance amethystItem = Named.VanillaItem("purpur_block");

        scene.Overlay.ShowControls(Points.BlockSurface(observerPos.North(), Direction.North), PointFrom.Right, 40)
            .WithItem(copperIngot);
        scene.Idle(7);
        scene.World.ToggleRedstonePower(scene.Select.Position(observerPos));
        scene.World.ToggleRedstonePower(redstoneDust);
        scene.Effects.IndicateRedstone(observerPos);
        scene.Idle(15);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(observerPos, Direction.West))
            .PlaceNearTarget();
        scene.Idle(65);

        scene.Overlay.ShowCenteredScrollInput(observerPos, Direction.UP, 10);
        scene.Idle(5);
        scene.Overlay.ShowControls(Points.BlockSurface(observerPos, Direction.UP), PointFrom.Down, 60)
            .RightClick()
            .WithItem(amethystItem);
        scene.Idle(7);
        scene.Machines.SetFilter(observerPos, amethystItem);
        scene.World.ToggleRedstonePower(scene.Select.Position(observerPos));
        scene.World.ToggleRedstonePower(redstoneDust);
        scene.Idle(25);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(observerPos, Direction.UP))
            .PlaceNearTarget();
        scene.Idle(50);

        scene.World.HideIndependentSection(chestLink, Direction.East);
        scene.Idle(10);
        SectionElement amethystLink = scene.World.ShowIndependentSection(amethyst, Direction.East);
        scene.World.MoveSection(amethystLink, Points.At(-1, 0, 1), 0);
        scene.Idle(15);
        scene.World.ToggleRedstonePower(scene.Select.Position(observerPos));
        scene.World.ToggleRedstonePower(redstoneDust);
        scene.Effects.IndicateRedstone(observerPos);
        scene.Idle(15);

        scene.Overlay.ShowText(50)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(observerPos.North(), Direction.West))
            .PlaceNearTarget();

        scene.Idle(45);
        scene.World.HideIndependentSection(amethystLink, Direction.East);
        scene.World.ToggleRedstonePower(scene.Select.Position(observerPos));
        scene.World.ToggleRedstonePower(redstoneDust);
        scene.Idle(15);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(smallCogs, Direction.Down);
        scene.World.ShowSection(belt, Direction.South);
        scene.Idle(15);
        scene.Machines.SetFilter(new BlockPos(0, 2, 4), copperIngot);
        scene.World.ShowSection(chuteObserver, Direction.Down);
        scene.Idle(2);
        scene.Machines.SetFilter(new BlockPos(4, 2, 4), Named.VanillaItem("lava_bucket"));
        scene.World.ShowSection(pipeObserver, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(chute, Direction.West);
        scene.Idle(2);
        scene.World.ShowSection(pipe, Direction.East);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(observerPos, Direction.UP))
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.CreateItemOnBelt(new BlockPos(3, 1, 1), Direction.East, amethystItem);
        scene.Idle(15);

        scene.World.ToggleRedstonePower(scene.Select.Position(observerPos));
        scene.World.ToggleRedstonePower(redstoneDust);
        scene.Effects.IndicateRedstone(observerPos);
        scene.Idle(13);

        scene.World.ToggleRedstonePower(scene.Select.Position(observerPos));
        scene.World.ToggleRedstonePower(redstoneDust);
        scene.Idle(25);

        scene.World.ShowSection(funnelChest, Direction.West);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(funnelPos), Direction.Down);
        scene.Idle(5);
        SectionElement observerLink = scene.World.MakeSectionIndependent(scene.Select.Position(observerPos));
        scene.World.MoveSection(observerLink, Points.At(1, 1, 0), 10);
        scene.World.HideSection(redstoneDust, Direction.East);
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(observerPos.Above().East(), Direction.West))
            .PlaceNearTarget();
        scene.Idle(60);

        for (int i = 0; i < 3; i++)
        {
            scene.World.CreateItemOnBelt(new BlockPos(3, 1, 1), Direction.East, amethystItem);

            scene.World.ToggleRedstonePower(scene.Select.Position(observerPos));
            scene.Effects.IndicateRedstone(observerPos.Above().East());
            scene.Idle(5);

            scene.World.ToggleRedstonePower(scene.Select.Position(observerPos));
            scene.Idle(25);
        }
    }

    internal static void ThresholdSwitch(SceneBuilder scene)
    {
        scene.Title("threshold_switch");
        scene.ConfigureBasePlate(0, 1, 5);

        Selection fluidTank = scene.Select.FromTo(1, 1, 5, 1, 3, 5);
        Selection pulley = scene.Select.FromTo(3, 2, 3, 2, 2, 3);
        var pulleyPos = new BlockPos(2, 2, 3);
        var switchPos = new BlockPos(1, 1, 3);
        Selection redstone = scene.Select.FromTo(1, 1, 2, 1, 1, 1);
        Selection chest = scene.Select.FromTo(3, 1, 3, 2, 1, 3);
        Selection belt = scene.Select.FromTo(3, 0, 0, 3, 0, 6);
        Selection cogs = scene.Select.FromTo(4, 0, 6, 5, 0, 6).Add(scene.Select.Position(5, 0, 5));
        Selection inFunnel = scene.Select.Position(3, 1, 2);
        Selection outFunnel = scene.Select.Position(3, 1, 4);
        Selection baseStrip = scene.Select.FromTo(1, 0, 1, 1, 0, 5);
        Selection basePlate = scene.Select.FromTo(0, 0, 1, 2, 0, 5).Add(scene.Select.FromTo(4, 0, 5, 4, 0, 1));

        scene.World.ShowSection(basePlate, Direction.UP);
        SectionElement stripLink = scene.World.ShowIndependentSection(baseStrip, Direction.UP);
        scene.World.MoveSection(stripLink, Points.At(2, 0, 0), 0);
        scene.Idle(5);

        scene.World.ShowSection(scene.Select.Position(switchPos), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(chest, Direction.West);
        scene.Idle(10);
        scene.World.CycleProperty(switchPos, "level");
        scene.Idle(5);

        scene.Overlay.ShowText(60)
            .Text()
            .PointAt(Points.BlockSurface(switchPos, Direction.North))
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.HideIndependentSection(stripLink, Direction.Down);
        scene.Idle(15);
        scene.World.ShowSection(cogs, Direction.West);
        scene.World.ShowSection(belt, Direction.North);
        scene.Idle(5);
        scene.World.ShowSection(inFunnel, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(redstone, Direction.South);
        ItemInstance ironIngot = Named.VanillaItem("iron_ingot", 32);

        for (int i = 0; i < 5; i++)
        {
            scene.World.CreateItemOnBelt(new BlockPos(3, 0, 0), Direction.North, ironIngot);
            scene.Idle(10);
            scene.World.RemoveItemsFromBelt(new BlockPos(3, 0, 2));
            scene.World.FlapFunnel(new BlockPos(3, 1, 2), false);

            if (i % 2 == 1)
                scene.World.CycleProperty(switchPos, "level");
        }

        scene.AddLazyKeyframe();
        scene.World.CreateItemOnBelt(new BlockPos(3, 0, 0), Direction.North, ironIngot);
        scene.World.RemoveItemsFromBelt(new BlockPos(3, 0, 2));
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 8.0f);
        scene.Idle(10);

        Vector3d upper = Points.BlockSurface(switchPos, Direction.North) + Points.At(0, 3 / 16.0f, 0);
        scene.Overlay.ShowLine(Palette.Red, upper + Points.At(2 / 16.0f, 0, 0), upper - Points.At(2 / 16.0f, 0, 0), 60);
        scene.Overlay.ShowText(70)
            .Text()
            .ColorCode(Palette.Red)
            .PointAt(upper - Points.At(2 / 16.0f, 0, 0))
            .PlaceNearTarget();

        scene.Idle(60);
        scene.World.RemoveItemsFromBelt(new BlockPos(3, 0, 2));
        scene.World.FlapFunnel(new BlockPos(3, 1, 2), false);
        scene.World.CycleProperty(switchPos, "level");
        scene.Effects.IndicateRedstone(switchPos);
        scene.World.ToggleRedstonePower(redstone);
        scene.Idle(20);

        scene.Overlay.ShowText(50)
            .Text()
            .PointAt(Points.BlockSurface(switchPos.North(), Direction.Down))
            .PlaceNearTarget();
        scene.Idle(50);

        scene.World.ShowSection(outFunnel, Direction.Down);
        scene.World.ToggleRedstonePower(outFunnel);
        scene.Idle(15);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 8.0f);
        for (int i = 0; i < 5; i++)
        {
            scene.Idle(10);
            scene.World.CreateItemOnBelt(new BlockPos(3, 0, 4), Direction.North, ironIngot);
            if (i % 3 == 1)
                scene.World.ModifyBlock(switchPos, s => LowerLevel(s),
                    false);
        }
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 8.0f);

        Vector3d lower = Points.BlockSurface(switchPos, Direction.North) + Points.At(0, -3 / 16.0f, 0);
        scene.Overlay.ShowLine(Palette.Green, lower + Points.At(2 / 16.0f, 0, 0), lower - Points.At(2 / 16.0f, 0, 0),
            60);
        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PointAt(lower - Points.At(2 / 16.0f, 0, 0))
            .PlaceNearTarget();
        scene.Idle(30);

        for (int i = 0; i < 3; i++)
        {
            scene.Idle(10);
            scene.World.CreateItemOnBelt(new BlockPos(3, 0, 4), Direction.North, ironIngot);
            if (i % 3 == 2)
                scene.World.ModifyBlock(switchPos, s => LowerLevel(s),
                    false);
        }

        scene.World.ToggleRedstonePower(redstone);
        scene.Idle(40);

        scene.Overlay.ShowText(90)
            .Text()
            .PointAt(Points.BlockSurface(switchPos.North(), Direction.Down))
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(100);

        scene.AddKeyframe();
        scene.Overlay.ShowLine(Palette.Green, lower + Points.At(2 / 16.0f, 0, 0), lower - Points.At(2 / 16.0f, 0, 0),
            105);
        scene.Idle(5);
        scene.Overlay.ShowLine(Palette.Red, upper + Points.At(2 / 16.0f, 0, 0), upper - Points.At(2 / 16.0f, 0, 0),
            100);
        scene.Idle(15);
        scene.Overlay.ShowControls(Points.BlockSurface(switchPos, Direction.UP), PointFrom.Down, 60).RightClick();
        scene.Idle(7);
        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(upper - Points.At(2 / 16.0f, 0, 0))
            .PlaceNearTarget();
        scene.Idle(80);

        scene.Overlay.ShowCenteredScrollInput(switchPos, Direction.UP, 70);
        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(Points.BlockSurface(switchPos, Direction.UP))
            .AttachKeyFrame()
            .PlaceNearTarget();

        scene.Idle(80);
        scene.World.HideSection(belt, Direction.South);
        scene.World.HideSection(cogs, Direction.East);
        scene.Idle(2);
        scene.World.HideSection(inFunnel, Direction.East);
        scene.Idle(2);
        scene.World.HideSection(chest, Direction.East);
        scene.Idle(2);
        scene.World.HideSection(outFunnel, Direction.East);
        scene.Idle(9);
        stripLink = scene.World.ShowIndependentSection(baseStrip, Direction.UP);
        scene.World.MoveSection(stripLink, Points.At(2, 0, 0), 0);
        scene.Idle(5);
        SectionElement tankLink = scene.World.ShowIndependentSection(fluidTank, Direction.Down);
        scene.World.MoveSection(tankLink, Points.At(1, 0, -2), 0);
        scene.Idle(10);

        scene.World.CycleProperty(switchPos, "level");
        scene.World.CycleProperty(switchPos, "level");
        scene.Idle(15);

        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(Points.BlockSurface(switchPos, Direction.North))
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(80);

        scene.World.HideIndependentSection(tankLink, Direction.South);
        scene.World.HideSection(redstone, Direction.North);
        SectionElement switchLink = scene.World.MakeSectionIndependent(scene.Select.Position(switchPos));
        scene.Idle(10);
        scene.World.MoveSection(switchLink, Points.At(0, 1, 0), 15);
        scene.World.ModifyBlock(switchPos, s => s.With("level", 0), false);
        scene.Idle(5);
        scene.World.ShowSection(pulley, Direction.Down);
        scene.Idle(15);
        SectionElement hole = scene.World.MakeSectionIndependent(scene.Select.Position(2, 0, 3));
        scene.World.HideIndependentSection(hole, Direction.Down);

        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(Points.BlockSurface(switchPos.Above(), Direction.North))
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(10);

        scene.World.SetKineticSpeed(pulley, 32);
        scene.Machines.MovePulley(pulleyPos, 15, 205);

        for (int i = 0; i < 4; i++)
        {
            scene.Idle(5);
            scene.World.CycleProperty(switchPos, "level");
            scene.Idle(45);
            if (i == 1)
                scene.MarkAsFinished();
        }

        scene.Idle(5);
        scene.World.CycleProperty(switchPos, "level");
        scene.World.SetKineticSpeed(pulley, 0);
    }

    private static BlockState LowerLevel(BlockState state)
    {
        return state.With("level", int.Parse(state.Get("level"), CultureInfo.InvariantCulture) - 1);
    }
}

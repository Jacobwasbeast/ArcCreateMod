using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes;

internal static class SteamScenes
{
    internal static void Whistle(SceneBuilder scene)
    {
        scene.Title("steam_whistle");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();

        Selection tank = scene.Select.FromTo(3, 1, 2, 3, 2, 2);
        Selection boiler = scene.Select.FromTo(2, 2, 2, 2, 3, 2);
        var leverPos = new BlockPos(1, 3, 2);
        Selection lever = scene.Select.Position(leverPos);
        Selection whistleArea = scene.Select.FromTo(2, 3, 1, 2, 7, 1);
        var whistlePos = new BlockPos(2, 3, 1);
        Selection campfire = scene.Select.Position(2, 1, 2);

        scene.Idle(15);
        SectionElement tankElement = scene.World.ShowIndependentSection(tank, Direction.Down);
        scene.World.MoveSection(tankElement, Points.At(-1, 0, 0), 0);
        scene.Idle(10);
        SectionElement whistleElement = scene.World.ShowIndependentSection(whistleArea, Direction.South);
        scene.World.MoveSection(whistleElement, Points.At(0, -1, 0), 0);
        scene.Idle(15);
        scene.World.MoveSection(tankElement, Points.At(0, -1000, 0), 0);
        scene.World.HideIndependentSection(tankElement, null);
        SectionElement boilerElement = scene.World.ShowIndependentSectionImmediately(boiler);
        scene.World.MoveSection(boilerElement, Points.At(0, -1, 0), 0);
        scene.Effects.IndicateSuccess(new BlockPos(2, 1, 2));
        scene.Idle(25);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.North))
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.MoveSection(boilerElement, Points.At(0, 1, 0), 15);
        scene.World.MoveSection(whistleElement, Points.At(0, 1, 0), 15);
        scene.Idle(10);
        scene.World.ShowSection(campfire, Direction.North);
        scene.Idle(15);

        scene.Overlay.ShowText(50)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(2, 1, 2), Direction.West))
            .PlaceNearTarget();
        scene.Idle(40);

        scene.World.ShowSection(lever, Direction.Down);
        scene.Idle(20);
        scene.World.ToggleRedstonePower(whistleArea);
        scene.World.ToggleRedstonePower(lever);
        scene.Effects.IndicateRedstone(leverPos);
        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(2, 3, 2), Direction.North))
            .PlaceNearTarget();

        scene.Idle(10);
        scene.World.ToggleRedstonePower(whistleArea);
        scene.World.ToggleRedstonePower(lever);
        scene.Idle(20);
        scene.World.ToggleRedstonePower(whistleArea);
        scene.World.ToggleRedstonePower(lever);
        scene.Effects.IndicateRedstone(leverPos);
        scene.Idle(20);
        scene.World.ToggleRedstonePower(whistleArea);
        scene.World.ToggleRedstonePower(lever);
        scene.Idle(40);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.East), PointFrom.Right, 50)
            .WithItem(Named.Item("steam_whistle"))
            .RightClick();
        scene.Idle(6);
        BlockState extension = Named.Block("steam_whistle_extension");
        scene.World.SetBlock(whistlePos.Above(), extension, false);
        scene.Idle(20);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(2, 3, 2), Direction.North))
            .PlaceNearTarget();

        scene.Idle(40);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.East), PointFrom.Right, 2)
            .WithItem(Named.Item("steam_whistle"))
            .RightClick();
        scene.Idle(6);
        scene.World.CycleProperty(whistlePos.Above(), "shape");
        scene.Idle(4);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.East), PointFrom.Right, 2)
            .WithItem(Named.Item("steam_whistle"))
            .RightClick();
        scene.Idle(6);
        scene.World.SetBlock(whistlePos.Above(2), extension, false);
        scene.World.CycleProperty(whistlePos.Above(), "shape");
        scene.Idle(4);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.East), PointFrom.Right, 2)
            .WithItem(Named.Item("steam_whistle"))
            .RightClick();
        scene.Idle(6);
        scene.World.CycleProperty(whistlePos.Above(2), "shape");
        scene.Idle(4);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.East), PointFrom.Right, 2)
            .WithItem(Named.Item("steam_whistle"))
            .RightClick();
        scene.Idle(6);
        scene.World.CycleProperty(whistlePos.Above(2), "shape");
        scene.World.SetBlock(whistlePos.Above(3), extension, false);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.East), PointFrom.Right, 50)
            .WithItem(Named.Item("wrench"))
            .RightClick();
        scene.Idle(6);
        for (int i = 0; i < 4; i++)
        {
            scene.World.CycleProperty(whistlePos.Above(i), "size");
            scene.Idle(1);
        }
        scene.Idle(20);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(2, 3, 2), Direction.North))
            .PlaceNearTarget();

        scene.Idle(40);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.East), PointFrom.Right, 4)
            .WithItem(Named.Item("wrench"))
            .RightClick();
        scene.Idle(6);
        for (int i = 0; i < 4; i++)
        {
            scene.World.CycleProperty(whistlePos.Above(i), "size");
            scene.Idle(1);
        }

        scene.Idle(20);
        scene.World.ToggleRedstonePower(whistleArea);
        scene.World.ToggleRedstonePower(lever);
        scene.Effects.IndicateRedstone(leverPos);
        scene.Idle(20);
        scene.World.ToggleRedstonePower(whistleArea);
        scene.World.ToggleRedstonePower(lever);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.Down), PointFrom.Up, 80)
            .WithItem(Named.Item("goggles"));
        scene.Idle(6);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(2, 3, 2), Direction.North))
            .PlaceNearTarget();
        scene.Idle(40);
    }

    internal static void Engine(SceneBuilder scene)
    {
        scene.Title("steam_engine");
        scene.ConfigureBasePlate(0, 0, 7);
        scene.SetSceneOffsetY(-1);
        scene.ScaleSceneView(0.9f);
        scene.ShowBasePlate();

        Selection fakeGround = scene.Select.FromTo(4, 0, 0, 2, 0, 0);
        SectionElement fakeGroundElement = scene.World.ShowIndependentSection(fakeGround, Direction.UP);
        scene.World.MoveSection(fakeGroundElement, Points.At(1, 0, 1), 0);

        Selection campfires = scene.Select.FromTo(4, 1, 4, 5, 1, 3);
        Selection burners = scene.Select.FromTo(3, 1, 3, 2, 1, 4);

        Selection tank = scene.Select.FromTo(4, 2, 3, 5, 2, 4);
        Selection boiler1 = scene.Select.FromTo(5, 4, 2, 4, 4, 1);
        Selection boiler2 = scene.Select.FromTo(5, 7, 6, 4, 4, 5);
        Selection boiler3 = scene.Select.FromTo(5, 4, 3, 4, 11, 4);

        Selection engine = scene.Select.Position(2, 2, 3);
        Selection engine1 = scene.Select.FromTo(3, 4, 1, 2, 4, 1);
        var engine1ShaftPos = new BlockPos(1, 4, 1);
        Selection engine1Shaft = scene.Select.Position(1, 4, 1);

        Selection pumpCogs = scene.Select.FromTo(6, 1, 7, 6, 1, 2);
        Selection largeCog = scene.Select.Position(5, 0, 7);

        Selection pump1 = scene.Select.FromTo(5, 2, 2, 4, 1, 1);
        Selection pump2 = scene.Select.FromTo(5, 2, 7, 4, 1, 6);
        Selection pump3 = scene.Select.FromTo(2, 3, 7, 1, 1, 6);

        scene.World.ModifyBlock(new BlockPos(4, 2, 7), s => s.With("facing", "south"), false);
        scene.World.ModifyBlock(new BlockPos(1, 2, 7), s => s.With("facing", "south"), false);
        scene.World.ModifyBlock(new BlockPos(2, 3, 7), s => s.With("facing", "south"), false);

        scene.Idle(15);
        SectionElement tankElement = scene.World.ShowIndependentSection(tank, Direction.Down);
        scene.World.MoveSection(tankElement, Points.At(0, -1, 0), 0);
        scene.Idle(10);
        SectionElement engineElement = scene.World.ShowIndependentSection(engine, Direction.East);
        scene.World.MoveSection(engineElement, Points.At(1, -1, 0), 0);
        scene.Idle(15);
        scene.World.MoveSection(tankElement, Points.At(0, -1000, 0), 0);
        scene.World.HideIndependentSection(tankElement, null);
        SectionElement boilerElement = scene.World.ShowIndependentSectionImmediately(boiler1);
        scene.World.MoveSection(boilerElement, Points.At(0, -3, 2), 0);
        scene.Effects.IndicateSuccess(new BlockPos(5, 1, 3));
        scene.Effects.IndicateSuccess(new BlockPos(4, 1, 3));
        scene.Effects.IndicateSuccess(new BlockPos(5, 1, 4));
        scene.Effects.IndicateSuccess(new BlockPos(4, 1, 4));
        scene.Idle(25);

        scene.Overlay.ShowText(50)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 3), Direction.West))
            .PlaceNearTarget();
        scene.Idle(60);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(3, 1, 3), Direction.UP), PointFrom.Down, 60)
            .WithItem(Named.Item("shaft"))
            .RightClick();
        scene.Idle(10);
        scene.World.SetBlock(engine1ShaftPos, Named.Block("shaft").With("axis", "z"), false);
        SectionElement engineShaftElement = scene.World.ShowIndependentSection(engine1Shaft, null);
        scene.World.MoveSection(engineShaftElement, Points.At(0, -3, 2), 0);
        scene.Idle(5);
        scene.World.MoveSection(engineElement, Points.At(0, -1000, 0), 0);
        scene.World.HideIndependentSection(engineElement, null);
        engineElement = scene.World.ShowIndependentSectionImmediately(engine1);
        scene.World.MoveSection(engineElement, Points.At(0, -3, 2), 0);
        scene.World.SetBlock(engine1ShaftPos, Named.Block("powered_shaft").With("axis", "z"), false);
        scene.Effects.IndicateSuccess(new BlockPos(1, 1, 3));
        scene.Idle(40);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(Points.CenterOf(new BlockPos(1, 1, 3)))
            .PlaceNearTarget();
        scene.Idle(90);

        scene.World.MultiplyKineticSpeed(largeCog, -1);
        scene.World.MultiplyKineticSpeed(pumpCogs, -1);
        scene.World.MultiplyKineticSpeed(pump1, -1);
        scene.World.MultiplyKineticSpeed(pump2, -1);

        scene.World.MoveSection(boilerElement, Points.At(0, 1, 0), 15);
        scene.World.MoveSection(engineElement, Points.At(0, 1, 0), 15);
        scene.World.MoveSection(engineShaftElement, Points.At(0, 1, 0), 15);
        scene.Idle(10);
        scene.World.ShowSection(campfires, Direction.North);
        scene.Idle(10);
        scene.World.HideIndependentSection(fakeGroundElement, Direction.Down);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(pump1, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(pumpCogs, Direction.West);
        scene.Idle(25);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(4, 2, 4), Direction.UP))
            .PlaceNearTarget();
        scene.Idle(30);

        scene.World.SetKineticSpeed(engine1Shaft, 16);
        scene.Effects.CreateRedstoneParticles(new BlockPos(3, 2, 3), 0xFFFFFF, 10);
        scene.Idle(40);

        scene.Overlay.ShowText(60)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 3), Direction.North))
            .PlaceNearTarget();
        scene.Idle(70);

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(5, 2, 3, 4, 2, 4), 50)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(4, 2, 4), Direction.UP))
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.HideSection(campfires, Direction.South);
        scene.Idle(15);
        SectionElement burnersElement = scene.World.ShowIndependentSection(burners, Direction.South);
        scene.World.MoveSection(burnersElement, Points.At(2, 0, 0), 0);
        scene.Idle(25);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(4, 1, 3), Direction.East), PointFrom.Right, 60)
            .WithItem(Named.VanillaItem("oak_log"))
            .RightClick();
        scene.Idle(10);
        scene.World.SetBlocks(burners, Named.Block("blaze_burner").With("heat_level", "kindled"), false);
        scene.Idle(5);

        scene.World.SetKineticSpeed(engine1Shaft, 64);
        scene.Effects.CreateRedstoneParticles(new BlockPos(3, 2, 3), 0xFFFFFF, 10);
        scene.Idle(40);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(4, 1, 3), Direction.West))
            .PlaceNearTarget();
        scene.Idle(90);

        scene.World.HideSection(pump1, Direction.UP);
        scene.Idle(5);
        scene.World.HideIndependentSection(boilerElement, Direction.South);
        scene.Idle(10);
        boilerElement = scene.World.ShowIndependentSection(boiler2, Direction.South);
        scene.World.MoveSection(boilerElement, Points.At(0, -2, -2), 0);
        scene.Idle(10);
        SectionElement pumpElement = scene.World.ShowIndependentSection(pump2, Direction.Down);
        scene.World.MoveSection(pumpElement, Points.At(0, 0, -5), 0);
        scene.Idle(20);

        Vector3d target = Points.BlockSurface(new BlockPos(4, 3, 3), Direction.West);
        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PointAt(target)
            .PlaceNearTarget();
        scene.Idle(90);

        scene.Overlay.ShowControls(target + Points.At(0, 0, 0.5), PointFrom.Down, 60).WithItem(Named.Item("goggles"));
        scene.Idle(6);
        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PointAt(target + Points.At(0, 0, 0.5))
            .PlaceNearTarget();
        scene.Idle(90);

        scene.World.ShowSectionAndMerge(scene.Select.FromTo(3, 4, 6, 1, 4, 6), Direction.East, boilerElement);
        scene.Idle(5);
        scene.World.SetKineticSpeed(scene.Select.Position(1, 4, 6), 64);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(3, 5, 6, 1, 5, 6), Direction.East, boilerElement);
        scene.Idle(5);
        scene.World.SetKineticSpeed(scene.Select.Position(1, 5, 6), -64);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(3, 5, 5, 1, 5, 5), Direction.East, boilerElement);
        scene.Idle(5);
        scene.World.SetKineticSpeed(scene.Select.Position(1, 5, 5), -64);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(1, 4, 7, 1, 5, 7), Direction.North, boilerElement);
        scene.Idle(5);
        scene.World.SetKineticSpeed(scene.Select.Position(1, 5, 7), -64);
        scene.World.SetKineticSpeed(scene.Select.Position(1, 4, 7), 64);
        scene.Idle(20);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PointAt(Points.BlockSurface(new BlockPos(1, 3, 3), Direction.North))
            .PlaceNearTarget();
        scene.Idle(110);

        scene.Overlay.ShowText(30)
            .Text()
            .ColorCode(Palette.Blue)
            .PointAt(Points.BlockSurface(new BlockPos(4, 4, 4), Direction.West))
            .PlaceNearTarget();
        scene.Idle(40);
        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(3, 2, 3, 3, 3, 4), 30)
            .Text()
            .ColorCode(Palette.Blue)
            .PointAt(Points.BlockSurface(new BlockPos(3, 3, 4), Direction.UP))
            .PlaceNearTarget();
        scene.Idle(30);

        scene.World.HideIndependentSection(pumpElement, Direction.UP);
        scene.Idle(5);
        scene.World.HideIndependentSection(boilerElement, Direction.South);
        scene.World.HideIndependentSection(engineElement, Direction.South);
        scene.World.HideIndependentSection(engineShaftElement, Direction.South);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.At(5, 2, 4), PointFrom.Down, 10)
            .WithItem(Named.Item("blaze_cake"))
            .RightClick();
        scene.Idle(6);
        scene.World.SetBlocks(burners, Named.Block("blaze_burner").With("heat_level", "seething"), false);
        scene.Idle(15);

        boilerElement = scene.World.ShowIndependentSection(boiler3, Direction.South);
        scene.World.MoveSection(boilerElement, Points.At(0, -2, 0), 0);
        scene.Idle(10);
        pumpElement = scene.World.ShowIndependentSection(pump3, Direction.Down);
        scene.World.MoveSection(pumpElement, Points.At(3, 0, -5), 0);
        scene.Idle(20);

        SectionElement cogsElement = scene.World.ShowIndependentSection(scene.Select.Position(1, 1, 7),
            Direction.North);
        scene.World.MoveSection(cogsElement, Points.At(0, -2, -2), 0);

        Selection previous = null;
        bool previousForward = false;
        for (int y = 4; y < 9; y++)
        {
            if (y != 6)
                foreach (bool left in new[] { true, false })
            {
                int z = (left ^ y % 2 == 0) ? 3 : 4;
                if (previous != null)
                    scene.World.SetKineticSpeed(previous, previousForward ? 64 : -64);
                scene.World.ShowSectionAndMerge(previous = scene.Select.FromTo(3, y, z, 1, y, z), Direction.East,
                    boilerElement);
                previousForward = y % 2 == 0;
                scene.Idle(5);
            }

            scene.World.ShowSectionAndMerge(scene.Select.Position(1, y, 7), Direction.North, cogsElement);
            scene.World.SetKineticSpeed(scene.Select.Position(1, y, 7), y % 2 == 0 ? 64 : -64);
        }

        scene.World.SetKineticSpeed(previous, 64);

        scene.Overlay.ShowText(30)
            .Text()
            .ColorCode(Palette.Blue)
            .PointAt(Points.BlockSurface(new BlockPos(4, 4, 3), Direction.North))
            .PlaceNearTarget();
        scene.Idle(40);
        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(3, 2, 3, 3, 6, 4), 30)
            .Text()
            .ColorCode(Palette.Blue)
            .PointAt(Points.BlockSurface(new BlockPos(3, 3, 4), Direction.UP))
            .PlaceNearTarget();
        scene.Idle(30);
    }
}

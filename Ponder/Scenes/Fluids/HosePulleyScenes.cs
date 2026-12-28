using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes.Fluids;

internal static class HosePulleyScenes
{
    internal static void Intro(SceneBuilder scene)
    {
        scene.Title("hose_pulley");
        scene.ConfigureBasePlate(0, 0, 3);
        scene.SetSceneOffsetY(-1);
        scene.ScaleSceneView(0.9f);
        scene.ShowBasePlate();
        scene.Idle(5);

        Selection cogs = scene.Select.FromTo(3, 1, 2, 3, 2, 2);
        Selection pipes = scene.Select.FromTo(3, 1, 1, 3, 5, 1).Add(scene.Select.Position(2, 5, 1));
        var hosePos = new BlockPos(1, 5, 1);
        Selection hose = scene.Select.Position(1, 5, 1);
        Selection crank = scene.Select.Position(0, 5, 1);

        SectionElement hoselink = scene.World.ShowIndependentSection(hose, Direction.UP);
        scene.World.MoveSection(hoselink, Points.At(0, -1, 0), 0);
        scene.Idle(10);

        Vector3d shaftInput = Points.BlockSurface(hosePos.Below(), Direction.West);
        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(hosePos.Below()));
        scene.Idle(80);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(shaftInput);
        scene.Idle(40);

        scene.World.ShowSectionAndMerge(crank, Direction.East, hoselink);
        scene.Idle(20);

        Selection kinetics = scene.Select.FromTo(1, 5, 1, 0, 5, 1);
        scene.World.SetKineticSpeed(kinetics, 32);
        scene.Idle(50);

        scene.World.SetKineticSpeed(kinetics, 0);
        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(hosePos.Below(3)));
        scene.Idle(30);

        scene.World.SetKineticSpeed(kinetics, -32);
        scene.Idle(16);
        scene.World.SetKineticSpeed(kinetics, 0);
        scene.Idle(10);
        scene.RotateCameraY(70);
        scene.Idle(40);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(hosePos.Below(), Direction.East));
        scene.Idle(70);

        scene.RotateCameraY(-70);
        scene.Idle(10);

        scene.World.ShowSectionAndMerge(cogs, Direction.North, hoselink);
        scene.World.ShowSectionAndMerge(pipes, Direction.West, hoselink);
        scene.World.ShowSection(scene.Select.FromTo(0, 1, 0, 2, 2, 2), Direction.UP);
        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.CenterOf(new BlockPos(3, 1, 1)));
        scene.Idle(40);

        var blocks = new List<BlockPos>();
        for (int y = 1; y < 3; y++)
        {
            blocks.Add(new BlockPos(1, y, 1));
            blocks.Add(new BlockPos(0, y, 1));
            blocks.Add(new BlockPos(1, y, 0));
            blocks.Add(new BlockPos(2, y, 1));
            blocks.Add(new BlockPos(1, y, 2));
            blocks.Add(new BlockPos(0, y, 0));
            blocks.Add(new BlockPos(2, y, 0));
            blocks.Add(new BlockPos(2, y, 2));
            blocks.Add(new BlockPos(0, y, 2));
        }

        foreach (BlockPos blockPos in blocks)
        {
            scene.World.SetBlock(blockPos, Named.VanillaBlock("water"), false);
            scene.Idle(3);
        }

        scene.Fluids.Fill(new BlockPos(1, 5, 1), Named.VanillaFluid("water"), 100);

        scene.Idle(20);
        scene.World.ModifyBlock(new BlockPos(3, 2, 1), s => s.With("facing", "down"), true);
        scene.Machines.PropagatePipeChange(new BlockPos(3, 2, 1));
        scene.Idle(20);
        scene.World.SetKineticSpeed(kinetics, 32);
        scene.Idle(16);
        scene.World.SetKineticSpeed(kinetics, 0);
        scene.Idle(5);
        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.CenterOf(new BlockPos(3, 1, 1)));
        scene.Idle(40);

        blocks.Reverse();
        foreach (BlockPos blockPos in blocks)
        {
            scene.World.DestroyBlock(blockPos);
            scene.Idle(3);
        }

        scene.Idle(20);
        scene.Overlay.ShowText(120)
            .Text()
            .PlaceNearTarget()
            .ColorCode(Palette.Medium)
            .AttachKeyFrame()
            .PointAt(Points.CenterOf(new BlockPos(3, 1, 1)));
        scene.Idle(40);
        scene.MarkAsFinished();
    }

    internal static void Level(SceneBuilder scene)
    {
        scene.Title("hose_pulley_level");
        scene.ConfigureBasePlate(0, 0, 3);
        scene.SetSceneOffsetY(-1.5f);
        scene.ScaleSceneView(0.9f);
        scene.ShowBasePlate();

        var blocks = new List<BlockPos>();
        for (int y = 1; y < 4; y++)
        {
            blocks.Add(new BlockPos(1, y, 1));
            blocks.Add(new BlockPos(0, y, 1));
            blocks.Add(new BlockPos(1, y, 0));
            blocks.Add(new BlockPos(2, y, 1));
            blocks.Add(new BlockPos(1, y, 2));
            blocks.Add(new BlockPos(0, y, 0));
            blocks.Add(new BlockPos(2, y, 0));
            blocks.Add(new BlockPos(2, y, 2));
            blocks.Add(new BlockPos(0, y, 2));
        }

        foreach (BlockPos blockPos in blocks)
            scene.World.SetBlock(blockPos, Named.VanillaBlock("water"), false);
        scene.Idle(5);

        Selection water = scene.Select.FromTo(2, 1, 0, 0, 4, 2);
        scene.World.ShowSection(water, Direction.UP);
        scene.Idle(10);

        Selection cogs = scene.Select.FromTo(3, 1, 2, 3, 2, 2);
        Selection pipes = scene.Select.FromTo(3, 1, 1, 3, 6, 1).Add(scene.Select.Position(2, 6, 1));
        var hosePos = new BlockPos(1, 6, 1);
        Selection hose = scene.Select.Position(1, 6, 1);
        Selection crank = scene.Select.Position(0, 6, 1);

        SectionElement hoselink = scene.World.ShowIndependentSection(hose, Direction.Down);
        scene.World.MoveSection(hoselink, Points.At(0, -1, 0), 0);
        scene.Idle(10);

        scene.World.ShowSectionAndMerge(crank, Direction.East, hoselink);
        scene.Idle(20);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(hosePos.Below()), 50)
            .Text()
            .PlaceNearTarget()
            .ColorCode(Palette.Red)
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(hosePos.Below(), Direction.UP));
        scene.Idle(55);

        scene.World.ModifyBlock(new BlockPos(3, 2, 1), s => s.With("facing", "down"), false);
        Selection kinetics = scene.Select.FromTo(1, 6, 1, 0, 6, 1);
        scene.World.SetKineticSpeed(kinetics, 32);
        scene.Idle(50);

        scene.World.SetKineticSpeed(kinetics, 0);
        scene.Overlay.ShowText(40)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(hosePos.Below(3)));
        scene.Idle(10);

        scene.World.ShowSectionAndMerge(cogs, Direction.North, hoselink);
        scene.World.ShowSectionAndMerge(pipes, Direction.West, hoselink);
        scene.Fluids.Fill(new BlockPos(1, 6, 1), Named.VanillaFluid("water"), 100);
        scene.Machines.PropagatePipeChange(new BlockPos(3, 2, 1));

        Vector3d surface = Points.TopOf(1, 3, 1) - Points.At(0, 2 / 8.0f, 0);
        var bb = SceneBox.At(surface).Inflate(1.5, 0, 1.5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, bb, bb, 3);
        scene.Idle(3);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, bb, bb.ExpandTowards(0, -2, 0), 70);
        scene.Idle(20);

        blocks.Reverse();
        int i = 0;
        foreach (BlockPos blockPos in blocks)
        {
            if (i++ == 18)
                break;
            scene.World.DestroyBlock(blockPos);
            scene.Idle(3);
        }

        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, bb, bb.Move(0, -2, 0), 60);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.At(0, 2 - 1 / 8.0f, 1.5f));
        scene.Idle(30);

        scene.Idle(30);
        scene.World.HideSection(water, Direction.South);
        scene.Idle(15);
        foreach (BlockPos blockPos in blocks)
            scene.World.DestroyBlock(blockPos);
        scene.World.ShowSection(water, Direction.UP);
        scene.Idle(15);
        scene.World.SetKineticSpeed(kinetics, -32);
        scene.World.ModifyBlock(new BlockPos(3, 2, 1), s => s.With("facing", "up"), true);
        scene.Machines.PropagatePipeChange(new BlockPos(3, 2, 1));
        scene.Idle(16);
        scene.World.SetKineticSpeed(kinetics, 0);

        scene.Overlay.ShowText(40)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(hosePos.Below(3)));
        scene.Idle(10);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, bb, bb.Move(0, -3 + 2 / 8.0f, 0), 3);
        scene.Idle(3);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, bb, bb.ExpandTowards(0, -3 + 2 / 8.0f, 0), 120);
        scene.Idle(20);

        scene.World.SetBlock(new BlockPos(1, 3, 1), Named.VanillaBlock("water"), false);
        scene.Idle(3);
        scene.World.SetBlock(new BlockPos(1, 2, 1), Named.VanillaBlock("water"), false);
        scene.Idle(3);

        blocks.Reverse();
        foreach (BlockPos blockPos in blocks)
        {
            scene.World.SetBlock(blockPos, Named.VanillaBlock("water"), false);
            scene.Idle(3);
        }

        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, bb, bb, 100);
        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.At(0, 4 - 1 / 8.0f, 1.5f));
        scene.Idle(80);
    }

    internal static void Infinite(SceneBuilder scene)
    {
        scene.Title("hose_pulley_infinite");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.SetSceneOffsetY(-0.5f);
        scene.ScaleSceneView(0.9f);
        scene.ShowBasePlate();
        scene.Idle(5);

        Selection tank = scene.Select.FromTo(4, 1, 1, 4, 3, 1);
        Selection pipes = scene.Select.FromTo(3, 1, 1, 2, 3, 2);
        Selection kinetics = scene.Select.FromTo(5, 1, 2, 4, 2, 2).Add(scene.Select.Position(5, 0, 2));
        Selection hose = scene.Select.FromTo(1, 3, 2, 0, 3, 2);
        var pumpPos = new BlockPos(3, 2, 2);

        scene.World.MultiplyKineticSpeed(kinetics, 0.25f);
        scene.World.MultiplyKineticSpeed(scene.Select.Position(pumpPos), 0.25f);

        scene.World.ShowSection(hose, Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(tank, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(pipes, Direction.North);
        scene.Idle(5);
        scene.World.ShowSection(kinetics, Direction.Down);
        scene.Idle(10);

        scene.World.SetKineticSpeed(hose, 32);
        scene.Idle(10);

        Vector3d entryPoint = Points.TopOf(1, 0, 2);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(entryPoint);

        scene.Idle(40);
        scene.Fluids.Fill(new BlockPos(1, 3, 2), Named.VanillaFluid("water"), 1000);
        scene.World.SetKineticSpeed(hose, 0);
        scene.World.ModifyBlock(pumpPos, s => s.With("facing", "down"), true);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Idle(30);

        Selection pulleyPos = scene.Select.Position(1, 3, 2);
        scene.Overlay.ShowOutlineWithText(pulleyPos, 60)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(new BlockPos(1, 3, 2)));

        scene.Idle(60);

        scene.Fluids.Fill(new BlockPos(4, 1, 1), Named.VanillaFluid("water"), 24000);

        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 2), Direction.West));
        scene.Idle(40);
    }
}

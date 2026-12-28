using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes.Fluids;

internal static class PumpScenes
{
    internal static void Flow(SceneBuilder scene)
    {
        scene.Title("mechanical_pump_flow");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), -1);
        scene.Idle(5);

        var pumpPos = new BlockPos(2, 1, 1);
        Selection tank1 = scene.Select.FromTo(0, 2, 3, 0, 1, 3);
        Selection tank2 = scene.Select.FromTo(4, 2, 3, 4, 1, 3);
        Selection pipes = scene.Select.FromTo(3, 1, 3, 1, 1, 1);
        Selection largeCog = scene.Select.Position(5, 0, 1);
        Selection kinetics = scene.Select.FromTo(5, 1, 0, 2, 1, 0);
        var leverPos = new BlockPos(4, 2, 0);
        Selection pump = scene.Select.Position(pumpPos);

        scene.World.SetBlock(pumpPos, FluidSteps.StraightPipe(), false);

        scene.World.ShowSection(tank1, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(tank2, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(pipes, Direction.North);
        scene.Idle(15);

        scene.World.DestroyBlock(pumpPos);
        scene.World.RestoreBlocks(pump);
        scene.World.ModifyBlock(pumpPos, s => s.With("facing", "west"), false);
        scene.World.SetKineticSpeed(pump, 0);

        scene.Idle(15);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(pumpPos));

        scene.Idle(70);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(kinetics, Direction.South);
        scene.World.ShowSection(scene.Select.Position(leverPos), Direction.South);
        scene.Idle(10);
        scene.World.SetKineticSpeed(pump, 64);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Effects.RotationDirectionIndicator(pumpPos.North());
        scene.Idle(15);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(pumpPos) - Points.At(0.5f, 0.125f, 0));

        var bb1 = SceneBox.At(Vector3d.Zero).Inflate(0.25, 0.25, 0).Move(0, 0, 0.25);
        var bb2 = SceneBox.At(Vector3d.Zero).Inflate(0.25, 0.25, 1.25);
        scene.Idle(65);

        var input = new object();
        var output = new object();

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, input, bb1.Move(Points.CenterOf(3, 1, 3)), 3);
        scene.Idle(2);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, input, bb2.Move(Points.CenterOf(3, 1, 2)), 50);
        scene.Idle(10);

        scene.Overlay.ShowText(50)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .ColorCode(Palette.Input)
            .PointAt(Points.CenterOf(3, 1, 2));

        scene.Idle(60);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, output,
            bb1.Move(Points.CenterOf(1, 1, 1) + Points.At(0, 0, -0.5)), 3);
        scene.Idle(2);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, output, bb2.Move(Points.CenterOf(1, 1, 2)), 50);
        scene.Idle(10);

        scene.Overlay.ShowText(50)
            .Text()
            .PlaceNearTarget()
            .ColorCode(Palette.Output)
            .PointAt(Points.CenterOf(1, 1, 2));

        scene.Idle(70);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 2, 0, 4, 1, 0));
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.MultiplyKineticSpeed(scene.Select.FromTo(3, 1, 0, 2, 1, 1), -1);
        scene.Effects.RotationDirectionIndicator(pumpPos.North());
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Idle(15);

        scene.Overlay.ShowText(60)
            .Text()
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(pumpPos) - Points.At(0.5f, 0.125f, 0));

        scene.Idle(25);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, input, SceneBox.Of(leverPos.Below()), 30);
        scene.Idle(45);

        scene.Overlay.ShowControls(Points.TopOf(pumpPos), PointFrom.Down, 40)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.World.ModifyBlock(pumpPos, s => s.With("facing", "east"), true);
        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .PointAt(Points.CenterOf(2, 1, 1))
            .PlaceNearTarget()
            .Text();
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Idle(40);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, input, bb1.Move(Points.CenterOf(3, 1, 3)), 3);
        scene.Idle(2);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Input, input, bb2.Move(Points.CenterOf(3, 1, 2)), 30);
        scene.Idle(15);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, output,
            bb1.Move(Points.CenterOf(1, 1, 1) + Points.At(0, 0, -0.5)), 3);
        scene.Idle(2);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Output, output, bb2.Move(Points.CenterOf(1, 1, 2)), 30);
        scene.Idle(25);
    }

    internal static void Speed(SceneBuilder scene)
    {
        scene.Title("mechanical_pump_speed");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(5);

        Selection largeCog = scene.Select.Position(5, 0, 3);
        Selection cogs = scene.Select.FromTo(5, 1, 4, 2, 1, 4).Add(scene.Select.Position(2, 1, 3));
        var pumpPos = new BlockPos(2, 1, 2);
        Selection pump = scene.Select.Position(pumpPos);
        Selection tank1 = scene.Select.FromTo(4, 1, 2, 4, 2, 2);
        Selection tank2 = scene.Select.FromTo(0, 1, 2, 0, 2, 2);
        Selection megapipe1 = scene.Select.FromTo(0, 3, 5, 1, 4, 2);
        Selection megapipe2 = scene.Select.FromTo(3, 3, 1, 5, 6, 2);

        scene.World.ModifyBlock(pumpPos, s => s.With("facing", "west"), false);
        scene.Fluids.Drain(new BlockPos(0, 1, 2), 3000);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 0.125f);

        BlockPos east = pumpPos.East();
        scene.World.SetBlock(east, Named.VanillaBlock("air"), false);
        scene.World.SetBlock(east, Named.Block("glass_fluid_pipe").With("axis", "x"), false);

        scene.World.SetBlock(pumpPos.South(), Named.Block("cogwheel").With("axis", "x"), false);
        Selection southPump = scene.Select.Position(pumpPos.South());
        scene.World.SetKineticSpeed(southPump, 4);

        scene.World.SetKineticSpeed(pump, 0);
        scene.World.ShowSection(pump, Direction.Down);
        scene.Idle(10);
        SectionElement mp1 = scene.World.ShowIndependentSection(megapipe1, Direction.East);
        scene.World.MoveSection(mp1, Points.At(0, -3, 0), 0);
        scene.Idle(5);
        SectionElement mp2 = scene.World.ShowIndependentSection(megapipe2, Direction.West);
        scene.World.MoveSection(mp2, Points.At(0, -3, 0), 0);
        scene.Idle(15);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(pumpPos))
            .PlaceNearTarget()
            .Text();
        scene.Idle(75);

        scene.World.HideIndependentSection(mp1, Direction.West);
        scene.Idle(5);
        scene.World.HideIndependentSection(mp2, Direction.East);
        scene.Idle(15);

        scene.World.ShowSection(tank1, Direction.Down);
        scene.Idle(2);
        scene.World.ShowSection(scene.Select.Position(east), Direction.Down);
        scene.Idle(5);
        BlockPos west = pumpPos.West();
        scene.World.ShowSection(scene.Select.Position(west), Direction.Down);
        scene.Idle(2);
        scene.World.ShowSection(tank2, Direction.Down);
        scene.Idle(5);

        scene.World.ShowSection(largeCog, Direction.UP);
        scene.World.ShowSection(cogs, Direction.South);
        scene.Idle(10);
        scene.World.SetKineticSpeed(scene.Select.Position(pumpPos), -4);
        scene.Effects.RotationSpeedIndicator(pumpPos);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Idle(40);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 8);
        scene.Effects.RotationSpeedIndicator(pumpPos);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(pumpPos))
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.Overlay.ShowText(50)
            .PointAt(Points.BlockSurface(new BlockPos(0, 1, 2), Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(60);

        BlockState pipeState = Named.Block("fluid_pipe").With("down", "false").With("up", "false");
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);
        scene.Idle(10);

        scene.World.SetBlock(east, pipeState, true);
        scene.World.SetBlock(west, pipeState, true);

        scene.World.SetBlock(east.North(), pipeState.With("north", "false").With("east", "false"), false);
        scene.World.SetBlock(east.South(), pipeState.With("south", "false").With("east", "false"), false);
        scene.World.ShowSection(scene.Select.Position(east.North()), Direction.Down);
        scene.World.ShowSection(scene.Select.Position(east.South()), Direction.Down);
        Selection northPump = scene.Select.Position(pumpPos.North());

        scene.World.SetBlock(west.North(), pipeState.With("north", "false").With("west", "false"), false);
        scene.World.SetBlock(west.South(), pipeState.With("south", "false").With("west", "false"), false);
        scene.World.ShowSection(scene.Select.Position(west.North()), Direction.Down);
        scene.World.ShowSection(scene.Select.Position(west.South()), Direction.Down);

        scene.World.RestoreBlocks(southPump);
        scene.World.ModifyBlock(pumpPos.South(), s => s.With("facing", "west"), true);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);
        scene.World.ShowSection(northPump, Direction.Down);
        scene.World.ModifyBlock(pumpPos.North(), s => s.With("facing", "east"), false);
        scene.Idle(4);

        scene.World.SetKineticSpeed(scene.Select.Everywhere(), -16);
        scene.World.SetKineticSpeed(northPump, 16);
        scene.World.SetKineticSpeed(southPump, 16);
        scene.World.SetKineticSpeed(largeCog, 8);
        scene.Idle(20);

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(2, 1, 1, 2, 1, 3), 60)
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PointAt(Points.TopOf(pumpPos))
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.Idle(30);
        scene.Overlay.ShowControls(Points.TopOf(pumpPos.North()), PointFrom.Down, 30)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.World.ModifyBlock(pumpPos.North(), s => s.With("facing", "west"), true);
        scene.Idle(30);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(pumpPos.North()) - Points.At(0.5f, 0.125f, 0))
            .PlaceNearTarget()
            .Text();
        scene.Idle(40);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 4);
        scene.Effects.RotationSpeedIndicator(pumpPos);
        scene.Effects.RotationSpeedIndicator(pumpPos.North());
        scene.Effects.RotationSpeedIndicator(pumpPos.South());
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Machines.PropagatePipeChange(pumpPos.North());
        scene.Machines.PropagatePipeChange(pumpPos.South());
        scene.Idle(100);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), -1);
        scene.Effects.RotationSpeedIndicator(pumpPos);
        scene.Effects.RotationSpeedIndicator(pumpPos.North());
        scene.Effects.RotationSpeedIndicator(pumpPos.South());
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Machines.PropagatePipeChange(pumpPos.North());
        scene.Machines.PropagatePipeChange(pumpPos.South());
    }
}

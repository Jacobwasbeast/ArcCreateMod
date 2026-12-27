using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Fluids;

internal static class PipeScenes
{
    internal static void Flow(SceneBuilder scene)
    {
        scene.Title("fluid_pipe_flow");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(5);

        BlockState pipeState = Named.Block("fluid_pipe").With("up", "false").With("down", "false");

        scene.World.SetBlock(new BlockPos(2, 1, 1), pipeState.With("north", "false").With("south", "false"), false);
        scene.World.SetBlock(new BlockPos(1, 1, 2), pipeState.With("west", "false").With("east", "false"), false);

        Selection largeCog = scene.Select.Position(5, 0, 1);
        Selection kinetics = scene.Select.FromTo(5, 1, 0, 3, 1, 0);
        Selection tank = scene.Select.FromTo(4, 1, 2, 4, 2, 2);
        Selection tank2 = scene.Select.FromTo(0, 1, 3, 0, 2, 3);

        Selection strayPipes = scene.Select.FromTo(2, 1, 2, 2, 2, 2).Add(scene.Select.FromTo(1, 2, 2, 1, 3, 2));

        scene.World.ShowSection(tank, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(tank2, Direction.Down);
        LiquidBlock content = Named.VanillaFluid("lava");
        scene.Fluids.Fill(new BlockPos(4, 1, 2), content, 10000);
        scene.Idle(10);

        for (int i = 4; i >= 1; i--)
        {
            scene.World.ShowSection(scene.Select.Position(i, 1, 1), i == 4 ? Direction.South : Direction.East);
            scene.Idle(3);
        }

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(1, 1, 1));

        for (int i = 2; i <= 3; i++)
        {
            scene.World.ShowSection(scene.Select.Position(1, 1, i), Direction.North);
            scene.Idle(3);
        }

        scene.Idle(60);

        scene.Overlay.ShowControls(Points.CenterOf(2, 1, 1), PointFrom.Down, 40)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.World.RestoreBlocks(scene.Select.Position(2, 1, 1));
        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .PointAt(Points.CenterOf(2, 1, 1))
            .PlaceNearTarget()
            .Text();
        scene.Idle(40);

        scene.Overlay.ShowControls(Points.CenterOf(1, 1, 2), PointFrom.Down, 10)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.World.RestoreBlocks(scene.Select.Position(1, 1, 2));
        scene.Idle(40);

        Vector3d center = Points.CenterOf(2, 1, 2);
        var bb = SceneBox.At(center).Inflate(1 / 6.0f);
        SceneBox bb1 = bb.Move(-0.5, 0, 0);
        SceneBox bb2 = bb.Move(0, 0, -0.5);

        scene.World.ShowSection(strayPipes, Direction.Down);
        scene.Idle(10);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb1, bb, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb2, bb, 1);
        scene.Idle(1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb1, bb1, 50);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb2, bb2, 50);
        scene.Idle(10);
        scene.Overlay.ShowText(55)
            .AttachKeyFrame()
            .PointAt(Points.CenterOf(2, 1, 2))
            .PlaceNearTarget()
            .ColorCode(Palette.Red)
            .Text();
        scene.Idle(60);
        scene.World.HideSection(strayPipes, Direction.UP);
        scene.Idle(10);

        var pumpPos = new BlockPos(3, 1, 1);
        scene.World.SetBlock(pumpPos, Named.Block("mechanical_pump").With("facing", "west"), true);
        scene.Idle(10);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.World.ShowSection(kinetics, Direction.South);
        scene.Idle(10);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 0.25f);
        scene.World.SetKineticSpeed(scene.Select.Position(pumpPos), 8);
        scene.Machines.PropagatePipeChange(pumpPos);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(pumpPos))
            .PlaceNearTarget()
            .Text();
        scene.Idle(85);
        scene.Overlay.ShowOutlineWithText(tank, 40)
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.Overlay.ShowOutline(Palette.Green, new object(), tank, 100);
        scene.Idle(5);
        scene.Overlay.ShowOutline(Palette.Green, new object(), tank2, 100);
        scene.Idle(5);
        scene.Overlay.ShowText(100)
            .AttachKeyFrame()
            .Independent()
            .Text();
        scene.Overlay.ShowLine(Palette.Green, Points.BlockSurface(new BlockPos(4, 2, 2), Direction.West),
            Points.BlockSurface(new BlockPos(0, 2, 3), Direction.East), 80);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 2);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Effects.RotationSpeedIndicator(pumpPos);

        scene.Idle(120);

        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(1, 1, 1));
        scene.Idle(50);
    }

    internal static void Interaction(SceneBuilder scene)
    {
        scene.Title("fluid_pipe_interaction");
        scene.ConfigureBasePlate(0, 1, 5);
        scene.ShowBasePlate();
        scene.Idle(5);

        var pumpPos = new BlockPos(2, 1, 4);
        Selection largeCog = scene.Select.Position(5, 0, 4);
        Selection kinetics = scene.Select.FromTo(5, 1, 5, 2, 1, 5);
        Selection pipes = scene.Select.FromTo(1, 1, 4, 3, 1, 3).Add(scene.Select.Position(3, 1, 2));
        Selection tank = scene.Select.FromTo(4, 1, 3, 4, 2, 3);
        Selection drain = scene.Select.Position(1, 1, 2);
        Selection basin = scene.Select.Position(3, 1, 1);

        Selection waterSourceS = scene.Select.Position(1, 1, 1);
        Selection waterTargetS = scene.Select.Position(4, 1, 1);
        Selection waterTarget2S = scene.Select.FromTo(4, 0, 0, 4, 1, 0);

        scene.World.SetKineticSpeed(scene.Select.Position(pumpPos), 0);

        scene.World.ShowSection(pipes, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(basin, Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(drain, Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(tank, Direction.West);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 3), Direction.North));
        scene.Idle(60);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(kinetics, Direction.North);
        scene.Idle(10);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 0.5f);
        scene.World.SetKineticSpeed(scene.Select.Position(pumpPos), 32);
        var drainPos = new BlockPos(1, 1, 2);
        scene.Fluids.Fill(drainPos, Named.VanillaFluid("water"), 1500);

        scene.Idle(50);
        scene.Overlay.ShowOutline(Palette.Medium, new object(), drain, 40);
        scene.Idle(5);
        scene.Overlay.ShowOutline(Palette.Medium, new object(), tank, 40);
        scene.Idle(5);
        scene.Overlay.ShowOutline(Palette.Medium, new object(), basin, 40);
        scene.Idle(5);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Medium)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(drainPos, Direction.UP));
        scene.Idle(100);

        scene.World.HideSection(drain, Direction.North);
        scene.Idle(5);
        scene.World.HideSection(tank, Direction.East);
        scene.Idle(5);
        scene.World.SetBlock(drainPos, Named.VanillaBlock("air"), false);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.World.HideSection(basin, Direction.North);
        scene.Idle(5);
        scene.World.SetBlock(new BlockPos(3, 1, 1), Named.VanillaBlock("air"), false);
        scene.Idle(5);
        scene.World.SetBlock(new BlockPos(3, 1, 3), Named.Block("glass_fluid_pipe").With("axis", "z"), false);
        scene.Idle(10);

        scene.Machines.PropagatePipeChange(pumpPos);
        SectionElement water = scene.World.ShowIndependentSection(waterSourceS, Direction.Down);
        scene.World.MoveSection(water, Points.At(0, 0, 1), 0);
        scene.Idle(10);
        scene.World.SetBlock(drainPos, Named.VanillaBlock("water"), false);
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(drainPos, Direction.South));

        scene.Idle(40);
        scene.World.SetBlock(drainPos.North(), Named.VanillaBlock("air"), false);
        scene.Idle(40);
        SectionElement target = scene.World.ShowIndependentSection(waterTargetS, Direction.UP);
        scene.World.MoveSection(target, Points.At(-1, 0, 0), 0);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(waterTarget2S, Direction.UP, target);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 2), Direction.North));

        scene.Idle(80);
        scene.World.HideIndependentSection(target, Direction.Down);
        scene.Idle(5);
        scene.World.SetBlock(drainPos, Named.VanillaBlock("bee_nest").With("honey_level", 5), false);
        scene.World.ShowSection(drain, Direction.Down);
        scene.World.SetBlock(new BlockPos(3, 1, 2), Named.Block("fluid_tank"), false);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Idle(15);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(drainPos));

        scene.Idle(60);
        scene.World.SetBlock(drainPos, Named.VanillaBlock("bee_nest").With("honey_level", 0), false);
    }

    internal static void Encasing(SceneBuilder scene)
    {
        scene.Title("encased_fluid_pipe");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(2, 0, 5), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Layer(1), Direction.Down);
        scene.Idle(15);

        BlockState copperEncased = Named.Block("encased_fluid_pipe").With("south", "true").With("west", "true");
        ItemInstance casingItem = Named.Item("copper_casing");

        scene.Overlay.ShowControls(Points.TopOf(3, 1, 1), PointFrom.Down, 60)
            .RightClick()
            .WithItem(casingItem);
        scene.Idle(7);
        scene.World.SetBlock(new BlockPos(3, 1, 1), copperEncased, true);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(3, 1, 1));

        scene.Idle(70);
        scene.World.DestroyBlock(new BlockPos(2, 1, 1));
        scene.World.ModifyBlock(new BlockPos(1, 1, 1), s => s.With("east", "false").With("north", "true"), false);
        scene.Idle(5);

        scene.Overlay.ShowLine(Palette.Red, Points.At(1.5, 1.75, 1), Points.At(1.5, 1.75, 2), 80);
        scene.Idle(5);
        scene.AddKeyframe();
        scene.Overlay.ShowLine(Palette.Green, Points.At(3.5, 2, 1.5), Points.At(3.5, 2, 2), 80);
        scene.Overlay.ShowLine(Palette.Green, Points.At(3, 2, 1.5), Points.At(3.5, 2, 1.5), 80);

        scene.Idle(25);
        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 1), Direction.West));

        scene.Idle(70);
        scene.World.SetBlock(new BlockPos(3, 2, 1), FluidSteps.StraightPipe(), false);
        scene.World.SetBlock(new BlockPos(1, 2, 1),
            FluidSteps.ClosedPipe().With("up", "true").With("down", "true"), false);
        scene.World.ShowSection(scene.Select.Layer(2), Direction.Down);
        scene.Idle(10);
        scene.World.ModifyBlock(new BlockPos(1, 1, 1), s => s.With("up", "true").With("north", "false"), false);
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .ColorCode(Palette.Red)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.CenterOf(3, 2, 1));
        scene.Idle(20);
    }

    internal static void Valve(SceneBuilder scene)
    {
        scene.Title("valve_pipe");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();

        Selection cogs = scene.Select.FromTo(5, 0, 2, 5, 1, 2);
        Selection tank1 = scene.Select.FromTo(3, 1, 3, 3, 2, 3);
        Selection tank2 = scene.Select.FromTo(1, 1, 3, 1, 2, 3);
        var valvePos = new BlockPos(2, 1, 1);
        var handlePos = new BlockPos(2, 2, 1);
        var pumpPos = new BlockPos(4, 1, 2);
        Selection pipes1 = scene.Select.FromTo(4, 1, 3, 4, 1, 1);
        Selection pipes2 = scene.Select.FromTo(3, 1, 1, 1, 1, 1);
        Selection pipes3 = scene.Select.FromTo(0, 1, 1, 0, 1, 3);

        scene.World.SetKineticSpeed(pipes1, 0);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.World.SetBlock(valvePos, FluidSteps.StraightPipe(), false);
        scene.World.SetBlock(new BlockPos(3, 1, 1), Named.VanillaBlock("air"), false);
        scene.World.SetBlock(new BlockPos(3, 1, 1), Named.Block("glass_fluid_pipe").With("axis", "x"), false);

        scene.Idle(5);
        scene.World.ShowSection(tank1, Direction.North);
        scene.Idle(5);
        scene.World.ShowSection(tank2, Direction.North);
        scene.Idle(10);
        scene.World.ShowSection(pipes1, Direction.West);
        scene.Idle(5);
        scene.World.ShowSection(pipes2, Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(pipes3, Direction.East);
        scene.Idle(15);

        scene.World.DestroyBlock(valvePos);
        scene.World.RestoreBlocks(scene.Select.Position(valvePos));

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(valvePos, Direction.West));
        scene.Idle(75);

        scene.World.ShowSection(cogs, Direction.West);
        scene.Idle(10);
        scene.World.SetKineticSpeed(scene.Select.Position(pumpPos), 64);
        scene.Machines.PropagatePipeChange(pumpPos);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(valvePos));
        scene.Idle(60);
        SectionElement handleLink = scene.World.ShowIndependentSection(scene.Select.Position(handlePos),
            Direction.Down);
        scene.Idle(15);

        Selection valveKinetics = scene.Select.FromTo(2, 1, 1, 2, 2, 1);
        scene.World.SetKineticSpeed(valveKinetics, 16);
        scene.World.RotateSection(handleLink, 0, 90, 0, 22);
        scene.Effects.RotationSpeedIndicator(handlePos);
        scene.Idle(22);
        scene.World.ModifyBlock(valvePos, s => s.With("enabled", "true"), false);
        scene.Effects.IndicateSuccess(valvePos);
        scene.Idle(5);
        scene.World.SetKineticSpeed(valveKinetics, 0);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(valvePos, Direction.North));
        scene.Idle(90);

        scene.Overlay.ShowText(50)
            .PlaceNearTarget()
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(valvePos, Direction.North));
        scene.Idle(40);

        scene.World.SetKineticSpeed(valveKinetics, -16);
        scene.World.RotateSection(handleLink, 0, -90, 0, 22);
        scene.Effects.RotationSpeedIndicator(handlePos);
        scene.Idle(22);
        scene.World.ModifyBlock(valvePos, s => s.With("enabled", "false"), false);
        scene.Effects.IndicateRedstone(valvePos);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Idle(5);
        scene.World.SetKineticSpeed(valveKinetics, 0);
    }

    internal static void Smart(SceneBuilder scene)
    {
        scene.Title("smart_pipe");
        scene.ConfigureBasePlate(1, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(5);

        Selection tank1 = scene.Select.FromTo(4, 1, 3, 4, 2, 3);
        Selection tank2 = scene.Select.FromTo(4, 1, 4, 4, 2, 4);
        Selection additionalPipes = scene.Select.FromTo(3, 1, 4, 1, 1, 4);
        Selection mainPipes = scene.Select.FromTo(3, 1, 3, 1, 1, 1);
        Selection kinetics1 = scene.Select.FromTo(0, 0, 2, 0, 0, 5);
        Selection kinetics2 = scene.Select.Position(1, 0, 5);
        var basinPos = new BlockPos(4, 1, 1);
        var pumpPos = new BlockPos(1, 1, 2);
        Selection pump = scene.Select.Position(1, 1, 2);
        Selection basin = scene.Select.Position(basinPos);
        var smartPos = new BlockPos(3, 1, 1);

        scene.Fluids.Fill(basinPos, Named.Fluid("milk"), 1000);

        scene.World.SetBlock(new BlockPos(3, 1, 3), FluidSteps.StraightPipe(), false);
        scene.World.SetBlock(smartPos, FluidSteps.StraightPipe(), false);
        scene.World.SetBlock(new BlockPos(2, 1, 3), Named.Block("glass_fluid_pipe").With("axis", "x"), false);
        scene.World.SetBlock(new BlockPos(1, 1, 3),
            FluidSteps.StraightPipe().With("north", "true").With("west", "false"),
            false);

        scene.World.ShowSection(basin, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(tank1, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(mainPipes, Direction.East);
        scene.Idle(15);

        scene.World.DestroyBlock(smartPos);
        scene.World.RestoreBlocks(scene.Select.Position(smartPos));

        Vector3d filterVec = Points.TopOf(smartPos) - Points.At(0.25, 0, 0);
        scene.Overlay.ShowText(50)
            .PlaceNearTarget()
            .Text()
            .PointAt(filterVec);
        scene.Idle(60);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(basinPos), 80)
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .Text()
            .AttachKeyFrame()
            .PointAt(filterVec);
        scene.Idle(90);

        LiquidBlock chocolate = Named.Fluid("chocolate");
        ItemInstance bucket = Named.Item("chocolate_bucket");
        ItemInstance milkBucket = Named.VanillaItem("milk_bucket");
        scene.Overlay.ShowControls(filterVec, PointFrom.Down, 80)
            .RightClick()
            .WithItem(bucket);
        scene.Idle(7);
        scene.Machines.SetFilter(new BlockPos(3, 1, 1), bucket);
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text()
            .PointAt(filterVec);
        scene.Idle(50);

        scene.World.ShowSection(kinetics2, Direction.West);
        scene.World.SetKineticSpeed(kinetics2, 24);
        scene.Idle(5);
        scene.World.ShowSection(kinetics1, Direction.East);
        scene.World.SetKineticSpeed(kinetics1, -24);
        scene.Idle(10);
        scene.World.SetKineticSpeed(pump, 48);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Idle(100);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Idle(15);
        scene.World.ShowSection(tank2, Direction.Down);
        scene.World.ShowSection(additionalPipes, Direction.North);
        scene.World.SetBlock(new BlockPos(3, 1, 1), FluidSteps.StraightPipe(), true);
        scene.Idle(10);
        for (int i = 0; i < 3; i++)
        {
            var pos = new BlockPos(1 + i, 1, 3);
            scene.World.DestroyBlock(pos);
            scene.World.RestoreBlocks(scene.Select.Position(pos));
            scene.Idle(2);
        }
        scene.Idle(15);
        scene.Fluids.Fill(basinPos, chocolate, 1000);
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .Text()
            .AttachKeyFrame()
            .PointAt(filterVec + Points.At(-1, 0, 2));
        scene.Idle(90);

        scene.Overlay.ShowControls(filterVec + Points.At(-1, 0, 3), PointFrom.Down, 30)
            .RightClick()
            .WithItem(milkBucket);
        scene.Idle(7);
        scene.Machines.SetFilter(new BlockPos(2, 1, 4), milkBucket);
        scene.Idle(30);

        scene.Overlay.ShowControls(filterVec + Points.At(-1, 0, 2), PointFrom.Down, 30)
            .RightClick()
            .WithItem(bucket);
        scene.Idle(7);
        scene.Machines.SetFilter(new BlockPos(2, 1, 3), bucket);
        scene.Idle(30);

        scene.World.SetKineticSpeed(kinetics2, 24);
        scene.World.SetKineticSpeed(kinetics1, -24);
        scene.World.SetKineticSpeed(pump, 48);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Effects.RotationSpeedIndicator(pumpPos);
        scene.Idle(40);
    }
}

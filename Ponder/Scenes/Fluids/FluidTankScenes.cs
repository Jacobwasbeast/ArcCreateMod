using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Fluids;

internal static class FluidTankScenes
{
    internal static void Storage(SceneBuilder scene)
    {

        scene.Title("fluid_tank_storage");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(5);

        var tankPos = new BlockPos(3, 1, 2);
        Selection chocolate = scene.Select.FromTo(1, 5, 0, 0, 8, 1);
        Selection tank = scene.Select.FromTo(3, 1, 2, 3, 2, 2);
        Selection largeCog1 = scene.Select.Position(3, 0, 5);
        Selection kinetics1 = scene.Select.FromTo(2, 1, 5, 2, 1, 3).Add(scene.Select.Position(2, 2, 4));
        Selection largeCog2 = scene.Select.Position(6, 0, 1);
        Selection comparatorStuff = scene.Select.FromTo(2, 1, 1, 2, 1, 0);
        Selection pump = scene.Select.Position(1, 1, 3);
        var pumpPos = new BlockPos(1, 1, 3);
        Selection spoutstuff = scene.Select.FromTo(3, 1, 0, 5, 3, 2).Subtract(tank);
        Selection pipe = scene.Select.FromTo(1, 1, 2, 1, 1,
            5).Add(scene.Select.Position(1, 0, 5)).Add(scene.Select.Position(2, 1, 2));

        SectionElement tankLink = scene.World.ShowIndependentSection(tank, Direction.North);
        scene.World.MoveSection(tankLink, Points.At(0, 0, -1), 0);
        scene.Idle(5);
        SectionElement chocLink = scene.World.ShowIndependentSection(chocolate, Direction.North);
        scene.World.MoveSection(chocLink, Points.At(2, -4, 3), 0);
        scene.Idle(10);

        scene.Overlay.ShowOutline(Palette.Green, chocLink, scene.Select.FromTo(3, 1, 3, 2, 4, 4), 40);
        scene.Idle(10);
        scene.Overlay.ShowLine(Palette.Green, Points.At(3, 1, 2), Points.At(2, 1, 3), 30);
        scene.Overlay.ShowLine(Palette.Green, Points.At(3, 3, 2), Points.At(2, 5, 3), 30);
        scene.Overlay.ShowLine(Palette.Green, Points.At(4, 3, 2), Points.At(4, 5, 3), 30);
        scene.Overlay.ShowOutline(Palette.Green, tankLink, scene.Select.FromTo(3, 1, 1, 3, 2, 1), 40);
        scene.Idle(10);

        scene.Overlay.ShowText(40)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 1), Direction.West));
        scene.Idle(50);

        scene.World.HideIndependentSection(chocLink, Direction.Down);
        scene.Idle(5);
        LiquidBlock content = Named.Fluid("chocolate");
        scene.Fluids.Fill(tankPos, content, 16000);
        scene.Idle(25);

        scene.World.MoveSection(tankLink, Points.At(0, 0, 1), 10);
        scene.Idle(5);
        scene.World.SetKineticSpeed(pump, 0);
        scene.World.ShowSection(pipe, Direction.East);
        scene.World.ModifyBlock(pumpPos, s => s.With("facing", "south"), false);
        scene.Idle(10);
        scene.World.ShowSection(largeCog1, Direction.UP);
        scene.World.ShowSection(kinetics1, Direction.West);
        scene.Idle(10);
        scene.World.SetBlock(new BlockPos(1, -1, 5), Named.Block("fluid_tank"), false);
        scene.World.SetKineticSpeed(pump, -32);

        scene.Idle(5);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Fluids.Fill(new BlockPos(2, 0, 5), content, 16000);
        scene.Idle(20);

        for (int i = 0; i < 4; i++)
        {
            scene.Fluids.Drain(tankPos, 2000);
            scene.Idle(5);
        }

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(1, 1, 2));
        scene.Idle(40);

        scene.World.ModifyBlock(pumpPos, s => s.With("facing", "north"), true);
        scene.Machines.PropagatePipeChange(pumpPos);
        for (int i = 0; i < 4; i++)
        {
            scene.Fluids.Fill(tankPos, content, 2000);
            scene.Idle(5);
        }
        scene.Idle(40);

        scene.World.HideSection(largeCog1, Direction.Down);
        scene.World.HideSection(kinetics1, Direction.South);
        scene.World.HideSection(pipe, Direction.West);
        scene.Idle(10);
        scene.World.ShowSection(comparatorStuff, Direction.South);
        scene.Idle(5);
        scene.World.MoveSection(tankLink, Points.At(-1, 0, 0), 10);
        scene.Idle(10);
        scene.World.ToggleRedstonePower(comparatorStuff);
        scene.Machines.SetTubeStrength(new BlockPos(2, 1, 0), 15);

        scene.Overlay.ShowText(50)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(2, 1, 1), Direction.Down) + Points.At(0, 1 / 8.0f, 0));
        scene.Idle(50);

        scene.World.HideSection(comparatorStuff, Direction.East);
        scene.Idle(20);

        ItemInstance bucket = Named.VanillaItem("bucket", 1);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.North), PointFrom.Right, 40)
            .Showing(SceneIcon.Close)
            .WithItem(bucket);
        scene.Idle(7);
        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(2, 1, 2, 2, 2, 2), 70)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.West));
        scene.Idle(80);
        scene.Fluids.Fill(new BlockPos(4, 3, 0), content, 16000);

        scene.World.MoveSection(tankLink, Points.At(0, 0, 1), 7);
        scene.World.MultiplyKineticSpeed(spoutstuff, -1);
        scene.World.MultiplyKineticSpeed(largeCog2, -1);
        scene.Idle(7);
        SectionElement spoutLink = scene.World.ShowIndependentSection(spoutstuff, Direction.South);
        SectionElement largeCogLink = scene.World.ShowIndependentSection(largeCog2, Direction.UP);
        scene.World.MoveSection(spoutLink, Points.At(-1, 0, 1), 0);
        scene.World.MoveSection(largeCogLink, Points.At(-1, 0, 1), 0);
        scene.Idle(20);
        scene.Overlay.ShowOutline(Palette.Green, new object(), scene.Select.Position(2, 1, 1), 50);
        scene.Idle(5);
        scene.Overlay.ShowOutline(Palette.Green, new object(), scene.Select.Position(3, 3, 1), 50);
        scene.Idle(5);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(2, 1, 1));
        scene.Idle(90);

        ItemInstance chocBucket = Named.Item("chocolate_bucket");
        scene.World.CreateItemOnBeltLike(new BlockPos(3, 1, 0), Direction.West, chocBucket);
        scene.Idle(40);
        scene.World.ModifyBlockEntityTag(new BlockPos(4, 3, 0), nbt => nbt.PutInt("ProcessingTicks", 20));
        scene.Idle(20);
        scene.World.RemoveItemsFromBelt(new BlockPos(4, 1, 0));
        scene.World.CreateItemOnBeltLike(new BlockPos(4, 1, 0), Direction.UP, chocBucket);
        for (int i = 0; i < 10; i++)
        {
            scene.Effects.EmitParticles(Points.TopOf(3, 1, 1) + Points.At(0, 1 / 16.0f, 0),
                scene.Fluids.Drops(content), 1, 1);
        }
    }

    internal static void Sizes(SceneBuilder scene)
    {
        scene.Title("fluid_tank_sizes");
        scene.ConfigureBasePlate(0, 0, 6);
        scene.ScaleSceneView(0.9f);
        scene.ShowBasePlate();
        scene.Idle(5);

        Selection single = scene.Select.Position(0, 3, 0);
        Selection single2 = scene.Select.FromTo(1, 2, 1, 0, 2, 0);
        Selection single3 = scene.Select.FromTo(2, 1, 0, 0, 1, 2);

        SectionElement s1 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s1, Points.At(2, -2, 2), 0);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(2, 1, 2));
        scene.Idle(40);

        SectionElement s2 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s2, Points.At(2, -2, 3), 0);
        scene.Idle(5);
        SectionElement s3 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s3, Points.At(3, -2, 3), 0);
        scene.Idle(5);
        SectionElement s4 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s4, Points.At(3, -2, 2), 0);
        scene.Idle(10);

        scene.World.MoveSection(s1, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s2, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s3, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s4, Points.At(0, -100, 0), 0);

        SectionElement d = scene.World.ShowIndependentSectionImmediately(single2);
        scene.World.MoveSection(d, Points.At(2, -1, 2), 0);
        scene.Effects.IndicateSuccess(new BlockPos(2, 1, 2));
        scene.Effects.IndicateSuccess(new BlockPos(3, 1, 2));
        scene.Effects.IndicateSuccess(new BlockPos(2, 1, 3));
        scene.Effects.IndicateSuccess(new BlockPos(3, 1, 3));
        scene.World.HideIndependentSection(s1, Direction.Down);
        scene.World.HideIndependentSection(s2, Direction.Down);
        scene.World.HideIndependentSection(s3, Direction.Down);
        scene.World.HideIndependentSection(s4, Direction.Down);
        scene.Idle(25);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(2, 1, 2));
        scene.Idle(40);

        s1 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s1, Points.At(2, -2, 4), 0);
        scene.Idle(3);
        s2 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s2, Points.At(3, -2, 4), 0);
        scene.Idle(3);
        s3 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s3, Points.At(4, -2, 4), 0);
        scene.Idle(3);
        s4 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s4, Points.At(4, -2, 3), 0);
        scene.Idle(3);
        SectionElement s5 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s5, Points.At(4, -2, 2), 0);
        scene.Idle(10);

        scene.World.MoveSection(d, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s1, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s2, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s3, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s4, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s5, Points.At(0, -100, 0), 0);

        SectionElement t = scene.World.ShowIndependentSectionImmediately(single3);
        scene.World.MoveSection(t, Points.At(2, 0, 2), 0);

        for (int i = 2; i < 5; i++)
            for (int j = 2; j < 5; j++)
            scene.Effects.IndicateSuccess(new BlockPos(i, 1, j));

        scene.World.HideIndependentSection(d, Direction.Down);
        scene.World.HideIndependentSection(s1, Direction.Down);
        scene.World.HideIndependentSection(s2, Direction.Down);
        scene.World.HideIndependentSection(s3, Direction.Down);
        scene.World.HideIndependentSection(s4, Direction.Down);
        scene.World.HideIndependentSection(s5, Direction.Down);
        scene.Idle(25);

        scene.World.HideIndependentSection(t, Direction.Down);
        scene.Idle(10);

        Selection full1 = scene.Select.FromTo(5, 1, 0, 5, 6, 0);
        Selection full2 = scene.Select.FromTo(4, 1, 1, 3, 6, 2);
        Selection full3 = scene.Select.FromTo(0, 6, 5, 2, 1, 3);

        scene.World.ShowSection(full1, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(full2, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(full3, Direction.Down);
        scene.Idle(10);

        Vector3d blockSurface = Points.BlockSurface(new BlockPos(3, 3, 1), Direction.West);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(blockSurface);
        scene.Idle(70);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(3, 3, 1), Direction.North), PointFrom.Right, 60)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.World.ModifyBlocks(full2, s => s.With("shape", "plain"), false);
        scene.Idle(30);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(blockSurface);
        scene.Idle(50);
    }

    internal static void Creative(SceneBuilder scene)
    {
        scene.Title("creative_fluid_tank");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(5);

        Selection largeCog = scene.Select.Position(5, 0, 2);
        Selection cTank = scene.Select.FromTo(3, 1, 1, 3, 2, 1);
        Selection tank = scene.Select.FromTo(1, 1, 3, 1, 3, 3);
        Selection pipes = scene.Select.FromTo(3, 1, 2, 2, 1, 3);
        Selection cog = scene.Select.Position(4, 1, 2);
        var cTankPos = new BlockPos(3, 1, 1);
        var pumpPos = new BlockPos(3, 1, 2);

        SectionElement cTankLink = scene.World.ShowIndependentSection(cTank, Direction.Down);
        scene.World.MoveSection(cTankLink, Points.At(-1, 0, 1), 0);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.West));
        scene.Idle(80);

        ItemInstance bucket = Named.VanillaItem("lava_bucket");
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.North), PointFrom.Right, 40)
            .RightClick()
            .WithItem(bucket);
        scene.Idle(7);
        scene.Fluids.FillEndless(cTankPos, Named.VanillaFluid("lava"));
        scene.Idle(5);

        scene.Overlay.ShowText(50)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.West));
        scene.Idle(60);
        scene.World.MoveSection(cTankLink, Points.At(1, 0, -1), 6);
        scene.Idle(7);
        scene.World.ShowSection(tank, Direction.Down);
        scene.Idle(5);

        scene.RotateCameraY(-30);

        scene.World.ShowSection(largeCog, Direction.UP);
        scene.World.ShowSection(cog, Direction.North);
        scene.World.ShowSection(pipes, Direction.North);
        scene.World.ModifyBlock(pumpPos, s => s.With("facing", "south"), false);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Idle(40);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 2), Direction.West));
        scene.Idle(120);

        scene.World.ModifyBlock(pumpPos, s => s.With("facing", "north"), true);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Idle(40);

        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 2), Direction.West));
        scene.Idle(40);
    }
}

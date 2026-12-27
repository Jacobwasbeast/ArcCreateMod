using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Fluids;

internal static class FluidMovementActorScenes
{
    internal static void Transfer(SceneBuilder scene)
    {
        scene.Title("portable_fluid_interface");
        scene.ConfigureBasePlate(0, 0, 6);
        scene.ScaleSceneView(0.95f);
        scene.SetSceneOffsetY(-1);
        scene.ShowBasePlate();
        scene.Idle(5);

        Selection pipes = scene.Select.FromTo(2, 1, 3, 0, 1, 3).Add(scene.Select.Position(0, 1, 4));
        var pumpPos = new BlockPos(0, 1, 4);
        Selection kinetics = scene.Select.FromTo(1, 1, 7, 1, 1, 4);
        Selection tank = scene.Select.FromTo(0, 1, 5, 0, 3, 5);
        Selection largeCog = scene.Select.Position(2, 0, 7);
        LiquidBlock chocolate = Named.Fluid("chocolate");
        var ct1 = new BlockPos(5, 3, 2);
        var ct2 = new BlockPos(6, 3, 2);
        var st = new BlockPos(0, 1, 5);
        ItemInstance bucket = Named.Item("chocolate_bucket");

        scene.World.ModifyBlock(pumpPos, s => s.With("facing", "north"), false);

        scene.Fluids.Fill(st, chocolate, 10000);

        var bearing = new BlockPos(5, 1, 2);
        scene.World.ShowSection(scene.Select.Position(bearing), Direction.Down);
        scene.Idle(5);
        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.FromTo(5, 2, 2, 6, 4, 2),
            Direction.Down);
        scene.World.ConfigureCenterOfRotation(contraption, Points.CenterOf(bearing));
        scene.Idle(10);
        scene.Machines.RotateBearing(bearing, 360, 70);
        scene.World.RotateSection(contraption, 0, 360, 0, 70);
        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(bearing.Above(2)))
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();

        scene.Idle(70);
        var psi = new BlockPos(4, 2, 2);
        scene.World.ShowSectionAndMerge(scene.Select.Position(psi), Direction.East, contraption);
        scene.Idle(13);
        scene.Effects.SuperGlue(psi, Direction.East, true);

        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(psi))
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(90);

        BlockPos psi2 = psi.West(2);
        scene.World.ShowSection(scene.Select.Position(psi2), Direction.Down);
        scene.Overlay.ShowOutlineWithText(scene.Select.Position(psi.West()), 50)
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(55);

        scene.Machines.RotateBearing(bearing, 360, 60);
        scene.World.RotateSection(contraption, 0, 360, 0, 60);
        scene.Idle(20);

        scene.Overlay.ShowText(40)
            .PlaceNearTarget()
            .PointAt(Points.At(3, 3, 2.5))
            .Text();
        scene.Idle(38);

        Selection both = scene.Select.FromTo(2, 2, 2, 4, 2, 2);

        scene.World.ModifyBlockEntityTag(both, nbt =>
        {
            nbt.PutFloat("Distance", 1);
            nbt.PutFloat("Timer", 14);
        });

        scene.Idle(17);
        scene.Overlay.ShowOutline(Palette.Green, psi, scene.Select.FromTo(5, 3, 2, 6, 4, 2), 80);
        scene.Idle(10);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(psi2), 70)
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .AttachKeyFrame()
            .Text();
        scene.Idle(80);

        SectionElement p = scene.World.ShowIndependentSection(tank, Direction.Down);
        scene.World.MoveSection(p, Points.At(0, 0, -1), 0);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(pipes, Direction.East, p);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(largeCog, Direction.UP, p);
        scene.World.ShowSectionAndMerge(kinetics, Direction.North, p);
        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(pumpPos))
            .AttachKeyFrame()
            .Text();
        scene.Idle(30);

        for (int i = 0; i < 16; i++)
        {
            if (i == 8)
                scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(5, 3, 2), Direction.West) + Points.At(0,
                    0.5, 0), PointFrom.Left, 30)
                    .WithItem(bucket);

            scene.Fluids.Drain(st, 1000);
            scene.Fluids.Fill(ct1, chocolate, 1000);
            scene.Idle(2);
        }
        for (int i = 0; i < 8; i++)
        {
            scene.Fluids.Drain(st, 1000);
            scene.Fluids.Fill(ct2, chocolate, 1000);
            scene.Idle(2);
        }

        scene.Idle(50);

        scene.Overlay.ShowText(40)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(pumpPos))
            .Text();
        scene.World.ModifyBlock(pumpPos, s => s.With("facing", "south"), true);
        scene.Machines.PropagatePipeChange(pumpPos);
        scene.Idle(30);

        for (int i = 0; i < 8; i++)
        {
            scene.Fluids.Drain(ct2, 1000);
            scene.Fluids.Fill(st, chocolate, 1000);
            scene.Idle(2);
        }
        for (int i = 0; i < 16; i++)
        {
            scene.Fluids.Drain(ct1, 1000);
            scene.Fluids.Fill(st, chocolate, 1000);
            scene.Idle(2);
        }

        scene.Fluids.Drain(new BlockPos(2, 2, 3), 8000);
        scene.Idle(50);

        scene.Overlay.ShowText(120)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(psi2))
            .Text();
        scene.World.ModifyBlockEntityTag(both, nbt => nbt.PutFloat("Timer", 2));

        scene.Idle(15);
        scene.Machines.RotateBearing(bearing, 270, 120);
        scene.World.RotateSection(contraption, 0, 270, 0, 120);
        scene.Idle(100);
        scene.MarkAsFinished();
    }
}

using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes;

internal static class PistonScenes
{
    internal static void Movement(SceneBuilder scene)
    {
        scene.Title("mechanical_piston");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0).Add(scene.Select.Position(0, 1, 2)), Direction.UP);

        Selection kinetics = scene.Select.FromTo(3, 1, 3, 3, 1, 2);
        var piston = new BlockPos(3, 1, 2);
        var leverPos = new BlockPos(3, 2, 4);
        var shaft = new BlockPos(3, 1, 3);

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 3, 3, 2, 5), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(piston), Direction.Down);
        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.Position(3, 1, 1), Direction.Down);
        scene.World.MoveSection(contraption, Points.At(0, 0, 1), 0);
        scene.Idle(20);
        scene.World.ShowSectionAndMerge(scene.Select.Position(piston.North().East()), Direction.Down, contraption);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(piston.North().East(2)), Direction.Down, contraption);
        scene.World.ShowSectionAndMerge(scene.Select.Position(piston.North().West()), Direction.Down, contraption);
        scene.Idle(15);

        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.Below()));
        scene.World.ModifyKineticSpeed(kinetics, f => -f);
        scene.Effects.RotationDirectionIndicator(shaft);
        scene.World.MoveSection(contraption, Points.At(-2, 0, 0), 40);
        scene.Overlay.ShowText(55)
            .PointAt(Points.TopOf(piston))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(65);

        scene.Overlay.ShowText(45)
            .PointAt(Points.BlockSurface(shaft, Direction.South))
            .PlaceNearTarget()
            .Text();
        scene.World.SetBlock(new BlockPos(2, 1, 1), Named.VanillaBlock("air"), false);
        scene.World.SetBlock(new BlockPos(0, 1, 2), Named.VanillaBlock("oak_planks"), false);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.Below()));
        scene.World.ModifyKineticSpeed(kinetics, f => -f);
        scene.Effects.RotationDirectionIndicator(shaft);
        scene.World.MoveSection(contraption, Points.At(2, 0, 0), 40);
        scene.Idle(60);

        scene.Overlay.ShowControls(Points.BlockSurface(piston, Direction.West), PointFrom.Down, 30)
            .RightClick()
            .WithItem(Named.VanillaItem("slime_ball"));
        scene.Idle(7);
        scene.World.ModifyBlock(piston.North(), s => s.With("type", "sticky"), false);
        scene.Effects.SuperGlue(piston, Direction.West, true);

        scene.Idle(33);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.Below()));
        scene.World.ModifyKineticSpeed(kinetics, f => -f);
        scene.Effects.RotationDirectionIndicator(shaft);
        scene.World.MoveSection(contraption, Points.At(-2, 0, 0), 40);

        scene.Idle(25);
        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(piston))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(20);
        scene.World.SetBlock(new BlockPos(2, 1, 1), Named.VanillaBlock("oak_planks"), false);
        scene.World.SetBlock(new BlockPos(0, 1, 2), Named.VanillaBlock("air"), false);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.Below()));
        scene.World.ModifyKineticSpeed(kinetics, f => -f);
        scene.Effects.RotationDirectionIndicator(shaft);
        scene.World.MoveSection(contraption, Points.At(2, 0, 0), 40);

        scene.Idle(50);
        scene.World.SetBlock(new BlockPos(2, 1, 1), Named.VanillaBlock("air"), false);

        scene.World.ReplaceBlocks(scene.Select.FromTo(2, 3, 2, 2, 2, 0), Named.VanillaBlock("oak_planks"), false);
        scene.Overlay.ShowOutline(Palette.Green, "glue",
            scene.Select.FromTo(2, 2, 3, 2, 1,
            3).Add(scene.Select.FromTo(2, 1, 3, 2, 1, 1)).Add(scene.Select.Position(1, 1, 1)), 40);
        scene.Overlay.ShowControls(Points.CenterOf(new BlockPos(2, 2, 0)), PointFrom.Right, 40)
            .WithItem(Named.Item("super_glue"));

        SectionElement chassis = scene.World.ShowIndependentSection(scene.Select.FromTo(2, 2, 0, 2, 3, 2),
            Direction.Down);
        scene.World.MoveSection(chassis, Points.At(0, -1, 1), 0);
        scene.AddKeyframe();
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(1, 2, 0), Direction.East, chassis);
        scene.Idle(15);
        scene.Effects.SuperGlue(piston.West().North(), Direction.West, true);
        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(piston.West()))
            .PlaceNearTarget()
            .SharedText("movement_anchors");

        scene.Idle(90);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.Below()));
        scene.World.ModifyKineticSpeed(kinetics, f => -f);
        scene.Effects.RotationDirectionIndicator(shaft);
        scene.World.MoveSection(contraption, Points.At(-2, 0, 0), 40);
        scene.World.MoveSection(chassis, Points.At(-2, 0, 0), 40);
    }

    internal static void Poles(SceneBuilder scene)
    {
        scene.Title("piston_pole");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);

        Selection kinetics = scene.Select.FromTo(3, 1, 3, 3, 1, 2);
        var piston = new BlockPos(3, 1, 2);

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 3, 3, 2, 5), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(piston), Direction.Down);
        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.Position(3, 1, 1), Direction.Down);
        scene.World.MoveSection(contraption, Points.At(0, 0, 1), 0);
        scene.Idle(20);

        var leverPos = new BlockPos(3, 2, 4);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.Below()));
        scene.World.SetKineticSpeed(kinetics, 16);
        scene.Idle(10);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(piston), 50)
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(60);

        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.Below()));
        scene.World.SetKineticSpeed(kinetics, 0);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(piston.North().East()), Direction.Down, contraption);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(piston.North().East(2)), Direction.Down, contraption);
        scene.Idle(10);

        scene.Overlay.ShowOutline(Palette.Red, new object(), scene.Select.FromTo(piston.East(), piston.East(2)), 100);
        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(piston.West(), piston.West(2)), 100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .ColorCode(Palette.Green);
        scene.Idle(110);

        scene.World.ShowSectionAndMerge(scene.Select.Position(piston.North().West()), Direction.East, contraption);
        scene.Idle(10);
        ParrotElement birb = scene.Special.CreateBirb(Points.TopOf(piston.West()), ParrotPose.FaceCursor);
        scene.Idle(15);

        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.Below()));
        scene.World.SetKineticSpeed(kinetics, 16);
        scene.World.MoveSection(contraption, Points.At(-2, 0, 0), 40);
        scene.Special.MoveParrot(birb, Points.At(-2, 0, 0), 40);
    }

    internal static void MovementModes(SceneBuilder scene)
    {
        scene.Title("mechanical_piston_modes");
        scene.ConfigureBasePlate(0, 0, 5);
        Selection rose = scene.Select.FromTo(0, 2, 2, 0, 1, 2);
        scene.World.ShowSection(scene.Select.Layer(0).Add(rose), Direction.UP);

        Selection kinetics = scene.Select.FromTo(3, 1, 3, 3, 1, 2);
        var piston = new BlockPos(3, 1, 2);
        var leverPos = new BlockPos(3, 2, 4);
        var shaft = new BlockPos(3, 1, 3);

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 3, 3, 2, 5), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(piston), Direction.Down);
        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.Position(3, 1, 1), Direction.Down);
        scene.World.MoveSection(contraption, Points.At(0, 0, 1), 0);
        scene.Idle(20);
        scene.World.ShowSectionAndMerge(scene.Select.Position(piston.North().East()), Direction.Down, contraption);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(piston.North().East(2)), Direction.Down, contraption);
        scene.World.ShowSectionAndMerge(scene.Select.Position(piston.North().West()), Direction.Down, contraption);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(piston.North().West().Above()), Direction.Down,
            contraption);
        scene.Idle(15);
        scene.Effects.SuperGlue(piston.West(), Direction.UP, true);
        scene.Idle(10);

        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.Below()));
        scene.World.ModifyKineticSpeed(kinetics, f => -f);
        scene.Effects.RotationDirectionIndicator(shaft);
        scene.World.MoveSection(contraption, Points.At(-2, 0, 0), 40);
        scene.Idle(40);

        scene.World.DestroyBlock(new BlockPos(0, 1, 2));
        scene.World.DestroyBlock(new BlockPos(0, 2, 2));
        scene.Idle(10);
        scene.Overlay.ShowOutlineWithText(rose, 70)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Red);
        scene.Idle(80);

        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.Below()));
        scene.World.ModifyKineticSpeed(kinetics, f => -f);
        scene.Effects.RotationDirectionIndicator(shaft);
        scene.World.MoveSection(contraption, Points.At(2, 0, 0), 40);
        scene.World.HideSection(rose, Direction.UP);
        scene.Idle(50);

        scene.World.SetBlock(new BlockPos(0, 1, 2), Named.VanillaBlock("rose_bush"), false);
        scene.World.SetBlock(new BlockPos(0, 2, 2), Named.VanillaBlock("rose_bush").With("half", "upper"), false);
        scene.World.ShowIndependentSection(rose, Direction.Down);
        Vector3d filter = Points.TopOf(piston) + Points.At(0.125, 0, 0);
        scene.Overlay.ShowFilterSlotInput(filter, Direction.UP, 60);
        scene.Overlay.ShowControls(filter + Points.At(0, 0.125, 0), PointFrom.Down, 60).RightClick();
        scene.Overlay.ShowText(70)
            .PointAt(filter + Points.At(-0.125, 0, 0))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .SharedText("behaviour_modify_value_panel");
        scene.Idle(80);

        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.Below()));
        scene.World.ModifyKineticSpeed(kinetics, f => -f);
        scene.Effects.RotationDirectionIndicator(shaft);
        scene.World.MoveSection(contraption, Points.At(-2, 0, 0), 40);
        scene.Idle(50);
        scene.Overlay.ShowText(120)
            .ColorCode(Palette.Green)
            .PointAt(Points.BlockSurface(new BlockPos(0, 1, 2), Direction.West))
            .PlaceNearTarget()
            .Text();
    }
}

using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes;

internal static class PulleyScenes
{
    internal static void Movement(SceneBuilder scene)
    {
        scene.Title("rope_pulley");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ScaleSceneView(0.95f);
        scene.SetSceneOffsetY(-1);

        Selection reversable = scene.Select.FromTo(2, 3, 4, 2, 4, 2);
        var leverPos = new BlockPos(1, 2, 4);
        var pulleyPos = new BlockPos(2, 4, 2);
        Selection redstoneStuff = scene.Select.FromTo(leverPos, leverPos.East());

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        SectionElement plank = scene.World.ShowIndependentSection(scene.Select.Position(2, 1, 2), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(1, 4, 3, 2, 1, 4), Direction.Down);
        scene.Idle(10);

        scene.World.ShowSection(scene.Select.Position(pulleyPos), Direction.South);
        scene.Idle(20);

        scene.World.ToggleRedstonePower(redstoneStuff);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ModifyKineticSpeed(reversable, f => -f);
        scene.Effects.RotationDirectionIndicator(pulleyPos.South());
        scene.Machines.MovePulley(pulleyPos, 2, 40);

        scene.Idle(45);
        scene.Overlay.ShowText(60)
            .PointAt(Points.BlockSurface(pulleyPos, Direction.West))
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget();
        scene.Idle(70);

        scene.World.ToggleRedstonePower(redstoneStuff);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ModifyKineticSpeed(reversable, f => -f);
        scene.Effects.RotationDirectionIndicator(pulleyPos.South());
        scene.Machines.MovePulley(pulleyPos, -2, 40);
        scene.World.MoveSection(plank, Points.At(0, 2, 0), 40);
        scene.Idle(60);

        scene.Overlay.ShowText(60)
            .PointAt(Points.BlockSurface(pulleyPos, Direction.South))
            .Text()
            .PlaceNearTarget();

        scene.World.ToggleRedstonePower(redstoneStuff);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ModifyKineticSpeed(reversable, f => -f);
        scene.Effects.RotationDirectionIndicator(pulleyPos.South());
        scene.Machines.MovePulley(pulleyPos, 2, 40);
        scene.World.MoveSection(plank, Points.At(0, -2, 0), 40);
        scene.Idle(50);

        scene.World.HideIndependentSection(plank, Direction.North);
        scene.Idle(15);
        SectionElement chassis = scene.World.ShowIndependentSection(scene.Select.FromTo(2, 1, 1, 0, 2, 1),
            Direction.South);
        scene.World.MoveSection(chassis, Points.At(1, 0, 1), 0);
        scene.World.ReplaceBlocks(scene.Select.FromTo(0, 2, 1, 2, 1, 1), Named.VanillaBlock("oak_planks"), false);

        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(2, 1, 0), Direction.South, chassis);
        scene.Overlay.ShowOutline(Palette.Green, "glue",
            scene.Select.Position(3, 1,
            1).Add(scene.Select.FromTo(1, 1, 2, 3, 1, 2)).Add(scene.Select.Position(1, 2, 2)), 40);
        scene.Overlay.ShowControls(Points.CenterOf(new BlockPos(2, 2, 0)), PointFrom.Right, 40)
            .WithItem(Named.Item("super_glue"));
        scene.Idle(15);
        scene.Effects.SuperGlue(new BlockPos(3, 1, 1), Direction.South, true);
        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 2), Direction.North))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .SharedText("movement_anchors");
        scene.Idle(90);

        scene.World.ToggleRedstonePower(redstoneStuff);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ModifyKineticSpeed(reversable, f => -f);
        scene.Effects.RotationDirectionIndicator(pulleyPos.South());
        scene.Machines.MovePulley(pulleyPos, -2, 40);
        scene.World.MoveSection(chassis, Points.At(0, 2, 0), 40);
        scene.Idle(50);

        scene.World.ToggleRedstonePower(redstoneStuff);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ModifyKineticSpeed(reversable, f => -f);
        scene.Effects.RotationDirectionIndicator(pulleyPos.South());
        scene.Machines.MovePulley(pulleyPos, 2, 40);
        scene.World.MoveSection(chassis, Points.At(0, -2, 0), 40);
        scene.Idle(50);
    }

    internal static void MovementModes(SceneBuilder scene)
    {
        scene.Title("rope_pulley_modes");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ScaleSceneView(0.95f);
        scene.SetSceneOffsetY(-1);

        Selection reversable = scene.Select.FromTo(2, 3, 4, 2, 4, 2);
        var leverPos = new BlockPos(1, 2, 4);
        var pulleyPos = new BlockPos(2, 4, 2);
        Selection redstoneStuff = scene.Select.FromTo(leverPos, leverPos.East());
        var flowerPos = new BlockPos(2, 1, 2);

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.World.ShowSection(scene.Select.Position(flowerPos), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(1, 4, 3, 2, 1, 4), Direction.Down);
        scene.Idle(10);

        scene.World.ShowSection(scene.Select.Position(pulleyPos), Direction.South);
        SectionElement glass = scene.World.ShowIndependentSection(scene.Select.Position(pulleyPos.Below()),
            Direction.UP);
        scene.Idle(20);

        scene.World.ToggleRedstonePower(redstoneStuff);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ModifyKineticSpeed(reversable, f => -f);
        scene.Effects.RotationDirectionIndicator(pulleyPos.South());
        scene.Machines.MovePulley(pulleyPos, 2, 40);
        scene.World.MoveSection(glass, Points.At(0, -2, 0), 40);
        scene.Idle(40);

        scene.World.DestroyBlock(flowerPos);
        scene.Idle(10);
        scene.Overlay.ShowOutlineWithText(scene.Select.Position(flowerPos), 70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .ColorCode(Palette.Red);
        scene.Idle(80);

        scene.World.ToggleRedstonePower(redstoneStuff);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ModifyKineticSpeed(reversable, f => -f);
        scene.Effects.RotationDirectionIndicator(pulleyPos.South());
        scene.Machines.MovePulley(pulleyPos, -2, 40);
        scene.World.MoveSection(glass, Points.At(0, 2, 0), 40);
        scene.World.HideSection(scene.Select.Position(flowerPos), Direction.Down);
        scene.Idle(40);

        scene.World.SetBlock(flowerPos, Named.VanillaBlock("blue_orchid"), false);
        scene.World.ShowSection(scene.Select.Position(flowerPos), Direction.Down);
        scene.Overlay.ShowCenteredScrollInput(pulleyPos, Direction.UP, 60);
        scene.Overlay.ShowControls(Points.TopOf(pulleyPos), PointFrom.Down, 60).RightClick();
        scene.Overlay.ShowText(70)
            .PointAt(Points.TopOf(pulleyPos))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .SharedText("behaviour_modify_value_panel");
        scene.Idle(80);

        scene.World.ToggleRedstonePower(redstoneStuff);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ModifyKineticSpeed(reversable, f => -f);
        scene.Effects.RotationDirectionIndicator(pulleyPos.South());
        scene.Machines.MovePulley(pulleyPos, 2, 40);
        scene.World.MoveSection(glass, Points.At(0, -2, 0), 40);
        scene.Idle(50);
        scene.Overlay.ShowText(120)
            .ColorCode(Palette.Green)
            .PointAt(Points.BlockSurface(flowerPos, Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(90);
    }

    internal static void Attachment(SceneBuilder scene)
    {
        scene.Title("rope_pulley_attachment");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ScaleSceneView(0.95f);
        scene.SetSceneOffsetY(-1);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        Selection kinetics = scene.Select.FromTo(4, 3, 2, 4, 1, 5);
        Selection largeCog = scene.Select.Position(3, 0, 5);

        scene.World.ShowSection(kinetics, Direction.Down);
        SectionElement poles = scene.World.ShowIndependentSection(scene.Select.FromTo(4, 4, 2, 6, 4, 2),
            Direction.Down);
        scene.World.MoveSection(poles, Points.At(0, -1, 0), 0);
        scene.Idle(10);

        var pulleyPos = new BlockPos(3, 3, 2);
        SectionElement pulley = scene.World.ShowIndependentSection(scene.Select.Position(pulleyPos), Direction.East);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(3, 1, 1, 3, 1, 2).Add(scene.Select.Position(3, 2, 1)),
            Direction.South, pulley);

        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .PointAt(Points.BlockSurface(pulleyPos, Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(60);

        scene.World.SetKineticSpeed(largeCog, -16);
        scene.World.SetKineticSpeed(kinetics, 32);
        scene.Effects.RotationDirectionIndicator(new BlockPos(4, 1, 5));
        scene.World.MoveSection(poles, Points.At(-2, 0, 0), 40);
        scene.World.MoveSection(pulley, Points.At(-2, 0, 0), 40);
        scene.Idle(40);

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(1, 1, 1, 1, 1, 2), 50)
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(60);
        scene.Overlay.ShowText(80)
            .ColorCode(Palette.Red)
            .PointAt(Points.TopOf(pulleyPos.West(2)))
            .PlaceNearTarget()
            .Text();
        scene.Idle(50);
    }

    internal static void MultiRope(SceneBuilder scene)
    {
        scene.Title("rope_pulley_multi_rope");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.SetSceneOffsetY(-1);
        scene.ScaleSceneView(0.95f);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        Selection contraption = scene.Select.FromTo(3, 1, 1, 1, 1, 3);
        var crankPos = new BlockPos(3, 4, 0);
        var pulley1 = new BlockPos(3, 4, 1);
        var pulley2 = new BlockPos(3, 4, 3);
        var pulley3 = new BlockPos(1, 4, 3);
        Selection kinetics = scene.Select.FromTo(3, 4, 0, 3, 4, 1);

        SectionElement planksLink = scene.World.ShowIndependentSection(contraption, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(pulley1), Direction.Down);
        scene.Idle(4);
        scene.World.ShowSection(scene.Select.Position(pulley2), Direction.Down);
        scene.Idle(4);
        scene.World.ShowSection(scene.Select.Position(pulley3), Direction.Down);
        scene.Idle(4);
        scene.World.ShowSection(scene.Select.Position(crankPos), Direction.South);
        scene.Idle(15);

        scene.World.SetKineticSpeed(kinetics, 32);
        scene.Machines.MovePulley(pulley1, 2, 20);
        scene.Idle(20);

        scene.World.SetKineticSpeed(kinetics, 0);
        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(new BlockPos(3, 1, 1)))
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.Machines.MovePulley(pulley2, 2, 0);
        scene.Machines.MovePulley(pulley3, 2, 0);
        scene.Idle(1);
        scene.World.SetKineticSpeed(kinetics, -32);
        scene.Machines.MovePulley(pulley1, -2, 20);
        scene.Machines.MovePulley(pulley2, -2, 20);
        scene.Machines.MovePulley(pulley3, -2, 20);
        scene.World.MoveSection(planksLink, Points.At(0, 2, 0), 20);
        scene.Idle(20);
        scene.World.SetKineticSpeed(kinetics, 0);

        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(new BlockPos(1, 4, 3), Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(60);

        scene.World.SetKineticSpeed(kinetics, 32);
        scene.Machines.MovePulley(pulley1, 2, 20);
        scene.Machines.MovePulley(pulley2, 2, 20);
        scene.Machines.MovePulley(pulley3, 2, 20);
        scene.World.MoveSection(planksLink, Points.At(0, -2, 0), 20);
        scene.Idle(20);
        scene.World.SetKineticSpeed(kinetics, 0);

        scene.Idle(20);
        scene.World.SetKineticSpeed(kinetics, 32);
        scene.Machines.MovePulley(pulley1, -2, 20);
        scene.Machines.MovePulley(pulley2, -2, 20);
        scene.Machines.MovePulley(pulley3, -2, 20);
        scene.World.MoveSection(planksLink, Points.At(0, 2, 0), 20);
        scene.Idle(20);
        scene.World.SetKineticSpeed(kinetics, 0);

        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(new BlockPos(1, 4, 3), Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(60);

        scene.World.SetKineticSpeed(kinetics, 32);
        scene.Machines.MovePulley(pulley1, 2, 20);
        scene.Machines.MovePulley(pulley2, 2, 20);
        scene.Machines.MovePulley(pulley3, 2, 20);
        scene.World.MoveSection(planksLink, Points.At(0, -2, 0), 20);
        scene.Idle(20);
        scene.World.SetKineticSpeed(kinetics, 0);
    }
}

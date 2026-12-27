using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes;

internal static class BearingScenes
{
    internal static void WindmillsAsSource(SceneBuilder scene)
    {
        scene.Title("windmill_source");
        scene.ConfigureBasePlate(1, 1, 5);
        scene.SetSceneOffsetY(-1);
        scene.ScaleSceneView(0.9f);

        scene.World.ShowSection(scene.Select.FromTo(1, 0, 1, 5, 0, 5), Direction.UP);
        scene.World.SetBlock(new BlockPos(2, -1, 0), Named.Block("white_sail").With("facing", "north"), false);
        scene.Idle(5);
        Selection kinetics = scene.Select.FromTo(3, 1, 1, 4, 1, 4);
        Selection largeCog = scene.Select.Position(3, 2, 2);
        var windmill = new BlockPos(3, 2, 1);
        scene.World.ShowSection(kinetics.Add(largeCog), Direction.Down);
        scene.Idle(10);

        scene.World.ShowSection(scene.Select.Position(windmill), Direction.Down);
        scene.Idle(10);

        BlockPos anchorPos = windmill.North();
        scene.Overlay.ShowOutlineWithText(scene.Select.Position(anchorPos), 60)
            .ColorCode(Palette.Green)
            .PointAt(Points.BlockSurface(windmill, Direction.West))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(50);

        SectionElement structure = scene.World.ShowIndependentSection(scene.Select.Position(anchorPos),
            Direction.South);
        scene.Idle(10);
        foreach (Direction d in Direction.Values)
            if (d.Axis != DirectionAxis.Z)
            scene.World.ShowSectionAndMerge(scene.Select.FromTo(anchorPos.Relative(d, 1), anchorPos.Relative(d, 2)),
                d.GetOpposite(), structure);
        scene.Idle(10);

        scene.World.ShowSectionAndMerge(scene.Select.FromTo(anchorPos.Above().East(), anchorPos.Above(3).East()),
            Direction.West, structure);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(anchorPos.Below().West(), anchorPos.Below(3).West()),
            Direction.East, structure);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(anchorPos.East().Below(), anchorPos.East(3).Below()),
            Direction.UP, structure);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(anchorPos.West().Above(), anchorPos.West(3).Above()),
            Direction.Down, structure);

        scene.Idle(5);
        foreach (Direction d in Direction.Values)
            if (d.Axis != DirectionAxis.Z)
            scene.Effects.SuperGlue(anchorPos.Relative(d, 1), d.GetOpposite(), false);
        scene.Idle(10);

        var bb1 = SceneBox.Of(new BlockPos(5, 2, 0));
        var bb2 = SceneBox.Of(new BlockPos(3, 4, 0));
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb1, bb1, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb1, bb1.ExpandTowards(-4, 0, 0), 75);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb2, bb2, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb2, bb2.ExpandTowards(0, -4, 0), 80);
        scene.Idle(10);
        scene.Overlay.ShowControls(Points.CenterOf(new BlockPos(5, 2, 0)), PointFrom.Right, 40)
            .WithItem(Named.Item("super_glue"));

        scene.Idle(15);
        scene.Overlay.ShowText(60)
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 0), Direction.North))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.Overlay.ShowText(80)
            .PointAt(Points.CenterOf(1, 3, 0))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.RotateCameraY(-90);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.TopOf(windmill) - Points.At(0.5, 0, 0), PointFrom.Down, 60).RightClick();
        scene.Idle(7);
        scene.Machines.RotateBearing(windmill, 360, 200);
        scene.World.RotateSection(structure, 0, 0, 360, 200);
        scene.World.SetKineticSpeed(largeCog, 4);
        scene.World.SetKineticSpeed(kinetics, -8);
        scene.Effects.RotationDirectionIndicator(windmill.South());
        var gaugePos = new BlockPos(4, 1, 4);
        scene.Effects.IndicateSuccess(gaugePos);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(windmill) - Points.At(0.5, 0, 0))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(70);

        scene.Overlay.ShowText(60)
            .PointAt(Points.BlockSurface(gaugePos, Direction.West))
            .ColorCode(Palette.Slow)
            .PlaceNearTarget()
            .Text();
        scene.Idle(90);

        Vector3d surface = Points.BlockSurface(windmill, Direction.West) + Points.At(0, 0, 2 / 16.0f);
        scene.Overlay.ShowControls(surface, PointFrom.Down, 60).RightClick();
        scene.Overlay.ShowFilterSlotInput(surface, Direction.West, 50);
        scene.Overlay.ShowText(60)
            .PointAt(surface)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(36);

        scene.Machines.RotateBearing(windmill, -90 - 45, 75);
        scene.World.RotateSection(structure, 0, 0, -90 - 45, 75);
        scene.World.ModifyKineticSpeed(largeCog, f => -f);
        scene.World.ModifyKineticSpeed(kinetics, f => -f);
        scene.Effects.RotationDirectionIndicator(windmill.South());
        scene.Idle(69);

        scene.Overlay.ShowControls(Points.TopOf(windmill) - Points.At(0.5, 0, 0), PointFrom.Down, 60).RightClick();
        scene.Idle(7);
        scene.Machines.RotateBearing(windmill, -45, 0);
        scene.World.RotateSection(structure, 0, 0, -45, 0);
        scene.World.SetKineticSpeed(largeCog, 0);
        scene.World.SetKineticSpeed(kinetics, 0);
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(windmill) - Points.At(0.5, 0, 0))
            .PlaceNearTarget()
            .Text();
        scene.Idle(30);
    }

    internal static void WindmillsAnyStructure(SceneBuilder scene)
    {
        scene.Title("windmill_structure");
        scene.ConfigureBasePlate(1, 1, 5);
        scene.SetSceneOffsetY(-1);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        var bearingPos = new BlockPos(3, 1, 3);
        scene.World.ShowSection(scene.Select.Position(bearingPos), Direction.Down);
        scene.Idle(10);
        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.Position(bearingPos.Above()),
            Direction.Down);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(3, 2, 2, 3, 3, 1), Direction.South, contraption);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(3, 2, 4, 3, 3, 5), Direction.North, contraption);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(3, 1, 5), Direction.North, contraption);
        scene.World.ShowSectionAndMerge(scene.Select.Position(3, 4, 2), Direction.Down, contraption);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(2, 1, 5), Direction.East, contraption);
        scene.World.ShowSectionAndMerge(scene.Select.Position(3, 3, 3), Direction.Down, contraption);
        scene.Idle(5);
        scene.Effects.SuperGlue(bearingPos.Above(), Direction.South, true);
        scene.Effects.SuperGlue(bearingPos.Above(), Direction.North, true);
        scene.Idle(5);
        scene.Effects.SuperGlue(new BlockPos(3, 1, 5), Direction.UP, true);
        scene.Idle(5);
        scene.Effects.SuperGlue(new BlockPos(3, 3, 3), Direction.Down, true);
        scene.Idle(10);

        scene.Overlay.ShowOutline(Palette.Blue, bearingPos, scene.Select.FromTo(3, 2, 1, 3, 3, 2), 80);
        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(3, 2, 4, 3, 3, 5), 80)
            .ColorCode(Palette.Blue)
            .AttachKeyFrame()
            .Text();

        scene.Idle(90);
        scene.Overlay.ShowControls(Points.BlockSurface(bearingPos, Direction.West), PointFrom.Left, 40).RightClick();
        scene.Idle(7);
        scene.MarkAsFinished();
        scene.Machines.RotateBearing(bearingPos, -720, 400);
        scene.World.RotateSection(contraption, 0, -720, 0, 400);
        scene.Machines.Roll(new BlockPos(2, 1, 5), -150);
        scene.Idle(400);
        scene.Machines.Roll(new BlockPos(2, 1, 5), 0);
    }

    internal static void MechanicalBearing(SceneBuilder scene)
    {
        scene.Title("mechanical_bearing");
        scene.ConfigureBasePlate(1, 1, 5);
        scene.SetSceneOffsetY(-1);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Layer(1), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Layer(2), Direction.Down);
        scene.Idle(10);

        Selection cog1 = scene.Select.Position(6, 0, 4);
        Selection cog2 = scene.Select.Position(5, 1, 4);
        Selection cog3 = scene.Select.Position(4, 1, 3);
        Selection cog4 = scene.Select.Position(3, 1, 3);
        Selection all = cog1.Add(cog2).Add(cog3).Add(cog4);

        var bearingPos = new BlockPos(3, 2, 3);
        scene.Overlay.ShowOutlineWithText(scene.Select.Position(bearingPos.Above()), 60)
            .ColorCode(Palette.Green)
            .PointAt(Points.BlockSurface(bearingPos, Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(50);

        SectionElement plank =
            scene.World.ShowIndependentSection(scene.Select.Position(bearingPos.Above().East().North()),
            Direction.Down);
        scene.World.MoveSection(plank, Points.At(-1, 0, 1), 0);
        scene.Idle(20);

        scene.World.SetKineticSpeed(cog1, -8);
        scene.World.SetKineticSpeed(cog2, 8);
        scene.World.SetKineticSpeed(cog3, -16);
        scene.World.SetKineticSpeed(cog4, 16);
        scene.Effects.RotationSpeedIndicator(bearingPos.Below());
        scene.Machines.RotateBearing(bearingPos, 360, 37 * 2);
        scene.World.RotateSection(plank, 0, 360, 0, 37 * 2);

        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(bearingPos.Above()))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(37 * 2);
        scene.World.SetKineticSpeed(all, 0);
        scene.Idle(20);

        scene.World.HideIndependentSection(plank, Direction.UP);
        scene.Idle(15);
        Selection plank2 = scene.Select.Position(4, 3, 2);
        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.LayersFrom(3).Subtract(plank2),
            Direction.Down);
        scene.World.ReplaceBlocks(scene.Select.FromTo(2, 4, 3, 4, 3, 3), Named.VanillaBlock("oak_planks"), false);
        scene.Idle(10);

        scene.Overlay.ShowOutline(Palette.Green, "glue",
            scene.Select.Position(2, 4,
            3).Add(scene.Select.FromTo(4, 3, 3, 2, 3, 3)).Add(scene.Select.Position(4, 3, 2)), 40);
        scene.Overlay.ShowControls(Points.CenterOf(new BlockPos(4, 3, 3)), PointFrom.Right, 40)
            .WithItem(Named.Item("super_glue"));

        scene.Idle(10);
        scene.World.ShowSectionAndMerge(plank2, Direction.South, contraption);
        scene.Idle(15);
        scene.Effects.SuperGlue(new BlockPos(4, 3, 2), Direction.South, true);
        scene.Overlay.ShowText(120)
            .PointAt(Points.TopOf(bearingPos.Above()))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .SharedText("movement_anchors");
        scene.Idle(25);

        scene.World.ConfigureCenterOfRotation(contraption, Points.TopOf(bearingPos));
        scene.World.SetKineticSpeed(cog1, -8);
        scene.World.SetKineticSpeed(cog2, 8);
        scene.World.SetKineticSpeed(cog3, -16);
        scene.World.SetKineticSpeed(cog4, 16);
        scene.Effects.RotationSpeedIndicator(bearingPos.Below());
        scene.Machines.RotateBearing(bearingPos, 360 * 2, 37 * 4);
        scene.World.RotateSection(contraption, 0, 360 * 2, 0, 37 * 4);

        scene.Idle(37 * 4);
        scene.World.SetKineticSpeed(all, 0);
    }

    internal static void BearingModes(SceneBuilder scene)
    {
        scene.Title("bearing_modes");
        scene.ConfigureBasePlate(1, 1, 6);
        scene.SetSceneOffsetY(-1);

        Selection sideCog = scene.Select.Position(new BlockPos(7, 0, 3));
        Selection cogColumn = scene.Select.FromTo(6, 1, 3, 6, 4, 3);
        Selection cogAndClutch = scene.Select.FromTo(5, 3, 1, 5, 4, 2);
        var leverPos = new BlockPos(5, 3, 1);

        scene.World.SetKineticSpeed(sideCog, 4);
        scene.World.SetKineticSpeed(cogColumn, -4);
        scene.World.SetKineticSpeed(cogAndClutch, 8);
        scene.World.ToggleRedstonePower(cogAndClutch);

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(cogColumn, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(cogAndClutch, Direction.Down);
        scene.Idle(10);

        var bearingPos = new BlockPos(5, 2, 2);
        scene.World.ShowSection(scene.Select.Position(bearingPos), Direction.UP);
        scene.Idle(10);

        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.FromTo(5, 1, 2, 2, 1, 2),
            Direction.East);
        scene.World.ConfigureCenterOfRotation(contraption, Points.CenterOf(bearingPos));
        scene.Idle(20);

        scene.World.ToggleRedstonePower(cogAndClutch);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.RotateSection(contraption, 0, 55, 0, 23);
        scene.Machines.RotateBearing(bearingPos, 55, 23);
        scene.Idle(24);

        scene.World.ToggleRedstonePower(cogAndClutch);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.RotateSection(contraption, 0, 35, 0, 0);
        scene.Machines.RotateBearing(bearingPos, 35, 0);

        Vector3d target = Points.TopOf(bearingPos.Below());
        scene.Overlay.ShowLine(Palette.Red, target + Points.At(-2.5, 0, 3.5), target, 50);
        scene.Overlay.ShowLine(Palette.Green, target + Points.At(0, 0, 4.5), target, 50);

        scene.Idle(50);

        scene.Overlay.ShowText(100)
            .PointAt(Points.TopOf(new BlockPos(5, 0, 4)))
            .PlaceNearTarget()
            .ColorCode(Palette.Red)
            .AttachKeyFrame()
            .Text();
        scene.Idle(110);

        Vector3d blockSurface = Points.BlockSurface(bearingPos, Direction.North) + Points.At(0, 2 / 16.0f, 0);
        scene.Overlay.ShowFilterSlotInput(blockSurface, Direction.North, 60);
        scene.Overlay.ShowControls(blockSurface, PointFrom.Down, 60).RightClick();
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .PointAt(blockSurface)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .SharedText("behaviour_modify_value_panel");
        scene.Idle(70);

        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);
        scene.World.ToggleRedstonePower(cogAndClutch);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.RotateSection(contraption, 0, -55, 0, 23);
        scene.Machines.RotateBearing(bearingPos, -55, 23);
        scene.Idle(24);

        scene.World.ToggleRedstonePower(cogAndClutch);
        scene.Effects.IndicateRedstone(leverPos);
        scene.Idle(40);

        scene.Overlay.ShowText(120)
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 3), Direction.UP))
            .Text();
        scene.Idle(90);
    }

    internal static void StabilizedBearings(SceneBuilder scene)
    {
        scene.Title("stabilized_bearings");
        scene.ConfigureBasePlate(1, 1, 5);
        scene.SetSceneOffsetY(-1);

        Selection beltAndBearing = scene.Select.FromTo(3, 3, 4, 3, 1, 6);
        Selection largeCog = scene.Select.Position(2, 0, 6);
        var parentBearingPos = new BlockPos(3, 3, 4);
        var bearingPos = new BlockPos(3, 4, 2);

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(beltAndBearing, Direction.Down);
        scene.Idle(10);

        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.FromTo(3, 3, 3, 3, 4, 3),
            Direction.South);
        scene.World.ConfigureCenterOfRotation(contraption, Points.CenterOf(parentBearingPos));
        scene.Idle(20);
        scene.World.GlueBlockOnto(bearingPos, Direction.South, contraption);

        scene.Idle(15);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(bearingPos), 60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(70);

        scene.World.SetKineticSpeed(largeCog, -8);
        scene.World.SetKineticSpeed(beltAndBearing, 16);
        scene.Machines.RotateBearing(parentBearingPos, 360, 74);
        scene.World.RotateSection(contraption, 0, 0, 360, 74);
        scene.Machines.RotateBearing(bearingPos, -360, 74);
        scene.Idle(74);

        scene.World.SetKineticSpeed(largeCog, 0);
        scene.World.SetKineticSpeed(beltAndBearing, 0);
        scene.Overlay.ShowText(60)
            .Text()
            .PointAt(Points.BlockSurface(bearingPos, Direction.North))
            .PlaceNearTarget();
        scene.Idle(70);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(bearingPos.North()), 60)
            .ColorCode(Palette.Green)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(70);

        SectionElement subContraption = scene.World.ShowIndependentSection(scene.Select.FromTo(4, 4, 1, 2, 4, 1),
            Direction.South);
        scene.World.ConfigureCenterOfRotation(subContraption, Points.CenterOf(parentBearingPos));
        scene.World.ConfigureStabilization(subContraption, Points.CenterOf(bearingPos));
        scene.Idle(20);

        scene.Overlay.ShowText(80).Text();

        scene.World.SetKineticSpeed(largeCog, -8);
        scene.World.SetKineticSpeed(beltAndBearing, 16);
        scene.Machines.RotateBearing(parentBearingPos, 360 * 2, 74 * 2);
        scene.World.RotateSection(contraption, 0, 0, 360 * 2, 74 * 2);
        scene.Machines.RotateBearing(bearingPos, -360 * 2, 74 * 2);
        scene.World.RotateSection(subContraption, 0, 0, 360 * 2, 74 * 2);

        scene.MarkAsFinished();
        scene.Idle(74 * 2);
        scene.World.SetKineticSpeed(largeCog, 0);
        scene.World.SetKineticSpeed(beltAndBearing, 0);
    }

    internal static void Clockwork(SceneBuilder scene)
    {
        scene.Title("clockwork_bearing");
        scene.ConfigureBasePlate(1, 1, 5);
        scene.SetSceneOffsetY(-1);

        Selection kinetics = scene.Select.FromTo(3, 3, 4, 3, 1, 6);
        Selection largeCog = scene.Select.Position(2, 0, 6);
        var bearingPos = new BlockPos(3, 3, 3);

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(kinetics, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(bearingPos), Direction.Down);
        scene.Idle(10);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(bearingPos.North()), 60)
            .ColorCode(Palette.Green)
            .PointAt(Points.BlockSurface(bearingPos, Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(50);

        SectionElement plank = scene.World.ShowIndependentSection(scene.Select.Position(2, 3, 2), Direction.South);
        scene.World.MoveSection(plank, Points.At(1, 0, 0), 0);
        scene.Idle(20);

        scene.World.RotateSection(plank, 0, 0, 60, 25);
        scene.Machines.RotateBearing(bearingPos, 60, 25);
        scene.World.SetKineticSpeed(kinetics, 8);
        scene.World.SetKineticSpeed(largeCog, -4);

        scene.Idle(25);
        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(bearingPos.North(), Direction.North))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(90);

        scene.Overlay.ShowText(30)
            .PointAt(Points.BlockSurface(bearingPos.North(), Direction.North))
            .PlaceNearTarget()
            .Text();
        scene.World.RotateSection(plank, 0, 0, 30, 12);
        scene.Machines.RotateBearing(bearingPos, 30, 12);
        scene.Idle(42);
        scene.Overlay.ShowText(30)
            .PointAt(Points.BlockSurface(bearingPos.North(), Direction.North))
            .PlaceNearTarget()
            .Text();
        scene.World.RotateSection(plank, 0, 0, 30, 12);
        scene.Machines.RotateBearing(bearingPos, 30, 12);
        scene.Idle(42);

        scene.Overlay.ShowControls(Points.TopOf(bearingPos), PointFrom.Down, 60).RightClick();
        scene.Idle(7);
        scene.World.RotateSection(plank, 0, 0, -120, 0);
        scene.Machines.RotateBearing(bearingPos, -120, 0);
        scene.Overlay.ShowText(60)
            .PointAt(Points.BlockSurface(bearingPos, Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(70);

        scene.World.HideIndependentSection(plank, Direction.North);
        scene.Idle(15);

        scene.World.ReplaceBlocks(scene.Select.FromTo(3, 3, 1, 3, 4, 2), Named.VanillaBlock("oak_planks"), false);
        SectionElement hourHand = scene.World.ShowIndependentSection(scene.Select.FromTo(3, 3, 1, 3, 5, 2),
            Direction.South);
        scene.World.ConfigureCenterOfRotation(hourHand, Points.CenterOf(bearingPos));
        scene.Idle(15);
        scene.Overlay.ShowControls(Points.CenterOf(new BlockPos(3, 4, 1)), PointFrom.Right, 40)
            .WithItem(Named.Item("super_glue"));
        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(3, 3, 1, 3, 4, 2), 80)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .SharedText("movement_anchors");
        scene.Idle(90);

        scene.Overlay.ShowControls(Points.BlockSurface(bearingPos, Direction.West), PointFrom.Left, 20).RightClick();
        scene.Idle(7);
        scene.World.RotateSection(hourHand, 0, 0, 120, 50);
        scene.Machines.RotateBearing(bearingPos, 120, 50);
        scene.Idle(60);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(bearingPos.North(3)), 80)
            .PlaceNearTarget()
            .ColorCode(Palette.Blue)
            .AttachKeyFrame()
            .Text();
        scene.Idle(90);
        scene.Overlay.ShowControls(Points.BlockSurface(bearingPos, Direction.West), PointFrom.Left, 20).RightClick();
        scene.Idle(7);
        scene.World.RotateSection(hourHand, 0, 0, -120, 0);
        scene.Machines.RotateBearing(bearingPos, -120, 0);
        scene.Idle(10);

        scene.World.SetBlock(new BlockPos(3, 3, 0), Named.VanillaBlock("stone_brick_wall").With("south_wall", "tall"),
            false);
        SectionElement minuteHand = scene.World.ShowIndependentSection(scene.Select.FromTo(3, 3, 0, 3, 6, 0),
            Direction.South);
        scene.World.ConfigureCenterOfRotation(minuteHand, Points.CenterOf(bearingPos));
        scene.Idle(30);

        scene.Overlay.ShowOutline(Palette.Blue, minuteHand, scene.Select.FromTo(3, 3, 0, 3, 6, 0), 85);
        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(3, 3, 1, 3, 4, 2), 80)
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .Text();
        scene.Idle(90);

        scene.Overlay.ShowControls(Points.BlockSurface(bearingPos, Direction.West), PointFrom.Left, 20).RightClick();
        scene.Idle(7);

        scene.World.RotateSection(hourHand, 0, 0, 120, 50);
        scene.World.RotateSection(minuteHand, 0, 0, 180, 75);
        scene.Machines.RotateBearing(bearingPos, 120, 50);
        scene.Idle(90);
        scene.World.RotateSection(minuteHand, 0, 0, 6, 3);

        scene.Overlay.ShowText(80)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(bearingPos.North(3), Direction.North))
            .ColorCode(Palette.Green)
            .Text();
        scene.MarkAsFinished();

        for (int i = 0; i < 40; i++)
        {
            scene.Idle(23);
            scene.World.RotateSection(minuteHand, 0, 0, 6, 3);
            if (i == 29)
                scene.World.RotateSection(hourHand, 0, 0, 30, 20);
        }
    }

    internal static void Sail(SceneBuilder scene)
    {
        Sails(scene, false);
    }

    internal static void SailFrame(SceneBuilder scene)
    {
        Sails(scene, true);
    }

    private static void Sails(SceneBuilder scene, bool frame)
    {
        string plural = frame ? "Sail Frames" : "Sails";
        scene.Title(frame ? "sail_frame" : "sail");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ScaleSceneView(0.9f);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        var bearingPos = new BlockPos(2, 1, 2);
        scene.World.ShowSection(scene.Select.Position(bearingPos), Direction.Down);
        scene.Idle(5);
        SectionElement plank = scene.World.ShowIndependentSection(scene.Select.Position(bearingPos.Above()),
            Direction.Down);
        scene.Idle(10);

        for (int i = 0; i < 3; i++)
        {
            foreach (Direction d in DirectionPlane.Horizontal.Iterator())
            {
                BlockPos location = bearingPos.Above(i + 1).Relative(d);
                if (frame)
                    scene.World.ModifyBlock(location,
                        s => Named.Block("sail_frame").With("facing", s.Get("facing")), false);
                scene.World.ShowSectionAndMerge(scene.Select.Position(location), d.GetOpposite(), plank);
                scene.Idle(2);
            }
        }

        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(1, 3, 2), Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame();
        scene.Idle(80);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(bearingPos.Above()), 80)
            .ColorCode(Palette.Green)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget();
        scene.Idle(40);
        scene.World.ConfigureCenterOfRotation(plank, Points.CenterOf(bearingPos));

        if (!frame)
        {
            scene.Machines.RotateBearing(bearingPos, 180, 75);
            scene.World.RotateSection(plank, 0, 180, 0, 75);
            scene.Idle(76);
            scene.Machines.RotateBearing(bearingPos, 180, 0);
            scene.World.RotateSection(plank, 0, 180, 0, 0);
            scene.RotateCameraY(-30);
            scene.Idle(10);
            scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.North), PointFrom.Right, 30)
                .WithItem(Named.VanillaItem("blue_dye"));
            scene.Idle(7);
            scene.World.SetBlock(new BlockPos(2, 3, 1), Named.Block("blue_sail").With("facing", "west"), false);
            scene.Idle(10);
            scene.Overlay.ShowText(40)
                .ColorCode(Palette.Blue)
                .Text()
                .AttachKeyFrame()
                .PointAt(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.West))
                .PlaceNearTarget();
            scene.Idle(20);
            scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.North), PointFrom.Right, 30)
                .WithItem(Named.VanillaItem("blue_dye"));
            scene.Idle(7);
            scene.World.ReplaceBlocks(scene.Select.FromTo(2, 2, 1, 2, 4, 1),
                Named.Block("blue_sail").With("facing", "west"), false);

            scene.Idle(20);
            scene.Machines.RotateBearing(bearingPos, 90, 33);
            scene.World.RotateSection(plank, 0, 90, 0, 33);
            scene.Idle(40);

            scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.North), PointFrom.Right, 30)
                .WithItem(Named.VanillaItem("shears"));
            scene.Idle(7);
            scene.World.SetBlock(new BlockPos(3, 3, 2), Named.Block("sail_frame").With("facing", "north"), false);
            scene.Idle(10);
            scene.Overlay.ShowText(40)
                .Text()
                .AttachKeyFrame()
                .PointAt(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.West))
                .PlaceNearTarget();
            scene.Idle(20);
            scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 1), Direction.North), PointFrom.Right, 30)
                .WithItem(Named.VanillaItem("shears"));
            scene.Idle(7);
            scene.World.ReplaceBlocks(scene.Select.FromTo(3, 2, 2, 3, 4, 2),
                Named.Block("sail_frame").With("facing", "north"), false);
            scene.Idle(20);
        }

        scene.Machines.RotateBearing(bearingPos, 720, 300);
        scene.World.RotateSection(plank, 0, 720, 0, 300);
    }
}

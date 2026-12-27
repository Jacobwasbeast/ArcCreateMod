using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes;

internal static class ChassisScenes
{
    internal static void LinearGroup(SceneBuilder scene)
    {
        scene.Title("linear_chassis_group");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Layer(1), Direction.Down);
        scene.Idle(10);

        var centralChassis = new BlockPos(2, 2, 2);
        SectionElement chassis = scene.World.ShowIndependentSection(scene.Select.Position(centralChassis),
            Direction.Down);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(scene.Select.Position(centralChassis.West()), Direction.East, chassis);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(centralChassis.East()), Direction.West, chassis);
        scene.Idle(4);
        scene.World.ShowSectionAndMerge(scene.Select.Position(centralChassis.East().North()), Direction.South, chassis);
        scene.Idle(3);
        scene.World.ShowSectionAndMerge(scene.Select.Position(centralChassis.Above()), Direction.Down, chassis);
        scene.Idle(2);
        scene.World.ShowSectionAndMerge(scene.Select.Position(centralChassis.Above().East()), Direction.Down, chassis);
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text()
            .PointAt(Points.TopOf(new BlockPos(2, 3, 2)));
        scene.Idle(90);

        var bearingPos = new BlockPos(2, 1, 2);
        scene.World.MoveSection(chassis, Points.At(0, -1 / 1024.0f, 0), 0);
        scene.World.ConfigureCenterOfRotation(chassis, Points.CenterOf(bearingPos));
        scene.Machines.RotateBearing(bearingPos, 360, 80);
        scene.World.RotateSection(chassis, 0, 360, 0, 80);

        scene.Idle(20);
        scene.Overlay.ShowText(80)
            .PlaceNearTarget()
            .Text()
            .PointAt(Points.TopOf(new BlockPos(2, 3, 2)));
        scene.Idle(90);

        Selection wrong1 = scene.Select.Position(2, 4, 2);
        Selection wrong2 = scene.Select.Position(0, 2, 2);

        scene.AddKeyframe();
        scene.World.ShowSection(wrong2, Direction.East);
        scene.Idle(10);
        scene.World.ShowSection(wrong1, Direction.Down);
        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.Red, wrong2, wrong2, 80);
        scene.Overlay.ShowOutlineWithText(wrong1, 80)
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .Text();
        scene.Idle(40);

        scene.Machines.RotateBearing(bearingPos, 360, 80);
        scene.World.RotateSection(chassis, 0, 360, 0, 80);
        scene.Idle(50);
    }

    internal static void LinearAttachement(SceneBuilder scene)
    {
        scene.Title("linear_chassis_attachment");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.SetSceneOffsetY(-1);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        var chassisPos = new BlockPos(2, 2, 2);
        Selection chassis = scene.Select.Position(chassisPos);

        scene.World.ShowSection(scene.Select.Layer(1), Direction.Down);
        scene.World.ShowSection(chassis, Direction.Down);
        scene.Idle(10);

        scene.Overlay.ShowControls(Points.BlockSurface(chassisPos, Direction.West), PointFrom.Left, 30)
            .RightClick()
            .WithItem(Named.VanillaItem("slime_ball"));
        scene.Idle(7);
        scene.World.ModifyBlock(chassisPos, s => s.With("sticky_bottom", "true"), false);
        scene.Effects.SuperGlue(chassisPos, Direction.West, false);
        scene.Idle(30);

        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(chassisPos, Direction.West));
        scene.Idle(70);

        scene.Overlay.ShowControls(Points.BlockSurface(chassisPos, Direction.West), PointFrom.Left, 15)
            .RightClick()
            .WithItem(Named.VanillaItem("slime_ball"));
        scene.Idle(7);
        scene.World.ModifyBlock(chassisPos, s => s.With("sticky_top", "true"), false);
        scene.Effects.SuperGlue(chassisPos, Direction.East, false);
        scene.Idle(15);

        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(chassisPos));
        scene.Idle(10);
        scene.RotateCameraY(60);
        scene.Idle(35);
        scene.RotateCameraY(-60);
        scene.Idle(25);

        scene.Overlay.ShowControls(Points.BlockSurface(chassisPos, Direction.West), PointFrom.Left, 30)
            .RightClick()
            .WhileSneaking();
        scene.Idle(7);
        scene.World.ModifyBlock(chassisPos, s => s.With("sticky_bottom", "false"), false);
        scene.Effects.SuperGlue(chassisPos, Direction.West, false);
        scene.Idle(30);

        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(chassisPos, Direction.West));
        scene.Idle(70);

        scene.World.HideSection(chassis, Direction.UP);

        scene.Idle(20);
        SectionElement glassSection = scene.World.ShowIndependentSection(scene.Select.Position(chassisPos.Above()),
            Direction.Down);
        scene.World.MoveSection(glassSection, Points.At(0, -1, 0), 0);
        scene.Idle(25);
        scene.AddKeyframe();
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(2, 4, 2, 2, 5, 2), Direction.Down, glassSection);
        SectionElement topGlassSection = scene.World.ShowIndependentSection(scene.Select.Position(2, 6, 2),
            Direction.Down);
        scene.World.MoveSection(topGlassSection, Points.At(0, -1, 0), 0);
        scene.Idle(30);

        Selection column1 = scene.Select.FromTo(2, 3, 2, 2, 3, 2);
        Selection column2 = scene.Select.FromTo(2, 3, 2, 2, 4, 2);
        Selection column3 = scene.Select.FromTo(2, 3, 2, 2, 5, 2);

        scene.Overlay.ShowOutlineWithText(column3, 80)
            .ColorCode(Palette.Green)
            .Text()
            .PlaceNearTarget();
        scene.Idle(90);

        var bearingPos = new BlockPos(2, 1, 2);
        scene.World.ConfigureCenterOfRotation(glassSection, Points.CenterOf(bearingPos));
        scene.Machines.RotateBearing(bearingPos, 180, 40);
        scene.World.RotateSection(glassSection, 0, 180, 0, 40);
        scene.World.RotateSection(topGlassSection, 0, 180, 0, 40);
        scene.Idle(50);

        Vector3d blockSurface = Points.BlockSurface(chassisPos, Direction.North);
        scene.Overlay.ShowCenteredScrollInput(chassisPos, Direction.North, 50);
        scene.Overlay.ShowControls(blockSurface, PointFrom.Up, 50)
            .RightClick()
            .WithItem(Named.Item("wrench"));

        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.White, chassis, column3, 20);
        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.White, chassis, column2, 20);
        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.White, chassis, column1, 20);
        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.White, chassis, column2, 15);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .PointAt(blockSurface)
            .Text()
            .PlaceNearTarget();
        scene.Idle(70);

        scene.Machines.RotateBearing(bearingPos, 180, 40);
        scene.World.RotateSection(glassSection, 0, 180, 0, 40);
        scene.Idle(50);

        scene.World.RotateSection(topGlassSection, 0, 180, 0, 0);
        scene.World.ShowSectionAndMerge(scene.Select.Position(1, 3, 2), Direction.UP, glassSection);
        scene.World.ShowSectionAndMerge(scene.Select.Position(3, 3, 2), Direction.UP, glassSection);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(1, 4, 2, 1, 6, 2), Direction.Down, glassSection);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(3, 4, 2, 3, 6, 2), Direction.Down, glassSection);
        scene.AddKeyframe();
        scene.Idle(20);

        scene.Overlay.ShowCenteredScrollInput(chassisPos, Direction.North, 50);
        scene.Overlay.ShowControls(blockSurface, PointFrom.Up, 50)
            .WhileControl()
            .RightClick()
            .WithItem(Named.Item("wrench"));

        column1 = scene.Select.FromTo(1, 3, 2, 3, 3, 2);
        column2 = scene.Select.FromTo(1, 3, 2, 3, 4, 2);
        column3 = scene.Select.FromTo(1, 3, 2, 3, 5, 2);

        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.White, chassis, column2, 20);
        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.White, chassis, column1, 20);
        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.White, chassis, column2, 20);
        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.White, chassis, column3, 15);
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .PointAt(blockSurface)
            .Text()
            .PlaceNearTarget();
        scene.Idle(90);

        scene.Machines.RotateBearing(bearingPos, 180, 40);
        scene.World.RotateSection(glassSection, 0, 180, 0, 40);
        scene.World.RotateSection(topGlassSection, 0, 180, 0, 40);
        scene.Idle(50);

        Vector3d glueSurface = Points.BlockSurface(chassisPos.West(), Direction.North);
        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .PointAt(glueSurface)
            .Text()
            .PlaceNearTarget();
        scene.Idle(90);
        scene.Overlay.ShowControls(glueSurface, PointFrom.Down, 30)
            .RightClick()
            .WithItem(Named.Item("super_glue"));
        scene.Idle(7);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, glueSurface,
            SceneBox.Of(new BlockPos(1, 2, 2)).ExpandTowards(0, 0, -1), 40);
        scene.Idle(20);
        SectionElement gluedPlank = scene.World.ShowIndependentSection(scene.Select.Position(3, 3, 1), Direction.South);
        scene.World.MoveSection(gluedPlank, Points.At(-2, -1, 0), 0);
        scene.Idle(15);
        scene.Effects.SuperGlue(chassisPos.West(), Direction.North, true);
        scene.Idle(20);

        scene.World.HideIndependentSection(glassSection, Direction.UP);
        scene.World.HideIndependentSection(gluedPlank, Direction.UP);
        scene.World.HideIndependentSection(topGlassSection, Direction.UP);
        scene.Idle(15);

        scene.AddKeyframe();
        SectionElement chain = scene.World.ShowIndependentSection(scene.Select.Position(2, 7, 2), Direction.Down);
        scene.World.ConfigureCenterOfRotation(chain, Points.CenterOf(bearingPos));
        scene.World.MoveSection(chain, Points.At(0, -5, 0), 0);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(2, 8, 2, 3, 9, 2), Direction.Down, chain);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(3, 9, 1, 3, 9, 0), Direction.South, chain);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(2, 9, 0, 1, 9, 0), Direction.East, chain);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .PointAt(Points.TopOf(chassisPos.Above(2)))
            .Text()
            .PlaceNearTarget();
        scene.Idle(30);

        scene.Machines.RotateBearing(bearingPos, 720, 160);
        scene.World.RotateSection(chain, 0, 720, 0, 160);
    }

    internal static void Radial(SceneBuilder scene)
    {
        scene.Title("radial_chassis");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.SetSceneOffsetY(-1);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        scene.Select.Position(2, 4, 2);

        var chassisPos = new BlockPos(2, 2, 2);
        Selection chassis = scene.Select.Position(chassisPos);

        scene.World.ShowSection(scene.Select.Layer(1), Direction.Down);
        scene.Idle(10);
        SectionElement contraption = scene.World.ShowIndependentSection(chassis, Direction.Down);
        scene.Idle(5);
        SectionElement top = scene.World.ShowIndependentSection(scene.Select.Position(chassisPos.Above()),
            Direction.Down);
        scene.Idle(10);

        scene.Overlay.ShowText(50)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text()
            .PointAt(Points.TopOf(chassisPos.Above()));
        scene.Idle(60);

        var bearingPos = new BlockPos(2, 1, 2);
        scene.World.MoveSection(contraption, Points.At(0, -1 / 1024.0f, 0), 0);
        scene.World.ConfigureCenterOfRotation(contraption, Points.CenterOf(bearingPos));
        scene.Machines.RotateBearing(bearingPos, 360, 80);
        scene.World.RotateSection(contraption, 0, 360, 0, 80);
        scene.World.RotateSection(top, 0, 360, 0, 80);

        scene.Idle(20);
        scene.Overlay.ShowText(70)
            .PlaceNearTarget()
            .Text()
            .PointAt(Points.TopOf(new BlockPos(2, 3, 2)));
        scene.Idle(80);

        scene.World.HideIndependentSection(top, Direction.UP);
        scene.Idle(15);

        scene.AddKeyframe();
        scene.Overlay.ShowControls(Points.BlockSurface(chassisPos, Direction.West), PointFrom.Left, 30)
            .RightClick()
            .WithItem(Named.VanillaItem("slime_ball"));
        scene.Idle(7);
        scene.World.ModifyBlock(chassisPos, s => s.With("sticky_west", "true"), false);
        scene.Effects.SuperGlue(chassisPos, Direction.West, false);
        scene.Idle(30);

        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(chassisPos, Direction.West));
        scene.Idle(70);

        scene.Overlay.ShowControls(Points.BlockSurface(chassisPos, Direction.West), PointFrom.Left, 15)
            .RightClick()
            .WithItem(Named.VanillaItem("slime_ball"));
        scene.Idle(7);
        scene.World.ModifyBlock(chassisPos,
            s => s.With("sticky_east", "true").With("sticky_north", "true").With("sticky_south", "true"), false);
        scene.Effects.SuperGlue(chassisPos, Direction.East, false);
        scene.Effects.SuperGlue(chassisPos, Direction.South, false);
        scene.Effects.SuperGlue(chassisPos, Direction.North, false);
        scene.Idle(15);

        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(chassisPos));
        scene.Idle(10);
        scene.RotateCameraY(60);
        scene.Idle(35);
        scene.RotateCameraY(-60);
        scene.Idle(25);

        scene.Overlay.ShowControls(Points.BlockSurface(chassisPos, Direction.West), PointFrom.Left, 30)
            .RightClick()
            .WhileSneaking();
        scene.Idle(7);
        scene.World.ModifyBlock(chassisPos, s => s.With("sticky_west", "false"), false);
        scene.Effects.SuperGlue(chassisPos, Direction.West, false);
        scene.Idle(30);

        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(chassisPos, Direction.West));
        scene.Idle(70);

        Selection s = scene.Select.Position(chassisPos.North());
        Selection growing = s;
        Selection r1 = scene.Select.FromTo(1, 2, 1, 3, 2, 3).Subtract(chassis);
        Selection r2 = r1
            .Add(scene.Select.FromTo(0, 2, 1, 0, 2, 3))
            .Add(scene.Select.FromTo(1, 2, 0, 3, 2, 0))
            .Add(scene.Select.FromTo(1, 2, 4, 3, 2, 4))
            .Add(scene.Select.FromTo(4, 2, 1, 4, 2, 3));
        Selection r3 = scene.Select.Layer(2).Add(scene.Select.FromTo(-1, 2, 1, 5, 2, 3)).Add(scene.Select.FromTo(1, 2,
            -1, 3, 2, 5)).Subtract(chassis);

        scene.AddKeyframe();
        scene.World.ShowSectionAndMerge(r1, Direction.Down, contraption);
        SectionElement outer = scene.World.ShowIndependentSection(scene.Select.Layer(2).Subtract(chassis).Subtract(r1),
            Direction.Down);
        scene.World.ShowSection(scene.Select.FromTo(0, 3, 3, 1, 3, 4), Direction.Down);
        scene.Idle(10);
        Vector3d blockSurface = Points.BlockSurface(chassisPos, Direction.North);
        var bb = SceneBox.At(blockSurface).Inflate(0.501, 0.501, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb, bb, 60);
        scene.Overlay.ShowOutline(Palette.White, s, s, 80);
        scene.Overlay.ShowText(40)
            .Text()
            .PlaceNearTarget()
            .PointAt(blockSurface + Points.At(0, 0.5, 0));
        scene.Idle(60);

        foreach (BlockPos pos in r2.Blocks)
        {
            scene.Idle(1);
            growing = growing.Add(scene.Select.Position(pos));
            scene.Overlay.ShowOutline(Palette.White, s, growing, 3);
        }

        scene.Overlay.ShowOutlineWithText(growing, 60)
            .ColorCode(Palette.Green)
            .Text();
        scene.Idle(70);

        scene.World.ConfigureCenterOfRotation(outer, Points.CenterOf(bearingPos));
        scene.Machines.RotateBearing(bearingPos, 360, 80);
        scene.World.RotateSection(contraption, 0, 360, 0, 80);
        scene.World.RotateSection(outer, 0, 360, 0, 80);
        scene.Idle(90);

        scene.AddKeyframe();
        blockSurface = Points.TopOf(chassisPos);
        scene.Overlay.ShowCenteredScrollInput(chassisPos, Direction.UP, 50);
        scene.Overlay.ShowControls(blockSurface, PointFrom.Down, 50)
            .RightClick()
            .WithItem(Named.Item("wrench"));

        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.White, chassis, r2, 20);
        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.White, chassis, r3, 20);
        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.White, chassis, r2, 20);
        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.White, chassis, r1, 15);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .PointAt(blockSurface)
            .Text()
            .PlaceNearTarget();
        scene.Idle(70);

        scene.Machines.RotateBearing(bearingPos, 360, 80);
        scene.World.RotateSection(contraption, 0, 360, 0, 80);
        scene.Idle(90);

        scene.World.DestroyBlock(new BlockPos(1, 2, 0));
        scene.Idle(1);
        scene.World.DestroyBlock(new BlockPos(1, 2, 1));
        scene.Idle(1);
        scene.World.DestroyBlock(new BlockPos(1, 2, 3));
        scene.Idle(1);
        scene.World.DestroyBlock(new BlockPos(1, 2, 4));
        scene.Idle(10);

        Selection ignored = scene.Select.FromTo(0, 2, 1, 0, 2, 3).Add(scene.Select.Position(1, 2, 2));
        scene.Overlay.ShowOutline(Palette.Green, r2, r2.Subtract(scene.Select.FromTo(0, 2, 0, 1, 2, 4)), 80);
        scene.MarkAsFinished();
        scene.Overlay.ShowOutlineWithText(ignored, 80)
            .ColorCode(Palette.Red)
            .Text();
    }

    internal static void SuperGlue(SceneBuilder scene)
    {
        scene.Title("super_glue");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.SetSceneOffsetY(-1);
        scene.Idle(15);

        Selection slab = scene.Select.FromTo(0, 2, 2, 1, 2, 2);
        Selection pulley = scene.Select.FromTo(2, 2, 2, 2, 4, 2);
        var pulleyPos = new BlockPos(2, 4, 2);
        Selection kinetics = scene.Select.FromTo(1, 4, 2, 2, 4, 2);
        var crankPos = new BlockPos(1, 4, 2);
        Selection torch = scene.Select.Position(1, 2, 3);
        Selection harvester = scene.Select.Position(3, 2, 3);
        Selection lever = scene.Select.Position(1, 1, 1);

        scene.World.SetBlocks(scene.Select.FromTo(2, 2, 2, 2, 3, 2), Named.VanillaBlock("air"), false);

        scene.World.ShowSection(scene.Select.FromTo(1, 1, 2, 2, 1, 2), Direction.Down);
        scene.World.ShowSection(scene.Select.FromTo(2, 2, 3, 2, 1, 3), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 2, 3, 1, 2), Direction.West);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .Text()
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(new BlockPos(2, 1, 2)));
        scene.Idle(70);

        scene.Overlay.ShowControls(Points.TopOf(2, 2, 3), PointFrom.Down, 40)
            .WithItem(Named.Item("super_glue"))
            .RightClick();
        scene.Idle(6);
        scene.Effects.IndicateSuccess(new BlockPos(2, 2, 3));

        scene.Idle(45);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.Down), PointFrom.Up, 40)
            .WithItem(Named.Item("super_glue"))
            .RightClick();
        scene.Idle(6);

        var bb = SceneBox.Of(new BlockPos(2, 2, 3));
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, lever, bb, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, lever, bb.ExpandTowards(-1, -1, -1), 285);
        scene.Idle(25);

        scene.Overlay.ShowText(70)
            .Text()
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.West));
        scene.Idle(80);

        bb = SceneBox.Of(new BlockPos(3, 1, 3));
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, crankPos, bb, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, crankPos, bb.ExpandTowards(0, 0, -2), 66);
        scene.Idle(20);

        scene.Overlay.ShowText(70)
            .Text()
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 1), Direction.West));
        scene.Idle(40);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(3, 1, 1), Direction.UP), PointFrom.Down, 40)
            .WithItem(Named.Item("super_glue"))
            .LeftClick();
        scene.Idle(50);

        Selection toMove = scene.Select.FromTo(1, 1, 2, 2, 1, 2).Add(scene.Select.FromTo(2, 2, 3, 2, 1, 3));
        scene.Overlay.ShowOutlineWithText(toMove, 70)
            .Text()
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.West));
        scene.Idle(50);

        scene.World.ShowSection(pulley, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(crankPos), Direction.East);
        scene.Idle(20);

        scene.Machines.MovePulley(pulleyPos, -1, 20);
        scene.World.SetKineticSpeed(kinetics, -24);
        SectionElement contraption = scene.World.MakeSectionIndependent(toMove);
        scene.World.MoveSection(contraption, Points.At(0, 1, 0), 20);
        scene.Idle(20);
        scene.World.SetKineticSpeed(kinetics, 0);
        scene.Idle(10);

        scene.Machines.MovePulley(pulleyPos, 1, 20);
        scene.World.SetKineticSpeed(kinetics, 24);
        scene.World.MoveSection(contraption, Points.At(0, -1, 0), 20);
        scene.Idle(20);
        scene.World.SetKineticSpeed(kinetics, 0);
        scene.Idle(10);

        bb = SceneBox.Of(new BlockPos(2, 2, 3));
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, "0", bb.ExpandTowards(-1, -1, -1), 70);
        scene.Idle(15);
        scene.World.ShowSection(slab, Direction.Down);
        bb = SceneBox.Of(new BlockPos(2, 1, 2));
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, "1", bb, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, "1", bb.ExpandTowards(2, 0, 0), 55);
        scene.Idle(15);
        bb = SceneBox.Of(new BlockPos(1, 2, 2));
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, "2", bb, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, "2", bb.ExpandTowards(-1, 0, 0), 40);

        scene.Overlay.ShowText(70)
            .Text()
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(0, 2, 2), Direction.West));
        scene.Idle(40);

        SectionElement cogs = scene.World.MakeSectionIndependent(scene.Select.FromTo(4, 1, 2, 3, 1,
            2).Add(scene.Select.FromTo(1, 2, 2, 0, 2, 2)));

        scene.Machines.MovePulley(pulleyPos, -1, 20);
        scene.World.SetKineticSpeed(kinetics, -24);
        scene.World.MoveSection(contraption, Points.At(0, 1, 0), 20);
        scene.World.MoveSection(cogs, Points.At(0, 1, 0), 20);
        scene.Idle(20);
        scene.World.SetKineticSpeed(kinetics, 0);
        scene.Idle(10);

        scene.Overlay.ShowOutline(Palette.Green, cogs,
            scene.Select.FromTo(4, 2, 2, 1, 2,
            2).Add(scene.Select.FromTo(2, 3, 3, 2, 2, 3)).Add(scene.Select.FromTo(1, 3, 2, 0, 3, 2)), 70);
        SectionElement brittles = scene.World.ShowIndependentSection(lever, Direction.South);
        scene.World.MoveSection(brittles, Points.At(0, 1, 0), 0);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(harvester, Direction.West, brittles);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(torch, Direction.East, brittles);
        scene.Idle(25);

        scene.Overlay.ShowText(80)
            .Text()
            .PlaceNearTarget()
            .ColorCode(Palette.Blue)
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 2), Direction.North));
        scene.Idle(80);

        scene.Machines.MovePulley(pulleyPos, 1, 20);
        scene.World.SetKineticSpeed(kinetics, 24);
        scene.World.MoveSection(cogs, Points.At(0, -1, 0), 20);
        scene.World.MoveSection(brittles, Points.At(0, -1, 0), 20);
        scene.World.MoveSection(contraption, Points.At(0, -1, 0), 20);
        scene.Idle(20);
        scene.World.SetKineticSpeed(kinetics, 0);
        scene.Idle(10);
    }
}

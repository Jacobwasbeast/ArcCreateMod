using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes;

internal static class ElevatorScenes
{
    internal static void Elevator(SceneBuilder scene)
    {
        scene.Title("elevator_pulley");
        scene.ConfigureBasePlate(1, 0, 5);
        scene.ScaleSceneView(0.85f);
        scene.SetSceneOffsetY(-1.5f);

        Selection topFloor = scene.Select.FromTo(5, 12, 0, 1, 12, 4);
        Selection midFloor = scene.Select.FromTo(5, 6, 0, 1, 6, 4);
        Selection botFloor = scene.Select.FromTo(5, 0, 0, 1, 0, 4);
        Selection topCutout = scene.Select.FromTo(4, 12, 3, 2, 12, 1);
        Selection midCutout = scene.Select.FromTo(4, 6, 3, 2, 6, 1);
        Selection botCutout = scene.Select.FromTo(4, 0, 3, 2, 0, 1);
        var topContact = new BlockPos(1, 13, 2);
        var midContact = new BlockPos(1, 7, 2);
        var botContact = new BlockPos(1, 1, 2);
        Selection outputRedstone = scene.Select.FromTo(0, 0, 2, 0, 1, 2);
        Selection topInput = scene.Select.FromTo(1, 13, 0, 1, 13, 1);
        Selection midInput = scene.Select.FromTo(1, 7, 0, 1, 7, 1);
        Selection botInput = scene.Select.FromTo(1, 1, 0, 1, 1, 1);
        Selection pole = scene.Select.FromTo(6, 0, 3, 6, 17, 3).Add(scene.Select.Position(5, 17, 3));
        Selection cog = scene.Select.FromTo(5, 18, 2, 4, 18, 2);
        var nixiePos = new BlockPos(4, 13, 0);
        var linkPos = new BlockPos(1, 14, 2);
        var doorPos = new BlockPos(3, 14, 1);
        Selection controls = scene.Select.Position(4, 14, 2);
        var pulleyPos = new BlockPos(3, 18, 2);

        SectionElement camLink = scene.World.ShowIndependentSection(topFloor, Direction.UP);
        scene.World.MoveSection(camLink, Points.At(0, -12, 0), 0);
        scene.World.SetKineticSpeed(scene.Select.Position(pulleyPos), 0);
        scene.Idle(5);
        SectionElement pulleyLink = scene.World.ShowIndependentSection(scene.Select.Position(pulleyPos),
            Direction.Down);
        scene.World.MoveSection(pulleyLink, Points.At(0, -16, 0), 0);
        scene.Idle(15);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 2, 2), Direction.West))
            .Text();
        scene.Idle(60);
        scene.World.MoveSection(pulleyLink, Points.At(0, 4, 0), 20);
        scene.World.SetBlocks(topCutout, Named.VanillaBlock("air"), false);
        scene.Idle(5);

        SectionElement elevatorLink = scene.World.ShowIndependentSection(scene.Select.FromTo(4, 13, 3, 2, 13, 1),
            Direction.Down);
        scene.World.MoveSection(elevatorLink, Points.At(0, -13, 0), 0);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(4, 14, 1, 4, 16, 1), Direction.Down, elevatorLink);
        scene.Idle(2);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(2, 14, 1, 2, 16, 1), Direction.Down, elevatorLink);
        scene.Idle(2);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(4, 14, 3, 4, 16, 3), Direction.Down, elevatorLink);
        scene.Idle(2);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(2, 14, 3, 2, 16, 3), Direction.Down, elevatorLink);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(4, 17, 1, 2, 17, 3), Direction.Down, elevatorLink);

        scene.Overlay.ShowText(40)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(2, 2, 1), Direction.UP))
            .Text();
        scene.Idle(30);

        scene.World.ShowSectionAndMerge(scene.Select.Position(2, 14, 2), Direction.West, elevatorLink);
        scene.Idle(2);
        scene.World.ShowSectionAndMerge(scene.Select.Position(1, 13, 2), Direction.East, camLink);
        scene.Idle(15);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(2, 14, 2, 1, 13, 2));
        scene.Idle(15);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 1), Direction.UP))
            .Text();
        scene.Idle(55);

        var glue1 = SceneBox.Of(new BlockPos(3, 4, 2));
        SceneBox glue2 = glue1.Inflate(1, 0, 1).ExpandTowards(0, -4, 0);

        scene.Overlay.ShowControls(Points.CenterOf(4, 3, 1), PointFrom.Right, 60).WithItem(Named.Item("super_glue"));
        scene.Idle(7);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, glue1, glue1, 5);
        scene.Idle(1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, glue1, glue2, 90);
        scene.Idle(10);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(2, 1, 2), 80)
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 1), Direction.UP))
            .Text();
        scene.Idle(70);

        scene.World.ShowSectionAndMerge(controls, Direction.Down, elevatorLink);
        scene.Idle(15);
        scene.Effects.SuperGlue(new BlockPos(4, 1, 2), Direction.Down, true);

        scene.Overlay.ShowText(80)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(4, 1, 2), Direction.UP))
            .Text();
        scene.Idle(70);

        scene.World.ShowSectionAndMerge(cog, Direction.Down, camLink);
        scene.World.ShowSectionAndMerge(pole, Direction.UP, camLink);
        scene.Idle(10);
        scene.World.SetKineticSpeed(scene.Select.Position(pulleyPos), 64);
        scene.Idle(5);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 6, 2), Direction.West))
            .Text();
        scene.Idle(75);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(3, 6, 2), Direction.North), PointFrom.Right, 60)
            .RightClick();
        scene.Idle(7);
        scene.Effects.IndicateSuccess(new BlockPos(3, 6, 2));
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 13, 2));
        scene.World.SetBlock(topContact,
            Named.Block("elevator_contact").With("facing", "east").With("powering", "true"), false);
        scene.Machines.MovePulley(pulleyPos, 1, 0);

        scene.Overlay.ShowText(50)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(3, 6, 2), Direction.West))
            .Text();
        scene.Idle(60);

        scene.Overlay.ShowText(70)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.UP))
            .Text();
        scene.Idle(80);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.UP), PointFrom.Down, 60)
            .RightClick();
        scene.Idle(7);
        scene.Overlay.ShowOutlineWithText(scene.Select.Position(1, 1, 2), 60)
            .PlaceNearTarget()
            .ColorCode(Palette.Blue)
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.UP))
            .Text();
        scene.Idle(75);

        scene.World.MoveSection(elevatorLink, Points.At(0, 7, 0), 15);
        scene.World.MoveSection(camLink, Points.At(0, 7, 0), 15);
        scene.World.MoveSection(pulleyLink, Points.At(0, 7, 0), 15);
        scene.AddLazyKeyframe();
        scene.World.SetBlocks(midCutout, Named.VanillaBlock("air"), false);
        scene.Idle(15);
        scene.World.ShowSectionAndMerge(midFloor, Direction.East, camLink);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(midContact), Direction.Down, camLink);
        scene.Idle(10);
        scene.Effects.IndicateSuccess(new BlockPos(1, 2, 2));
        scene.World.SetBlock(midContact, Named.Block("elevator_contact").With("facing", "east"), false);
        scene.Idle(15);

        var bb = SceneBox.Of(new BlockPos(1, 8, 2));
        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, bb, bb, 5);
        scene.Idle(1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, bb, bb.ExpandTowards(0, -6, 0), 90);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 2), Direction.UP))
            .Text();
        scene.Idle(50);
        scene.World.ShowSectionAndMerge(midInput, Direction.South, camLink);
        scene.Idle(15);

        scene.World.ToggleRedstonePower(midInput);
        scene.Effects.IndicateRedstone(new BlockPos(1, 2, 0));
        scene.World.CycleProperty(midContact, "calling");
        scene.World.CycleProperty(topContact, "powering");
        scene.World.MoveSection(elevatorLink, Points.At(0, -6, 0), 60);
        scene.Machines.MovePulley(pulleyPos, 6, 60);
        scene.Idle(20);
        scene.World.ToggleRedstonePower(midInput);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 0), Direction.UP))
            .Text();

        scene.Idle(30);
        scene.World.CycleProperty(midContact, "calling");
        scene.World.CycleProperty(midContact, "powering");
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 7, 1));
        scene.Idle(40);

        scene.Overlay.ShowText(70)
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(new BlockPos(2, 3, 3)))
            .Text();
        scene.Idle(80);
        scene.AddLazyKeyframe();
        scene.Idle(10);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(4, 2, 2), Direction.UP), PointFrom.Down, 60)
            .Scroll();
        scene.Idle(15);
        scene.Overlay.ShowText(90)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(4, 2, 2), Direction.UP))
            .Text();
        scene.Idle(85);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(4, 2, 2), Direction.UP), PointFrom.Down, 10)
            .RightClick();
        scene.Idle(7);
        scene.World.CycleProperty(midContact, "powering");
        scene.World.CycleProperty(topContact, "calling");
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 7, 1));
        scene.World.MoveSection(camLink, Points.At(0, -7, 0), 60);
        scene.World.MoveSection(pulleyLink, Points.At(0, -7, 0), 60);
        scene.World.MoveSection(elevatorLink, Points.At(0, -1, 0), 60);
        scene.Machines.MovePulley(pulleyPos, -6, 60);
        scene.Idle(60);

        scene.World.CycleProperty(topContact, "powering");
        scene.World.CycleProperty(topContact, "calling");
        scene.Idle(15);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(3, 6, 2), Direction.North), PointFrom.Right, 60)
            .RightClick();
        scene.Idle(7);
        scene.Effects.IndicateSuccess(new BlockPos(3, 6, 2));
        scene.Machines.MovePulley(pulleyPos, -1, 0);

        scene.Overlay.ShowText(80)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(3, 6, 2), Direction.West))
            .Text();
        scene.Idle(90);

        scene.World.ShowSectionAndMerge(scene.Select.FromTo(doorPos, doorPos.Above()), Direction.Down, elevatorLink);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(3, 6, 2), Direction.North), PointFrom.Right, 60)
            .RightClick();
        scene.Idle(7);
        scene.Effects.IndicateSuccess(new BlockPos(3, 6, 2));
        scene.Machines.MovePulley(pulleyPos, 1, 0);
        scene.World.CycleProperty(doorPos, "open");
        scene.World.CycleProperty(doorPos, "visible");
        scene.World.CycleProperty(doorPos.Above(), "visible");

        scene.Overlay.ShowText(80)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 1), Direction.North))
            .Text();
        scene.Idle(90);

        scene.World.MoveSection(elevatorLink, Points.At(0, 13, 0), 15);
        scene.World.MoveSection(camLink, Points.At(0, 13, 0), 15);
        scene.World.MoveSection(pulleyLink, Points.At(0, 13, 0), 15);
        scene.World.SetBlocks(botCutout, Named.VanillaBlock("air"), false);
        scene.Idle(15);
        scene.World.ShowSectionAndMerge(botFloor, Direction.East, camLink);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(scene.Select.Position(botContact), Direction.Down, camLink);
        scene.Idle(10);
        scene.Effects.IndicateSuccess(new BlockPos(1, 2, 2));
        scene.World.SetBlock(botContact, Named.Block("elevator_contact").With("facing", "east"), false);
        scene.Idle(5);
        scene.World.ShowSectionAndMerge(botInput, Direction.South, camLink);
        scene.Idle(15);

        scene.World.ToggleRedstonePower(botInput);
        scene.Effects.IndicateRedstone(new BlockPos(1, 2, 0));
        scene.World.CycleProperty(botContact, "calling");
        scene.World.CycleProperty(topContact, "powering");
        scene.World.MoveSection(elevatorLink, Points.At(0, -12, 0), 50);
        scene.Machines.MovePulley(pulleyPos, 12, 50);
        scene.World.CycleProperty(doorPos, "open");
        scene.World.CycleProperty(doorPos, "visible");
        scene.World.CycleProperty(doorPos.Above(), "visible");
        scene.Idle(20);

        scene.World.ToggleRedstonePower(botInput);
        scene.World.ShowSectionAndMerge(outputRedstone, Direction.East, camLink);
        scene.Idle(30);

        scene.World.CycleProperty(botContact, "calling");
        scene.World.CycleProperty(botContact, "powering");
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 1));
        scene.World.ToggleRedstonePower(outputRedstone);
        scene.World.CycleProperty(doorPos, "open");
        scene.World.CycleProperty(doorPos, "visible");
        scene.World.CycleProperty(doorPos.Above(), "visible");
        scene.Idle(15);

        scene.Overlay.ShowText(80)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(0, 1, 2))
            .Text();
        scene.Idle(90);

        scene.Overlay.ShowText(80)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(0, 1, 2))
            .Text();
        scene.Idle(90);

        scene.World.SetBlock(nixiePos, Named.Block("green_nixie_tube").With("facing", "west"), false);

        scene.World.MoveSection(camLink, Points.At(0, -13, 0), 20);
        scene.World.MoveSection(pulleyLink, Points.At(0, -13, 0), 20);
        scene.World.MoveSection(elevatorLink, Points.At(0, -13, 0), 20);
        scene.Idle(30);
        scene.World.ShowSectionAndMerge(scene.Select.Position(nixiePos), Direction.Down, camLink);
        scene.Idle(15);
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(4, 1, 0), Direction.UP), PointFrom.Down, 15)
            .RightClick()
            .WithItem(Named.Item("display_link"));
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 14, 2));
        scene.Idle(15);
        scene.World.ShowSectionAndMerge(scene.Select.Position(linkPos), Direction.Down, camLink);
        scene.Machines.FlashDisplayLink(linkPos);
        scene.Machines.SetTubeText(nixiePos, "0.0f", 0);

        scene.Overlay.ShowText(90)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.CenterOf(1, 2, 2))
            .Text();
        scene.Idle(90);

        scene.World.ShowSectionAndMerge(topInput, Direction.South, camLink);
        scene.Idle(15);

        scene.World.ToggleRedstonePower(topInput);
        scene.Effects.IndicateRedstone(new BlockPos(1, 2, 0));
        scene.World.CycleProperty(topContact, "calling");
        scene.World.CycleProperty(botContact, "powering");
        scene.World.MoveSection(elevatorLink, Points.At(0, 12, 0), 70);
        scene.Machines.MovePulley(pulleyPos, -12, 70);
        scene.World.CycleProperty(doorPos, "open");
        scene.World.CycleProperty(doorPos, "visible");
        scene.World.CycleProperty(doorPos.Above(), "visible");
        scene.Idle(20);

        scene.World.ToggleRedstonePower(topInput);
        scene.Idle(10);

        scene.Machines.FlashDisplayLink(linkPos);
        scene.Machines.SetTubeText(nixiePos, "1.0f", 0);

        scene.Idle(40);

        scene.World.CycleProperty(topContact, "calling");
        scene.World.CycleProperty(topContact, "powering");
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 13, 1));
        scene.World.CycleProperty(doorPos, "open");
        scene.World.CycleProperty(doorPos, "visible");
        scene.World.CycleProperty(doorPos.Above(), "visible");

        scene.Machines.FlashDisplayLink(linkPos);
        scene.Machines.SetTubeText(nixiePos, "2.0f", 0);
    }

    internal static void MultiRope(SceneBuilder scene)
    {
        scene.Title("elevator_pulley_multi_rope");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.SetSceneOffsetY(-1);
        scene.ScaleSceneView(0.95f);
        scene.ShowBasePlate();
        scene.Idle(5);

        Selection mainPulley = scene.Select.FromTo(5, 0, 1, 5, 4, 1).Add(scene.Select.FromTo(4, 4, 1, 3, 4, 1));
        var pulley1 = new BlockPos(3, 4, 1);
        var pulley2 = new BlockPos(3, 4, 3);
        var pulley3 = new BlockPos(1, 4, 3);
        Selection contraption = scene.Select.FromTo(3, 1, 3, 1, 1, 1);

        SectionElement planksLink = scene.World.ShowIndependentSection(contraption, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(mainPulley, Direction.West);
        scene.Idle(4);
        scene.World.ShowSection(scene.Select.Position(pulley2), Direction.Down);
        scene.Idle(4);
        scene.World.ShowSection(scene.Select.Position(pulley3), Direction.Down);
        scene.Idle(15);

        scene.Machines.MovePulley(pulley1, 2, 20);
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(new BlockPos(3, 1, 1)))
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.Machines.MovePulley(pulley2, 2, 0);
        scene.Machines.MovePulley(pulley3, 2, 0);
        scene.Idle(1);
        scene.Machines.MovePulley(pulley1, -2, 20);
        scene.Machines.MovePulley(pulley2, -2, 20);
        scene.Machines.MovePulley(pulley3, -2, 20);
        scene.World.MoveSection(planksLink, Points.At(0, 2, 0), 20);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(new BlockPos(1, 4, 3), Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(60);

        scene.Machines.MovePulley(pulley1, 2, 20);
        scene.Machines.MovePulley(pulley2, 2, 20);
        scene.Machines.MovePulley(pulley3, 2, 20);
        scene.World.MoveSection(planksLink, Points.At(0, -2, 0), 20);
        scene.Idle(20);

        scene.Idle(20);
        scene.Machines.MovePulley(pulley1, -2, 20);
        scene.Machines.MovePulley(pulley2, -2, 20);
        scene.Machines.MovePulley(pulley3, -2, 20);
        scene.World.MoveSection(planksLink, Points.At(0, 2, 0), 20);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(new BlockPos(1, 4, 3), Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(60);

        scene.Machines.MovePulley(pulley1, 2, 20);
        scene.Machines.MovePulley(pulley2, 2, 20);
        scene.Machines.MovePulley(pulley3, 2, 20);
        scene.World.MoveSection(planksLink, Points.At(0, -2, 0), 20);
        scene.Idle(20);
    }
}

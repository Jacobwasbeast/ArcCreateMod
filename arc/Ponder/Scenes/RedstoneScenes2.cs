using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes;

internal static class RedstoneScenes2
{
    internal static void RoseQuartzLamp(SceneBuilder scene)
    {
        scene.Title("rose_quartz_lamp");
        scene.ConfigureBasePlate(0, 0, 7);

        var centerLamp = new BlockPos(3, 1, 3);
        Selection input = scene.Select.FromTo(3, 1, 1, 3, 1, 2);
        Selection button = scene.Select.Position(3, 1, 1);
        Selection wire = scene.Select.Position(3, 1, 2);
        Selection output = scene.Select.FromTo(5, 1, 2, 5, 1, 1);
        Selection comparator = scene.Select.FromTo(1, 1, 3, 0, 1, 3);

        scene.ShowBasePlate();
        scene.Idle(15);

        SectionElement rowElement = scene.World.ShowIndependentSection(scene.Select.Position(centerLamp),
            Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(input, Direction.South);
        scene.Idle(15);

        scene.World.ToggleRedstonePower(input);
        scene.Effects.IndicateRedstone(new BlockPos(3, 1, 1));
        scene.World.CycleProperty(centerLamp, "powering");
        scene.Idle(15);

        scene.Overlay.ShowText(70)
            .PointAt(Points.BlockSurface(centerLamp, Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(5);
        scene.World.ToggleRedstonePower(button);
        scene.Idle(55);

        scene.World.HideSection(input, Direction.East);
        scene.Idle(10);
        SectionElement outputElement = scene.World.ShowIndependentSection(output, Direction.East);
        scene.World.MoveSection(outputElement, Points.At(-2, 0, 0), 0);
        scene.Idle(10);
        scene.World.ToggleRedstonePower(wire);
        scene.World.ToggleRedstonePower(output);
        scene.Idle(5);

        scene.Overlay.ShowText(70)
            .PointAt(Points.BlockSurface(centerLamp, Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(60);

        scene.World.HideIndependentSection(outputElement, Direction.North);
        scene.World.ShowSectionAndMerge(scene.Select.Position(centerLamp.West()), Direction.East, rowElement);
        scene.Idle(3);
        scene.World.ShowSectionAndMerge(scene.Select.Position(centerLamp.East()), Direction.West, rowElement);
        scene.Idle(25);

        scene.Overlay.ShowText(50)
            .PointAt(Points.BlockSurface(new BlockPos(2, 1, 3), Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(40);

        SectionElement inputElement = scene.World.ShowIndependentSection(input, Direction.South);
        scene.World.MoveSection(inputElement, Points.At(1, 0, 0), 0);
        scene.Idle(15);

        scene.World.ToggleRedstonePower(input);
        scene.Effects.IndicateRedstone(new BlockPos(4, 1, 1));
        scene.World.CycleProperty(centerLamp, "powering");
        scene.World.CycleProperty(centerLamp.East(), "powering");
        scene.Idle(15);

        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(new BlockPos(4, 1, 3), Direction.UP))
            .PlaceNearTarget()
            .Text();

        scene.Idle(5);
        scene.World.ToggleRedstonePower(button);
        scene.Idle(60);

        scene.World.HideIndependentSection(inputElement, Direction.North);
        scene.World.MoveSection(rowElement, Points.At(1, 0, 0), 10);
        scene.Idle(15);
        scene.World.ShowSectionAndMerge(comparator, Direction.East, rowElement);
        scene.Idle(15);
        scene.World.ToggleRedstonePower(comparator);
        scene.Machines.SetTubeStrength(comparator, 13);
        scene.Idle(25);

        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 3), Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(90);

        scene.Overlay.ShowControls(Points.TopOf(centerLamp.East(2)), PointFrom.Down, 20)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(6);
        scene.World.CycleProperty(centerLamp.East(), "powering");
        scene.World.ToggleRedstonePower(comparator);
        scene.Machines.SetTubeStrength(comparator, 0);
        scene.Idle(20);

        scene.Overlay.ShowControls(Points.TopOf(centerLamp), PointFrom.Down, 20)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(6);
        scene.World.CycleProperty(centerLamp.West(), "powering");
        scene.World.ToggleRedstonePower(comparator);
        scene.Machines.SetTubeStrength(comparator, 15);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 3), Direction.UP))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(50);
    }

    internal static void PulseTimer(SceneBuilder scene)
    {
        scene.Title("pulse_timer");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        var circuitPos = new BlockPos(2, 1, 2);
        var leverPos = new BlockPos(4, 1, 2);
        Vector3d circuitTop = Points.BlockSurface(circuitPos, Direction.Down) + Points.At(0, 3 / 16.0f, 0);

        scene.World.ModifyBlockEntityTag(scene.Select.Position(circuitPos), nbt => nbt.PutInt("ScrollValue", 30));
        scene.World.ShowSection(scene.Select.FromTo(1, 1, 2, 0, 1, 2), Direction.UP);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(circuitPos), Direction.Down);
        scene.Idle(8);

        for (int i = 0; i < 1; i++)
        {
            scene.Idle(12);
            scene.World.CycleProperty(circuitPos, "powering");
            scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 2, 0, 1, 2));
            scene.Idle(2);
            scene.World.CycleProperty(circuitPos, "powering");
            scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 2));
            scene.Idle(1);
            scene.World.ToggleRedstonePower(scene.Select.Position(0, 1, 2));
            scene.Idle(15);
        }

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(circuitTop);
        scene.Idle(13);

        for (int i = 0; i < 3; i++)
        {
            scene.World.CycleProperty(circuitPos, "powering");
            scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 2, 0, 1, 2));
            scene.Idle(2);
            scene.World.CycleProperty(circuitPos, "powering");
            scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 2));
            scene.Idle(1);
            scene.World.ToggleRedstonePower(scene.Select.Position(0, 1, 2));
            scene.Idle(27);
        }

        scene.Overlay.ShowRepeaterScrollInput(circuitPos, 60);
        scene.Overlay.ShowControls(circuitTop, PointFrom.Down, 60).RightClick();
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(circuitTop);

        scene.World.ModifyBlockEntityTag(scene.Select.Position(circuitPos), nbt => nbt.PutInt("ScrollValue", 100));
        scene.Idle(70);

        scene.World.ShowSection(scene.Select.FromTo(3, 1, 2, 4, 1, 2), Direction.West);

        scene.Idle(20);
        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 2, 0, 1, 2));
        scene.Idle(2);
        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 2));
        scene.Idle(1);
        scene.World.ToggleRedstonePower(scene.Select.Position(0, 1, 2));
        scene.Idle(10);

        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 2, 1, 2));
        scene.Idle(30);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(4, 0, 2));
        scene.Idle(70);

        scene.World.HideSection(scene.Select.FromTo(3, 1, 2, 4, 1, 2), Direction.East);
        scene.Idle(5);
        scene.World.CycleProperty(circuitPos, "powered");
        scene.World.HideSection(scene.Select.Position(0, 1, 2), Direction.West);
        scene.Idle(10);

        scene.Overlay.ShowControls(circuitTop + Points.At(-0.375, 0, 0.375), PointFrom.Down, 60).RightClick();
        scene.Idle(10);
        scene.World.CycleProperty(circuitPos, "inverted");
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 2));
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(circuitTop + Points.At(-0.375, 0, 0.375));

        scene.Idle(70);
        SectionElement link = scene.World.ShowIndependentSection(scene.Select.Position(0, 1, 4), Direction.East);
        scene.World.MoveSection(link, Points.At(0, 0, -2), 0);
        scene.Idle(10);

        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 2, 0, 1, 2));
        scene.Idle(3);
        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 2));
        scene.Idle(1);
        scene.World.ToggleRedstonePower(scene.Select.Position(0, 1, 2));
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(0, 1, 2));

        scene.Idle(86);
        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 2, 0, 1, 2));
        scene.Idle(3);
        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 2));
        scene.Idle(1);
        scene.World.ToggleRedstonePower(scene.Select.Position(0, 1, 2));
        scene.Idle(10);

        scene.MarkAsFinished();

        scene.Idle(86);
        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 2, 0, 1, 2));
        scene.Idle(3);
        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 2));
        scene.Idle(1);
        scene.World.ToggleRedstonePower(scene.Select.Position(0, 1, 2));
    }
}

using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class RedstoneScenes
{
    internal static void Sticker(SceneBuilder scene)
    {
        scene.Title("sticker");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(5);

        Selection redstone = scene.Select.FromTo(0, 2, 2, 2, 2, 2);
        var stickerPos = new BlockPos(2, 2, 2);
        Selection stickerSelect = scene.Select.Position(stickerPos);
        var buttonPos = new BlockPos(0, 2, 2);
        var bearingPos = new BlockPos(2, 1, 2);

        scene.World.ShowSection(scene.Select.FromTo(2, 1, 2, 0, 2, 2).Subtract(stickerSelect), Direction.Down);
        scene.Idle(10);
        SectionElement sticker = scene.World.ShowIndependentSection(stickerSelect, Direction.Down);
        scene.Idle(10);
        SectionElement plank = scene.World.ShowIndependentSection(scene.Select.Position(2, 2, 1), Direction.South);
        scene.World.ConfigureCenterOfRotation(sticker, Points.CenterOf(stickerPos));
        scene.World.ConfigureCenterOfRotation(plank, Points.CenterOf(stickerPos));
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(stickerPos, Direction.West))
            .PlaceNearTarget();
        scene.Idle(70);

        scene.World.ToggleRedstonePower(redstone);
        scene.World.ModifyBlock(stickerPos, s => s.With("extended", "true"), false);
        scene.Effects.IndicateRedstone(buttonPos);
        scene.World.ModifyBlockEntityTag(stickerSelect, nbt =>
        {
        });
        scene.Idle(20);

        scene.World.ToggleRedstonePower(redstone);
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .Text()
            .PointAt(Points.BlockSurface(stickerPos, Direction.West))
            .PlaceNearTarget();
        scene.Idle(70);

        scene.Machines.RotateBearing(bearingPos, 180 * 3, 80);
        scene.World.RotateSection(sticker, 0, 180 * 3, 0, 80);
        scene.World.RotateSection(plank, 0, 180 * 3, 0, 80);
        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(Points.TopOf(stickerPos))
            .PlaceNearTarget();
        scene.Idle(90);
        scene.AddKeyframe();

        scene.World.ToggleRedstonePower(redstone);
        scene.World.ModifyBlock(stickerPos, s => s.With("extended", "false"), false);
        scene.Effects.IndicateRedstone(buttonPos);
        scene.World.ModifyBlockEntityTag(stickerSelect, nbt =>
        {
        });
        scene.Idle(20);

        scene.World.ToggleRedstonePower(redstone);
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .Text()
            .PointAt(Points.BlockSurface(stickerPos, Direction.West))
            .PlaceNearTarget();
        scene.Idle(70);

        scene.Machines.RotateBearing(bearingPos, 180 * 3, 80);
        scene.World.RotateSection(sticker, 0, 180 * 3, 0, 80);
    }

    internal static void Contact(SceneBuilder scene)
    {
        scene.Title("redstone_contact");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(5);
        Selection contactAndRedstone = scene.Select.FromTo(1, 1, 0, 1, 1, 2);
        Selection topContact = scene.Select.Position(1, 2, 2);

        scene.World.ToggleRedstonePower(contactAndRedstone);
        scene.World.ToggleRedstonePower(topContact);
        scene.World.ShowSection(contactAndRedstone, Direction.Down);

        var bearingPos = new BlockPos(3, 1, 2);
        scene.Idle(25);

        SectionElement contact = scene.World.ShowIndependentSection(topContact, Direction.Down);
        scene.Idle(10);
        scene.World.ToggleRedstonePower(topContact);
        scene.World.ToggleRedstonePower(contactAndRedstone);
        scene.Effects.IndicateRedstone(new BlockPos(1, 1, 2));
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.At(1, 2, 2.5))
            .Text();
        scene.Idle(70);

        scene.World.ShowSection(scene.Select.Position(bearingPos), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(scene.Select.FromTo(2, 2, 2, 4, 2, 2), Direction.Down, contact);
        scene.Idle(10);
        scene.Effects.SuperGlue(new BlockPos(1, 2, 2), Direction.East, true);
        scene.World.ConfigureCenterOfRotation(contact, Points.CenterOf(bearingPos));

        int speed = 2;

        scene.Idle(10);
        scene.Machines.RotateBearing(bearingPos, 10, speed);
        scene.World.RotateSection(contact, 0, 10, 0, speed);
        scene.Idle(speed);

        scene.World.ToggleRedstonePower(topContact);
        scene.World.ToggleRedstonePower(contactAndRedstone);
        scene.Effects.IndicateRedstone(new BlockPos(1, 1, 2));
        scene.Machines.RotateBearing(bearingPos, 340, 34 * speed);
        scene.World.RotateSection(contact, 0, 340, 0, 34 * speed);
        scene.AddKeyframe();
        scene.Idle(34 * speed);

        scene.Overlay.ShowText(100)
            .PlaceNearTarget()
            .PointAt(Points.At(1, 1.5, 2.5))
            .Text();

        for (int i = 0; i < 5; i++)
        {
            scene.World.ToggleRedstonePower(topContact);
            scene.World.ToggleRedstonePower(contactAndRedstone);
            scene.Effects.IndicateRedstone(new BlockPos(1, 1, 2));
            scene.Machines.RotateBearing(bearingPos, 20, 2 * speed);
            scene.World.RotateSection(contact, 0, 20, 0, 2 * speed);
            scene.Idle(2 * speed);

            scene.World.ToggleRedstonePower(topContact);
            scene.World.ToggleRedstonePower(contactAndRedstone);
            scene.Machines.RotateBearing(bearingPos, 340, 34 * speed);
            scene.World.RotateSection(contact, 0, 340, 0, 34 * speed);
            scene.Idle(34 * speed);

            if (i == 0)
                scene.MarkAsFinished();
        }

        scene.World.ToggleRedstonePower(topContact);
        scene.World.ToggleRedstonePower(contactAndRedstone);
        scene.Machines.RotateBearing(bearingPos, 10, speed);
        scene.World.RotateSection(contact, 0, 10, 0, speed);
    }

    internal static void PulseExtender(SceneBuilder scene)
    {
        scene.Title("pulse_extender");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        var circuitPos = new BlockPos(2, 1, 2);
        var leverPos = new BlockPos(4, 1, 2);

        scene.World.ModifyBlockEntityTag(circuitPos, nbt => nbt.PutInt("ScrollValue", 30));
        scene.World.ShowSection(scene.Select.LayersFrom(1).Subtract(scene.Select.Position(circuitPos)), Direction.UP);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(circuitPos), Direction.Down);
        scene.Idle(20);

        Vector3d circuitTop = Points.BlockSurface(circuitPos, Direction.Down) + Points.At(0, 3 / 16.0f, 0);
        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(circuitTop);
        scene.Idle(60);

        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 2, 1, 2));
        scene.Idle(2);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 2, 0, 1, 2));
        scene.Idle(15);

        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(new BlockPos(0, 1, 2)));
        scene.Idle(50);

        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 2, 1, 2));
        scene.Idle(30);
        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 2));
        scene.Idle(1);
        scene.World.ToggleRedstonePower(scene.Select.Position(0, 1, 2));
        scene.Idle(15);

        scene.Overlay.ShowText(40)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(new BlockPos(0, 1, 2)));
        scene.Idle(50);

        scene.Overlay.ShowRepeaterScrollInput(circuitPos, 60);
        scene.Overlay.ShowControls(circuitTop, PointFrom.Down, 60).RightClick();
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(circuitTop);
        scene.World.ModifyBlockEntityTag(circuitPos, nbt => nbt.PutInt("ScrollValue", 120));
        scene.Idle(70);

        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 2, 1, 2));
        scene.Idle(2);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 2, 0, 1, 2));
        scene.Idle(20);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 2, 1, 2));
        scene.Idle(15);
        scene.Overlay.ShowText(50)
            .Text()
            .PlaceNearTarget()
            .PointAt(circuitTop);
        scene.Idle(70);
        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 2));
        scene.Idle(1);
        scene.World.ToggleRedstonePower(scene.Select.Position(0, 1, 2));
        scene.Idle(15);
    }

    internal static void PulseRepeater(SceneBuilder scene)
    {
        scene.Title("pulse_repeater");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        var circuitPos = new BlockPos(2, 1, 2);
        var leverPos = new BlockPos(4, 1, 2);

        scene.World.ModifyBlockEntityTag(circuitPos, nbt => nbt.PutInt("ScrollValue", 30));
        scene.World.ShowSection(scene.Select.LayersFrom(1).Subtract(scene.Select.Position(circuitPos)), Direction.UP);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(circuitPos), Direction.Down);
        scene.Idle(20);

        Vector3d circuitTop = Points.BlockSurface(circuitPos, Direction.Down) + Points.At(0, 3 / 16.0f, 0);

        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 2, 1, 2));
        scene.Idle(30);
        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 2, 0, 1, 2));
        scene.Idle(2);
        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 2));
        scene.Idle(1);
        scene.World.ToggleRedstonePower(scene.Select.Position(0, 1, 2));
        scene.Idle(15);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(circuitTop);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 2, 1, 2));
        scene.Idle(70);

        scene.Overlay.ShowRepeaterScrollInput(circuitPos, 60);
        scene.Overlay.ShowControls(circuitTop, PointFrom.Down, 60).RightClick();
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(circuitTop);
        scene.World.ModifyBlockEntityTag(circuitPos, nbt => nbt.PutInt("ScrollValue", 120));
        scene.Idle(70);

        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 2, 1, 2));
        scene.Idle(60);
        scene.Overlay.ShowText(50)
            .Text()
            .PlaceNearTarget()
            .PointAt(circuitTop);
        scene.Idle(60);
        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 1, 2, 0, 1, 2));
        scene.Idle(2);
        scene.World.CycleProperty(circuitPos, "powering");
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 2));
        scene.Idle(1);
        scene.World.ToggleRedstonePower(scene.Select.Position(0, 1, 2));
    }

    internal static void PoweredLatch(SceneBuilder scene)
    {
        scene.Title("powered_latch");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        var circuitPos = new BlockPos(2, 1, 2);
        var buttonPos = new BlockPos(4, 1, 2);
        Vector3d circuitTop = Points.BlockSurface(circuitPos, Direction.Down) + Points.At(0, 3 / 16.0f, 0);

        scene.World.ShowSection(scene.Select.LayersFrom(1).Subtract(scene.Select.Position(circuitPos)), Direction.UP);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(circuitPos), Direction.Down);
        scene.Idle(20);

        scene.Overlay.ShowText(40)
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget()
            .PointAt(circuitTop);
        scene.Idle(50);

        scene.Effects.IndicateRedstone(buttonPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 0, 1, 2));
        scene.World.CycleProperty(circuitPos, "powering");
        scene.Idle(30);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 3, 1, 2));

        var bb = SceneBox.Of(circuitPos).Inflate(-0.48f, -0.45f, -0.05f).Move(0.575, -0.45, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb, bb, 40);
        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Green)
            .Text()
            .PlaceNearTarget()
            .PointAt(bb.Centre);
        scene.Idle(60);

        scene.Effects.IndicateRedstone(new BlockPos(2, 1, 0));
        scene.World.ToggleRedstonePower(scene.Select.FromTo(2, 1, 0, 2, 1, 1));
        scene.World.ToggleRedstonePower(scene.Select.FromTo(2, 1, 2, 0, 1, 2));
        scene.World.CycleProperty(circuitPos, "powering");
        scene.Idle(30);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(2, 1, 0, 2, 1, 1));

        bb = SceneBox.Of(circuitPos).Inflate(-0.05f, -0.45f, -0.48f).Move(0, -0.45, 0.575);
        var bb2 = SceneBox.Of(circuitPos).Inflate(-0.05f, -0.45f, -0.48f).Move(0, -0.45, -0.575);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb, bb, 40);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb2, bb2, 40);
        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Red)
            .Text()
            .PlaceNearTarget()
            .PointAt(bb2.Centre);
        scene.Idle(50);

        scene.AddKeyframe();
        scene.Idle(10);
        scene.Overlay.ShowControls(circuitTop, PointFrom.Down, 40).RightClick();
        scene.Idle(7);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(2, 1, 2, 0, 1, 2));
        scene.World.CycleProperty(circuitPos, "powering");
        scene.Idle(10);

        scene.Overlay.ShowText(50)
            .Text()
            .PlaceNearTarget()
            .PointAt(circuitTop);
        scene.Idle(60);

        scene.Overlay.ShowControls(circuitTop, PointFrom.Down, 40).RightClick();
        scene.Idle(7);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(2, 1, 2, 0, 1, 2));
        scene.World.CycleProperty(circuitPos, "powering");
        scene.Idle(10);
    }

    internal static void PoweredToggleLatch(SceneBuilder scene)
    {
        scene.Title("powered_toggle_latch");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        var circuitPos = new BlockPos(2, 1, 2);
        var buttonPos = new BlockPos(4, 1, 2);
        Vector3d circuitTop = Points.BlockSurface(circuitPos, Direction.Down) + Points.At(0, 3 / 16.0f, 0);

        scene.World.ShowSection(scene.Select.LayersFrom(1).Subtract(scene.Select.Position(circuitPos)), Direction.UP);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(circuitPos), Direction.Down);
        scene.Idle(20);

        scene.Overlay.ShowText(40)
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget()
            .PointAt(circuitTop);
        scene.Idle(50);

        scene.Effects.IndicateRedstone(buttonPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 0, 1, 2));
        scene.World.CycleProperty(circuitPos, "powering");
        scene.Idle(30);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 3, 1, 2));

        var bb = SceneBox.Of(circuitPos).Inflate(-0.48f, -0.45f, -0.05f).Move(0.575, -0.45, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Green, bb, bb, 40);
        scene.Overlay.ShowText(40)
            .ColorCode(Palette.Green)
            .Text()
            .PlaceNearTarget()
            .PointAt(bb.Centre);
        scene.Idle(60);

        scene.Effects.IndicateRedstone(buttonPos);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 0, 1, 2));
        scene.World.CycleProperty(circuitPos, "powering");
        scene.Idle(30);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(4, 1, 2, 3, 1, 2));
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Red, bb, bb, 40);
        scene.Overlay.ShowText(30)
            .ColorCode(Palette.Red)
            .Text()
            .PlaceNearTarget()
            .PointAt(bb.Centre);
        scene.Idle(50);

        scene.AddKeyframe();
        scene.Idle(10);
        scene.Overlay.ShowControls(circuitTop, PointFrom.Down, 40).RightClick();
        scene.Idle(7);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(2, 1, 2, 0, 1, 2));
        scene.World.CycleProperty(circuitPos, "powering");
        scene.Idle(10);

        scene.Overlay.ShowText(50)
            .Text()
            .PlaceNearTarget()
            .PointAt(circuitTop);
        scene.Idle(60);

        scene.Overlay.ShowControls(circuitTop, PointFrom.Down, 40).RightClick();
        scene.Idle(7);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(2, 1, 2, 0, 1, 2));
        scene.World.CycleProperty(circuitPos, "powering");
        scene.Idle(10);
    }

    internal static void AnalogLever(SceneBuilder scene)
    {
        scene.Title("analog_lever");
        scene.ConfigureBasePlate(0, 0, 5);

        BlockPos[] wireLocations = new BlockPos[]{new BlockPos(2, 1, 1), new BlockPos(2, 1, 0), new BlockPos(1, 1, 0),
            new BlockPos(0, 1, 0), new BlockPos(0, 1, 1), new BlockPos(0, 1, 2), new BlockPos(0, 1, 3),
            new BlockPos(0, 1, 4), new BlockPos(1, 1, 4), new BlockPos(2, 1, 4), new BlockPos(3, 1, 4),
            new BlockPos(4, 1, 4), new BlockPos(4, 1, 3), new BlockPos(4, 1, 2), new BlockPos(4, 1, 1)};

        Selection leverSelection = scene.Select.FromTo(2, 1, 2, 2, 2, 2);
        Selection lamp = scene.Select.Position(4, 1, 0);
        var leverPos = new BlockPos(2, 2, 2);
        Vector3d leverVec = Points.CenterOf(leverPos) + Points.At(0, -0.25, 0);

        scene.World.ShowSection(scene.Select.LayersFrom(0).Subtract(lamp).Subtract(leverSelection), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(lamp, Direction.Down);
        scene.Idle(10);

        scene.World.ShowSection(leverSelection, Direction.Down);
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(leverVec);
        scene.Idle(70);

        scene.Overlay.ShowControls(leverVec, PointFrom.Down, 40).RightClick();
        scene.Idle(7);
        for (int i = 0; i < 7; i++)
        {
            scene.Idle(2);
            int state = i + 1;
            scene.Machines.SetLever(leverSelection, state);
            scene.World.ModifyBlock(wireLocations[i], s => s.With("power", 8 - state), false);
            scene.Effects.IndicateRedstone(wireLocations[i]);
        }
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget()
            .PointAt(leverVec);
        scene.Idle(70);

        scene.Overlay.ShowControls(leverVec, PointFrom.Down, 40)
            .RightClick()
            .WhileSneaking();
        scene.Idle(7);
        for (int i = 7; i > 0; i--)
        {
            scene.Idle(2);
            int state = i - 1;
            if (i > 4)
            {
                scene.Machines.SetLever(leverSelection, state);
                scene.Effects.IndicateRedstone(wireLocations[state]);
            }
            scene.World.ModifyBlock(wireLocations[i], s => s.With("power", state > 2 ? 0 : 3 - state), false);
        }
        scene.World.ModifyBlock(wireLocations[0], s => s.With("power", 4), false);
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget()
            .PointAt(leverVec);
        scene.Idle(70);

        scene.Overlay.ShowControls(leverVec, PointFrom.Down, 40).RightClick();
        scene.Idle(7);
        for (int i = 0; i < 15; i++)
        {
            scene.Idle(2);
            int state = i + 1;
            if (i >= 4)
            {
                scene.Machines.SetLever(leverSelection, state);
                scene.Effects.IndicateRedstone(wireLocations[i]);
            }
            scene.World.ModifyBlock(wireLocations[i], s => s.With("power", 16 - state), false);
        }

        scene.World.ToggleRedstonePower(lamp);
        scene.Effects.IndicateRedstone(leverPos);
        scene.Effects.IndicateRedstone(new BlockPos(4, 1, 1));
        scene.Idle(20);
    }

    internal static void NixieTube(SceneBuilder scene)
    {
        scene.Title("nixie_tube");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0).Add(scene.Select.FromTo(2, 1, 1, 2, 1, 2)), Direction.UP);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(2, 1, 3), Direction.Down);
        scene.Idle(20);

        Selection tubes = scene.Select.FromTo(3, 1, 3, 1, 1, 3);

        scene.Effects.IndicateRedstone(new BlockPos(2, 1, 1));
        scene.Machines.SetLever(new BlockPos(2, 1, 1), 11);
        scene.World.ModifyBlock(new BlockPos(2, 1, 2), s => s.With("power", 11), false);
        scene.Machines.SetTubeStrength(tubes, 11);
        scene.Idle(20);

        Vector3d centerTube = Points.CenterOf(2, 1, 3);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(2, 1, 3), Direction.West));
        scene.Idle(70);

        scene.World.HideSection(scene.Select.Position(2, 1, 3), Direction.UP);
        scene.Idle(5);
        scene.World.HideSection(scene.Select.FromTo(2, 1, 1, 2, 1, 2), Direction.North);
        scene.Idle(10);
        scene.Machines.SetTubeStrength(tubes, 0);
        scene.World.ShowSection(tubes, Direction.Down);
        scene.Idle(20);

        ItemInstance clipboard = Named.Item("clipboard");
        scene.Overlay.ShowControls(centerTube + Points.At(1, 0.35, 0), PointFrom.Down, 40)
            .RightClick()
            .WithItem(clipboard);
        scene.Idle(7);

        for (int i = 0; i < 3; i++)
            scene.Machines.SetTubeText(new BlockPos(3 - i, 1, 3), "CREATE", i);

        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(4, 1, 3), Direction.Down);
        scene.Idle(10);
        scene.Special.CreateBirb(Points.TopOf(new BlockPos(0, 0, 3)), ParrotPose.Dance);

        scene.Idle(20);
        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text()
            .PointAt(Points.TopOf(new BlockPos(3, 1, 3)) + Points.At(-0.75, -0.05f, 0));
        scene.Idle(90);

        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(3, 1, 3), Direction.UP), PointFrom.Down, 30)
            .WithItem(Named.VanillaItem("blue_dye"));
        scene.Idle(7);
        scene.World.SetBlocks(scene.Select.FromTo(1, 1, 3, 3, 1, 3),
            Named.Block("blue_nixie_tube").With("facing", "west"), false);
        scene.Idle(10);
        scene.Overlay.ShowText(80)
            .ColorCode(Palette.Blue)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(new BlockPos(3, 1, 3)) + Points.At(-0.75, -0.05f, 0))
            .PlaceNearTarget();
        scene.Idle(60);
    }

    internal static void RedstoneLink(SceneBuilder scene)
    {
        scene.Title("redstone_link");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0).Add(scene.Select.FromTo(3, 1, 1, 2, 1, 1)), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 3, 0, 2, 3), Direction.Down);
        scene.Idle(10);

        Selection redstone = scene.Select.FromTo(3, 1, 1, 1, 1, 1);
        var leverPos = new BlockPos(3, 1, 1);
        var link1Pos = new BlockPos(1, 1, 1);
        var link2Pos = new BlockPos(1, 2, 2);
        var link3Pos = new BlockPos(3, 2, 2);
        Selection link1Select = scene.Select.Position(link1Pos);
        Selection link2Select = scene.Select.Position(link2Pos);
        Selection link3Select = scene.Select.Position(link3Pos);
        Vector3d link1Vec = Points.BlockSurface(link1Pos, Direction.Down) + Points.At(0, 3 / 16.0f, 0);
        Vector3d link2Vec = Points.BlockSurface(link2Pos, Direction.South) + Points.At(0, 0, -3 / 16.0f);
        Vector3d link3Vec = Points.BlockSurface(link3Pos, Direction.South) + Points.At(0, 0, -3 / 16.0f);

        scene.World.ShowSection(link1Select, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(link2Select, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(link3Select, Direction.Down);
        scene.Idle(10);

        scene.Overlay.ShowText(50)
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget()
            .PointAt(link1Vec);
        scene.Idle(60);

        scene.Overlay.ShowControls(link2Vec, PointFrom.Up, 40)
            .RightClick()
            .WhileSneaking();
        scene.Idle(7);
        scene.World.ModifyBlock(link2Pos, s => s.Cycle("receiver"), true);
        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .Text()
            .PlaceNearTarget()
            .PointAt(link2Vec);
        scene.Idle(60);

        scene.Overlay.ShowControls(link3Vec, PointFrom.Up, 40)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.World.ModifyBlock(link3Pos, s => s.Cycle("receiver"), true);
        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .Text()
            .PlaceNearTarget()
            .PointAt(link3Vec);
        scene.Idle(70);

        scene.AddKeyframe();
        scene.Idle(10);
        scene.World.ToggleRedstonePower(redstone);
        scene.Effects.IndicateRedstone(leverPos);
        scene.Idle(5);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(3, 2, 3, 1, 2, 2));
        scene.Effects.IndicateRedstone(link2Pos);
        scene.Effects.IndicateRedstone(link3Pos);

        scene.Idle(10);
        scene.Overlay.ShowText(70)
            .ColorCode(Palette.Green)
            .Text()
            .PlaceNearTarget()
            .PointAt(link2Vec);
        scene.Idle(80);
        scene.World.ToggleRedstonePower(redstone);
        scene.Idle(5);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(3, 2, 3, 1, 2, 2));
        scene.Idle(20);

        Vector3d frontSlot = link1Vec + Points.At(0, 0.025, -0.15);
        Vector3d backSlot = link1Vec + Points.At(0, 0.025, 0.15);
        Vector3d top2Slot = link2Vec + Points.At(0, 0.15, 0);
        Vector3d bottom2Slot = link2Vec + Points.At(0, -0.2, 0);
        Vector3d top3Slot = link3Vec + Points.At(0, 0.15, 0);
        Vector3d bottom3Slot = link3Vec + Points.At(0, -0.2, 0);

        scene.AddKeyframe();
        scene.Idle(10);
        scene.Overlay.ShowFilterSlotInput(frontSlot, Direction.UP, 100);
        scene.Overlay.ShowFilterSlotInput(backSlot, Direction.UP, 100);
        scene.Idle(10);

        scene.Overlay.ShowText(50)
            .Text()
            .PlaceNearTarget()
            .PointAt(backSlot);
        scene.Idle(60);

        ItemInstance iron = Named.VanillaItem("iron_ingot");
        ItemInstance gold = Named.VanillaItem("gold_ingot");
        ItemInstance sapling = Named.VanillaItem("oak_sapling");

        scene.Overlay.ShowControls(frontSlot, PointFrom.Up, 30).WithItem(iron);
        scene.Idle(7);
        scene.Overlay.ShowControls(backSlot, PointFrom.Down, 30).WithItem(sapling);
        scene.Machines.TuneLink(link1Select, false, iron);
        scene.Idle(7);
        scene.Machines.TuneLink(link1Select, true, sapling);
        scene.Idle(20);

        scene.Overlay.ShowControls(bottom2Slot, PointFrom.Up, 30).WithItem(iron);
        scene.Idle(7);
        scene.Overlay.ShowControls(top2Slot, PointFrom.Down, 30).WithItem(sapling);
        scene.Machines.TuneLink(link2Select, false, iron);
        scene.Idle(7);
        scene.Machines.TuneLink(link2Select, true, sapling);
        scene.Idle(20);

        scene.Overlay.ShowControls(bottom3Slot, PointFrom.Up, 30).WithItem(gold);
        scene.Idle(7);
        scene.Overlay.ShowControls(top3Slot, PointFrom.Down, 30).WithItem(sapling);
        scene.Machines.TuneLink(link3Select, false, gold);
        scene.Idle(7);
        scene.Machines.TuneLink(link3Select, true, sapling);
        scene.Idle(20);

        scene.World.ToggleRedstonePower(redstone);
        scene.Effects.IndicateRedstone(leverPos);
        scene.Idle(2);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 2, 2, 1, 2, 3));
        scene.Overlay.ShowText(90)
            .AttachKeyFrame()
            .Text()
            .PlaceNearTarget()
            .PointAt(link2Vec);

        scene.Idle(30);
        for (int i = 0; i < 4; i++)
        {
            if (i % 2 == 1)
                scene.Effects.IndicateRedstone(leverPos);
            scene.World.ToggleRedstonePower(redstone);
            scene.Idle(2);
            scene.World.ToggleRedstonePower(scene.Select.FromTo(1, 2, 2, 1, 2, 3));
            scene.Idle(20);
        }
    }
}

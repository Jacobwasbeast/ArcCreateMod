using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class KineticsScenes
{
    internal static void ShaftAsRelay(SceneBuilder scene)
    {
        scene.Title("shaft");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        var gaugePos = new BlockPos(0, 1, 2);
        Selection gauge = scene.Select.Position(gaugePos);
        scene.World.ShowSection(gauge, Direction.UP);
        scene.World.SetKineticSpeed(gauge, 0);

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(5, 1, 2), Direction.Down);
        scene.Idle(10);

        for (int i = 4; i >= 1; i--)
        {
            if (i == 2)
                scene.RotateCameraY(70);
            scene.Idle(5);
            scene.World.ShowSection(scene.Select.Position(i, 1, 2), Direction.Down);
        }

        scene.World.SetKineticSpeed(gauge, 64);
        scene.Effects.IndicateSuccess(gaugePos);
        scene.Idle(10);
        scene.Overlay.ShowText(1000)
            .PlaceNearTarget()
            .Text()
            .PointAt(Points.At(3, 1.5, 2.5));

        scene.Idle(20);
        scene.MarkAsFinished();
    }

    internal static void ShaftsCanBeEncased(SceneBuilder scene)
    {
        scene.Title("shaft_casing");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        Selection shaft = scene.Select.Cuboid(new BlockPos(0, 1, 2), new BlockPos(5, 0, 2));
        Selection andesite = scene.Select.Position(3, 1, 2);
        Selection brass = scene.Select.Position(1, 1, 2);

        scene.World.ShowSection(shaft, Direction.Down);
        scene.Idle(20);

        BlockState andesiteEncased = Named.Block("andesite_encased_shaft");
        ItemInstance andesiteCasingItem = Named.Item("andesite_casing");

        scene.Overlay.ShowControls(Points.TopOf(3, 1, 2), PointFrom.Down, 60)
            .RightClick()
            .WithItem(andesiteCasingItem);
        scene.Idle(7);
        scene.World.SetBlocks(andesite, andesiteEncased.With("axis", "x"), true);
        scene.World.SetKineticSpeed(shaft, 32);
        scene.Idle(10);

        BlockState brassEncased = Named.Block("brass_encased_shaft");
        ItemInstance brassCasingItem = Named.Item("brass_casing");

        scene.Overlay.ShowControls(Points.TopOf(1, 0, 2), PointFrom.Up, 60)
            .RightClick()
            .WithItem(brassCasingItem);
        scene.Idle(7);
        scene.World.SetBlocks(brass, brassEncased.With("axis", "x"), true);
        scene.World.SetKineticSpeed(shaft, 32);

        scene.Idle(10);
        scene.Overlay.ShowText(100)
            .PlaceNearTarget()
            .Text()
            .PointAt(Points.TopOf(1, 1, 2));
        scene.Idle(70);
    }

    internal static void CogAsRelay(SceneBuilder scene)
    {
        scene.Title("cogwheel");
        scene.ConfigureBasePlate(0, 0, 5);
        var gauge = new BlockPos(4, 1, 1);
        Selection gaugeSelect = scene.Select.Position(gauge);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.World.ShowSection(gaugeSelect, Direction.UP);
        scene.World.SetKineticSpeed(gaugeSelect, 0);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(1, 1, 3, 1, 1, 5), Direction.Down);
        scene.Idle(10);

        for (int i = 1; i <= 4; i++)
        {
            scene.Idle(5);
            if (i == 2)
                scene.World.ShowSection(scene.Select.Position(0, 1, 2), Direction.Down);
            scene.World.ShowSection(scene.Select.Position(i, 1, 2), Direction.Down);
        }

        scene.World.SetKineticSpeed(gaugeSelect, 64);
        scene.Effects.IndicateSuccess(gauge);
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(0, 1, 2), Direction.East));

        scene.Idle(60);
        scene.World.ShowSection(scene.Select.FromTo(1, 1, 1, 2, 1, 1), Direction.South);
        scene.Idle(10);
        scene.Effects.RotationDirectionIndicator(new BlockPos(1, 1, 1));
        scene.Effects.RotationDirectionIndicator(new BlockPos(2, 1, 1));
        scene.Idle(20);
        scene.Overlay.ShowText(100)
            .Text()
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.North));
        scene.Idle(70);
    }

    internal static void LargeCogAsRelay(SceneBuilder scene)
    {
        scene.Title("large_cogwheel");
        scene.ConfigureBasePlate(1, 1, 5);
        scene.World.SetBlock(new BlockPos(4, 2, 3), Named.Block("large_cogwheel").With("axis", "x"), false);

        scene.ShowBasePlate();
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Layer(1), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(3, 2, 4), Direction.North);

        for (int i = 3; i >= 1; i--)
        {
            scene.Idle(5);
            if (i == 3)
                scene.World.ShowSection(scene.Select.Position(3, 2, 5), Direction.Down);
            scene.World.ShowSection(scene.Select.Position(3, 2, i), Direction.Down);
        }

        scene.Overlay.ShowText(70)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(3, 1, 4));
        scene.Idle(70);
        scene.World.HideSection(scene.Select.FromTo(3, 2, 1, 3, 2, 5), Direction.South);

        scene.Idle(15);
        scene.World.ModifyBlock(new BlockPos(3, 2, 3), s => s.With("axis", "x"), false);
        scene.World.SetKineticSpeed(scene.Select.FromTo(1, 2, 3, 5, 2, 3), 16);
        scene.World.ShowSection(scene.Select.Position(4, 2, 3), Direction.West);

        for (int i = 3; i >= 1; i--)
        {
            scene.Idle(5);
            if (i == 3)
                scene.World.ShowSection(scene.Select.Position(5, 2, 3), Direction.Down);
            scene.World.ShowSection(scene.Select.Position(i, 2, 3), Direction.Down);
        }

        scene.Idle(5);
        scene.Overlay.ShowText(90)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 3), Direction.West));
        scene.Effects.RotationSpeedIndicator(new BlockPos(3, 1, 3));
        scene.Effects.RotationSpeedIndicator(new BlockPos(4, 2, 3));
        scene.Idle(60);
    }

    internal static void CogsSpeedUp(SceneBuilder scene)
    {
        scene.Title("cog_speedup");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(5, 1, 2, 4, 1, 2), Direction.Down);
        scene.Idle(10);

        var lowerCog = new BlockPos(3, 1, 2);
        var upperCog = new BlockPos(3, 2, 3);
        BlockState largeCogState = Named.Block("large_cogwheel").With("axis", "x");
        BlockState smallCogState = Named.Block("cogwheel").With("axis", "x");

        scene.World.SetBlock(lowerCog, largeCogState, false);
        scene.World.SetBlock(upperCog, smallCogState, false);
        BlockPos upperShaftEnd = upperCog.West(3);
        BlockPos lowerShaftEnd = lowerCog.West(3);

        scene.World.SetKineticSpeed(scene.Select.FromTo(upperCog, upperShaftEnd), -64);
        scene.World.ShowSection(scene.Select.FromTo(lowerCog, upperCog), Direction.East);
        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(upperCog, Direction.West));
        scene.Idle(80);

        Selection gaugesSelect = scene.Select.FromTo(0, 1, 2, 2, 2, 3);
        scene.World.ShowSection(gaugesSelect, Direction.Down);
        scene.Overlay.ShowText(80)
            .Text()
            .ColorCode(Palette.Green)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 3), Direction.North));
        scene.Idle(30);
        scene.Effects.RotationSpeedIndicator(upperCog);
        scene.Idle(60);

        scene.Overlay.ShowText(30)
            .SharedText("rpm32")
            .ColorCode(Palette.Fast)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(upperShaftEnd, Direction.West));
        scene.Idle(5);
        scene.Overlay.ShowText(30)
            .SharedText("rpm16")
            .ColorCode(Palette.Medium)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(lowerShaftEnd, Direction.West));
        scene.Idle(45);

        scene.World.SetKineticSpeed(scene.Select.FromTo(lowerCog, upperShaftEnd), 0);
        SectionElement cogs = scene.World.MakeSectionIndependent(scene.Select.FromTo(lowerCog, upperCog));
        scene.World.MoveSection(cogs, Points.At(0, 1, 0), 5);
        scene.Idle(5);
        scene.World.RotateSection(cogs, 180, 0, 0, 10);
        scene.Idle(10);
        scene.World.SetBlock(lowerCog, smallCogState, false);
        scene.World.SetBlock(upperCog, largeCogState, false);
        scene.World.RotateSection(cogs, 180, 0, 0, 0);
        scene.World.MoveSection(cogs, Points.At(0, -1, 0), 5);
        scene.Idle(5);

        scene.World.SetKineticSpeed(scene.Select.FromTo(lowerCog, lowerShaftEnd), 32);
        scene.World.SetKineticSpeed(scene.Select.FromTo(upperCog, upperShaftEnd), -16);

        scene.Overlay.ShowText(80)
            .Text()
            .ColorCode(Palette.Red)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 3), Direction.North));
        scene.Idle(10);
        scene.Effects.RotationSpeedIndicator(upperCog);
        scene.Idle(80);

        scene.Overlay.ShowText(60)
            .SharedText("rpm8")
            .ColorCode(Palette.Slow)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(upperShaftEnd, Direction.West));
        scene.Idle(5);
        scene.Overlay.ShowText(60)
            .SharedText("rpm16")
            .ColorCode(Palette.Medium)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(lowerShaftEnd, Direction.West));
        scene.Idle(40);
    }

    internal static void CogwheelsCanBeEncased(SceneBuilder scene)
    {
        scene.Title("cogwheel_casing");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        Selection large1 = scene.Select.Position(4, 1, 3);
        Selection small1 = scene.Select.FromTo(3, 1, 2, 3, 2, 2);
        Selection small2 = scene.Select.Position(2, 1, 2);
        Selection large2 = scene.Select.FromTo(1, 1, 3, 1, 1, 4);
        Selection shaft2 = scene.Select.Position(2, 2, 2);

        scene.World.SetKineticSpeed(shaft2, 0);
        scene.Idle(10);

        scene.World.ShowSection(large1, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(small1, Direction.Down);
        scene.World.ShowSection(small2, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(large2, Direction.East);
        scene.Idle(20);

        BlockState andesiteEncased = Named.Block("andesite_encased_cogwheel");
        ItemInstance andesiteCasingItem = Named.Item("andesite_casing");

        scene.Overlay.ShowControls(Points.TopOf(3, 0, 2), PointFrom.Up, 100)
            .RightClick()
            .WithItem(andesiteCasingItem);
        scene.Idle(7);
        scene.World.SetBlocks(scene.Select.Position(3, 1, 2),
            andesiteEncased.With("axis", "y").With("top_shaft", "true"), true);
        scene.World.SetKineticSpeed(scene.Select.Position(3, 1, 2), -32);
        scene.Idle(15);

        scene.Overlay.ShowControls(Points.TopOf(2, 1, 2), PointFrom.Down, 30)
            .RightClick()
            .WithItem(andesiteCasingItem);
        scene.Idle(7);
        scene.World.SetBlocks(small2, andesiteEncased.With("axis", "y"), true);
        scene.World.SetKineticSpeed(small2, 32);
        scene.Idle(15);

        BlockState brassEncased = Named.Block("brass_encased_large_cogwheel");
        ItemInstance brassCasingItem = Named.Item("brass_casing");

        scene.Overlay.ShowControls(Points.TopOf(1, 0, 3), PointFrom.Up, 60)
            .RightClick()
            .WithItem(brassCasingItem);
        scene.Idle(7);
        scene.World.SetBlocks(scene.Select.Position(1, 1, 3), brassEncased.With("axis", "y"), true);
        scene.World.SetKineticSpeed(scene.Select.Position(1, 1, 3), -16);

        scene.Idle(10);
        scene.Overlay.ShowText(70)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.TopOf(1, 1, 3));
        scene.Idle(80);

        SectionElement shaftLink = scene.World.ShowIndependentSection(shaft2, Direction.Down);
        scene.Idle(15);
        scene.Overlay.ShowText(90)
            .PlaceNearTarget()
            .ColorCode(Palette.Red)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.CenterOf(2, 2, 2));
        scene.Idle(90);

        scene.World.MoveSection(shaftLink, Points.At(0, 0.5f, 0), 10);
        scene.Idle(10);

        scene.AddKeyframe();
        Vector3d wrenchHere = Points.TopOf(2, 1, 2) + Points.At(0.25, 0, -0.25);
        scene.Overlay.ShowControls(wrenchHere, PointFrom.Right, 25)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.World.CycleProperty(new BlockPos(2, 1, 2), "top_shaft");
        scene.Idle(15);
        scene.World.MoveSection(shaftLink, Points.At(0, -0.5f, 0), 10);
        scene.Idle(10);
        scene.World.SetKineticSpeed(shaft2, 32);
        scene.Effects.RotationDirectionIndicator(new BlockPos(2, 2, 2));
        scene.Idle(20);

        scene.Overlay.ShowText(90)
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .Text()
            .PointAt(wrenchHere + Points.At(-0.5, 0, 0.5));
        scene.Idle(40);

        scene.Overlay.ShowControls(wrenchHere, PointFrom.Right, 25)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.World.CycleProperty(new BlockPos(2, 1, 2), "top_shaft");
        scene.World.SetKineticSpeed(shaft2, 0);
    }

    internal static void Gearbox(SceneBuilder scene)
    {
        scene.Title("gearbox");
        scene.ConfigureBasePlate(1, 1, 5);
        scene.SetSceneOffsetY(-1);

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 6, 3, 2, 5), Direction.UP);
        scene.Idle(10);

        var largeCogBack = new BlockPos(3, 2, 4);
        var largeCogLeft = new BlockPos(4, 2, 3);
        var largeCogFront = new BlockPos(3, 2, 2);
        var largeCogRight = new BlockPos(2, 2, 3);

        scene.World.ShowSection(scene.Select.Position(largeCogBack), Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(largeCogLeft), Direction.West);
        scene.World.ShowSection(scene.Select.Position(largeCogLeft.East()), Direction.West);
        scene.World.ShowSection(scene.Select.Position(largeCogRight), Direction.East);
        scene.World.ShowSection(scene.Select.Position(largeCogRight.West()), Direction.East);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(largeCogFront), Direction.South);
        scene.World.ShowSection(scene.Select.Position(largeCogFront.North()), Direction.South);

        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .ColorCode(Palette.Red)
            .PointAt(Points.BlockSurface(largeCogRight.West(), Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(80);
        Selection gearbox = scene.Select.Position(3, 2, 3);
        scene.World.HideSection(scene.Select.FromTo(4, 2, 2, 2, 2, 4).Subtract(gearbox), Direction.UP);
        scene.Idle(20);

        BlockState defaultState = Named.Block("shaft");
        BlockState cogState = Named.Block("cogwheel");
        scene.World.SetBlock(largeCogBack, defaultState.With("axis", "z"), false);
        scene.World.SetBlock(largeCogFront, defaultState.With("axis", "z"), false);
        scene.World.SetBlock(largeCogRight, defaultState.With("axis", "x"), false);
        scene.World.SetBlock(largeCogLeft, defaultState.With("axis", "x"), false);
        scene.World.ShowSection(scene.Select.FromTo(4, 2, 2, 2, 2, 4), Direction.Down);

        scene.Idle(20);
        scene.Overlay.ShowText(80)
            .ColorCode(Palette.Green)
            .PointAt(Points.TopOf(3, 2, 3))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();

        scene.Idle(90);
        scene.World.SetBlock(largeCogFront.North(), cogState.With("axis", "z"), true);
        scene.World.SetBlock(largeCogRight.West(), cogState.With("axis", "x"), true);
        scene.Idle(10);
        scene.Effects.RotationDirectionIndicator(largeCogFront.North());
        scene.Effects.RotationDirectionIndicator(largeCogRight.West());
        scene.Idle(15);
        scene.Overlay.ShowText(60)
            .PointAt(Points.At(3, 2.5, 3))
            .PlaceNearTarget()
            .Text();

        scene.Idle(70);

        scene.World.HideSection(scene.Select.FromTo(1, 2, 3, 2, 2, 3), Direction.West);
        scene.World.HideSection(scene.Select.FromTo(4, 2, 3, 5, 2, 3), Direction.East);
        scene.World.SetBlock(largeCogBack.South(), cogState.With("axis", "z"), true);
        scene.Idle(10);

        scene.Effects.RotationDirectionIndicator(largeCogFront.North());
        scene.Effects.RotationDirectionIndicator(largeCogBack.South());
        scene.Idle(15);
        scene.Overlay.ShowText(60)
            .PointAt(Points.CenterOf(3, 2, 5))
            .PlaceNearTarget()
            .Text();
    }

    internal static void Clutch(SceneBuilder scene)
    {
        scene.Title("clutch");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        var leverPos = new BlockPos(3, 1, 0);
        scene.World.ShowSection(scene.Select.FromTo(leverPos, leverPos.South()), Direction.UP);

        var gaugePos = new BlockPos(0, 1, 2);
        Selection gauge = scene.Select.Position(gaugePos);
        scene.World.ShowSection(gauge, Direction.UP);
        scene.World.SetKineticSpeed(gauge, 0);

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(5, 1, 2), Direction.Down);
        scene.Idle(10);

        for (int i = 4; i >= 1; i--)
        {
            scene.Idle(5);
            scene.World.ShowSection(scene.Select.Position(i, 1, 2), Direction.Down);
        }

        var clutch = new BlockPos(3, 1, 2);

        scene.World.SetKineticSpeed(gauge, 32);
        scene.Effects.IndicateSuccess(gaugePos);
        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(clutch));

        scene.Idle(60);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.South(2)));
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.SetKineticSpeed(scene.Select.FromTo(0, 1, 2, 2, 1, 2), 0);
        scene.Idle(10);

        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .ColorCode(Palette.Red)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(clutch));

        scene.Idle(70);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.South(2)));
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.SetKineticSpeed(scene.Select.FromTo(0, 1, 2, 2, 1, 2), 32);
        scene.Effects.IndicateSuccess(gaugePos);
    }

    internal static void Gearshift(SceneBuilder scene)
    {
        scene.Title("gearshift");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        var leverPos = new BlockPos(3, 1, 0);
        scene.World.ShowSection(scene.Select.FromTo(leverPos, leverPos.South()), Direction.UP);

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(5, 1, 2), Direction.Down);
        scene.Idle(10);

        for (int i = 4; i >= 1; i--)
        {
            scene.Idle(5);
            scene.World.ShowSection(scene.Select.Position(i, 1, 2), Direction.Down);
        }

        var gearshift = new BlockPos(3, 1, 2);
        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .PlaceNearTarget()
            .Text()
            .PointAt(Points.TopOf(gearshift));

        scene.Idle(60);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.South(2)));
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ModifyKineticSpeed(scene.Select.FromTo(0, 1, 2, 2, 2, 2), f => -f);
        scene.Effects.RotationDirectionIndicator(gearshift.East(2));
        scene.Effects.RotationDirectionIndicator(gearshift.West(2));
        scene.Idle(30);

        scene.Overlay.ShowText(50)
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(gearshift));

        for (int i = 0; i < 3; i++)
        {
            scene.Idle(60);
            scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.South(2)));
            scene.Effects.IndicateRedstone(leverPos);
            scene.World.ModifyKineticSpeed(scene.Select.FromTo(0, 1, 2, 2, 2, 2), f => -f);
            scene.Effects.RotationDirectionIndicator(gearshift.East(2));
            scene.Effects.RotationDirectionIndicator(gearshift.West(2));
        }
    }

    internal static void CreativeMotor(SceneBuilder scene)
    {
        scene.Title("creative_motor");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        var motor = new BlockPos(3, 1, 2);

        for (int i = 0; i < 3; i++)
        {
            scene.Idle(5);
            scene.World.ShowSection(scene.Select.Position(1 + i, 1, 2), Direction.Down);
        }

        scene.Idle(10);
        scene.Effects.RotationSpeedIndicator(motor);
        scene.Overlay.ShowText(50)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(motor));
        scene.Idle(70);

        Vector3d blockSurface = Points.BlockSurface(motor, Direction.North) + Points.At(1 / 16.0f, 0, 3 / 16.0f);
        scene.Overlay.ShowFilterSlotInput(blockSurface, Direction.North, 80);
        scene.Overlay.ShowControls(blockSurface, PointFrom.Down, 60).RightClick();
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(blockSurface);
        scene.Idle(10);
        scene.Idle(50);
        scene.World.ModifyKineticSpeed(scene.Select.FromTo(1, 1, 2, 3, 1, 2), f => 4 * f);
        scene.Idle(10);

        scene.Effects.RotationSpeedIndicator(motor);
    }

    internal static void WaterWheel(SceneBuilder scene)
    {
        scene.Title("water_wheel");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 3, 3, 2, 3), Direction.Down);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);

        var gaugePos = new BlockPos(1, 2, 2);

        for (int i = 0; i < 4; i++)
        {
            scene.Idle(5);
            scene.World.ShowSection(scene.Select.FromTo(gaugePos.East(i).Below(), gaugePos.East(i)), Direction.Down);
        }

        scene.Idle(10);

        for (int i = 0; i < 2; i++)
        {
            scene.Idle(5);
            scene.World.ShowSection(scene.Select.Position(3, 3, 3 - i), Direction.Down);
        }
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), -8);
        scene.Effects.IndicateSuccess(gaugePos);

        var wheel = new BlockPos(3, 2, 2);
        scene.Effects.RotationSpeedIndicator(wheel);
        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(wheel));
        scene.Idle(10);

        var bb = SceneBox.Of(wheel).Inflate(1 / 16.0f, 0, 0);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, new object(), bb.Move(0, 1, 0).Contract(0, 0.75, 0), 80);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, new object(), bb.Move(0, 0, -1).Contract(0, 0, -0.75),
            75);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, new object(), bb.Move(0, -1, 0).Contract(0, -0.75, 0),
            70);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, new object(), bb.Move(0, 0, 1).Contract(0, 0, 0.75), 65);
        scene.Idle(75);

        scene.AddKeyframe();
        scene.World.ShowSection(scene.Select.Position(3, 3, 1), Direction.Down);
        for (int i = 0; i < 2; i++)
        {
            scene.Idle(5);
            scene.World.ShowSection(scene.Select.Position(3, 2 - i, 1), Direction.Down);
        }

        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .Text()
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(wheel, Direction.North));

        scene.Idle(80);

        scene.AddKeyframe();

        SectionElement water = scene.World.MakeSectionIndependent(scene.Select.FromTo(3, 1, 1, 3, 3,
            1).Add(scene.Select.FromTo(3, 3, 2, 3, 3, 3)));
        scene.World.MoveSection(water, Points.At(1, 0.5, -0.5), 15);
        scene.Idle(5);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);

        scene.Idle(5);
        ItemInstance crimsonPlanks = Named.VanillaItem("crimson_planks");
        scene.Overlay.ShowControls(Points.TopOf(wheel), PointFrom.Down, 20)
            .RightClick()
            .WithItem(crimsonPlanks);
        scene.Idle(7);
        scene.Machines.CoverWheel(wheel, crimsonPlanks);
        scene.Overlay.ShowText(50)
            .Text()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(wheel, Direction.West));
        scene.Idle(40);

        ItemInstance birchPlanks = Named.VanillaItem("birch_planks");
        scene.Overlay.ShowControls(Points.TopOf(wheel), PointFrom.Down, 20)
            .RightClick()
            .WithItem(birchPlanks);
        scene.Idle(7);
        scene.Machines.CoverWheel(wheel, birchPlanks);
        scene.Idle(40);

        ItemInstance junglePlanks = Named.VanillaItem("jungle_planks");
        scene.Overlay.ShowControls(Points.TopOf(wheel), PointFrom.Down, 20)
            .RightClick()
            .WithItem(junglePlanks);
        scene.Idle(7);
        scene.Machines.CoverWheel(wheel, junglePlanks);
        scene.Idle(20);

        scene.World.MoveSection(water, Points.At(-1, -0.5, 0.5), 15);
        scene.Idle(10);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), -8);
        scene.Effects.IndicateSuccess(gaugePos);
    }

    internal static void LargeWaterWheel(SceneBuilder scene)
    {
        scene.Title("large_water_wheel");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0).Subtract(scene.Select.Position(3, 0, 0)), Direction.UP);
        SectionElement strip = scene.World.ShowIndependentSection(scene.Select.FromTo(1, 0, 0, 1, 0, 4), Direction.UP);
        scene.World.MoveSection(strip, Points.At(2, 0, 0), 0);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 3, 3, 2, 3), Direction.Down);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);

        var gaugePos = new BlockPos(1, 1, 2);

        for (int i = 0; i < 4; i++)
        {
            scene.Idle(5);
            if (i == 0)
                scene.World.HideIndependentSection(strip, Direction.Down);
            scene.World.ShowSection(scene.Select.Position(gaugePos.East(i)), Direction.Down);
        }

        scene.Idle(10);

        for (int i = 0; i < 3; i++)
        {
            scene.Idle(5);
            scene.World.ShowSection(scene.Select.Position(3, 3, 3 - i), Direction.Down);
        }
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), -4);
        scene.Effects.IndicateSuccess(gaugePos);

        var wheel = new BlockPos(3, 1, 2);
        scene.Effects.RotationSpeedIndicator(wheel);
        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(wheel));
        scene.Idle(10);

        var bb = SceneBox.Of(wheel).Inflate(0.125, 1, 1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, new object(), bb.Move(0, 3, 0).Contract(0, 2.75, 0), 80);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, new object(), bb.Move(0, 0, -3).Contract(0, 0, -2.75),
            75);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, new object(), bb.Move(0, -3, 0).Contract(0, -2.75, 0),
            70);
        scene.Idle(5);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, new object(), bb.Move(0, 0, 3).Contract(0, 0, 2.75), 65);
        scene.Idle(75);

        scene.AddKeyframe();
        scene.World.ShowSection(scene.Select.Position(3, 3, 0), Direction.Down);
        for (int i = 0; i < 3; i++)
        {
            scene.Idle(5);
            scene.World.ShowSection(scene.Select.Position(3, 2 - i, 0), Direction.Down);
        }

        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .Text()
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(wheel, Direction.North));

        scene.Idle(80);

        scene.Idle(10);
        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .ColorCode(Palette.White)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(gaugePos, Direction.North));

        scene.Idle(78);
        scene.Overlay.ShowText(60)
            .Text()
            .ColorCode(Palette.White)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(gaugePos, Direction.West));

        scene.Idle(80);

        scene.AddKeyframe();

        SectionElement water = scene.World.MakeSectionIndependent(scene.Select.FromTo(3, 0, 0, 3, 3,
            0).Add(scene.Select.FromTo(3, 3, 1, 3, 3, 3)));
        scene.World.MoveSection(water, Points.At(1, 0.5, -0.5), 15);
        scene.Idle(5);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);

        BlockPos target = wheel.South().Above();

        scene.Idle(5);
        ItemInstance crimsonPlanks = Named.VanillaItem("crimson_planks");
        scene.Overlay.ShowControls(Points.TopOf(target), PointFrom.Down, 20)
            .RightClick()
            .WithItem(crimsonPlanks);
        scene.Idle(7);
        scene.Machines.CoverWheel(wheel, crimsonPlanks);
        scene.Overlay.ShowText(50)
            .Text()
            .ColorCode(Palette.Blue)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(target, Direction.West));
        scene.Idle(40);

        ItemInstance birchPlanks = Named.VanillaItem("birch_planks");
        scene.Overlay.ShowControls(Points.TopOf(target), PointFrom.Down, 20)
            .RightClick()
            .WithItem(birchPlanks);
        scene.Idle(7);
        scene.Machines.CoverWheel(wheel, birchPlanks);
        scene.Idle(40);

        ItemInstance junglePlanks = Named.VanillaItem("jungle_planks");
        scene.Overlay.ShowControls(Points.TopOf(target), PointFrom.Down, 20)
            .RightClick()
            .WithItem(junglePlanks);
        scene.Idle(7);
        scene.Machines.CoverWheel(wheel, junglePlanks);
        scene.Idle(20);

        scene.World.MoveSection(water, Points.At(-1, -0.5, 0.5), 15);
        scene.Idle(10);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), -4);
        scene.Effects.IndicateSuccess(gaugePos);
    }

    internal static void HandCrank(SceneBuilder scene)
    {
        scene.Title("hand_crank");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        var gaugePos = new BlockPos(1, 3, 3);
        var handlePos = new BlockPos(2, 2, 2);
        Selection handleSelect = scene.Select.Position(handlePos);

        scene.World.ShowSection(scene.Select.LayersFrom(1).Subtract(handleSelect), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(handleSelect, Direction.Down);
        scene.Idle(20);

        Vector3d centerOf = Points.CenterOf(handlePos);
        Vector3d sideOf = centerOf + Points.At(-0.5, 0, 0);

        scene.Overlay.ShowText(70)
            .Text()
            .PlaceNearTarget()
            .PointAt(sideOf);
        scene.Idle(80);

        scene.Overlay.ShowControls(centerOf, PointFrom.Down, 40).RightClick();
        scene.Idle(7);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 32);
        scene.World.ModifyKineticSpeed(scene.Select.Column(1, 3), f => f * -2);
        scene.Effects.RotationDirectionIndicator(handlePos);
        scene.Effects.IndicateSuccess(gaugePos);
        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(sideOf);

        scene.Idle(35);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);
        scene.Idle(15);

        scene.Overlay.ShowControls(centerOf, PointFrom.Down, 40)
            .RightClick()
            .WhileSneaking();
        scene.Idle(7);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), -32);
        scene.World.ModifyKineticSpeed(scene.Select.Column(1, 3), f => f * -2);
        scene.Effects.RotationDirectionIndicator(handlePos);
        scene.Effects.IndicateSuccess(gaugePos);
        scene.Idle(10);
        scene.Overlay.ShowText(90)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(sideOf);

        scene.Idle(35);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);
        scene.Idle(45);
    }

    internal static void ValveHandle(SceneBuilder scene)
    {
        scene.Title("valve_handle");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        Selection armS = scene.Select.FromTo(3, 2, 3, 1, 2, 3);
        var bearing = new BlockPos(2, 2, 2);
        var valvePos = new BlockPos(2, 2, 1);
        Vector3d centerOf = Points.CenterOf(valvePos);
        Vector3d sideOf = centerOf + Points.At(-0.5, 0, 0);
        Vector3d topOf = centerOf + Points.At(0, 0.5, 0);

        scene.World.ShowSection(scene.Select.FromTo(bearing, bearing.Below()), Direction.Down);
        scene.Idle(3);
        SectionElement contraption = scene.World.ShowIndependentSection(armS, Direction.North);
        scene.Idle(3);
        SectionElement valve = scene.World.ShowIndependentSection(scene.Select.Position(valvePos), Direction.South);
        scene.World.RotateSection(valve, 0, 0, 45, 0);
        scene.Idle(20);

        scene.Overlay.ShowText(70)
            .Text()
            .PlaceNearTarget()
            .PointAt(sideOf);

        scene.Idle(20);
        scene.World.RotateSection(valve, 0, 0, 45, 15);
        scene.World.RotateSection(contraption, 0, 0, 45, 15);
        scene.Machines.RotateBearing(bearing, 45, 15);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 16);
        scene.Idle(15);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);
        scene.Idle(60);

        Vector3d blockSurface = Points.CenterOf(valvePos) + Points.At(0, 0, 4 / 16.0f);
        var point = SceneBox.At(blockSurface);
        SceneBox expanded = point.Inflate(1 / 8.0f, 1 / 8.0f, 1 / 16.0f);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, blockSurface, point, 1);
        scene.Idle(1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, blockSurface, expanded, 80);
        scene.Overlay.ShowControls(blockSurface, PointFrom.Down, 60).RightClick();
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(blockSurface);

        scene.Idle(70);
        scene.Overlay.ShowControls(topOf, PointFrom.Down, 40).RightClick();
        scene.Idle(7);
        scene.World.RotateSection(valve, 0, 0, 90, 30);
        scene.World.RotateSection(contraption, 0, 0, 90, 30);
        scene.Machines.RotateBearing(bearing, 90, 30);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 16);

        scene.Idle(10);
        scene.Overlay.ShowText(40)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(sideOf);

        scene.Idle(20);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);

        scene.Idle(25);
        scene.Overlay.ShowControls(topOf, PointFrom.Down, 40)
            .RightClick()
            .WhileSneaking();
        scene.Idle(7);
        scene.World.RotateSection(valve, 0, 0, -90, 30);
        scene.World.RotateSection(contraption, 0, 0, -90, 30);
        scene.Machines.RotateBearing(bearing, -90, 30);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), -16);

        scene.Idle(10);
        scene.Overlay.ShowText(50)
            .Text()
            .PlaceNearTarget()
            .PointAt(sideOf);

        scene.Idle(15);
        scene.World.SetKineticSpeed(scene.Select.Everywhere(), 0);
        scene.Idle(40);

        blockSurface = Points.TopOf(bearing) + Points.At(0, 0, -1 / 8.0f);
        point = SceneBox.At(blockSurface);
        expanded = point.Inflate(1 / 8.0f, 0, 1 / 8.0f);

        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, blockSurface, point, 1);
        scene.Idle(1);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.White, blockSurface, expanded, 80);
        scene.Idle(10);
        scene.Overlay.ShowText(70)
            .Text()
            .PlaceNearTarget()
            .PointAt(blockSurface);

        scene.Idle(90);

        scene.AddKeyframe();
        scene.Overlay.ShowControls(topOf, PointFrom.Down, 40)
            .RightClick()
            .WithItem(Named.VanillaItem("blue_dye"));
        scene.Idle(7);
        scene.World.ModifyBlock(valvePos, s => Named.Block("blue_valve_handle").With("facing", "north"), true);
        scene.Idle(10);
        scene.Overlay.ShowText(70)
            .Text()
            .PlaceNearTarget()
            .ColorCode(Palette.Blue)
            .PointAt(sideOf);
        scene.Idle(60);
    }

    internal static void SequencedGearshift(SceneBuilder scene)
    {
        scene.Title("sequenced_gearshift");
        scene.ConfigureBasePlate(1, 0, 5);
        scene.ShowBasePlate();

        Selection redstone = scene.Select.FromTo(3, 1, 0, 3, 1, 1);

        scene.World.ShowSection(scene.Select.Position(6, 0, 3).Add(redstone), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(6, 1, 2, 4, 1, 2), Direction.Down);

        var gearshiftPos = new BlockPos(3, 1, 2);
        Selection gearshiftSelection = scene.Select.Position(gearshiftPos);
        var bearingPos = new BlockPos(1, 1, 2);
        var buttonPos = new BlockPos(3, 1, 0);
        Selection outputKinetics = scene.Select.FromTo(3, 1, 2, 1, 1, 2);

        scene.World.SetKineticSpeed(gearshiftSelection, 0);
        scene.Idle(10);

        scene.World.ShowSection(gearshiftSelection, Direction.Down);
        scene.Idle(10);

        scene.World.ShowSection(scene.Select.FromTo(2, 1, 2, 1, 1, 2), Direction.East);
        scene.Idle(10);

        Vector3d top = Points.TopOf(gearshiftPos);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(top)
            .PlaceNearTarget();
        scene.Idle(80);

        scene.Overlay.ShowControls(top, PointFrom.Down, 40).RightClick();
        scene.Idle(7);
        scene.Overlay.ShowOutlineWithText(gearshiftSelection, 50)
            .ColorCode(Palette.Blue)
            .Text()
            .PointAt(top)
            .PlaceNearTarget();
        scene.Idle(60);

        SectionElement contraption = scene.World.ShowIndependentSection(scene.Select.FromTo(0, 3, 2, 0, 0, 2),
            Direction.East);
        scene.World.ConfigureCenterOfRotation(contraption, Points.CenterOf(bearingPos));

        scene.Idle(20);
        scene.World.ToggleRedstonePower(redstone);
        scene.Effects.IndicateRedstone(buttonPos);
        scene.World.CycleProperty(gearshiftPos, "state");
        scene.World.SetKineticSpeed(outputKinetics, 16);
        scene.Machines.RotateBearing(bearingPos, 90, 40);
        scene.World.RotateSection(contraption, 90, 0, 0, 40);
        scene.Effects.RotationDirectionIndicator(gearshiftPos.West());
        scene.Idle(20);
        scene.World.ToggleRedstonePower(redstone);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PointAt(top);

        scene.World.CycleProperty(gearshiftPos, "state");
        scene.World.SetKineticSpeed(outputKinetics, -32);
        scene.Machines.RotateBearing(bearingPos, -180, 40);
        scene.World.RotateSection(contraption, -180, 0, 0, 40);
        scene.Effects.RotationDirectionIndicator(gearshiftPos.West());
        scene.Idle(40);

        scene.World.CycleProperty(gearshiftPos, "state");
        scene.World.SetKineticSpeed(outputKinetics, 0);
        scene.Idle(20);

        scene.World.CycleProperty(gearshiftPos, "state");
        scene.World.SetKineticSpeed(outputKinetics, 16);
        scene.Machines.RotateBearing(bearingPos, 90, 40);
        scene.World.RotateSection(contraption, 90, 0, 0, 40);
        scene.Effects.RotationDirectionIndicator(gearshiftPos.West());
        scene.Idle(40);

        scene.World.CycleProperty(gearshiftPos, "state");
        scene.World.CycleProperty(gearshiftPos, "state");
        scene.World.SetKineticSpeed(outputKinetics, 0);

        scene.Idle(20);
        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(Points.TopOf(new BlockPos(3, 0, 1)));
        scene.Idle(80);

        scene.Idle(20);
        scene.World.ToggleRedstonePower(redstone);
        scene.Effects.IndicateRedstone(buttonPos);

        scene.World.CycleProperty(gearshiftPos, "state");
        scene.World.SetKineticSpeed(outputKinetics, 16);
        scene.Machines.RotateBearing(bearingPos, 90, 40);
        scene.World.RotateSection(contraption, 90, 0, 0, 40);
        scene.Effects.RotationDirectionIndicator(gearshiftPos.West());
        scene.Idle(20);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(new BlockPos(3, 0, 1)));

        scene.World.HideSection(redstone, Direction.North);
        scene.Idle(15);

        var wire = new BlockPos(5, 1, 0);
        Selection nixie = scene.Select.Position(4, 1, 0);
        scene.World.CycleProperty(new BlockPos(4, 1, 0), "facing");
        scene.World.CycleProperty(new BlockPos(4, 1, 0), "facing");

        SectionElement comparator = scene.World.ShowIndependentSection(scene.Select.FromTo(5, 1, 1, 4, 1, 0),
            Direction.South);
        scene.World.MoveSection(comparator, Points.At(-2, 0, 0), 0);
        scene.World.ToggleRedstonePower(scene.Select.Position(5, 1, 1));
        scene.World.CycleProperty(wire, "power");
        scene.Machines.SetTubeStrength(nixie, 1);

        scene.Idle(5);

        scene.World.CycleProperty(gearshiftPos, "state");
        scene.World.SetKineticSpeed(outputKinetics, -32);
        scene.Machines.RotateBearing(bearingPos, -180, 40);
        scene.World.RotateSection(contraption, -180, 0, 0, 40);
        scene.Effects.RotationDirectionIndicator(gearshiftPos.West());
        scene.World.CycleProperty(wire, "power");
        scene.Machines.SetTubeStrength(nixie, 2);
        scene.Idle(40);

        scene.World.CycleProperty(gearshiftPos, "state");
        scene.World.SetKineticSpeed(outputKinetics, 0);
        scene.World.CycleProperty(wire, "power");
        scene.Machines.SetTubeStrength(nixie, 3);
        scene.Idle(20);

        scene.World.CycleProperty(gearshiftPos, "state");
        scene.World.SetKineticSpeed(outputKinetics, 16);
        scene.Machines.RotateBearing(bearingPos, 90, 40);
        scene.World.RotateSection(contraption, 90, 0, 0, 40);
        scene.Effects.RotationDirectionIndicator(gearshiftPos.West());
        scene.World.CycleProperty(wire, "power");
        scene.Machines.SetTubeStrength(nixie, 4);
        scene.Idle(40);

        scene.World.CycleProperty(gearshiftPos, "state");
        scene.World.CycleProperty(gearshiftPos, "state");
        scene.World.ModifyBlock(wire, s => s.With("power", 0), false);
        scene.World.ToggleRedstonePower(scene.Select.Position(5, 1, 1));
        scene.Machines.SetTubeStrength(nixie, 0);
        scene.World.SetKineticSpeed(outputKinetics, 0);
    }

    internal static void SpeedController(SceneBuilder scene)
    {
        scene.Title("rotation_speed_controller");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        var cogPos = new BlockPos(1, 2, 1);
        Selection gaugeSelect = scene.Select.Position(1, 2, 3);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 0.5f);
        scene.World.SetKineticSpeed(gaugeSelect, 0);
        scene.World.ShowSection(scene.Select.FromTo(5, 1, 1, 2, 1, 1), Direction.Down);
        scene.World.ShowSection(scene.Select.FromTo(1, 1, 3, 1, 2, 3), Direction.Down);
        scene.Idle(10);
        SectionElement rsc = scene.World.ShowIndependentSection(scene.Select.Position(0, 1, 1), Direction.Down);
        scene.World.MoveSection(rsc, Points.At(1, 0, 0), 0);
        SectionElement rsc2 = scene.World.ShowIndependentSection(scene.Select.Position(1, 1, 1), Direction.Down);
        scene.World.MoveSection(rsc2, Points.At(0, -100, 0), 0);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(1, 2, 1), Direction.Down);
        scene.Idle(15);
        scene.Effects.IndicateSuccess(cogPos);
        scene.World.MoveSection(rsc2, Points.At(0, 100, 0), 0);
        scene.World.MoveSection(rsc, Points.At(0, -100, 0), 0);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(1, 2, 2), Direction.Down);
        scene.Idle(10);
        scene.World.SetKineticSpeed(gaugeSelect, 8);
        scene.Effects.IndicateSuccess(new BlockPos(1, 2, 3));

        scene.Overlay.ShowText(90)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(cogPos, Direction.North))
            .Text();
        scene.Idle(100);

        Vector3d inputVec = Points.At(1.5, 1.75 - 1 / 16.0f, 1);
        scene.Overlay.ShowFilterSlotInput(inputVec, Direction.North, 60);

        scene.Overlay.ShowText(70)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .PointAt(inputVec)
            .Text();
        scene.Idle(80);

        scene.Overlay.ShowControls(inputVec, PointFrom.Up, 40).RightClick();
        scene.Idle(15);
        scene.World.MultiplyKineticSpeed(scene.Select.FromTo(1, 2, 1, 1, 2, 3), 4);
        scene.Effects.RotationSpeedIndicator(cogPos);
        scene.Idle(55);
        scene.MarkAsFinished();

        scene.Overlay.ShowControls(inputVec, PointFrom.Up, 30).RightClick();
        scene.Idle(15);
        scene.World.MultiplyKineticSpeed(scene.Select.FromTo(1, 2, 1, 1, 2, 3), 4);
        scene.Effects.RotationSpeedIndicator(cogPos);
        scene.Idle(55);

        scene.Overlay.ShowControls(inputVec, PointFrom.Up, 30).RightClick();
        scene.Idle(15);
        scene.World.MultiplyKineticSpeed(scene.Select.FromTo(1, 2, 1, 1, 2, 3), -0.05f);
        scene.Effects.RotationSpeedIndicator(cogPos);
        scene.Idle(35);
    }

    internal static void Speedometer(SceneBuilder scene)
    {
        Gauge(scene, true);
    }

    internal static void Stressometer(SceneBuilder scene)
    {
        Gauge(scene, false);
    }

    private static void Gauge(SceneBuilder scene, bool speed)
    {
        scene.Title(speed ? "speedometer" : "stressometer");
        scene.ConfigureBasePlate(1, 0, 5);

        var gaugePos = new BlockPos(2, 1, 3);

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        for (int x = 6; x >= 0; x--)
        {
            scene.Idle(2);
            scene.World.ShowSection(scene.Select.Position(x, 1, 3), Direction.Down);
        }
        scene.Idle(10);

        BlockState gauge = Named.Block(speed ? "speedometer" : "stressometer").With("facing", "up")
            .With("axis_along_first", "true");
        scene.World.SetBlock(gaugePos, gauge, true);
        scene.World.SetKineticSpeed(scene.Select.Position(gaugePos), 32);
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.TopOf(gaugePos))
            .PlaceNearTarget();
        scene.Idle(90);

        if (speed)
        {
            scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 4);
            scene.Effects.RotationSpeedIndicator(new BlockPos(6, 1, 3));
            scene.Idle(5);
            scene.Effects.IndicateSuccess(gaugePos);
        }
        else
        {
            BlockState state = Named.Block("crushing_wheel").With("axis", "x");
            scene.World.SetBlock(new BlockPos(5, 1, 3), state, true);
            scene.World.SetKineticSpeed(scene.Select.Position(5, 1, 3), 32);
            scene.World.ModifyBlockEntityTag(gaugePos, nbt => nbt.PutFloat("Value", 0.5f));
            scene.Effects.IndicateRedstone(gaugePos);
            scene.Idle(20);
            scene.World.SetBlock(new BlockPos(4, 1, 3), state, true);
            scene.World.SetKineticSpeed(scene.Select.Position(4, 1, 3), 32);
            scene.World.ModifyBlockEntityTag(gaugePos, nbt => nbt.PutFloat("Value", 0.9f));
            scene.Effects.IndicateRedstone(gaugePos);
            scene.Idle(10);
        }

        scene.Idle(30);

        Vector3d blockSurface = Points.BlockSurface(gaugePos, Direction.North);
        scene.Overlay.ShowControls(blockSurface, PointFrom.Right, 80).WithItem(Named.Item("goggles"));
        scene.Idle(7);
        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Medium)
            .PointAt(blockSurface)
            .PlaceNearTarget();
        scene.Idle(100);

        Selection comparator = scene.Select.FromTo(2, 1, 1, 2, 1, 2);
        scene.World.ShowSection(comparator, Direction.South);
        scene.Idle(10);
        scene.World.ToggleRedstonePower(comparator);
        scene.Effects.IndicateRedstone(new BlockPos(2, 1, 2));
        scene.Idle(20);

        scene.Overlay.ShowText(120)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .PointAt(Points.CenterOf(2, 1, 2) + Points.At(0, -0.35, 0))
            .PlaceNearTarget();
        scene.Idle(130);
        scene.MarkAsFinished();
    }

    internal static void CreativeMotorMojang(SceneBuilder scene)
    {
        scene.Title("creative_motor_mojang");
        scene.SetNextUpEnabled(false);
        scene.ConfigureBasePlate(0, 0, 15);
        scene.ScaleSceneView(0.55f);
        scene.ShowBasePlate();
        scene.Idle(15);
        scene.World.ShowSection(scene.Select.FromTo(12, 1, 7, 12, 1, 2), Direction.West);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(5, 1, 2, 7, 2, 1), Direction.East);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(7, 1, 3, 7, 1, 8), Direction.North);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.Position(7, 2, 8), Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.Position(4, 1, 4), Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.Position(4, 1, 6), Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.Position(3, 1, 10), Direction.South);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.Position(1, 1, 11), Direction.East);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.Position(11, 1, 3), Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(11, 2, 3, 11, 2, 7), Direction.North);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(8, 1, 2, 10, 1, 2), Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.Position(11, 1, 2), Direction.South);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(6, 1, 8, 5, 1, 8), Direction.East);
        scene.RotateCameraY(-90);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.Position(12, 1, 10), Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.Position(11, 1, 12), Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(8, 1, 8, 11, 1, 8), Direction.West);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(5, 2, 8, 5, 3, 8), Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(8, 1, 5, 8, 2, 7), Direction.West);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(7, 3, 9, 8, 3, 8), Direction.UP);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(6, 3, 7, 9, 3,
            7).Add(scene.Select.FromTo(6, 3, 8, 6, 3, 10)).Add(scene.Select.FromTo(7, 3, 10, 9, 3,
            10)).Add(scene.Select.FromTo(9, 3, 7, 9, 3, 9)), Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(10, 4, 7, 6, 4, 10), Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.FromTo(8, 1, 13, 8, 2, 11), Direction.North);
        scene.Idle(3);
        scene.Idle(20);
    }
}

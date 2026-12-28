using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes;

internal static class GantryScenes
{
    internal static void IntroForPinion(SceneBuilder scene)
    {
        Intro(scene, true);
    }

    internal static void IntroForShaft(SceneBuilder scene)
    {
        Intro(scene, false);
    }

    private static void Intro(SceneBuilder scene, bool pinion)
    {
        string id = "gantry_" + (pinion ? "carriage" : "shaft");
        scene.Title(id);

        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -2 * f);
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Layer(1), Direction.Down);
        scene.Idle(10);
        SectionElement gantry = scene.World.ShowIndependentSection(scene.Select.Layer(2), Direction.Down);
        scene.Idle(10);

        var centralShaft = new BlockPos(2, 1, 2);

        scene.World.MoveSection(gantry, Points.At(-4, 0, 0), 60);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.CenterOf(centralShaft));
        scene.Idle(80);

        scene.World.HideIndependentSection(gantry, Direction.UP);
        scene.Idle(10);
        gantry = scene.World.ShowIndependentSection(scene.Select.Layer(2), Direction.Down);
        Vector3d gantryTop = Points.TopOf(4, 2, 2);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => 0.0f);
        scene.Overlay.ShowText(40)
            .AttachKeyFrame()
            .Text()
            .PointAt(gantryTop)
            .PlaceNearTarget();
        scene.Idle(30);

        Selection planks = scene.Select.Position(5, 3, 1);

        scene.World.ShowSectionAndMerge(scene.Select.LayersFrom(3).Subtract(planks), Direction.Down, gantry);
        scene.World.ReplaceBlocks(scene.Select.FromTo(5, 3, 2, 3, 4, 2), Named.VanillaBlock("oak_planks"), false);
        scene.Idle(10);
        scene.World.ShowSectionAndMerge(planks, Direction.South, gantry);

        scene.Idle(10);
        scene.Overlay.ShowOutline(Palette.Green, "glue",
            scene.Select.Position(3, 4,
            2).Add(scene.Select.FromTo(3, 3, 2, 5, 3, 2)).Add(scene.Select.Position(5, 3, 1)), 40);
        scene.Overlay.ShowControls(Points.CenterOf(new BlockPos(3, 3, 2)), PointFrom.Up, 40)
            .WithItem(Named.Item("super_glue"));
        scene.Effects.SuperGlue(new BlockPos(5, 3, 1), Direction.South, true);
        scene.Idle(20);
        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .SharedText("movement_anchors")
            .PointAt(Points.BlockSurface(new BlockPos(3, 3, 2), Direction.West))
            .PlaceNearTarget();
        scene.Idle(80);

        scene.World.ModifyKineticSpeed(scene.Select.Layer(0), f => 32.0f);
        scene.World.ModifyKineticSpeed(scene.Select.Layer(1), f => -64.0f);

        scene.World.MoveSection(gantry, Points.At(-4, 0, 0), 60);
        scene.Idle(20);
        scene.MarkAsFinished();
    }

    internal static void Redstone(SceneBuilder scene)
    {
        scene.Title("gantry_redstone");
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);

        Selection leverRedstone = scene.Select.FromTo(3, 1, 0, 3, 1, 1);
        Selection shaft = scene.Select.FromTo(0, 1, 2, 4, 1, 2);
        Selection shaftAndCog = scene.Select.FromTo(0, 1, 2, 5, 1, 2);

        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0).Add(leverRedstone), Direction.UP);

        scene.Idle(10);
        scene.World.ShowSection(shaftAndCog, Direction.Down);
        scene.Idle(10);

        var gantryPos = new BlockPos(4, 2, 2);
        SectionElement gantry = scene.World.ShowIndependentSection(scene.Select.Position(gantryPos), Direction.Down);
        scene.Idle(15);
        scene.World.MoveSection(gantry, Points.At(-3, 0, 0), 40);
        scene.Idle(40);

        scene.World.ToggleRedstonePower(shaft);
        scene.World.ToggleRedstonePower(scene.Select.Position(3, 1, 0));
        scene.World.ToggleRedstonePower(scene.Select.Position(3, 1, 1));
        scene.Effects.IndicateRedstone(new BlockPos(3, 1, 0));
        scene.World.ModifyKineticSpeed(scene.Select.Position(gantryPos), f => 32.0f);
        scene.Idle(40);

        var cogPos = new BlockPos(1, 2, 1);
        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .PointAt(Points.CenterOf(cogPos.Below().South()))
            .Text()
            .PlaceNearTarget();
        scene.Idle(70);

        Selection cogSelection = scene.Select.Position(cogPos);
        scene.World.ShowSection(cogSelection, Direction.South);
        scene.World.ModifyKineticSpeed(cogSelection, f => 32.0f);
        scene.Overlay.ShowText(180)
            .ColorCode(Palette.Green)
            .PointAt(Points.BlockSurface(cogPos, Direction.North))
            .Text()
            .PlaceNearTarget();
        scene.Idle(10);

        scene.Effects.RotationSpeedIndicator(cogPos);
        scene.MarkAsFinished();
    }

    internal static void Travel(SceneBuilder scene)
    {
        scene.Title("gantry_direction");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(10);

        Selection shaftAndGearshiftAndLever = scene.Select.FromTo(0, 1, 2, 5, 2, 2);
        Selection shafts = scene.Select.FromTo(0, 1, 2, 3, 1, 2);

        scene.World.ShowSection(shaftAndGearshiftAndLever, Direction.Down);
        scene.Overlay.ShowText(60)
            .Text()
            .PointAt(Points.At(2, 1.5, 2.5))
            .PlaceNearTarget();
        scene.Idle(60);

        SectionElement gantry1 = scene.World.ShowIndependentSection(scene.Select.Position(0, 1, 3), Direction.North);
        SectionElement gantry2 = scene.World.ShowIndependentSection(scene.Select.Position(3, 1, 3), Direction.North);
        scene.Idle(10);

        scene.World.MoveSection(gantry1, Points.At(1, 0, 0), 20);
        scene.World.MoveSection(gantry2, Points.At(-1, 0, 0), 20);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.TopOf(1, 1, 3))
            .PlaceNearTarget();
        scene.Idle(80);

        var lastShaft = new BlockPos(0, 1, 2);
        bool flip = true;

        for (int i = 0; i < 3; i++)
        {
            scene.World.ModifyBlocks(scene.Select.FromTo(4, 1, 2, 4, 2, 2), s => s.Cycle("powered"),
                false);
            scene.Effects.IndicateRedstone(new BlockPos(4, 2, 2));
            scene.World.MoveSection(gantry1, Points.At(flip ? -1 : 1, 0, 0), 20);
            scene.World.MoveSection(gantry2, Points.At(flip ? 1 : -1, 0, 0), 20);
            scene.World.ModifyKineticSpeed(shafts, f => -f);
            scene.Effects.RotationDirectionIndicator(lastShaft.East(flip ? 1 : 0));
            scene.Idle(20);

            if (i == 0)
            {
                scene.Overlay.ShowText(80)
                    .AttachKeyFrame()
                    .Text()
                    .PointAt(Points.BlockSurface(lastShaft, Direction.West))
                    .PlaceNearTarget();
            }

            scene.Idle(30);
            flip = !flip;
        }

        Selection kinetics = scene.Select.FromTo(0, 2, 3, 3, 3, 3);
        Selection gears1 = scene.Select.FromTo(0, 1, 3, 0, 3, 3);
        Selection gears2 = scene.Select.FromTo(3, 1, 3, 3, 3, 3);

        scene.World.ShowSection(kinetics, Direction.Down);
        scene.World.ShowSection(scene.Select.FromTo(0, 1, 0, 4, 1, 1), Direction.South);
        scene.Idle(20);

        var leverPos = new BlockPos(4, 1, 0);
        scene.World.ModifyBlocks(scene.Select.FromTo(1, 1, 0, 3, 1, 1),
            s => s.With("power", 15), false);
        scene.World.ToggleRedstonePower(scene.Select.Position(leverPos));
        scene.World.ToggleRedstonePower(shafts);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ModifyKineticSpeed(gears1, f => -32.0f);
        scene.World.ModifyKineticSpeed(gears2, f => 32.0f);

        scene.Idle(20);
        scene.Overlay.ShowText(120)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.TopOf(0, 3, 3))
            .PlaceNearTarget();
        scene.Idle(20);

        foreach (bool flip2 in new[] { true, false })
        {
            scene.Effects.RotationDirectionIndicator(new BlockPos(0, 3, 3));
            scene.Effects.RotationDirectionIndicator(new BlockPos(3, 3, 3));

            scene.Idle(60);
            scene.World.ModifyBlocks(scene.Select.FromTo(4, 1, 2, 4, 2, 2), s => s.Cycle("powered"),
                false);
            scene.Effects.IndicateRedstone(new BlockPos(4, 2, 2));
            scene.World.ModifyKineticSpeed(gears1, f => -f);
            scene.World.ModifyKineticSpeed(gears2, f => -f);

            if (!flip2)
            {
                scene.Effects.RotationDirectionIndicator(new BlockPos(0, 3, 3));
                scene.Effects.RotationDirectionIndicator(new BlockPos(3, 3, 3));
                scene.MarkAsFinished();
            }
        }
    }

    internal static void Subgantry(SceneBuilder scene)
    {
        scene.Title("gantry_cascaded");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.SetSceneOffsetY(-1);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -2 * f);
        scene.World.ShowSection(scene.Select.Layer(0).Add(scene.Select.Column(5, 3)).Add(scene.Select.FromTo(2, 1, 3,
            4, 1, 3)), Direction.UP);
        scene.Idle(10);

        var gantryPos = new BlockPos(5, 1, 2);
        var gantryPos2 = new BlockPos(3, 2, 2);
        SectionElement gantry = scene.World.ShowIndependentSection(scene.Select.Position(gantryPos), Direction.South);
        scene.Idle(5);

        scene.World.ShowSectionAndMerge(scene.Select.FromTo(0, 1, 2, 4, 1, 2), Direction.East, gantry);
        scene.Idle(15);

        scene.World.MoveSection(gantry, Points.At(0, 2, 0), 40);
        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .Independent(20);
        scene.Idle(40);

        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => -f);
        scene.World.MoveSection(gantry, Points.At(0, -2, 0), 40);
        scene.Idle(40);

        SectionElement secondGantry = scene.World.ShowIndependentSection(scene.Select.Position(gantryPos2),
            Direction.Down);
        scene.Idle(15);
        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .Independent(20);
        scene.Idle(15);

        scene.World.MoveSection(gantry, Points.At(0, 2, 0), 40);
        scene.World.MoveSection(secondGantry, Points.At(0, 2, 0), 40);

        scene.Idle(40);
        var leverPos = new BlockPos(2, 1, 3);
        scene.World.ToggleRedstonePower(scene.Select.Position(leverPos));
        scene.World.ToggleRedstonePower(scene.Select.FromTo(3, 1, 3, 4, 1, 3));
        scene.World.ToggleRedstonePower(scene.Select.FromTo(5, 1, 3, 5, 4, 3));
        scene.World.ModifyKineticSpeed(scene.Select.FromTo(0, 1, 2, 5, 1, 2), f => -32.0f);
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.MoveSection(secondGantry, Points.At(-3, 0, 0), 60);

        scene.Idle(20);
        scene.Overlay.ShowText(120)
            .Text()
            .Independent(20);
    }
}

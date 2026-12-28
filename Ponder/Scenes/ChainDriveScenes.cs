using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Scenes;

internal static class ChainDriveScenes
{
    internal static void ChainDriveAsRelay(SceneBuilder scene)
    {
        scene.Title("chain_drive");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        var gaugePos = new BlockPos(0, 1, 3);
        Selection gauge = scene.Select.Position(gaugePos);
        scene.World.ShowSection(gauge, Direction.UP);
        scene.World.SetKineticSpeed(gauge, 0);

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(5, 1, 2, 4, 1, 2), Direction.Down);
        scene.Idle(10);

        for (int i = 0; i < 3; i++)
        {
            scene.Idle(5);
            scene.World.ShowSection(scene.Select.Position(3, 1, 2 - i), Direction.Down);
            if (i != 0)
                scene.World.ShowSection(scene.Select.Position(3, 1, 2 + i), Direction.Down);
        }

        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(gaugePos.East(2)), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(gaugePos.East()), Direction.Down);
        scene.Idle(5);

        scene.World.SetKineticSpeed(gauge, 64);
        scene.Effects.IndicateSuccess(gaugePos);
        scene.Idle(20);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(3, 1, 4), Direction.West));
        scene.Idle(60);

        Selection shafts = scene.Select.FromTo(2, 1, 0, 2, 1, 1);
        var rotatedECD = new BlockPos(3, 1, 0);
        Selection verticalShaft = scene.Select.FromTo(rotatedECD.Above(), rotatedECD.Above(2));

        scene.World.ShowSection(shafts, Direction.East);
        scene.Idle(10);
        scene.Effects.RotationDirectionIndicator(new BlockPos(2, 1, 0));
        scene.Effects.RotationDirectionIndicator(new BlockPos(2, 1, 1));
        scene.Idle(20);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(2, 1, 1), Direction.West));
        scene.Idle(50);
        scene.World.HideSection(shafts, Direction.West);
        scene.Idle(25);

        scene.AddKeyframe();
        scene.Overlay.ShowControls(Points.TopOf(rotatedECD), PointFrom.Down, 30)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.World.ModifyBlock(rotatedECD, s => s.With("axis", "y"), true);
        scene.Idle(40);

        scene.World.ShowSection(verticalShaft, Direction.Down);
        scene.Idle(10);

        scene.Effects.RotationDirectionIndicator(new BlockPos(3, 3, 0));
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.CenterOf(3, 2, 0));

        scene.MarkAsFinished();
    }

    internal static void AdjustableChainGearshift(SceneBuilder scene)
    {
        scene.Title("chain_gearshift");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.SetSceneOffsetY(-1);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);

        var leverPos = new BlockPos(3, 1, 0);
        var eastDrive = new BlockPos(3, 1, 2);

        BlockPos eastGauge = eastDrive.Above(3);
        BlockPos middleGauge = eastGauge.West().Below();
        BlockPos westGauge = eastGauge.West(2).Below(2);

        SectionElement lever = scene.World.ShowIndependentSection(scene.Select.FromTo(leverPos, leverPos.South()),
            Direction.UP);

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 3, 4, 2, 3), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.FromTo(eastDrive,
            eastDrive.West(2)).Add(scene.Select.Position(eastDrive.Above())), Direction.Down);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(eastDrive, Direction.North));
        scene.Idle(60);

        scene.World.ShowSection(scene.Select.FromTo(eastGauge, eastGauge.Below()), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(middleGauge, middleGauge.Below()), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(westGauge), Direction.Down);
        scene.Idle(5);

        foreach (BlockPos gauge in new BlockPos[] { eastGauge, middleGauge, westGauge })
        {
            scene.Idle(5);
            scene.Overlay.ShowText(50)
                .SharedText(gauge == eastGauge ? "rpm16_source" : "rpm16")
                .ColorCode(Palette.Medium)
                .PlaceNearTarget()
                .PointAt(Points.BlockSurface(gauge, Direction.North));
        }

        scene.Idle(60);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.South(2)));
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ModifyKineticSpeed(scene.Select.FromTo(westGauge.Below(), middleGauge), f => 2 * f);

        scene.Idle(10);

        var bb = SceneBox.Of(eastDrive);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, eastDrive, bb, 160);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Fast, eastDrive.West(),
            bb.Move(-2, 0, 0).ExpandTowards(15 / 16.0f, 0, 0), 160);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .ColorCode(Palette.Fast)
            .PointAt(Points.BlockSurface(eastDrive.West(2), Direction.West));
        scene.Idle(80);

        foreach (BlockPos gauge in new BlockPos[] { eastGauge, middleGauge, westGauge })
        {
            scene.Idle(5);
            scene.Overlay.ShowText(70)
                .SharedText(gauge == eastGauge ? "rpm16_source" : "rpm32")
                .ColorCode(gauge == eastGauge ? Palette.Medium : Palette.Fast)
                .PlaceNearTarget()
                .PointAt(Points.BlockSurface(gauge, Direction.North));
        }

        scene.Idle(80);

        scene.World.HideSection(scene.Select.FromTo(eastDrive, eastDrive.West(2)), Direction.South);
        scene.Idle(15);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.South(2)));
        Selection newDriveSelect = scene.Select.FromTo(eastDrive.South(2), eastDrive.South(2).West(2));
        SectionElement drives = scene.World.ShowIndependentSection(newDriveSelect, Direction.North);
        scene.World.ModifyKineticSpeed(scene.Select.FromTo(westGauge.Below(), middleGauge), f => 0.5f * f);
        scene.World.SetKineticSpeed(newDriveSelect, -32);
        scene.World.MoveSection(drives, Points.At(0, 0, -2), 0);
        scene.World.MoveSection(lever, Points.At(-2, 0, 0), 10);

        scene.Idle(40);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.South(1)));
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 4));
        BlockPos analogPos = leverPos.West(2);
        scene.Effects.IndicateRedstone(analogPos);
        scene.World.ModifyKineticSpeed(scene.Select.Position(westGauge), f => 0.5f * f);

        scene.Idle(10);

        bb = SceneBox.Of(eastDrive);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Medium, eastDrive, bb.ExpandTowards(-15 / 16.0f, 0, 0), 160);
        scene.Overlay.ChaseBoundingBoxOutline(Palette.Slow, eastDrive.West(), bb.Move(-2, 0, 0), 160);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .ColorCode(Palette.Slow)
            .PointAt(Points.BlockSurface(eastDrive.West(2), Direction.West));
        scene.Idle(80);

        foreach (BlockPos gauge in new BlockPos[] { eastGauge, middleGauge, westGauge })
        {
            scene.Idle(5);
            scene.Overlay.ShowText(180)
                .SharedText(gauge == westGauge ? "rpm8" : gauge == eastGauge ? "rpm16_source" : "rpm16")
                .ColorCode(gauge == westGauge ? Palette.Slow : Palette.Medium)
                .PlaceNearTarget()
                .PointAt(Points.BlockSurface(gauge, Direction.North));
        }

        scene.Idle(80);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(eastDrive.West(2), Direction.West));
        scene.Idle(100);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.South(2)));
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 4));
        scene.World.ModifyKineticSpeed(scene.Select.Position(westGauge), f => 2.0f * f);
        scene.World.HideIndependentSection(lever, Direction.UP);
        scene.Idle(15);

        scene.World.ShowSection(scene.Select.FromTo(analogPos, analogPos.South()), Direction.Down);

        scene.Idle(15);
        scene.Machines.SetLever(analogPos, 8);
        scene.World.ModifyBlock(analogPos.South(), s => s.With("power", 8), false);
        scene.World.ToggleRedstonePower(scene.Select.Position(1, 1, 4));
        scene.World.ModifyKineticSpeed(scene.Select.Position(westGauge), f => 0.75f * f);
        scene.Effects.IndicateRedstone(analogPos);

        scene.Idle(20);

        scene.Overlay.ShowText(100)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(eastDrive.West(2), Direction.West));
        scene.Idle(40);

        foreach (BlockPos gauge in new BlockPos[] { eastGauge, middleGauge, westGauge })
        {
            scene.Idle(5);
            TextSettings textBuilder = scene.Overlay.ShowText(180)
                .ColorCode(gauge == westGauge ? Palette.Slow : Palette.Medium)
                .PlaceNearTarget()
                .PointAt(Points.BlockSurface(gauge, Direction.North));
            if (gauge == westGauge)
                textBuilder.Text();
            else
                textBuilder.SharedText(gauge == eastGauge ? "rpm16_source" : "rpm16");
        }
    }
}

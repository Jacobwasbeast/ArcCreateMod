using System.Collections.Generic;
using ArcCreate.Belts;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class TunnelScenes
{
    internal static void Andesite(SceneBuilder scene)
    {
        scene.Title("andesite_tunnel");
        scene.ConfigureBasePlate(0, 0, 5);

        scene.Machines.EncaseBelt(new BlockPos(2, 1, 2), BeltCasing.Andesite, false);

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 5, 4, 1, 3), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 2, 0, 1, 2), Direction.South);
        scene.Idle(10);

        var tunnels = new List<SectionElement>();
        for (int i = 0; i < 3; i++)
        {
            tunnels.Add(scene.World.ShowIndependentSection(scene.Select.Position(1 + i, 2, 4), Direction.Down));
            scene.World.MoveSection(tunnels[i], Points.At(0, 0, -2), 0);
            scene.Idle(4);
        }

        for (int i = 0; i < 3; i++)
        {
            scene.Machines.EncaseBelt(new BlockPos(1 + i, 1, 2), BeltCasing.Andesite, false);
            scene.Idle(4);
        }

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(new BlockPos(1, 2, 2)))
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        for (int i = 0; i < 3; i++)
        {
            scene.Machines.EncaseBelt(new BlockPos(1 + i, 1, 2), BeltCasing.None, false);
            scene.World.HideIndependentSection(tunnels[i], Direction.UP);
            scene.Idle(4);
        }
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.FromTo(2, 1, 0, 0, 1, 1), Direction.South);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(2, 2, 2), Direction.Down);
        scene.Idle(10);
        scene.Machines.EncaseBelt(new BlockPos(2, 1, 2), BeltCasing.Andesite, false);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.North))
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.Overlay.ShowControls(Points.TopOf(new BlockPos(4, 1, 2)), PointFrom.Down, 20)
            .WithItem(Named.Item("copper_ingot"));
        scene.Idle(7);
        scene.World.CreateItemOnBelt(new BlockPos(4, 1, 2), Direction.UP, Named.Item("copper_ingot", 64));
        scene.Idle(40);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1 / 16.0f);
        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(2, 1, 0), Direction.West))
            .PlaceNearTarget();
        scene.Idle(90);
        scene.Overlay.ShowText(80)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(0, 1, 2), Direction.UP))
            .PlaceNearTarget();
        scene.Idle(90);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 16.0f);
    }

    internal static void Brass(SceneBuilder scene)
    {
        scene.Title("brass_tunnel");
        scene.ConfigureBasePlate(1, 0, 5);
        scene.Machines.EncaseBelt(new BlockPos(3, 1, 2), BeltCasing.Brass, false);

        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(5, 1, 5, 5, 1, 3), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(5, 1, 2, 1, 1, 2), Direction.South);
        scene.Idle(10);

        var tunnels = new List<SectionElement>();
        for (int i = 0; i < 3; i++)
        {
            tunnels.Add(scene.World.ShowIndependentSection(scene.Select.Position(2 + i, 2, 4), Direction.Down));
            scene.World.MoveSection(tunnels[i], Points.At(0, 0, -2), 0);
            scene.Idle(4);
        }

        for (int i = 0; i < 3; i++)
        {
            scene.Machines.EncaseBelt(new BlockPos(2 + i, 1, 2), BeltCasing.Brass, false);
            scene.Idle(4);
        }

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(new BlockPos(2, 2, 2)))
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        for (int i = 0; i < 3; i++)
        {
            scene.Machines.EncaseBelt(new BlockPos(2 + i, 1, 2), BeltCasing.None, false);
            scene.World.HideIndependentSection(tunnels[i], Direction.UP);
            scene.Idle(4);
        }
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 0, 1, 1, 1), Direction.South);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(3, 2, 2), Direction.Down);
        scene.Idle(10);
        scene.Machines.EncaseBelt(new BlockPos(3, 1, 2), BeltCasing.Brass, false);
        scene.Idle(10);

        var tunnelPos = new BlockPos(3, 2, 2);
        foreach (Direction d in DirectionPlane.Horizontal.Iterator())
        {
            if (d == Direction.South)
                continue;
            Vector3d filter = GetTunnelFilterVec(tunnelPos, d);
            scene.Overlay.ShowFilterSlotInput(filter, d, 40);
            scene.Idle(3);
        }

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PointAt(GetTunnelFilterVec(tunnelPos, Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.RotateCameraY(70);

        scene.Idle(20);
        Vector3d tunnelFilterVec = GetTunnelFilterVec(tunnelPos, Direction.East);
        scene.Overlay.ShowFilterSlotInput(tunnelFilterVec, Direction.East, 10);
        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PointAt(tunnelFilterVec)
            .PlaceNearTarget()
            .Text();
        ItemInstance copper = Named.Item("copper_ingot");
        scene.Processing.SetTunnelFilter(tunnelPos, Direction.East, copper);
        scene.Overlay.ShowControls(tunnelFilterVec, PointFrom.Down, 30).WithItem(copper);
        ItemInstance zinc = Named.Item("zinc_ingot");
        scene.World.CreateItemOnBelt(new BlockPos(5, 1, 2), Direction.East, zinc);
        scene.Idle(70);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), -2);
        scene.Idle(20);
        scene.RotateCameraY(-70);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), -0.5f);
        scene.Idle(20);
        scene.Processing.SetTunnelFilter(tunnelPos, Direction.East, ItemInstance.Empty);

        tunnelFilterVec = GetTunnelFilterVec(tunnelPos, Direction.North);
        scene.Overlay.ShowFilterSlotInput(tunnelFilterVec, Direction.North, 40);
        tunnelFilterVec = GetTunnelFilterVec(tunnelPos, Direction.West);
        scene.Overlay.ShowFilterSlotInput(tunnelFilterVec, Direction.West, 40);
        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PointAt(tunnelFilterVec)
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.Overlay.ShowControls(tunnelFilterVec, PointFrom.Left, 30).WithItem(copper);
        scene.Processing.SetTunnelFilter(tunnelPos, Direction.West, copper);
        scene.Idle(4);
        tunnelFilterVec = GetTunnelFilterVec(tunnelPos, Direction.North);
        scene.Overlay.ShowControls(tunnelFilterVec, PointFrom.Right, 30).WithItem(zinc);
        scene.Processing.SetTunnelFilter(tunnelPos, Direction.North, zinc);

        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1.5f);
        for (int i = 0; i < 6; i++)
        {
            scene.World.CreateItemOnBelt(new BlockPos(5, 1, 2), Direction.East, i % 2 == 0 ? zinc : copper);
            scene.Idle(12);
        }

        scene.Idle(30);
        scene.Processing.SetTunnelFilter(tunnelPos, Direction.North, ItemInstance.Empty);
        scene.Processing.SetTunnelFilter(tunnelPos, Direction.West, ItemInstance.Empty);
        scene.Idle(10);

        Vector3d tunnelTop = Points.TopOf(tunnelPos);
        scene.Overlay.ShowCenteredScrollInput(tunnelPos, Direction.UP, 120);
        scene.Overlay.ShowText(120)
            .AttachKeyFrame()
            .PointAt(tunnelTop)
            .PlaceNearTarget()
            .Text();
        for (int i = 0; i < 3; i++)
        {
            scene.Idle(40);
            scene.World.CreateItemOnBelt(new BlockPos(5, 1, 2), Direction.East, Named.Item("brass_ingot", 63));
        }
        scene.Idle(30);

        scene.World.HideSection(scene.Select.Position(3, 2, 2), Direction.UP);
        scene.Idle(5);
        scene.World.HideSection(scene.Select.FromTo(5, 1, 2, 1, 1, 0), Direction.UP);
        scene.Idle(15);

        SectionElement newBelt = scene.World.ShowIndependentSection(scene.Select.FromTo(3, 3, 2, 0, 3,
            4).Add(scene.Select.FromTo(5, 3, 3, 4, 3, 3)), Direction.Down);
        scene.World.MoveSection(newBelt, Points.At(0, -2, -1), 0);
        scene.Idle(15);
        for (int i = 0; i < 3; i++)
        {
            scene.Idle(4);
            scene.World.ShowSectionAndMerge(scene.Select.Position(3, 4, 2 + i), Direction.Down, newBelt);
        }

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(3, 1, 1, 3, 2, 3), 80)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(90);

        ItemInstance item1 = Named.VanillaItem("carrot");
        ItemInstance item2 = Named.VanillaItem("honey_bottle");
        ItemInstance item3 = Named.VanillaItem("sweet_berries");

        tunnelFilterVec = GetTunnelFilterVec(tunnelPos, Direction.West);
        BlockPos newTunnelPos = tunnelPos.Above(2).South();
        scene.Overlay.ShowControls(tunnelFilterVec + Points.At(0, 0, -1), PointFrom.Right, 20).WithItem(item1);
        scene.Processing.SetTunnelFilter(newTunnelPos.North(), Direction.West, item1);
        scene.Idle(4);
        scene.Overlay.ShowControls(tunnelFilterVec, PointFrom.Down, 20).WithItem(item2);
        scene.Processing.SetTunnelFilter(newTunnelPos, Direction.West, item2);
        scene.Idle(4);
        scene.Overlay.ShowControls(tunnelFilterVec + Points.At(0, 0, 1), PointFrom.Left, 20).WithItem(item3);
        scene.Processing.SetTunnelFilter(newTunnelPos.South(), Direction.West, item3);
        scene.Idle(30);

        scene.Overlay.ShowText(80)
            .PointAt(tunnelTop)
            .PlaceNearTarget()
            .Text();
        scene.Idle(90);

        var beltPos = new BlockPos(5, 3, 3);
        Vector3d m = Points.At(0, 0.1, 0);
        Vector3d spawn = Points.CenterOf(new BlockPos(5, 3, 2));
        scene.World.CreateItemEntity(spawn, m, item1);
        scene.Idle(12);
        scene.World.CreateItemOnBelt(beltPos, Direction.UP, item1);
        scene.World.RemoveItemEntities();
        scene.World.CreateItemEntity(spawn, m, item2);
        scene.Idle(12);
        scene.World.CreateItemOnBelt(beltPos, Direction.UP, item2);
        scene.World.RemoveItemEntities();
        scene.World.CreateItemEntity(spawn, m, item3);
        scene.Idle(12);
        scene.World.CreateItemOnBelt(beltPos, Direction.UP, item3);
        scene.World.RemoveItemEntities();
        scene.Idle(50);

        scene.World.ShowSectionAndMerge(scene.Select.Position(3, 5, 2), Direction.Down, newBelt);

        scene.Overlay.ShowText(80)
            .PointAt(Points.BlockSurface(tunnelPos.Above().North(), Direction.West))
            .PlaceNearTarget()
            .Text();
        scene.Idle(20);

        beltPos = new BlockPos(3, 3, 3);
        spawn = Points.CenterOf(new BlockPos(3, 5, 1));
        scene.World.CreateItemEntity(spawn, m, item1);
        scene.Idle(12);
        scene.World.CreateItemOnBelt(beltPos, Direction.East, item1);
        scene.World.RemoveItemEntities();
        scene.World.CreateItemEntity(spawn, m, item2);
        scene.Idle(12);
        scene.World.CreateItemOnBelt(beltPos, Direction.East, item2);
        scene.World.RemoveItemEntities();
        scene.World.CreateItemEntity(spawn, m, item3);
        scene.Idle(12);
        scene.World.CreateItemOnBelt(beltPos, Direction.East, item3);
        scene.World.RemoveItemEntities();
        scene.Idle(30);
    }

    private static Vector3d GetTunnelFilterVec(BlockPos pos, Direction d)
    {
        return Vector3d.CentreOf(pos) + Vector3d.StepOf(d) * 0.5 + Points.At(0, 0.3, 0);
    }

    internal static void BrassModes(SceneBuilder scene)
    {
        scene.Title("brass_tunnel_modes");
        scene.ConfigureBasePlate(0, 1, 5);
        BlockState barrier = Named.VanillaBlock("barrier");
        scene.World.SetBlock(new BlockPos(1, 1, 0), barrier, false);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(1, 1, 1, 5, 1, 5).Add(scene.Select.FromTo(3, 2, 5, 1, 2, 5)),
            Direction.Down);
        scene.Idle(10);
        for (int i = 0; i < 3; i++)
        {
            scene.World.ShowSection(scene.Select.Position(3 - i, 2, 3), Direction.Down);
            scene.Idle(4);
        }

        Vector3d tunnelTop = Points.TopOf(new BlockPos(2, 2, 3));
        scene.Overlay.ShowControls(tunnelTop, PointFrom.Down, 80).RightClick();
        scene.Idle(7);
        scene.Overlay.ShowCenteredScrollInput(new BlockPos(2, 2, 3), Direction.UP, 120);
        scene.Overlay.ShowText(120)
            .AttachKeyFrame()
            .PointAt(tunnelTop)
            .PlaceNearTarget()
            .Text();
        scene.Idle(130);

        SectionElement blockage = scene.World.ShowIndependentSection(scene.Select.Position(4, 1, 0), Direction.UP);
        scene.World.MoveSection(blockage, Points.At(-3, 0, 0), 0);

        Vector3d modeVec = Points.At(4, 2.5, 3);
        scene.Overlay.ShowControls(modeVec, PointFrom.Right, 140).Showing(SceneIcon.Split);

        SectionElement blockage2 = null;

        for (int i = 0; i < 32; i++)
        {
            if (i < 30)
                scene.World.CreateItemOnBelt(new BlockPos(1, 1, 5), Direction.East, Named.VanillaItem("snowball", 12));
            scene.Idle(i > 8 ? 30 : 40);

            if (i == 0)
            {
                scene.Overlay.ShowText(80)
                    .AttachKeyFrame()
                    .PointAt(tunnelTop)
                    .PlaceNearTarget()
                    .Text();
            }

            if (i == 2)
            {
                scene.Overlay.ShowText(60)
                    .Text()
                    .PointAt(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.UP))
                    .PlaceNearTarget()
                    .ColorCode(Palette.Green);
            }

            if (i == 4)
            {
                scene.Overlay.ShowControls(modeVec, PointFrom.Right, 140).Showing(SceneIcon.ForcedSplit);
                scene.Processing.SetTunnelMode(new BlockPos(1, 2, 3), "forced_split");
            }

            if (i == 5)
            {
                scene.Overlay.ShowText(80)
                    .AttachKeyFrame()
                    .Text()
                    .PointAt(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.UP))
                    .PlaceNearTarget()
                    .ColorCode(Palette.Red);
                scene.Idle(60);
                scene.World.MoveSection(blockage, Points.At(-1, 0, 0), 10);
                scene.World.SetBlock(new BlockPos(1, 1, 0), Named.VanillaBlock("air"), false);
                scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 1.5f);
            }

            if (i == 7)
            {
                scene.Processing.SetTunnelMode(new BlockPos(1, 2, 3), "round_robin");
                scene.Overlay.ShowControls(modeVec, PointFrom.Right, 140).Showing(SceneIcon.RoundRobin);
                scene.Overlay.ShowText(80)
                    .AttachKeyFrame()
                    .PointAt(tunnelTop)
                    .PlaceNearTarget()
                    .Text();
            }

            if (i == 7)
            {
                scene.World.MoveSection(blockage, Points.At(1, 0, 0), 10);
                scene.World.SetBlock(new BlockPos(1, 1, 0), barrier, false);
            }

            if (i == 13)
            {
                scene.Overlay.ShowText(60)
                    .Text()
                    .PlaceNearTarget()
                    .PointAt(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.UP))
                    .ColorCode(Palette.Green);
            }

            if (i == 15)
            {
                scene.Overlay.ShowControls(modeVec, PointFrom.Right, 140).Showing(SceneIcon.ForcedRoundRobin);
                scene.Processing.SetTunnelMode(new BlockPos(1, 2, 3), "forced_round_robin");
            }

            if (i == 16)
            {
                scene.Overlay.ShowText(50)
                    .AttachKeyFrame()
                    .PlaceNearTarget()
                    .Text()
                    .PointAt(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.UP))
                    .ColorCode(Palette.Red);
                scene.Idle(30);
                scene.World.MoveSection(blockage, Points.At(-1, 0, 0), 10);
                scene.World.SetBlock(new BlockPos(1, 1, 0), Named.VanillaBlock("air"), false);
            }

            if (i == 19)
            {
                scene.Overlay.ShowControls(modeVec, PointFrom.Right, 140).Showing(SceneIcon.PreferNearest);
                scene.Processing.SetTunnelMode(new BlockPos(1, 2, 3), "prefer_nearest");
                scene.World.MoveSection(blockage, Points.At(1, 0, 0), 10);
                scene.World.SetBlock(new BlockPos(1, 1, 0), barrier, false);
                scene.Overlay.ShowText(70)
                    .AttachKeyFrame()
                    .Text()
                    .PointAt(Points.BlockSurface(new BlockPos(1, 1, 2), Direction.UP))
                    .PlaceNearTarget()
                    .ColorCode(Palette.Green);
            }

            if (i == 21)
            {
                scene.World.SetBlock(new BlockPos(2, 1, 0), Named.VanillaBlock("barrier"), false);
                blockage2 = scene.World.ShowIndependentSection(scene.Select.Position(4, 1, 0), Direction.UP);
                scene.World.MoveSection(blockage2, Points.At(-2, 0, 0), 0);
            }

            if (i == 25)
            {
                scene.World.HideIndependentSection(blockage, Direction.Down);
                scene.World.SetBlock(new BlockPos(1, 1, 0), Named.VanillaBlock("air"), false);
                scene.World.HideIndependentSection(blockage2, Direction.Down);
                scene.World.SetBlock(new BlockPos(2, 1, 0), Named.VanillaBlock("air"), false);
            }

            if (i == 26)
            {
                scene.Overlay.ShowControls(modeVec, PointFrom.Right, 140).Showing(SceneIcon.Randomize);
                scene.Processing.SetTunnelMode(new BlockPos(1, 2, 3), "randomize");
            }

            if (i == 27)
            {
                scene.Overlay.ShowText(70)
                    .AttachKeyFrame()
                    .Text()
                    .PointAt(tunnelTop)
                    .PlaceNearTarget();
            }
        }

        scene.World.HideSection(scene.Select.FromTo(3, 2, 5, 1, 2, 5), Direction.UP);
        scene.Idle(10);
        scene.Overlay.ShowControls(modeVec, PointFrom.Right, 140).Showing(SceneIcon.Synchronize);
        scene.Processing.SetTunnelMode(new BlockPos(1, 2, 3), "synchronize");
        scene.Idle(30);
        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PointAt(tunnelTop)
            .PlaceNearTarget();

        ItemInstance item1 = Named.VanillaItem("carrot");
        ItemInstance item2 = Named.VanillaItem("honey_bottle");
        ItemInstance item3 = Named.Item("polished_rose_quartz");

        scene.World.CreateItemOnBelt(new BlockPos(3, 1, 4), Direction.UP, item1);
        scene.World.CreateItemOnBelt(new BlockPos(2, 1, 4), Direction.UP, item2);
        scene.World.CreateItemOnBelt(new BlockPos(3, 1, 5), Direction.South, item1);
        scene.World.CreateItemOnBelt(new BlockPos(2, 1, 5), Direction.South, item2);

        scene.Idle(80);
        scene.World.CreateItemOnBelt(new BlockPos(2, 1, 5), Direction.South, item2);
        scene.RotateCameraY(-90);
        scene.Idle(20);
        scene.World.MultiplyKineticSpeed(scene.Select.Everywhere(), 0.5f);

        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(2, 1, 4), Direction.UP))
            .PlaceNearTarget()
            .ColorCode(Palette.Output);
        scene.Idle(60);
        scene.World.CreateItemOnBelt(new BlockPos(1, 1, 5), Direction.South, item3);
        scene.Idle(90);
        scene.RotateCameraY(90);

        scene.Overlay.ShowText(100)
            .Text()
            .PointAt(Points.BlockSurface(new BlockPos(1, 2, 3), Direction.West))
            .PlaceNearTarget()
            .ColorCode(Palette.Green);
    }
}

using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class ItemVaultScenes
{
    internal static void Storage(SceneBuilder scene)
    {
        scene.Title("item_vault_storage");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(5);

        Selection chests = scene.Select.FromTo(4, 3, 2, 3, 4, 3);
        Selection largeCog = scene.Select.Position(3, 0, 5);
        Selection belt1 = scene.Select.FromTo(0, 2, 3, 2, 1, 5);
        Selection gearbox = scene.Select.Position(2, 1, 2);
        Selection belt2 = scene.Select.FromTo(0, 1, 1, 2, 2, 1);
        Selection vault = scene.Select.FromTo(3, 2, 3, 4, 1, 1);

        scene.World.ShowSection(vault, Direction.North);
        scene.Idle(5);
        SectionElement chestLink = scene.World.ShowIndependentSection(chests, Direction.North);
        scene.World.MoveSection(chestLink, Points.At(-3, -2, 0), 0);
        scene.Idle(10);

        scene.Overlay.ShowOutline(Palette.Green, "chestOutline", scene.Select.FromTo(1, 1, 2, 0, 2, 3), 40);
        scene.Idle(10);
        scene.Overlay.ShowLine(Palette.Green, Points.At(2, 1, 2), Points.At(3, 1, 1), 30);
        scene.Overlay.ShowLine(Palette.Green, Points.At(2, 3, 2), Points.At(3, 3, 1), 30);
        scene.Overlay.ShowLine(Palette.Green, Points.At(2, 3, 4), Points.At(3, 3, 4), 30);
        scene.Overlay.ShowOutline(Palette.Green, "vaultOutline", vault, 40);
        scene.Idle(10);

        var frontVault = new BlockPos(3, 2, 1);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(frontVault, Direction.North));
        scene.Idle(70);

        scene.World.HideIndependentSection(chestLink, Direction.Down);
        scene.Idle(15);

        ItemInstance hand = Named.Item("brass_hand");
        scene.Overlay.ShowControls(Points.BlockSurface(frontVault, Direction.North), PointFrom.Right, 40)
            .Showing(SceneIcon.Close)
            .WithItem(hand);
        scene.Idle(7);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(frontVault, Direction.West));
        scene.Idle(70);

        scene.World.ShowSection(largeCog, Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(belt1, Direction.East);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(2, 2, 3));

        ItemInstance[] junk =
        {
            Named.VanillaItem("apple"), Named.VanillaItem("gold_ingot", 8), Named.VanillaItem("andesite", 32)
        };
        for (int i = 0; i < junk.Length + 2; i++)
        {
            scene.Idle(4);

            if (i > 1)
            {
                scene.World.RemoveItemsFromBelt(new BlockPos(2, 1, 3));
                scene.World.FlapFunnel(new BlockPos(2, 2, 3), false);
            }

            scene.Idle(5);
            if (i < junk.Length)
                scene.World.CreateItemOnBeltLike(new BlockPos(0, 1, 3), Direction.South, junk[i]);
            scene.Idle(9);
        }

        scene.World.ShowSection(gearbox, Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(belt2, Direction.East);
        scene.Idle(15);

        scene.Overlay.ShowText(80)
            .Text()
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(2, 1, 1));

        foreach (ItemInstance stack in junk)
        {
            scene.World.CreateItemOnBeltLike(new BlockPos(2, 1, 1), Direction.East, stack);
            scene.Idle(18);
        }
    }

    internal static void Sizes(SceneBuilder scene)
    {
        scene.Title("item_vault_sizes");
        scene.ConfigureBasePlate(0, 0, 6);
        scene.ScaleSceneView(0.9f);
        scene.ShowBasePlate();
        scene.Idle(5);

        Selection single = scene.Select.Position(2, 4, 2);
        Selection single2 = scene.Select.FromTo(2, 4, 3, 3, 5, 3);
        Selection single3 = scene.Select.FromTo(2, 4, 4, 4, 6, 4);

        SectionElement s1 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s1, Points.At(0, -3, 0), 0);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(2, 1, 2));
        scene.Idle(40);

        SectionElement s2 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s2, Points.At(1, -3, 0), 0);
        scene.Idle(5);
        SectionElement s3 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s3, Points.At(1, -2, 0), 0);
        scene.Idle(5);
        SectionElement s4 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s4, Points.At(0, -2, 0), 0);
        scene.Idle(10);

        scene.World.MoveSection(s1, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s2, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s3, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s4, Points.At(0, -100, 0), 0);

        SectionElement d = scene.World.ShowIndependentSectionImmediately(single2);
        scene.World.MoveSection(d, Points.At(0, -3, -1), 0);
        scene.Effects.IndicateSuccess(new BlockPos(2, 1, 2));
        scene.Effects.IndicateSuccess(new BlockPos(2, 2, 2));
        scene.Effects.IndicateSuccess(new BlockPos(3, 2, 2));
        scene.Effects.IndicateSuccess(new BlockPos(3, 1, 2));
        scene.World.HideIndependentSection(s1, Direction.Down);
        scene.World.HideIndependentSection(s2, Direction.Down);
        scene.World.HideIndependentSection(s3, Direction.Down);
        scene.World.HideIndependentSection(s4, Direction.Down);
        scene.Idle(25);

        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(new BlockPos(2, 2, 2), Direction.North));
        scene.Idle(40);

        s1 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s1, Points.At(2, -3, 0), 0);
        scene.Idle(3);
        s2 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s2, Points.At(2, -2, 0), 0);
        scene.Idle(3);
        s3 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s3, Points.At(2, -1, 0), 0);
        scene.Idle(3);
        s4 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s4, Points.At(1, -1, 0), 0);
        scene.Idle(3);
        SectionElement s5 = scene.World.ShowIndependentSection(single, Direction.Down);
        scene.World.MoveSection(s5, Points.At(0, -1, 0), 0);
        scene.Idle(10);

        scene.World.MoveSection(d, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s1, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s2, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s3, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s4, Points.At(0, -100, 0), 0);
        scene.World.MoveSection(s5, Points.At(0, -100, 0), 0);

        SectionElement t = scene.World.ShowIndependentSectionImmediately(single3);
        scene.World.MoveSection(t, Points.At(0, -3, -2), 0);

        for (int i = 1; i < 4; i++)
            for (int j = 2; j < 5; j++)
            scene.Effects.IndicateSuccess(new BlockPos(j, i, 2));

        scene.World.HideIndependentSection(d, Direction.Down);
        scene.World.HideIndependentSection(s1, Direction.Down);
        scene.World.HideIndependentSection(s2, Direction.Down);
        scene.World.HideIndependentSection(s3, Direction.Down);
        scene.World.HideIndependentSection(s4, Direction.Down);
        scene.World.HideIndependentSection(s5, Direction.Down);
        scene.Idle(25);

        scene.World.HideIndependentSection(t, Direction.Down);
        scene.Idle(15);

        Selection full1 = scene.Select.FromTo(2, 1, 0, 4, 1, 0);
        Selection full2 = scene.Select.FromTo(0, 1, 1, 3, 2, 2);
        Selection full3 = scene.Select.FromTo(1, 1, 5, 5, 3, 3);

        scene.World.ShowSection(full3, Direction.West);
        scene.Idle(5);
        scene.World.ShowSection(full2, Direction.East);
        scene.Idle(5);
        scene.World.ShowSection(full1, Direction.West);
        scene.Idle(10);

        Vector3d blockSurface = Points.BlockSurface(new BlockPos(1, 3, 3), Direction.North);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(blockSurface);
        scene.Idle(40);
    }
}

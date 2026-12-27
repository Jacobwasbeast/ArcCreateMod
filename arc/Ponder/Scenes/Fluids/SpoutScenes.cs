using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes.Fluids;

internal static class SpoutScenes
{
    internal static void Filling(SceneBuilder scene)
    {

        scene.Title("spout_filling");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(5);

        SectionElement depot = scene.World.ShowIndependentSection(scene.Select.Position(2, 1, 1), Direction.Down);
        scene.World.MoveSection(depot, Points.At(0, 0, 1), 0);
        scene.Idle(10);

        scene.World.ModifyBlock(new BlockPos(2, 3, 3), s => s.With("facing", "north"), false);

        Selection largeCog = scene.Select.Position(3, 0, 5);
        Selection kinetics = scene.Select.FromTo(2, 1, 5, 2, 2, 3);
        Selection tank = scene.Select.FromTo(1, 1, 4, 1, 2, 4);
        Selection pipes = scene.Select.FromTo(1, 3, 4, 2, 3, 3);

        Selection spoutS = scene.Select.Position(2, 3, 2);
        var spoutPos = new BlockPos(2, 3, 2);
        var depotPos = new BlockPos(2, 1, 1);
        scene.World.ShowSection(spoutS, Direction.Down);
        scene.Idle(10);

        Vector3d spoutSide = Points.BlockSurface(spoutPos, Direction.West);
        scene.Overlay.ShowText(60)
            .PointAt(spoutSide)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();

        scene.Idle(50);

        scene.World.ShowSection(tank, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(largeCog, Direction.UP);
        scene.World.ShowSection(kinetics, Direction.North);
        scene.World.ShowSection(pipes, Direction.North);

        scene.Idle(20);
        LiquidBlock honey = Named.Fluid("honey");
        ItemInstance bucket = Named.Item("honey_bucket");
        scene.Overlay.ShowControls(Points.BlockSurface(new BlockPos(2, 3, 2), Direction.North), PointFrom.Right, 40)
            .Showing(SceneIcon.Close)
            .WithItem(bucket);
        scene.Idle(7);
        scene.Overlay.ShowOutlineWithText(scene.Select.Position(2, 3, 2), 50)
            .PointAt(Points.BlockSurface(new BlockPos(2, 3, 2), Direction.West))
            .AttachKeyFrame()
            .ColorCode(Palette.Red)
            .PlaceNearTarget()
            .Text();
        scene.Idle(60);
        scene.Overlay.ShowText(70)
            .PointAt(Points.BlockSurface(new BlockPos(2, 3, 3), Direction.West))
            .ColorCode(Palette.Green)
            .PlaceNearTarget()
            .Text();

        scene.Idle(90);
        scene.Overlay.ShowText(60)
            .PointAt(spoutSide - Points.At(0, 2, 0))
            .AttachKeyFrame()
            .PlaceNearTarget()
            .Text();
        scene.Idle(50);
        ItemInstance bottle = Named.VanillaItem("glass_bottle");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.North, bottle);
        Vector3d depotCenter = Points.CenterOf(depotPos.South());
        scene.Overlay.ShowControls(depotCenter, PointFrom.Up, 30).WithItem(bottle);
        scene.Idle(10);

        scene.Idle(20);
        scene.World.ModifyBlockEntityTag(spoutS, nbt => nbt.PutInt("ProcessingTicks", 20));
        scene.Idle(20);
        scene.World.RemoveItemsFromBelt(depotPos);
        ItemInstance potion = Named.VanillaItem("honey_bottle");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.UP, potion);
        for (int i = 0; i < 10; i++)
        {
            scene.Effects.EmitParticles(Points.TopOf(depotPos.South()) + Points.At(0, 1 / 16.0f, 0),
                scene.Fluids.Drops(Named.Fluid("honey")), 1, 1);
        }
        scene.Idle(10);
        scene.Overlay.ShowControls(depotCenter, PointFrom.Up, 50).WithItem(potion);
        scene.Idle(60);

        scene.World.HideIndependentSection(depot, Direction.North);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(0, 1, 3, 0, 2, 3), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 2, 0, 2, 2), Direction.South);
        scene.Idle(20);
        var beltPos = new BlockPos(0, 1, 2);
        scene.Overlay.ShowText(40)
            .PointAt(Points.BlockSurface(beltPos, Direction.West))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(30);

        BeltActor ingot = scene.World.CreateItemOnBelt(beltPos, Direction.South, bottle);
        scene.Idle(15);
        BeltActor ingot2 = scene.World.CreateItemOnBelt(beltPos, Direction.South, bottle);
        scene.Idle(15);
        scene.World.StallBeltItem(ingot, true);
        scene.World.ModifyBlockEntityTag(spoutS, nbt => nbt.PutInt("ProcessingTicks", 20));

        scene.Overlay.ShowText(50)
            .PointAt(spoutSide)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();

        scene.Idle(20);
        for (int i = 0; i < 10; i++)
        {
            scene.Effects.EmitParticles(Points.TopOf(depotPos.South()) + Points.At(0, 1 / 16.0f, 0),
                scene.Fluids.Drops(Named.Fluid("honey")), 1, 1);
        }
        scene.World.RemoveItemsFromBelt(spoutPos.Below(2));
        ingot = scene.World.CreateItemOnBelt(spoutPos.Below(2), Direction.UP, potion);
        scene.World.StallBeltItem(ingot, true);
        scene.Idle(5);
        scene.World.StallBeltItem(ingot, false);
        scene.Idle(15);
        scene.World.StallBeltItem(ingot2, true);
        scene.World.ModifyBlockEntityTag(spoutS, nbt => nbt.PutInt("ProcessingTicks", 20));
        scene.Idle(20);
        for (int i = 0; i < 10; i++)
        {
            scene.Effects.EmitParticles(Points.TopOf(depotPos.South()) + Points.At(0, 1 / 16.0f, 0),
                scene.Fluids.Drops(Named.Fluid("honey")), 1, 1);
        }
        scene.World.RemoveItemsFromBelt(spoutPos.Below(2));
        ingot2 = scene.World.CreateItemOnBelt(spoutPos.Below(2), Direction.UP, potion);
        scene.World.StallBeltItem(ingot2, true);
        scene.Idle(5);
        scene.World.StallBeltItem(ingot2, false);
    }
}

using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class ProcessingScenes
{
    internal static void Millstone(SceneBuilder scene)
    {
        scene.Title("millstone");
        scene.ConfigureBasePlate(0, 0, 5);

        Selection belt = scene.Select.FromTo(1, 1, 5, 0, 1, 2).Add(scene.Select.Position(1, 2, 2));
        Selection beltCog = scene.Select.Position(2, 0, 5);

        scene.World.ShowSection(scene.Select.Layer(0).Subtract(beltCog), Direction.UP);

        var millstone = new BlockPos(2, 2, 2);
        Selection millstoneSelect = scene.Select.Position(2, 2, 2);
        Selection cogs = scene.Select.FromTo(3, 1, 2, 3, 2, 2);
        scene.World.SetKineticSpeed(millstoneSelect, 0);

        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(4, 1, 3), Direction.Down);
        scene.World.ShowSection(scene.Select.Position(2, 1, 2), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(millstone), Direction.Down);
        scene.Idle(10);
        Vector3d millstoneTop = Points.TopOf(millstone);
        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .PointAt(millstoneTop)
            .PlaceNearTarget();
        scene.Idle(70);

        scene.World.ShowSection(cogs, Direction.Down);
        scene.Idle(10);
        scene.World.SetKineticSpeed(millstoneSelect, 32);
        scene.Effects.IndicateSuccess(millstone);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .Text()
            .PointAt(Points.TopOf(millstone.East()))
            .PlaceNearTarget();
        scene.Idle(70);

        ItemInstance itemStack = Named.VanillaItem("wheat");
        Vector3d entitySpawn = Points.TopOf(millstone.Above(3));

        SceneActor entity1 = scene.World.CreateItemEntity(entitySpawn, Points.At(0, 0.2, 0), itemStack);
        scene.Idle(18);
        scene.World.RemoveEntity(entity1);
        scene.Processing.Mill(millstone, itemStack);
        scene.Idle(10);
        scene.Overlay.ShowControls(millstoneTop, PointFrom.Down, 30).WithItem(itemStack);
        scene.Idle(7);

        scene.Overlay.ShowText(40)
            .AttachKeyFrame()
            .Text()
            .PointAt(millstoneTop)
            .PlaceNearTarget();
        scene.Idle(60);

        scene.Processing.Mill(millstone, ItemInstance.Empty);

        scene.Overlay.ShowText(50)
            .Text()
            .PointAt(Points.BlockSurface(millstone, Direction.West))
            .PlaceNearTarget();
        scene.Idle(60);

        ItemInstance flour = Named.Item("wheat_flour");
        scene.Overlay.ShowControls(Points.BlockSurface(millstone, Direction.North), PointFrom.Right, 40)
            .RightClick()
            .WithItem(flour);
        scene.Idle(50);

        scene.AddKeyframe();
        scene.World.ShowSection(beltCog, Direction.UP);
        scene.World.ShowSection(belt, Direction.East);
        scene.Idle(15);

        var beltPos = new BlockPos(1, 1, 2);
        scene.World.CreateItemOnBelt(beltPos, Direction.East, flour);
        scene.Idle(15);
        scene.World.CreateItemOnBelt(beltPos, Direction.East, Named.VanillaItem("wheat_seeds"));
        scene.Idle(20);

        scene.Overlay.ShowText(50)
            .Text()
            .PointAt(Points.BlockSurface(millstone, Direction.West) + Points.At(-0.5, 0.4, 0))
            .PlaceNearTarget();
        scene.Idle(60);
    }

    internal static void CrushingWheels(SceneBuilder scene)
    {
        scene.Title("crushing_wheels");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ScaleSceneView(0.9f);

        Selection wheels = scene.Select.FromTo(3, 2, 2, 1, 2, 2);
        Selection kinetics = scene.Select.FromTo(0, 1, 5, 4, 1, 3);
        Selection kinetics2 = scene.Select.FromTo(0, 2, 5, 4, 2, 3);
        Selection beltCog = scene.Select.Position(5, 0, 1);
        scene.World.SetKineticSpeed(wheels, 0);
        scene.World.SetBlock(new BlockPos(2, 3, 2), Named.VanillaBlock("air"), false);

        scene.World.ShowSection(scene.Select.Layer(0).Subtract(beltCog), Direction.UP);
        scene.Idle(5);

        Selection belt = scene.Select.FromTo(4, 1, 2, 4, 4,
            2).Add(scene.Select.FromTo(4, 3, 3, 4, 4, 3)).Add(scene.Select.Position(3, 3,
            2)).Add(scene.Select.Position(2, 3, 2));
        Selection bottomBelt = scene.Select.FromTo(5, 1, 0, 2, 1, 0).Add(scene.Select.FromTo(2, 1, 2, 2, 1, 1));

        var center = new BlockPos(2, 2, 2);
        Selection wWheel = scene.Select.Position(center.West());
        Selection eWheel = scene.Select.Position(center.East());

        scene.World.ShowSection(wWheel, Direction.South);
        scene.Idle(3);
        scene.World.ShowSection(eWheel, Direction.South);
        scene.Idle(10);

        Vector3d centerTop = Points.TopOf(center);
        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .PointAt(centerTop)
            .PlaceNearTarget();
        scene.Idle(70);

        scene.World.ShowSection(kinetics, Direction.Down);
        scene.Idle(3);
        scene.World.ShowSection(kinetics2, Direction.Down);
        scene.World.SetKineticSpeed(wWheel, -16);
        scene.World.SetKineticSpeed(eWheel, 16);
        scene.Idle(5);
        scene.Effects.RotationDirectionIndicator(center.West());
        scene.Effects.RotationDirectionIndicator(center.East());
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(center.West(), Direction.North))
            .PlaceNearTarget();
        scene.Idle(40);
        scene.Effects.RotationDirectionIndicator(center.West());
        scene.Effects.RotationDirectionIndicator(center.East());
        scene.Idle(30);

        ItemInstance input = Named.VanillaItem("gold_ore");
        ItemInstance output = Named.VanillaItem("gold_ore");
        Vector3d entitySpawn = Points.TopOf(center.Above(2));

        SceneActor entity1 = scene.World.CreateItemEntity(entitySpawn, Points.At(0, 0.2, 0), input);
        scene.Idle(18);
        scene.World.RemoveEntity(entity1);
        ParticleEmitter blockSpace = scene.Effects.WithinBlockSpace(ParticleType.ParticleIconCrack, Vector3d.Zero,
            Item.GetId(input.GetItem()), input.AuxValue);
        scene.Effects.EmitParticles(Points.CenterOf(center) + Points.At(0, -0.2, 0), blockSpace, 3, 40);
        scene.Idle(10);
        scene.Overlay.ShowControls(centerTop, PointFrom.Down, 30).WithItem(input);
        scene.Idle(7);

        scene.Overlay.ShowText(50)
            .AttachKeyFrame()
            .Text()
            .PointAt(centerTop)
            .PlaceNearTarget();
        scene.Idle(60);

        scene.World.CreateItemEntity(centerTop + Points.At(0, -1.4, 0), Points.At(0, 0, 0), output);
        scene.Idle(10);
        scene.World.CreateItemEntity(centerTop + Points.At(0, -1.4, 0), Points.At(0, 0, 0), output);
        scene.Overlay.ShowControls(centerTop + Points.At(0, -2, 0), PointFrom.Up, 30).WithItem(output);
        scene.Idle(40);

        scene.World.RestoreBlocks(scene.Select.Position(2, 3, 2));
        scene.World.ShowSection(belt, Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(beltCog, Direction.UP);
        scene.Idle(5);
        scene.World.RemoveItemEntities();
        scene.World.ShowSection(bottomBelt, Direction.South);
        scene.Idle(5);

        scene.Overlay.ShowText(50)
            .AttachKeyFrame()
            .Text()
            .PointAt(centerTop + Points.At(0, 0.5, 0))
            .PlaceNearTarget();
        scene.Idle(40);

        for (int i = 0; i < 5; i++)
        {
            if (i < 4)
                scene.World.CreateItemOnBelt(new BlockPos(4, 4, 2), Direction.East, input);
            scene.Idle(15);
            if (i < 3)
                scene.World.CreateItemOnBelt(new BlockPos(4, 4, 2), Direction.East, input);
            scene.Idle(15);
            if (i > 0)
            {
                scene.World.CreateItemOnBelt(center.Below(), Direction.UP, output);
                scene.Idle(15);
                scene.World.CreateItemOnBelt(center.Below(), Direction.UP, output);
            }
            scene.World.RemoveItemsFromBelt(new BlockPos(3, 3, 2));
            if (i < 4)
                scene.Effects.EmitParticles(Points.CenterOf(center) + Points.At(0, -0.2, 0), blockSpace, 3, 28);
            if (i == 0)
                scene.MarkAsFinished();
        }
    }

    internal static void Pressing(SceneBuilder scene)
    {
        scene.Title("mechanical_press");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        SectionElement depot = scene.World.ShowIndependentSection(scene.Select.Position(2, 1, 1), Direction.Down);
        scene.World.MoveSection(depot, Points.At(0, 0, 1), 0);
        scene.Idle(10);

        Selection pressS = scene.Select.Position(2, 3, 2);
        var pressPos = new BlockPos(2, 3, 2);
        var depotPos = new BlockPos(2, 1, 1);
        scene.World.SetKineticSpeed(pressS, 0);
        scene.World.ShowSection(pressS, Direction.Down);
        scene.Idle(10);

        scene.World.ShowSection(scene.Select.FromTo(2, 1, 3, 2, 1, 5), Direction.North);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.Position(2, 2, 3), Direction.South);
        scene.Idle(3);
        scene.World.ShowSection(scene.Select.Position(2, 3, 3), Direction.North);
        scene.World.SetKineticSpeed(pressS, -32);
        scene.Effects.IndicateSuccess(pressPos);
        scene.Idle(10);

        Vector3d pressSide = Points.BlockSurface(pressPos, Direction.West);
        scene.Overlay.ShowText(60)
            .PointAt(pressSide)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(70);
        scene.Overlay.ShowText(60)
            .PointAt(pressSide - Points.At(0, 2, 0))
            .PlaceNearTarget()
            .Text();
        scene.Idle(50);
        ItemInstance copper = Named.Item("copper_ingot");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.North, copper);
        Vector3d depotCenter = Points.CenterOf(depotPos.South());
        scene.Overlay.ShowControls(depotCenter, PointFrom.Up, 30).WithItem(copper);
        scene.Idle(10);

        scene.Processing.Press(pressPos);
        scene.Idle(30);
        scene.Processing.ThrowPressed(pressPos, copper);
        scene.World.RemoveItemsFromBelt(depotPos);
        ItemInstance sheet = Named.Item("copper_sheet");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.UP, sheet);
        scene.Idle(10);
        scene.Overlay.ShowControls(depotCenter, PointFrom.Up, 50).WithItem(sheet);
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

        BeltActor ingot = scene.World.CreateItemOnBelt(beltPos, Direction.South, copper);
        scene.Idle(15);
        BeltActor ingot2 = scene.World.CreateItemOnBelt(beltPos, Direction.South, copper);
        scene.Idle(15);
        scene.World.StallBeltItem(ingot, true);
        scene.Processing.Press(pressPos);

        scene.Overlay.ShowText(50)
            .PointAt(pressSide)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();

        scene.Idle(30);
        scene.Processing.ThrowPressed(pressPos, copper);
        scene.World.RemoveItemsFromBelt(pressPos.Below(2));
        ingot = scene.World.CreateItemOnBelt(pressPos.Below(2), Direction.UP, sheet);
        scene.World.StallBeltItem(ingot, true);
        scene.Idle(15);
        scene.World.StallBeltItem(ingot, false);
        scene.Idle(15);
        scene.World.StallBeltItem(ingot2, true);
        scene.Processing.Press(pressPos);
        scene.Idle(30);
        scene.Processing.ThrowPressed(pressPos, copper);
        scene.World.RemoveItemsFromBelt(pressPos.Below(2));
        ingot2 = scene.World.CreateItemOnBelt(pressPos.Below(2), Direction.UP, sheet);
        scene.World.StallBeltItem(ingot2, true);
        scene.Idle(15);
        scene.World.StallBeltItem(ingot2, false);
    }

    internal static void Mixing(SceneBuilder scene)
    {
        scene.Title("mechanical_mixer");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.SetBlock(new BlockPos(1, 1, 2), Named.Block("andesite_casing"), false);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(1, 4, 3, 1, 1, 5), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(1, 1, 2), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(1, 2, 2), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(1, 4, 2), Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 1, 1, 1, 1), Direction.South);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 5, 3, 1, 2), Direction.South);
        scene.Idle(20);

        var basin = new BlockPos(1, 2, 2);
        var pressPos = new BlockPos(1, 4, 2);
        Vector3d basinSide = Points.BlockSurface(basin, Direction.West);

        ItemInstance blue = Named.VanillaItem("blue_dye");
        ItemInstance red = Named.VanillaItem("red_dye");
        ItemInstance purple = Named.VanillaItem("purple_dye");

        scene.Overlay.ShowText(60)
            .PointAt(basinSide)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(40);

        scene.Overlay.ShowControls(Points.TopOf(basin), PointFrom.Left, 30).WithItem(blue);
        scene.Overlay.ShowControls(Points.TopOf(basin), PointFrom.Right, 30).WithItem(red);
        scene.Idle(30);
        scene.Processing.WorkBasin(pressPos);
        scene.World.CreateItemOnBeltLike(basin, Direction.UP, red);
        scene.World.CreateItemOnBeltLike(basin, Direction.UP, blue);
        scene.Idle(80);
        scene.Processing.EmptyBasin(basin);
        scene.Idle(4);
        scene.World.CreateItemOnBelt(new BlockPos(1, 1, 1), Direction.UP, purple);
        scene.Idle(30);

        scene.Overlay.ShowText(80)
            .PointAt(basinSide)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(80);

        scene.RotateCameraY(-30);
        scene.Idle(10);
        scene.World.SetBlock(new BlockPos(1, 1, 2), Named.Block("blaze_burner").With("blaze", "kindled"), true);
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .PointAt(basinSide - Points.At(0, 1, 0))
            .PlaceNearTarget()
            .Text();
        scene.Idle(40);

        scene.RotateCameraY(30);

        scene.Idle(60);
        Vector3d filterPos = Points.At(1, 2.75f, 2.5f);
        scene.Overlay.ShowFilterSlotInput(filterPos, Direction.West, 100);
        scene.Overlay.ShowText(100)
            .PointAt(filterPos)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(80);
    }

    internal static void Compacting(SceneBuilder scene)
    {
        scene.Title("mechanical_press_compacting");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.SetBlock(new BlockPos(1, 1, 2), Named.Block("andesite_casing"), false);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(1, 4, 3, 1, 1, 5), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(1, 1, 2), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(1, 2, 2), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.Position(1, 4, 2), Direction.South);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 1, 1, 1, 1), Direction.South);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 5, 3, 1, 2), Direction.South);
        scene.Idle(20);

        var basin = new BlockPos(1, 2, 2);
        var pressPos = new BlockPos(1, 4, 2);
        Vector3d basinSide = Points.BlockSurface(basin, Direction.West);

        ItemInstance copper = Named.Item("copper_ingot");
        ItemInstance copperBlock = Named.Item("copper_block");

        scene.Overlay.ShowText(60)
            .PointAt(basinSide)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(40);

        scene.Overlay.ShowControls(Points.TopOf(basin), PointFrom.Down, 30).WithItem(copper);
        scene.Idle(30);
        scene.Processing.WorkBasin(pressPos);
        scene.Idle(30);
        scene.Processing.ThrowPressed(pressPos, copper);
        scene.Processing.EmptyBasin(basin);
        scene.Idle(4);
        scene.World.CreateItemOnBelt(new BlockPos(1, 1, 1), Direction.UP, copperBlock);
        scene.Idle(30);

        scene.Overlay.ShowText(80)
            .PointAt(basinSide)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();

        scene.Idle(30);
        ItemInstance log = Named.VanillaItem("oak_log");
        ItemInstance bark = Named.VanillaItem("oak_wood");

        scene.Overlay.ShowControls(Points.TopOf(basin), PointFrom.Down, 30).WithItem(log);
        scene.Idle(30);
        scene.Processing.WorkBasin(pressPos);
        scene.Idle(30);
        scene.Processing.ThrowPressed(pressPos, log);
        scene.Processing.EmptyBasin(basin);
        scene.Idle(4);
        scene.World.CreateItemOnBelt(new BlockPos(1, 1, 1), Direction.UP, bark);
        scene.Idle(30);

        scene.RotateCameraY(-30);
        scene.Idle(10);
        scene.World.SetBlock(new BlockPos(1, 1, 2), Named.Block("blaze_burner").With("blaze", "kindled"), true);
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .PointAt(basinSide - Points.At(0, 1, 0))
            .PlaceNearTarget()
            .Text();
        scene.Idle(40);

        scene.RotateCameraY(30);

        scene.Idle(60);
        Vector3d filterPos = Points.At(1, 2.75f, 2.5f);
        scene.Overlay.ShowFilterSlotInput(filterPos, Direction.West, 100);
        scene.Overlay.ShowText(100)
            .PointAt(filterPos)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(80);
    }

    internal static void EmptyBlazeBurner(SceneBuilder scene)
    {
        scene.Title("empty_blaze_burner");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(10);
        var center = new BlockPos(2, 0, 2);

        scene.World.CreateEntity(world =>
        {
            Vector3d at = Points.TopOf(center);
            var blaze = new Blaze(world.Backstage) { YRot = 180, YRotO = 180 };
            blaze.SetPos(at.X, at.Y, at.Z);
            return blaze;
        });

        scene.Idle(20);
        scene.Overlay.ShowControls(Points.CenterOf(center.Above(2)), PointFrom.Down, 40)
            .RightClick()
            .WithItem(Named.Item("empty_blaze_burner"));
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(center.Above(2), Direction.West))
            .PlaceNearTarget();
        scene.Idle(50);

        scene.World.ModifyEntities<Blaze>(entity => entity.Remove());
        scene.Idle(20);

        scene.World.ShowSection(scene.Select.Position(2, 1, 2), Direction.Down);
        scene.Idle(20);
        scene.Overlay.ShowControls(Points.TopOf(center.Above()), PointFrom.Down, 40)
            .RightClick()
            .WithItem(Named.Item("empty_blaze_burner"));
        scene.Idle(10);
        scene.Overlay.ShowText(60)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(center.Above(), Direction.West))
            .PlaceNearTarget();
        scene.Idle(50);
        scene.World.HideSection(scene.Select.Position(2, 1, 2), Direction.UP);
        scene.Idle(20);
        scene.World.ShowSection(scene.Select.Position(1, 1, 2), Direction.Down);
        scene.Idle(20);

        scene.World.ModifyBlock(new BlockPos(1, 1, 2), s => s.With("blaze", "kindled"), false);
        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(center.West().Above(), Direction.West))
            .PlaceNearTarget();
        scene.Idle(80);

        scene.World.ShowSection(scene.Select.Position(3, 1, 2), Direction.Down);
        scene.Idle(20);
        scene.Overlay.ShowControls(Points.TopOf(center.East().Above()), PointFrom.Down, 40)
            .RightClick()
            .WithItem(Named.VanillaItem("flint_and_steel"));
        scene.Idle(7);
        scene.World.SetBlock(new BlockPos(3, 1, 2), Named.Block("lit_blaze_burner"), false);
        scene.Idle(10);
        scene.Overlay.ShowText(70)
            .Text()
            .AttachKeyFrame()
            .PointAt(Points.BlockSurface(center.East().Above(), Direction.UP))
            .PlaceNearTarget();
        scene.Idle(80);
        scene.Overlay.ShowControls(Points.TopOf(center.East().Above()), PointFrom.Down, 40)
            .RightClick()
            .WithItem(Named.VanillaItem("soul_sand"));
        scene.Idle(7);
        scene.World.ModifyBlock(new BlockPos(3, 1, 2), s => s.With("flame_type", "soul"), false);
        scene.Overlay.ShowText(60)
            .Text()
            .PointAt(Points.BlockSurface(center.East().Above(), Direction.UP))
            .PlaceNearTarget();
        scene.Idle(80);
        scene.Overlay.ShowText(90)
            .ColorCode(Palette.Red)
            .Text()
            .PointAt(Points.BlockSurface(center.East().Above(), Direction.UP))
            .PlaceNearTarget();
        scene.Idle(70);
    }

    internal static void BlazeBurner(SceneBuilder scene)
    {
        scene.Title("blaze_burner");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.ShowBasePlate();
        scene.Idle(10);

        var burner = new BlockPos(2, 1, 2);
        scene.World.ShowSection(scene.Select.Position(burner), Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(scene.Select.Position(burner.Above()), Direction.Down);
        scene.Idle(10);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(burner, Direction.West))
            .PlaceNearTarget();
        scene.Idle(80);

        scene.World.HideSection(scene.Select.Position(burner.Above()), Direction.UP);
        scene.Idle(20);
        scene.World.SetBlock(burner.Above(), Named.VanillaBlock("air"), false);
        scene.Overlay.ShowControls(Points.TopOf(burner), PointFrom.Down, 15)
            .RightClick()
            .WithItem(Named.VanillaItem("oak_planks"));
        scene.Idle(7);
        scene.World.ModifyBlock(burner, s => s.With("blaze", "kindled"), false);
        scene.Idle(20);

        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(burner, Direction.West))
            .PlaceNearTarget();
        scene.Idle(80);

        scene.Idle(20);
        scene.Overlay.ShowControls(Points.TopOf(burner), PointFrom.Down, 30)
            .RightClick()
            .WithItem(Named.Item("blaze_cake"));
        scene.Idle(7);
        scene.World.ModifyBlock(burner, s => s.With("blaze", "seething"), false);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .ColorCode(Palette.Medium)
            .Text()
            .PointAt(Points.BlockSurface(burner, Direction.West))
            .PlaceNearTarget();
        scene.Idle(90);

        scene.Machines.Hold(new BlockPos(4, 1, 2), Named.Item("blaze_cake"));

        scene.World.ShowSection(scene.Select.FromTo(3, 0, 5, 2, 0, 5), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(4, 1, 2, 4, 1, 5), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(2, 1, 4, 2, 1, 5), Direction.Down);
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(Points.BlockSurface(burner.East(2), Direction.UP));
        scene.Idle(90);
    }

    internal static void Basin(SceneBuilder scene)
    {
        scene.Title("basin");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);

        scene.World.ShowSection(scene.Select.Position(1, 1, 2), Direction.Down);
        scene.Idle(10);
        var basinPos = new BlockPos(1, 2, 2);
        scene.World.ModifyBlock(basinPos, s => s.With("facing", "down"), false);
        scene.World.ShowSection(scene.Select.Position(basinPos), Direction.Down);
        scene.Idle(10);
        Vector3d basinSide = Points.BlockSurface(basinPos, Direction.West);
        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(basinSide)
            .PlaceNearTarget();
        scene.Idle(10);

        ItemInstance stack = Named.VanillaItem("brick");
        for (int i = 0; i < 4; i++)
        {
            scene.World.CreateItemEntity(Points.CenterOf(basinPos.Above(3)), Points.At(0, 0, 0), stack);
            scene.Idle(10);
        }
        scene.Idle(10);
        scene.Overlay.ShowControls(Points.TopOf(basinPos), PointFrom.Down, 30).WithItem(stack);
        scene.Idle(30);

        foreach (Direction d in DirectionPlane.Horizontal.Iterator())
        {
            scene.Overlay.ShowOutline(Palette.Green, new object(), scene.Select.Position(basinPos.Below().Relative(d)),
                60);
            scene.Idle(4);
        }

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .Text()
            .PointAt(basinSide)
            .PlaceNearTarget();
        scene.Idle(90);

        SectionElement depot = scene.World.ShowIndependentSection(scene.Select.Position(3, 1, 1), Direction.East);
        scene.World.MoveSection(depot, Points.At(-2, 0, 0), 0);
        scene.Idle(10);
        scene.World.ModifyBlock(basinPos, s => s.With("facing", "north"), false);
        scene.Idle(10);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .Text()
            .PointAt(basinSide + Points.At(0.15, 0, -0.5))
            .PlaceNearTarget();
        scene.Idle(90);

        scene.World.HideIndependentSection(depot, Direction.East);
        scene.Idle(15);
        depot = scene.World.ShowIndependentSection(scene.Select.Position(0, 1, 1), Direction.East);
        scene.World.MoveSection(depot, Points.At(1, 0, 0), 0);
        scene.Idle(20);
        scene.World.HideIndependentSection(depot, Direction.East);

        scene.Overlay.ShowText(80)
            .Text()
            .PointAt(Points.CenterOf(new BlockPos(1, 1, 1)))
            .PlaceNearTarget();

        scene.Idle(15);
        depot = scene.World.ShowIndependentSection(scene.Select.Position(1, 1, 0), Direction.East);
        scene.World.MoveSection(depot, Points.At(0, 0, 1), 0);
        scene.Idle(20);
        scene.World.HideIndependentSection(depot, Direction.East);
        scene.Idle(15);
        depot = scene.World.ShowIndependentSection(scene.Select.Position(1, 1, 1), Direction.East);
        scene.Idle(20);
        scene.World.HideIndependentSection(depot, Direction.East);
        scene.Idle(15);
        depot = scene.World.ShowIndependentSection(scene.Select.FromTo(3, 1, 0, 2, 1, 0), Direction.East);
        scene.World.MoveSection(depot, Points.At(-2, 0, 1), 0);
        scene.Idle(20);
        scene.World.HideIndependentSection(depot, Direction.East);
        scene.Idle(15);
        depot = scene.World.ShowIndependentSection(scene.Select.Position(2, 1, 1), Direction.East);
        scene.World.MoveSection(depot, Points.At(-1, 0, 0), 0);

        scene.Idle(25);

        var pressPos = new BlockPos(1, 4, 2);
        scene.World.ShowSection(scene.Select.Position(pressPos), Direction.Down);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(1, 4, 3, 1, 1, 5), Direction.North);
        scene.Idle(10);

        scene.Processing.WorkBasin(pressPos);
        scene.Idle(30);
        scene.Processing.ThrowPressed(pressPos, stack);
        scene.Processing.EmptyBasin(basinPos);
        scene.Idle(4);
        scene.Overlay.ShowControls(Points.TopOf(basinPos.Below().North()), PointFrom.Right, 30)
            .WithItem(Named.VanillaItem("bricks"));

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .Text()
            .PointAt(basinSide + Points.At(0, -1, -1))
            .PlaceNearTarget();
        scene.Idle(70);

        scene.World.HideIndependentSection(depot, Direction.North);
        scene.Idle(10);
        scene.World.ModifyBlock(basinPos, s => s.With("facing", "down"), false);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Text()
            .PointAt(basinSide)
            .PlaceNearTarget();
        scene.Idle(50);

        ItemInstance nugget = Named.Item("copper_nugget");
        scene.Overlay.ShowControls(Points.TopOf(basinPos), PointFrom.Right, 30).WithItem(nugget);
        scene.Idle(30);
        scene.Processing.WorkBasin(pressPos);
        scene.Idle(30);
        scene.Processing.ThrowPressed(pressPos, nugget);

        ItemInstance ingot = Named.Item("copper_ingot");
        scene.Idle(30);
        scene.Overlay.ShowControls(Points.TopOf(basinPos), PointFrom.Right, 30).WithItem(ingot);
        scene.Idle(30);
        scene.Processing.WorkBasin(pressPos);
        scene.Idle(30);
        scene.Processing.ThrowPressed(pressPos, ingot);

        ItemInstance block = Named.Item("copper_block");
        scene.Idle(30);
        scene.Overlay.ShowControls(Points.TopOf(basinPos), PointFrom.Right, 30).WithItem(block);
        scene.Overlay.ShowText(70)
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .Text()
            .PointAt(basinSide)
            .PlaceNearTarget();
        scene.Idle(80);

        scene.World.ShowSection(scene.Select.FromTo(2, 2, 5, 4, 1, 2), Direction.Down);
        scene.RotateCameraY(70);
        scene.World.CreateItemOnBelt(new BlockPos(2, 1, 2), Direction.West, block);
        scene.Idle(40);
        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(Points.TopOf(new BlockPos(3, 1, 2)) - Points.At(0, 3 / 16.0f, 0))
            .PlaceNearTarget();
        scene.Idle(80);

        Vector3d filter = Points.At(2.5, 2.825, 2.5);
        scene.Overlay.ShowFilterSlotInput(filter, Direction.East, 80);
        scene.Overlay.ShowText(70)
            .Text()
            .PointAt(filter)
            .PlaceNearTarget();
        scene.Idle(40);
        scene.MarkAsFinished();
    }
}

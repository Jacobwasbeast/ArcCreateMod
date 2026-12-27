using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class DeployerScenes
{
    private const float SheepYaw = 210.0f;

    internal static void Filter(SceneBuilder scene)
    {
        scene.Title("deployer");
        scene.ConfigureBasePlate(0, 0, 5);

        var potPosition = new BlockPos(1, 1, 2);
        var deployerPos = new BlockPos(3, 1, 2);
        Selection deployerSelection = scene.Select.Position(deployerPos);

        scene.World.SetBlock(potPosition, Named.VanillaBlock("air"), false);
        scene.World.ShowSection(scene.Select.Layer(0).Add(scene.Select.Position(1, 1, 2)), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 3, 3, 1, 5), Direction.Down);
        scene.Idle(10);

        scene.World.ShowSection(deployerSelection, Direction.South);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.TopOf(deployerPos))
            .Text();
        scene.Machines.MoveDeployer(deployerPos, 1, 25);
        scene.Idle(26);
        scene.Machines.MoveDeployer(deployerPos, -1, 25);
        scene.Idle(44);

        scene.Overlay.ShowOutlineWithText(scene.Select.Position(deployerPos.West(2)), 60)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .ColorCode(Palette.Green)
            .AttachKeyFrame();
        scene.Machines.MoveDeployer(deployerPos, 1, 25);
        scene.Idle(26);
        scene.Machines.MoveDeployer(deployerPos, -1, 25);
        scene.Idle(20);
        scene.World.ShowSection(scene.Select.FromTo(2, 1, 3, 2, 1, 1), Direction.Down);
        scene.Idle(24);

        scene.Overlay.ShowText(50)
            .PointAt(Points.TopOf(deployerPos.West()))
            .Text()
            .PlaceNearTarget();
        scene.Machines.MoveDeployer(deployerPos, 1, 25);
        scene.Idle(26);
        scene.Machines.MoveDeployer(deployerPos, -1, 25);
        scene.Idle(34);
        scene.World.HideSection(scene.Select.FromTo(2, 1, 3, 2, 1, 1), Direction.UP);
        scene.Idle(20);

        string[] actions = new string[] { "Place Blocks,", "Use Items,", "Activate Blocks,", "Harvest blocks",
            "and Attack Mobs" };

        scene.Overlay.ShowText(80)
            .AttachKeyFrame()
            .Independent(40)
            .PlaceNearTarget()
            .Text();

        int y = 60;
        foreach (string s in actions)
        {
            scene.Idle(15);
            scene.Overlay.ShowText(50)
                .ColorCode(Palette.Medium)
                .PlaceNearTarget()
                .Independent(y)
                .Text();
            y += 16;
        }
        scene.Idle(50);

        ItemInstance pot = Named.VanillaItem("flower_pot");
        Vector3d frontVec = Points.BlockSurface(deployerPos, Direction.West) + Points.At(-0.125, 0, 0);

        scene.Overlay.ShowControls(frontVec, PointFrom.Down, 40)
            .RightClick()
            .WithItem(pot);
        scene.Idle(7);
        scene.Machines.Hold(deployerSelection, pot);
        scene.Idle(10);

        scene.Overlay.ShowText(40)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(frontVec)
            .Text();
        scene.Idle(40);
        scene.Machines.MoveDeployer(deployerPos, 1, 25);
        scene.Idle(26);
        scene.World.RestoreBlocks(scene.Select.Position(potPosition));
        scene.Machines.Hold(deployerSelection, ItemInstance.Empty);
        scene.Machines.MoveDeployer(deployerPos, -1, 25);
        scene.Idle(20);

        scene.World.ShowSection(scene.Select.Position(deployerPos.Above()), Direction.Down);

        ItemInstance tulip = Named.VanillaItem("red_tulip");
        Vector3d entitySpawn = Points.TopOf(deployerPos.Above(3));

        SceneActor entity1 = scene.World.CreateItemEntity(entitySpawn, Points.At(0, 0.2, 0), tulip);
        scene.Idle(17);
        scene.World.RemoveEntity(entity1);
        scene.Machines.Hold(deployerSelection, tulip);
        scene.Idle(10);
        scene.Overlay.ShowText(40)
            .PlaceNearTarget()
            .PointAt(Points.At(3, 2.5, 3))
            .Text();
        scene.Idle(30);
        scene.Machines.MoveDeployer(deployerPos, 1, 25);
        scene.Idle(26);
        scene.World.SetBlock(potPosition, Named.VanillaBlock("potted_red_tulip"), false);
        scene.Machines.Hold(deployerSelection, ItemInstance.Empty);
        scene.Machines.MoveDeployer(deployerPos, -1, 25);
        scene.Idle(25);
        scene.World.HideSection(scene.Select.Position(potPosition), Direction.UP);
        scene.World.HideSection(scene.Select.Position(deployerPos.Above()), Direction.East);
        scene.Idle(20);

        Vector3d filterSlot = Points.TopOf(deployerPos) + Points.At(2 / 16.0f, 0, 0);
        scene.Overlay.ShowFilterSlotInput(filterSlot, Direction.UP, 80);
        scene.Overlay.ShowText(40)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(filterSlot)
            .Text();
        scene.Idle(50);

        ItemInstance shears = Named.VanillaItem("shears");

        scene.Overlay.ShowControls(filterSlot, PointFrom.Down, 40)
            .RightClick()
            .WithItem(shears);
        scene.Idle(7);
        scene.Machines.SetFilter(deployerSelection, shears);
        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(filterSlot)
            .Text();
        scene.Idle(70);

        SceneActor sheep = scene.World.CreateEntity(w =>
        {
            Vector3d at = Points.TopOf(new BlockPos(1, 0, 2));
            var entity = new Sheep(w.Backstage)
            {
                YRot = SheepYaw, YRotO = SheepYaw, YHeadRot = SheepYaw, YHeadRotO = SheepYaw
            };
            entity.SetColor(DyeColor.Pink);
            entity.SetPos(at.X, at.Y, at.Z);
            return entity;
        });
        scene.Idle(20);
        scene.World.ShowSection(scene.Select.Position(deployerPos.Above()), Direction.West);
        entity1 = scene.World.CreateItemEntity(entitySpawn, Points.At(0, 0.2, 0), shears);
        scene.Idle(17);
        scene.World.RemoveEntity(entity1);
        scene.Machines.Hold(deployerSelection, shears);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .PlaceNearTarget()
            .PointAt(Points.At(3, 2.5, 3))
            .Text();

        scene.Idle(70);
        scene.Machines.MoveDeployer(deployerPos, 1, 25);
        scene.Idle(26);
        scene.World.ModifyEntity(sheep, e => ((Sheep)e).SetSheared(true));
        scene.Effects.EmitParticles(Points.TopOf(deployerPos.West(2)) + Points.At(0, -0.25, 0),
            scene.Effects.WithinBlockSpace(ParticleType.ParticleBlockCrack, Vector3d.Zero,
                Block.GetStateId(Named.VanillaBlock("pink_wool"))), 25, 1);
        scene.Machines.MoveDeployer(deployerPos, -1, 25);
        scene.World.ShowSection(scene.Select.Position(deployerPos.North()), Direction.South);
        scene.Idle(25);

        scene.Overlay.ShowText(80)
            .PlaceNearTarget()
            .PointAt(Points.At(3.5, 1.25, 1.25))
            .Text();
        scene.World.FlapFunnel(deployerPos.North(), true);
        scene.World.CreateItemEntity(Points.CenterOf(deployerPos.North()) - Points.At(0, 0.45, 0),
            Points.At(0, 0, -0.1), Named.VanillaItem("pink_wool"));

        scene.MarkAsFinished();
        for (int i = 0; i < 10; i++)
        {
            scene.Idle(26);
            scene.Machines.MoveDeployer(deployerPos, 1, 25);
            scene.Idle(26);
            scene.Machines.MoveDeployer(deployerPos, -1, 25);
            scene.Idle(26);
        }
    }

    internal static void Modes(SceneBuilder scene)
    {
        scene.Title("deployer_modes");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 3, 3, 1, 5), Direction.Down);
        scene.Idle(10);

        var deployerPos = new BlockPos(3, 1, 2);
        Vector3d frontVec = Points.BlockSurface(deployerPos, Direction.West) + Points.At(-0.125, 0, 0);
        Selection grassBlock = scene.Select.Position(1, 1, 2);

        Selection deployerSelection = scene.Select.Position(deployerPos);
        scene.World.ShowSection(deployerSelection, Direction.Down);
        scene.Idle(10);
        scene.World.ShowSection(grassBlock, Direction.Down);
        scene.Idle(10);

        ItemInstance tool = Named.VanillaItem("golden_hoe");
        scene.Overlay.ShowControls(Points.TopOf(deployerPos), PointFrom.Down, 30).WithItem(tool);
        scene.Idle(7);
        scene.Machines.Hold(deployerSelection, tool);
        scene.Idle(45);

        scene.World.SetKineticSpeed(scene.Select.Position(2, 0, 5), 16);
        scene.World.SetKineticSpeed(scene.Select.Layer(1), -32);
        scene.Machines.MoveDeployer(deployerPos, 1, 25);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(1, 1, 2))
            .Text();

        scene.Idle(26);
        scene.World.ReplaceBlocks(grassBlock, Named.VanillaBlock("farmland"), false);
        scene.Machines.MoveDeployer(deployerPos, -1, 25);
        scene.Idle(46);

        scene.Overlay.ShowControls(frontVec, PointFrom.Left, 40)
            .RightClick()
            .WithItem(Named.Item("wrench"));
        scene.Idle(7);
        scene.World.ModifyBlockEntityTag(deployerSelection, nbt => nbt.PutString("Mode", "PUNCH"));
        scene.Idle(45);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(1, 1, 2))
            .Text();

        BlockPos breakingPos = deployerPos.West(2);
        for (int i = 0; i < 4; i++)
        {
            scene.Idle(26);
            scene.Machines.MoveDeployer(deployerPos, 1, 25);
            scene.Idle(26);
            scene.World.IncrementBlockBreakingProgress(breakingPos);
            scene.World.IncrementBlockBreakingProgress(breakingPos);
            scene.World.IncrementBlockBreakingProgress(breakingPos);
            scene.Machines.MoveDeployer(deployerPos, -1, 25);
            if (i == 3)
                scene.World.CreateItemEntity(Points.CenterOf(breakingPos), Points.At(0, 0, 0),
                    Named.VanillaItem("dirt"));
            scene.Idle(26);

            if (i == 0)
                scene.MarkAsFinished();
        }
    }

    internal static void Processing(SceneBuilder scene)
    {
        scene.Title("deployer_processing");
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

        ItemInstance tool = Named.Item("sand_paper");
        scene.Overlay.ShowControls(Points.BlockSurface(pressPos.Below(), Direction.East) + Points.At(0, 0.15, 0),
            PointFrom.Right, 30)
            .WithItem(tool);
        scene.Idle(7);
        scene.Machines.Hold(pressS, tool);
        scene.Idle(25);

        Vector3d pressSide = Points.BlockSurface(pressPos, Direction.West);
        scene.Overlay.ShowText(60)
            .PointAt(pressSide)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.Idle(80);

        scene.Overlay.ShowText(60)
            .PointAt(pressSide - Points.At(0, 2, 0))
            .PlaceNearTarget()
            .Text();
        scene.Idle(50);
        ItemInstance quartz = Named.Item("rose_quartz");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.North, quartz);
        Vector3d depotCenter = Points.CenterOf(depotPos.South());
        scene.Overlay.ShowControls(depotCenter, PointFrom.Up, 30).WithItem(quartz);
        scene.Idle(10);

        Vector3d targetV = Points.CenterOf(pressPos) - Points.At(0, 1.65, 0);

        scene.Machines.MoveDeployer(pressPos, 1, 30);
        scene.Idle(30);
        scene.Machines.MoveDeployer(pressPos, -1, 30);
        scene.Processing.Polish(targetV, quartz);

        scene.World.RemoveItemsFromBelt(depotPos);
        ItemInstance polished = Named.Item("polished_rose_quartz");
        scene.World.CreateItemOnBeltLike(depotPos, Direction.UP, polished);
        scene.Idle(10);
        scene.Overlay.ShowControls(depotCenter, PointFrom.Up, 50).WithItem(polished);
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

        BeltActor ingot = scene.World.CreateItemOnBelt(beltPos, Direction.South, quartz);
        scene.Idle(15);
        BeltActor ingot2 = scene.World.CreateItemOnBelt(beltPos, Direction.South, quartz);
        scene.Idle(15);
        scene.World.StallBeltItem(ingot, true);
        scene.Machines.MoveDeployer(pressPos, 1, 30);

        scene.Overlay.ShowText(50)
            .PointAt(pressSide)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();

        scene.Idle(30);
        scene.Machines.MoveDeployer(pressPos, -1, 30);
        scene.Processing.Polish(targetV, quartz);
        scene.World.RemoveItemsFromBelt(pressPos.Below(2));
        ingot = scene.World.CreateItemOnBelt(pressPos.Below(2), Direction.UP, polished);
        scene.World.StallBeltItem(ingot, true);
        scene.Idle(15);
        scene.World.StallBeltItem(ingot, false);
        scene.Idle(15);
        scene.World.StallBeltItem(ingot2, true);
        scene.Machines.MoveDeployer(pressPos, 1, 30);
        scene.Idle(30);
        scene.Machines.MoveDeployer(pressPos, -1, 30);
        scene.Processing.Polish(targetV, quartz);
        scene.World.RemoveItemsFromBelt(pressPos.Below(2));
        ingot2 = scene.World.CreateItemOnBelt(pressPos.Below(2), Direction.UP, polished);
        scene.World.StallBeltItem(ingot2, true);
        scene.Idle(15);
        scene.World.StallBeltItem(ingot2, false);
    }

    internal static void Redstone(SceneBuilder scene)
    {
        scene.Title("deployer_redstone");
        scene.ConfigureBasePlate(0, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 5, 3, 1, 3), Direction.Down);

        var deployerPos = new BlockPos(3, 1, 3);
        Selection redstone = scene.Select.FromTo(3, 1, 1, 3, 1, 2);
        var leverPos = new BlockPos(3, 1, 1);

        scene.World.ToggleRedstonePower(redstone);

        scene.Idle(26);
        scene.Machines.MoveDeployer(deployerPos, 1, 30);
        scene.Idle(31);
        scene.Machines.MoveDeployer(deployerPos, -1, 30);
        scene.World.ShowSection(redstone, Direction.South);
        scene.Idle(31);

        scene.World.ToggleRedstonePower(redstone);
        scene.Effects.IndicateRedstone(leverPos);
        scene.Idle(10);

        scene.Overlay.ShowText(60)
            .ColorCode(Palette.Red)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(deployerPos))
            .PlaceNearTarget()
            .Text();
        scene.Idle(70);

        scene.World.ToggleRedstonePower(redstone);
        scene.Idle(10);
        scene.Machines.MoveDeployer(deployerPos, 1.0f, 30);
        scene.Idle(10);

        scene.World.ToggleRedstonePower(redstone);
        scene.Effects.IndicateRedstone(leverPos);
        scene.Idle(21);

        scene.Overlay.ShowText(60)
            .PointAt(Points.TopOf(deployerPos))
            .PlaceNearTarget()
            .Text();

        scene.Machines.MoveDeployer(deployerPos, -1.0f, 30);
        scene.Idle(70);

        scene.World.ToggleRedstonePower(redstone);
        scene.Idle(3);
        scene.World.ToggleRedstonePower(redstone);
        scene.Effects.IndicateRedstone(leverPos);
        scene.Machines.MoveDeployer(deployerPos, 1, 30);
        scene.Overlay.ShowText(100)
            .ColorCode(Palette.Green)
            .AttachKeyFrame()
            .PointAt(Points.TopOf(deployerPos))
            .PlaceNearTarget()
            .Text();
        scene.Idle(31);
        scene.Machines.MoveDeployer(deployerPos, -1, 30);
        scene.Idle(40);
    }

    internal static void Contraption(SceneBuilder scene)
    {
        scene.Title("deployer_contraption");
        scene.ConfigureBasePlate(0, 0, 6);
        scene.ScaleSceneView(0.9f);
        Selection flowers = scene.Select.FromTo(4, 1, 1, 1, 1, 1);
        scene.World.ReplaceBlocks(flowers, Named.VanillaBlock("air"), false);

        Selection kinetics = scene.Select.FromTo(5, 1, 6, 5, 1, 3);
        var deployerPos = new BlockPos(4, 1, 3);
        Selection deployerSelection = scene.Select.Position(deployerPos);

        scene.World.CycleProperty(deployerPos, "axis_along_first_coordinate");

        scene.World.ShowSection(scene.Select.Layer(0).Add(flowers), Direction.UP);
        scene.Idle(5);

        SectionElement pistonHead = scene.World.ShowIndependentSection(scene.Select.FromTo(5, 1, 2, 8, 1, 2),
            Direction.Down);
        scene.World.MoveSection(pistonHead, Points.At(0, 0, 1), 0);
        scene.World.ShowSection(kinetics, Direction.Down);
        scene.Idle(5);

        SectionElement contraption = scene.World.ShowIndependentSection(deployerSelection, Direction.Down);
        scene.Idle(5);
        scene.World.GlueBlockOnto(new BlockPos(4, 2, 3), Direction.Down, contraption);

        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.BlockSurface(deployerPos, Direction.West))
            .Text();
        scene.Idle(70);

        scene.World.SetKineticSpeed(scene.Select.Position(4, 0, 6), -8);
        scene.World.SetKineticSpeed(kinetics, 16);
        scene.World.MoveSection(pistonHead, Points.At(-3, 0, 0), 100);
        scene.World.MoveSection(contraption, Points.At(-3, 0, 0), 100);

        for (int x = 0; x < 4; x++)
        {
            scene.Machines.MoveDeployer(deployerPos, 1, 9);
            scene.Idle(10);
            scene.Machines.MoveDeployer(deployerPos, -1, 9);
            scene.World.RestoreBlocks(scene.Select.Position(4 - x, 1, 1));
            scene.Idle(18);
        }

        scene.Overlay.ShowOutlineWithText(flowers, 90)
            .AttachKeyFrame()
            .ColorCode(Palette.Green)
            .Text();
        scene.Idle(100);

        scene.World.HideSection(flowers, Direction.UP);
        scene.Idle(15);
        scene.World.ReplaceBlocks(flowers, Named.VanillaBlock("air"), false);
        scene.World.ShowSection(flowers, Direction.UP);

        Vector3d filterSlot = Points.BlockSurface(deployerPos.West(3), Direction.West) + Points.At(0, 0, 2 / 16.0f);
        scene.Overlay.ShowFilterSlotInput(filterSlot, Direction.West, 80);
        scene.Overlay.ShowText(60)
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(filterSlot)
            .Text();
        scene.Idle(70);

        ItemInstance poppy = Named.VanillaItem("poppy");
        scene.Overlay.ShowControls(filterSlot, PointFrom.Down, 30).WithItem(poppy);
        scene.Idle(7);
        scene.Machines.SetFilter(deployerSelection, poppy);
        scene.Idle(25);

        scene.World.SetKineticSpeed(scene.Select.Position(4, 0, 6), 8);
        scene.World.SetKineticSpeed(kinetics, -16);
        scene.World.MoveSection(pistonHead, Points.At(3, 0, 0), 100);
        scene.World.MoveSection(contraption, Points.At(3, 0, 0), 100);

        for (int x = 0; x < 4; x++)
        {
            scene.Machines.MoveDeployer(deployerPos, 1, 9);
            scene.Idle(10);
            scene.Machines.MoveDeployer(deployerPos, -1, 9);
            scene.World.SetBlock(new BlockPos(1 + x, 1, 1), Named.VanillaBlock("poppy"), false);
            scene.Idle(18);
        }
    }
}

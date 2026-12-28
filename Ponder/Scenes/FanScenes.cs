using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;
using ArcCreate.Ponder.Elements;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Scenes;

internal static class FanScenes
{
    internal static void Airflow(SceneBuilder scene)
    {
        scene.Title("fan_direction");
        scene.ConfigureBasePlate(0, 1, 5);
        scene.World.ShowSection(scene.Select.Layer(0), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(3, 1, 0, 3, 1, 5).Add(scene.Select.Position(3, 2, 4)),
            Direction.Down);
        scene.World.ShowSection(scene.Select.FromTo(2, 1, 5, 1, 1, 5), Direction.Down);
        scene.Idle(10);

        var fanPos = new BlockPos(1, 1, 4);
        scene.World.ShowSection(scene.Select.Position(fanPos), Direction.South);

        scene.Idle(40);
        scene.Effects.RotationDirectionIndicator(fanPos.South());

        ParrotElement flappyBirb = scene.Special.CreateBirb(Points.TopOf(1, 0, 3), ParrotPose.Flappy);
        scene.Idle(2);
        scene.Special.RotateParrot(flappyBirb, 0, 235, 0, 30);
        scene.Special.MoveParrot(flappyBirb, Points.At(0, 0, -2.5), 30);
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .Text()
            .AttachKeyFrame()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(fanPos));
        scene.Idle(90);

        var leverPos = new BlockPos(3, 2, 4);
        Selection reverse = scene.Select.FromTo(3, 1, 5, 1, 1, 4);
        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.Below()));
        scene.Effects.IndicateRedstone(leverPos);
        scene.AddKeyframe();
        scene.World.ModifyKineticSpeed(reverse, f => -f);
        scene.Effects.RotationDirectionIndicator(fanPos.South());
        scene.Special.RotateParrot(flappyBirb, 0, 215 * 2, 0, 30);
        scene.Special.MoveParrot(flappyBirb, Points.At(0, 0, 2.5), 30);
        scene.Idle(31);

        scene.Overlay.ShowText(60)
            .Text()
            .PlaceNearTarget()
            .PointAt(Points.TopOf(fanPos));
        scene.MarkAsFinished();
        scene.Idle(70);

        scene.World.ToggleRedstonePower(scene.Select.FromTo(leverPos, leverPos.Below()));
        scene.Effects.IndicateRedstone(leverPos);
        scene.World.ModifyKineticSpeed(reverse, f => -f);
        scene.World.ModifyKineticSpeed(scene.Select.Everywhere(), f => 4 * f);
        scene.Effects.RotationSpeedIndicator(fanPos.South());
        scene.Special.RotateParrot(flappyBirb, 0, 245 * 4, 0, 30);
        scene.Special.MoveParrot(flappyBirb, Points.At(0, 0, -20), 30);
    }

    internal static void Processing(SceneBuilder scene)
    {
        scene.Title("fan_processing");
        scene.ConfigureBasePlate(1, 0, 5);
        scene.World.ShowSection(scene.Select.Layer(0).Subtract(scene.Select.Position(0, 0, 4)), Direction.UP);
        scene.Idle(5);
        scene.World.ShowSection(scene.Select.FromTo(6, 1, 2, 5, 1, 2).Add(scene.Select.Position(1, 1, 2)),
            Direction.Down);
        scene.Idle(25);

        var blockPos = new BlockPos(4, 1, 2);

        SectionElement blockInFront = scene.World.ShowIndependentSection(scene.Select.Position(3, 1, 0),
            Direction.South);
        scene.World.MoveSection(blockInFront, Points.At(1, 0, 2), 0);
        scene.World.SetBlock(blockPos, Named.VanillaBlock("lava"), false);
        scene.Idle(10);

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(blockPos, blockPos.West(2)), 80)
            .ColorCode(Palette.Red)
            .Text();
        scene.Idle(80);

        ItemInstance stack = Named.VanillaItem("gold_ore");
        ItemInstance smelted = Named.VanillaItem("gold_ingot");

        SceneActor entityLink = scene.World.CreateItemEntity(Points.CenterOf(blockPos.West(2).Above(2)),
            Points.At(0, 0.1, 0), stack);
        scene.Idle(15);
        scene.World.PushEntity(entityLink, Points.At(-0.2f, 0, 0));
        Vector3d itemVec = Points.BlockSurface(new BlockPos(1, 1, 2), Direction.East) + Points.At(0.1, 0, 0);
        scene.Overlay.ShowControls(itemVec, PointFrom.Down, 20).WithItem(stack);
        scene.Idle(20);
        scene.Effects.EmitParticles(itemVec + Points.At(0, 0.2f, 0),
            EffectSteps.SimpleEmitter(ParticleType.ParticleLargeSmoke, Vector3d.Zero), 1, 60);

        scene.Overlay.ShowText(80)
            .ColorCode(Palette.White)
            .PointAt(itemVec)
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();

        scene.Idle(60);
        scene.World.ModifyEntities<ItemEntity>(ie => ie.SetItem(smelted));
        scene.Idle(40);
        scene.Overlay.ShowControls(itemVec, PointFrom.Down, 20).WithItem(smelted);
        scene.Idle(20);
        scene.World.RemoveItemEntities();
        scene.Idle(20);

        scene.Overlay.ShowText(80)
            .ColorCode(Palette.Red)
            .PointAt(itemVec)
            .PlaceNearTarget()
            .Text();
        scene.Idle(40);

        BlockState campfire = Named.VanillaBlock("fire");
        scene.World.HideIndependentSection(blockInFront, Direction.North);
        scene.Idle(15);
        scene.World.SetBlock(new BlockPos(3, 1, 0), campfire, false);
        scene.World.SetBlock(blockPos, campfire, true);
        blockInFront = scene.World.ShowIndependentSection(scene.Select.Position(3, 1, 0), Direction.North);
        scene.World.MoveSection(blockInFront, Points.At(1, 0, 2), 0);
        scene.Idle(50);

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(blockPos, blockPos.West(2)), 60)
            .ColorCode(Palette.Black)
            .AttachKeyFrame()
            .Text();
        scene.Idle(80);

        BlockState water = Named.VanillaBlock("water");
        scene.World.HideIndependentSection(blockInFront, Direction.North);
        scene.Idle(15);
        scene.World.SetBlock(new BlockPos(3, 1, 0), water, false);
        scene.World.SetBlock(blockPos, water, true);
        blockInFront = scene.World.ShowIndependentSection(scene.Select.Position(3, 1, 0), Direction.North);
        scene.World.MoveSection(blockInFront, Points.At(1, 0, 2), 0);
        scene.Idle(20);

        scene.Overlay.ShowOutlineWithText(scene.Select.FromTo(blockPos, blockPos.West(2)), 60)
            .ColorCode(Palette.Medium)
            .AttachKeyFrame()
            .Text();
        scene.Idle(70);

        stack = Named.VanillaItem("red_sand", 16);
        ItemInstance washed = Named.VanillaItem("gold_nugget", 16);

        entityLink = scene.World.CreateItemEntity(Points.CenterOf(blockPos.West(2).Above(2)), Points.At(0, 0.1, 0),
            stack);
        scene.Idle(15);
        scene.World.PushEntity(entityLink, Points.At(-0.2f, 0, 0));
        scene.Overlay.ShowControls(itemVec, PointFrom.Down, 20).WithItem(stack);
        scene.Idle(20);
        scene.Effects.EmitParticles(itemVec + Points.At(0, 0.2f, 0),
            EffectSteps.SimpleEmitter(ParticleType.ParticleSpit, Vector3d.Zero), 1, 60);

        scene.Overlay.ShowText(50)
            .ColorCode(Palette.White)
            .PointAt(itemVec)
            .PlaceNearTarget()
            .Text();

        scene.Idle(60);
        scene.World.ModifyEntities<ItemEntity>(ie => ie.SetItem(washed));
        scene.Overlay.ShowControls(itemVec, PointFrom.Down, 20).WithItem(washed);
        scene.Idle(20);
        scene.World.RemoveItemEntities();
        scene.Idle(20);

        scene.Overlay.ShowText(100)
            .ColorCode(Palette.Red)
            .PointAt(Points.TopOf(blockPos.East()))
            .PlaceNearTarget()
            .AttachKeyFrame()
            .Text();
        scene.World.DestroyBlock(new BlockPos(1, 1, 2));
        scene.Idle(110);

        SectionElement cogs = scene.World.MakeSectionIndependent(scene.Select.FromTo(6, 1, 2, 6, 0,
            3).Add(scene.Select.FromTo(4, 0, 2, 5, 0, 2)));
        scene.World.ModifyKineticSpeed(scene.Select.Position(5, 2, 2), f => f / 3.0f);
        scene.World.MoveSection(cogs, Points.At(0, 1, 0), 15);
        scene.World.MoveSection(blockInFront, Points.At(0, 1, 0), 15);
        scene.World.DestroyBlock(blockPos.East());
        scene.World.ShowSection(scene.Select.Position(blockPos.East().Above()), Direction.Down);
        scene.World.SetBlock(blockPos.Above(), Named.VanillaBlock("water"), false);

        ItemInstance sand = Named.VanillaItem("sand");
        ItemInstance clay = Named.VanillaItem("clay_ball");

        scene.Idle(20);
        var depos = new BlockPos(3, 4, 2);
        SectionElement depot = scene.World.ShowIndependentSection(scene.Select.Position(depos), Direction.Down);
        scene.World.MoveSection(depot, Points.At(-1, -3, 0), 0);
        scene.World.CreateItemOnBeltLike(depos, Direction.North, sand);
        scene.Idle(10);
        Vector3d depotTop = Points.TopOf(2, 1, 2) + Points.At(0, 0.25, 0);
        scene.Effects.EmitParticles(depotTop, EffectSteps.SimpleEmitter(ParticleType.ParticleSpit, Vector3d.Zero),
            0.5f, 30);
        scene.Idle(30);
        scene.Processing.ChangeDepotItem(depos, clay);
        scene.Effects.EmitParticles(depotTop, EffectSteps.SimpleEmitter(ParticleType.ParticleSpit, Vector3d.Zero),
            0.5f, 30);
        scene.Overlay.ShowText(90)
            .PointAt(depotTop)
            .AttachKeyFrame()
            .Text();

        scene.Idle(100);
        scene.World.MoveSection(depot, Points.At(-1, 0, 0), 15);
        scene.Idle(15);
        SectionElement largeCog = scene.World.ShowIndependentSection(scene.Select.Position(1, 2, 4), Direction.UP);
        SectionElement belt = scene.World.ShowIndependentSection(scene.Select.FromTo(3, 3, 1, 1, 3, 3), Direction.Down);
        scene.World.MoveSection(largeCog, Points.At(-1, -2, 0), 0);
        scene.World.MoveSection(belt, Points.At(-1, -2, 0), 0);
        BeltActor transported = scene.World.CreateItemOnBelt(new BlockPos(3, 3, 3), Direction.South, sand);
        scene.Idle(60);
        scene.Effects.EmitParticles(depotTop, EffectSteps.SimpleEmitter(ParticleType.ParticleSpit, Vector3d.Zero),
            0.5f, 25);
        scene.Idle(25);
        scene.World.ChangeBeltItemTo(transported, Named.VanillaItem("clay_ball"));
        scene.Effects.EmitParticles(depotTop, EffectSteps.SimpleEmitter(ParticleType.ParticleSpit, Vector3d.Zero),
            0.5f, 25);
        scene.Idle(60);

        scene.World.SetKineticSpeed(scene.Select.Position(1, 2, 4).Add(scene.Select.FromTo(3, 3, 1, 1, 3, 3)), 0);
    }
}

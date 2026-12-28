using System;
using System.Collections.Generic;
using ArcCreate.Belts;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ArcCreate.Ponder.Elements;
using ArcCreate.Ponder.Levels;
using ArcCreate.Ponder.Playback;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcCreate.Ponder.Building;

internal sealed class WorldSteps
{
    private const int FadeTicks = 15;
    private const float BeltReach = 0.52f;

    private readonly SceneBuilder _scene;

    internal WorldSteps(SceneBuilder scene)
    {
        _scene = scene;
    }

    internal void ShowSection(Selection selection, Direction from)
    {
        _scene.Add(new ShowSectionStep(new SectionElement(selection), FadeTicks, from, stage => stage.Base));
    }

    internal void ShowSectionAndMerge(Selection selection, Direction from, SectionElement target)
    {
        _scene.Add(new ShowSectionStep(new SectionElement(selection), FadeTicks, from, _ => target));
    }

    internal SectionElement ShowIndependentSection(Selection selection, Direction from)
    {
        return ShowIndependentSection(selection, from, FadeTicks);
    }

    internal SectionElement ShowIndependentSectionImmediately(Selection selection)
    {
        return ShowIndependentSection(selection, Direction.Down, 0);
    }

    internal void HideSection(Selection selection, Direction towards)
    {
        HideIndependentSection(MakeSectionIndependent(selection), towards);
    }

    internal void HideIndependentSection(SectionElement section, Direction towards)
    {
        HideIndependentSection(section, towards, FadeTicks);
    }

    internal void HideIndependentSection(SectionElement section, Direction towards, int ticks)
    {
        _scene.Add(new HideElementStep(section, ticks, towards));
    }

    internal SectionElement MakeSectionIndependent(Selection selection)
    {
        var section = new SectionElement(selection);
        _scene.Run(stage =>
        {
            stage.Base.Erase(selection);
            stage.Sections.Add(section);
        });
        return section;
    }

    internal void MoveSection(SectionElement section, Vector3d offset, int ticks)
    {
        _scene.Add(new ChangeStep(offset, ticks, () => section.Offset.Value, section.MoveTo));
    }

    internal void RotateSection(SectionElement section, double x, double y, double z, int ticks)
    {
        _scene.Add(new ChangeStep(new Vector3d(x, y, z), ticks, () => section.Turn.Value, section.TurnTo));
    }

    internal void ConfigureCenterOfRotation(SectionElement section, Vector3d pivot)
    {
        _scene.Run(_ => section.TurnAround(pivot));
    }

    internal void ConfigureStabilization(SectionElement section, Vector3d anchor)
    {
        _scene.Run(_ => section.Anchor = anchor);
    }

    internal void GlueBlockOnto(BlockPos pos, Direction from, SectionElement target)
    {
        ShowSectionAndMerge(Selection.At(pos), from, target);
        _scene.Effects.SuperGlue(pos, from, false);
    }

    internal void SetBlock(BlockPos pos, BlockState state, bool showsParticles)
    {
        SetBlocks(Selection.At(pos), state, showsParticles);
    }

    internal void SetBlocks(Selection selection, BlockState state, bool showsParticles)
    {
        ModifyBlocks(selection, _ => state, showsParticles);
    }

    internal void ReplaceBlocks(Selection selection, BlockState state, bool showsParticles)
    {
        ModifyBlocks(selection, before => before.GetBlock() == Blocks.Air ? before : state, showsParticles);
    }

    internal void DestroyBlock(BlockPos pos) => SetBlock(pos, Blocks.Air.DefaultBlockState, true);

    internal void ModifyBlock(BlockPos pos, Func<BlockState, BlockState> change, bool showsParticles)
    {
        ModifyBlocks(Selection.At(pos), change, showsParticles);
    }

    internal void ModifyBlocks(Selection selection, Func<BlockState, BlockState> change, bool showsParticles)
    {
        _scene.Run(stage =>
        {
            foreach (BlockPos pos in selection.Blocks)
            {
                BlockState before = stage.World.GetBlock(pos);
                BlockState after = change(before);
                if (showsParticles)
                    stage.World.Particles.Break(pos, before);
                stage.World.SetBlock(pos, after);
            }
        });
    }

    internal void RestoreBlocks(Selection selection)
    {
        _scene.Run(stage =>
        {
            foreach (BlockPos pos in selection.Blocks)
                stage.World.Restore(pos);
        });
    }

    internal void CycleProperty(BlockPos pos, string property)
    {
        ModifyBlock(pos, state => state.Cycle(property), false);
    }

    internal void ToggleRedstonePower(Selection selection)
    {
        ModifyBlocks(selection, TogglePower, false);
    }

    internal void IncrementBlockBreakingProgress(BlockPos pos)
    {
        _scene.Run(stage => stage.World.Crack(pos));
    }

    internal void SetKineticSpeed(Selection selection, float speed) => ModifyKineticSpeed(selection, _ => speed);

    internal void MultiplyKineticSpeed(Selection selection, float factor)
    {
        ModifyKineticSpeed(selection, speed => speed * factor);
    }

    internal void ModifyKineticSpeed(Selection selection, Func<float, float> change)
    {
        ModifyBlockEntity<KineticBlockEntity>(selection, entity => entity.TurnAt(change(entity.TheoreticalSpeed)));
    }

    internal void ModifyBlockEntity<T>(BlockPos pos, Action<T> change) where T : BlockEntity
    {
        ModifyBlockEntity(Selection.At(pos), change);
    }

    internal void ModifyBlockEntity<T>(Selection selection, Action<T> change) where T : BlockEntity
    {
        _scene.Run(stage =>
        {
            foreach (BlockPos pos in selection.Blocks)
            {
                if (stage.World.Backstage.GetBlockEntity(pos) is not T entity)
                    continue;
                change(entity);
                stage.World.Share(entity);
            }
        });
    }

    internal void ModifyShown<T>(BlockPos pos, Action<T> change) where T : BlockEntity
    {
        _scene.Run(stage =>
        {
            if (stage.World.Stage.GetBlockEntity(pos) is T entity)
                change(entity);
        });
    }

    internal void ModifyBlockEntityTag(BlockPos pos, Action<CompoundTag> change)
    {
        ModifyBlockEntityTag(Selection.At(pos), change);
    }

    internal void ModifyBlockEntityTag(Selection selection, Action<CompoundTag> change)
    {
        ModifyBlockEntity<BlockEntity>(selection, entity =>
        {
            CompoundTag tag = entity.Save(new CompoundTag());
            change(tag);
            entity.Load(tag);
        });
    }

    internal SceneActor CreateItemEntity(Vector3d at, Vector3d motion, ItemInstance stack)
    {
        return CreateEntity(world => new ItemEntity(world.Backstage, at.X, at.Y, at.Z, stack.Copy())
        {
            Xd = motion.X,
            Yd = motion.Y,
            Zd = motion.Z
        });
    }

    internal SceneActor CreateEntity(Func<SceneWorld, Entity> create)
    {
        var actor = new SceneActor();
        _scene.Run(stage =>
        {
            actor.Entity = create(stage.World);
            stage.World.AddEntity(actor.Entity);
        });
        return actor;
    }

    internal void ModifyEntity(SceneActor actor, Action<Entity> change)
    {
        _scene.Run(_ =>
        {
            if (actor.Entity is { Removed: false })
                change(actor.Entity);
        });
    }

    internal void RemoveEntity(SceneActor actor) => ModifyEntity(actor, entity => entity.Remove());

    internal void PushEntity(SceneActor actor, Vector3d motion)
    {
        ModifyEntity(actor, entity =>
        {
            entity.Xd = motion.X;
            entity.Yd = motion.Y;
            entity.Zd = motion.Z;
        });
    }

    internal void ModifyEntities<T>(Action<T> change) where T : Entity
    {
        _scene.Run(stage =>
        {
            foreach (Entity entity in stage.World.Entities)
                if (entity is T item)
                    change(item);
        });
    }

    internal void RemoveItemEntities() => ModifyEntities<ItemEntity>(entity => entity.Remove());

    internal void CreateItemOnBeltLike(BlockPos pos, Direction side, ItemInstance stack)
    {
        _scene.Run(stage => PutOnBelt(stage, pos, side, stack));
        FlapFunnel(pos.Above(), true);
    }

    internal BeltActor CreateItemOnBelt(BlockPos pos, Direction side, ItemInstance stack)
    {
        var actor = new BeltActor();
        _scene.Run(stage =>
        {
            PutOnBelt(stage, pos, side, stack);
            if (stage.World.Backstage.GetBlockEntity(pos) is not BeltBlockEntity { Controller: { } belt } segment)
                return;
            foreach (BeltItem item in belt.Items.All)
                if (item.InsertedAt == segment.Index)
                    actor.Follow(belt, item);
        });
        FlapFunnel(pos.Above(), true);
        return actor;
    }

    internal void RemoveItemsFromBelt(BlockPos pos)
    {
        _scene.Run(stage =>
        {
            if (stage.World.Backstage.GetBlockEntity(pos) is not IItemCarrier carrier)
                return;
            while (!carrier.TakeCentred(_ => true).IsEmpty())
            {
            }

            if (stage.World.Backstage.GetBlockEntity(pos) is BeltBlockEntity { Controller: { } belt } segment)
                belt.Items.TakeNear(segment.Index + 0.5f, BeltReach, _ => { });
        });
    }

    internal void StallBeltItem(BeltActor actor, bool isStalled)
    {
        ChangeBeltItem(actor, item => item.IsStalled = isStalled);
    }

    internal void ChangeBeltItemTo(BeltActor actor, ItemInstance stack)
    {
        ChangeBeltItem(actor, item => item.Stack = stack.Copy());
    }

    internal void FlapFunnel(BlockPos pos, bool isOutward)
    {
        ModifyShown<Logistics.Funnels.FunnelBlockEntity>(pos, funnel => funnel.Push(!isOutward));
    }

    private void ChangeBeltItem(BeltActor actor, Action<BeltItem> change)
    {
        _scene.Run(stage =>
        {
            if (actor.Item == null)
                return;
            change(actor.Item);
            stage.World.Share(actor.Belt);
        });
    }

    private SectionElement ShowIndependentSection(Selection selection, Direction from, int ticks)
    {
        var section = new SectionElement(selection);
        _scene.Add(new ShowSectionStep(section, ticks, from, null));
        return section;
    }

    private static void PutOnBelt(SceneStage stage, BlockPos pos, Direction side, ItemInstance stack)
    {
        if (stage.World.Backstage.GetBlockEntity(pos) is IBeltTarget target)
            target.Receive(new BeltItem(stack.Copy(), stage.World.Backstage.Random), side.GetOpposite());
        if (stage.World.Backstage.GetBlockEntity(pos) is { } entity)
            stage.World.Share(entity);
    }

    private static BlockState TogglePower(BlockState state)
    {
        string power = state.Get("power");
        if (power.Length > 0)
            state = state.With("power", power == "0" ? "15" : "0");
        return state.Cycle("powered").Cycle("lit");
    }
}

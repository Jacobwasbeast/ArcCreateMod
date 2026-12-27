using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using ArcCreate.Schematics.Printing;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Ponder.Levels;

internal sealed class SceneWorld : IDisposable
{
    private const double LowestEntity = -0.5;
    private const int LastCrack = 9;

    private readonly SceneStructure _structure;
    private readonly Dictionary<BlockPos, BlockState> _blocks = new();
    private readonly HashSet<BlockPos> _changed = new();

    internal SceneWorld(Level real, SceneStructure structure)
    {
        _structure = structure;
        Backstage = new SceneLevel(real, this, false);
        Stage = new SceneLevel(real, this, true);
        Particles = new SceneParticles(Stage);
        var listener = new SceneListener(this);
        Backstage.Listeners.Add(listener);
        Stage.Listeners.Add(listener);
        Restore();
    }

    internal SceneLevel Backstage { get; }
    internal SceneLevel Stage { get; }
    internal SceneParticles Particles { get; }
    internal List<Entity> Entities { get; } = new();
    internal Dictionary<BlockPos, int> Cracks { get; } = new();
    internal HashSet<BlockPos> Changed => _changed;
    internal BlockPos Size => _structure.Size;

    public void Dispose()
    {
        Backstage.Forget();
        Stage.Forget();
        Backstage.Dispose();
        Stage.Dispose();
    }

    internal BlockState GetBlock(BlockPos pos)
    {
        return _blocks.TryGetValue(pos, out BlockState state) ? state : Blocks.Air.DefaultBlockState;
    }

    internal BlockState GetFirstBlock(BlockPos pos)
    {
        return _structure.Blocks.TryGetValue(pos, out BlockState state) ? state : Blocks.Air.DefaultBlockState;
    }

    internal void Restore()
    {
        Backstage.Forget();
        Stage.Forget();
        Entities.Clear();
        Cracks.Clear();
        Particles.Clear();
        foreach (BlockPos pos in _blocks.Keys)
            _changed.Add(pos);
        _blocks.Clear();
        foreach ((BlockPos pos, BlockState state) in _structure.Blocks)
        {
            _blocks.Add(pos, state);
            _changed.Add(pos);
        }

        foreach (BlockPos pos in _structure.Blocks.Keys)
        {
            Backstage.Refresh(pos, Blocks.Air);
            Stage.Refresh(pos, Blocks.Air);
        }

        foreach (BlockPos pos in _structure.Blocks.Keys)
            LoadEntity(pos);
        foreach (BlockEntity entity in new List<BlockEntity>(Backstage.Machines.Values))
            if (SceneMachines.Assembles(entity))
                entity.Tick();
        foreach (BlockEntity entity in Backstage.Machines.Values)
            Share(entity);
    }

    internal void Restore(BlockPos pos)
    {
        SetBlock(pos, GetFirstBlock(pos));
        LoadEntity(pos);
        if (Backstage.GetBlockEntity(pos) is { } entity)
            Share(entity);
    }

    internal bool SetBlock(BlockPos pos, BlockState state)
    {
        BlockState before = GetBlock(pos);
        if (before == state)
            return false;
        _blocks[pos] = state;
        Backstage.Refresh(pos, before.GetBlock());
        Stage.Refresh(pos, before.GetBlock());
        if (Backstage.GetBlockEntity(pos) is { } entity)
            Share(entity);
        MarkChanged(pos);
        return true;
    }

    internal void Crack(BlockPos pos)
    {
        int crack = Cracks.TryGetValue(pos, out int before) ? before + 1 : 0;
        if (crack < LastCrack)
        {
            Cracks[pos] = crack;
            return;
        }

        Cracks.Remove(pos);
        Particles.Break(pos, GetBlock(pos));
        SetBlock(pos, Blocks.Air.DefaultBlockState);
    }

    internal void MarkChanged(BlockPos pos) => _changed.Add(pos);

    internal void AddEntity(Entity entity)
    {
        entity.Level = Backstage;
        Entities.Add(entity);
    }

    internal void Share(BlockEntity entity) => Share(entity, entity as IBlockEntityClientSerializable);

    internal void Share(BlockEntity entity, IBlockEntityClientSerializable synced)
    {
        if (Stage.GetBlockEntity(entity.Pos) is not { } shown || shown.GetType() != entity.GetType())
            return;
        if (synced == null)
            shown.Load(entity.Save(new CompoundTag()));
        else
            ((IBlockEntityClientSerializable)shown).FromClientTag(Place(synced.ToClientTag(new CompoundTag()),
                entity.Pos));
    }

    internal void Tick(BlockPos pos)
    {
        if (Backstage.GetBlockEntity(pos) is { } entity && SceneMachines.Performs(entity))
            entity.Tick();
        if (Stage.GetBlockEntity(pos) is { } shown)
            shown.Tick();
    }

    internal void TriggerEvent(BlockPos pos, int kind, int value)
    {
        Backstage.GetBlockEntity(pos)?.TriggerEvent(kind, value);
        Stage.GetBlockEntity(pos)?.TriggerEvent(kind, value);
    }

    internal void TickEntities()
    {
        for (int i = Entities.Count - 1; i >= 0; i--)
        {
            Entity entity = Entities[i];
            entity.XOld = entity.X;
            entity.YOld = entity.Y;
            entity.ZOld = entity.Z;
            entity.YRotO = entity.YRot;
            entity.XRotO = entity.XRot;
            entity.TickCount++;
            if (entity.Y > LowestEntity)
                entity.Tick();
            if (entity.Removed || entity.Y <= LowestEntity)
                Entities.Remove(entity);
        }
    }

    private void LoadEntity(BlockPos pos)
    {
        if (_structure.Data.TryGetValue(pos, out CompoundTag data) && Backstage.GetBlockEntity(pos) is { } entity)
            SchematicPlacer.Load(entity, data, pos);
    }

    private static CompoundTag Place(CompoundTag tag, BlockPos pos)
    {
        tag.PutInt("x", pos.X);
        tag.PutInt("y", pos.Y);
        tag.PutInt("z", pos.Z);
        return tag;
    }
}

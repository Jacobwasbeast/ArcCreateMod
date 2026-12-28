using System.Collections.Generic;
using Arc.Api.BlockEntities;
using ArcCreate.Contraptions.Glue;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Kinetics;
using ArcCreate.Schematics.Printing;
using ArcCreate.Trains.Targets;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Commands;

internal sealed class ClonedArea
{
    private const int QuietUpdate = (int)(UpdateFlag.Clients | UpdateFlag.NoObservers);

    private readonly Level _level;
    private readonly List<ClonedBlock> _blocks = new();
    private readonly List<SuperGlueEntity> _glue = new();

    internal ClonedArea(Level level, BoundingBox area, bool takesBlocks)
    {
        _level = level;
        if (takesBlocks)
            TakeBlocks(area);
        AABB box = AABB.NewTemp(area.X0, area.Y0, area.Z0, area.X1 + 1.0, area.Y1 + 1.0, area.Z1 + 1.0);
        foreach (Entity entity in level.GetEntitiesOfClass(typeof(SuperGlueEntity), box))
            if (!entity.Removed)
                _glue.Add(((SuperGlueEntity)entity).Crop(area));
    }

    internal int PlaceBlocks(BlockPos offset)
    {
        for (int i = _blocks.Count - 1; i >= 0; i--)
            Clear(_blocks[i].Pos + offset);
        int placed = 0;
        foreach (ClonedBlock block in _blocks)
            if (_level.SetBlock(block.Pos + offset, block.State, QuietUpdate, false))
                placed++;
        foreach (ClonedBlock block in _blocks)
            if (block.Data != null && _level.GetBlockEntity(block.Pos + offset) is { } entity)
                Load(entity, block.Data, block.Pos + offset);
        foreach (ClonedBlock block in _blocks)
            _level.BlockUpdated(block.Pos + offset, block.State.GetBlock(), true);
        return placed;
    }

    internal int PlaceGlue(BlockPos offset)
    {
        foreach (SuperGlueEntity glue in _glue)
        {
            glue.SetPos(glue.X + offset.X, glue.Y + offset.Y, glue.Z + offset.Z);
            _level.AddEntity(glue);
        }

        return _glue.Count;
    }

    private void TakeBlocks(BoundingBox area)
    {
        var brittle = new List<ClonedBlock>();
        for (int y = area.Y0; y <= area.Y1; y++)
            for (int z = area.Z0; z <= area.Z1; z++)
                for (int x = area.X0; x <= area.X1; x++)
                {
                    var pos = new BlockPos(x, y, z);
                    BlockState state = _level.GetBlockState(pos);
                    var block = new ClonedBlock(pos, state, _level.GetBlockEntity(pos)?.Save(new CompoundTag()));
                    (BlockMovement.Of(state).IsBrittle(state) ? brittle : _blocks).Add(block);
                }

        _blocks.AddRange(brittle);
    }

    private void Clear(BlockPos pos)
    {
        if (_level.GetBlockEntity(pos) is { } entity)
        {
            if (entity is KineticBlockEntity kinetic)
                kinetic.Disconnect(_level.GetBlockState(pos));
            _level.RemoveBlockEntity(pos);
        }

        _level.SetBlock(pos, Blocks.Air.DefaultBlockState, QuietUpdate, false);
    }

    private static void Load(BlockEntity entity, CompoundTag data, BlockPos pos)
    {
        if (entity is KineticBlockEntity)
            KineticBlockEntity.ForgetRotation(data);
        if (entity is ITrackTargeting)
            TrackTarget.ForgetPoint(data);
        SchematicPlacer.Load(entity, data, pos);
        entity.SetChanged();
        if (entity is IBlockEntityClientSerializable synced)
            synced.Sync();
    }
}

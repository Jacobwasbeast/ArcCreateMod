using System.Collections.Generic;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Kinetics;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions;

internal static class StructureMover
{
    private const int QuietUpdate = (int)(UpdateFlag.Clients | UpdateFlag.Immediate | UpdateFlag.NoObservers);

    internal static void Take(Level level, Contraption contraption)
    {
        contraption.Glue.Take(contraption);
        List<MovedBlock> blocks = SortForRemoval(contraption);
        foreach (MovedBlock block in blocks)
        {
            BlockPos pos = block.Pos + contraption.Origin;
            BlockState state = level.GetBlockState(pos);
            if (contraption.KeepsInWorld(level, pos, state))
                continue;
            if (state.GetBlock() != block.State.GetBlock())
                contraption.Drop(block.Pos);
            if (level.GetBlockEntity(pos) is { } entity)
            {
                if (entity is KineticBlockEntity kinetic)
                    kinetic.Disconnect(state);
                level.RemoveBlockEntity(pos);
            }

            level.SetBlock(pos, Blocks.Air.DefaultBlockState, QuietUpdate, false);
        }

        foreach (MovedBlock block in contraption.Blocks.Values)
            level.BlockUpdated(block.Pos + contraption.Origin, block.State.GetBlock(), true);
        contraption.Parts.Take(level);
    }

    internal static void Place(Level level, Contraption contraption, StructureTransform transform)
    {
        contraption.Storage.Write();
        List<MovedBlock> blocks = SortForRemoval(contraption);
        blocks.Reverse();
        foreach (MovedBlock block in blocks)
            Place(level, contraption, block, transform);
        foreach (MovedBlock block in blocks)
            if (level.GetBlockEntity(transform.Apply(block.Pos)) is IMovedBlockEntity moved)
                moved.OnPlacedByContraption(transform);
        foreach (MovedBlock block in blocks)
            level.BlockUpdated(transform.Apply(block.Pos), block.State.GetBlock(), true);
        contraption.Glue.Place(level, transform);
    }

    private static void Place(Level level, Contraption contraption, MovedBlock block,
        StructureTransform transform)
    {
        BlockPos pos = transform.Apply(block.Pos);
        BlockState state = transform.Apply(block.State);
        if (level.IsOutsideBuildHeight(pos) || contraption.MergesIntoWorld(level, pos, state))
            return;
        BlockState replaced = level.GetBlockState(pos);
        bool drops = WorldRules.IsOn(level, WorldRules.DropsReplacedBlocks);
        if (replaced.GetBlock().IsIndestructible() || transform.IsTilted && state.GetBlock() is DoorBlock ||
            Collision.Exists(level, pos) && !HasCollision(level, pos, state))
        {
            level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(state));
            if (drops)
                state.GetBlock().SpawnResources(level, pos, state, 0);
            contraption.Storage.DropContents(level, block.Pos, pos);
            return;
        }

        level.DestroyBlock(pos, drops);
        level.SetBlock(pos, state, (int)UpdateFlag.All, false);
        if (level.GetBlockEntity(pos) is not { } entity)
            return;
        entity.SetLevel(level);
        if (block.Data != null)
        {
            CompoundTag data = block.Data.Copy();
            data.PutInt("x", pos.X);
            data.PutInt("y", pos.Y);
            data.PutInt("z", pos.Z);
            entity.Load(data);
        }

        if (transform.Axis == DirectionAxis.Y)
            entity.Rotate(Rotation.Values[transform.Quarters]);
        entity.SetChanged();
    }

    private static bool HasCollision(Level level, BlockPos pos, BlockState state)
    {
        var boxes = new List<AABB>();
        state.GetBlock().AddCollisionAABBs(state, level, pos,
            AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1.0, pos.Y + 1.0, pos.Z + 1.0), boxes, null, false);
        return boxes.Count > 0;
    }

    private static List<MovedBlock> SortForRemoval(Contraption contraption)
    {
        var sorted = new List<MovedBlock>(contraption.Blocks.Count);
        foreach (MovedBlock block in contraption.Blocks.Values)
            if (BlockMovement.Of(block.State).IsBrittle(block.State))
                sorted.Add(block);
        foreach (MovedBlock block in contraption.Blocks.Values)
            if (!BlockMovement.Of(block.State).IsBrittle(block.State))
                sorted.Add(block);
        return sorted;
    }
}

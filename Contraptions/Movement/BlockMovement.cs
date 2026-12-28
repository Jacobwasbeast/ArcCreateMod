using System.Collections.Concurrent;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcCreate.Kinetics;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Movement;

public class BlockMovement
{
    private static readonly Tag<Block> s_brittle = TagRegistry.Block(new Identifier(CreateMod.Id, "brittle"));

    private static readonly Tag<Block> s_nonMovable = TagRegistry.Block(new Identifier(CreateMod.Id, "non_movable"));

    private static readonly Tag<Block> s_notRelocatable =
        TagRegistry.Block(new Identifier("c", "relocation_not_supported"));

    private static readonly Tag<Block> s_movableWithoutCollision =
        TagRegistry.Block(new Identifier(CreateMod.Id, "movable_empty_collider"));

    private static readonly ConcurrentDictionary<Block, BlockMovement> s_movements = new();

    public static void Register(Block block, BlockMovement movement) => s_movements[block] = movement;

    public static BlockMovement Of(BlockState state)
    {
        Block block = state.GetBlock();
        if (s_movements.TryGetValue(block, out BlockMovement movement))
            return movement;
        movement = GameBlockMovements.Find(block);
        return s_movements.TryAdd(block, movement) ? movement : s_movements[block];
    }

    public virtual bool IsNecessary(Level level, BlockPos pos, BlockState state)
    {
        if (IsBrittle(state) || s_movableWithoutCollision.Contains(state.GetBlock()))
            return true;
        return Collision.Exists(level, pos) && !state.GetMaterial().IsReplaceable();
    }

    public virtual bool IsAllowed(Level level, BlockPos pos, BlockState state)
    {
        Block block = state.GetBlock();
        if (block.IsIndestructible() || s_notRelocatable.Contains(block) || s_nonMovable.Contains(block) ||
            WorldRules.FindMovement(level, block) == WorldRules.Unmovable)
            return false;
        return block is BaseEntityBlock || block.GetPistonPushReaction(state) != PistonPushReaction.Block;
    }

    public virtual bool AllowsPickup(Level level, BlockState state)
    {
        return WorldRules.FindMovement(level, state.GetBlock()) == WorldRules.Movable;
    }

    public virtual bool IsBrittle(BlockState state) => s_brittle.Contains(state.GetBlock());

    public virtual bool IsAttachedTowards(Level level, BlockPos pos, BlockState state, Direction side) => false;

    public virtual bool IsNotSupportive(BlockState state, Direction side) => IsBrittle(state);

    public virtual bool IsSticky(BlockState state, Direction side) => false;

    public virtual bool HoldsBlockAbove(BlockState state) => false;

    internal bool CanGlue(Level level, BlockPos pos, BlockState state, Direction side)
    {
        return IsAttachedTowards(level, pos, state, side) ||
               IsNecessary(level, pos, state) && !IsNotSupportive(state, side);
    }

    public virtual BlockState Capture(Level level, BlockPos pos, BlockState state) => state;

    public virtual void AddLinked(StructureSearch search, BlockPos pos, BlockState state)
    {
    }

    public virtual BlockState Turn(BlockState state, StructureTransform transform)
    {
        return StateTurner.Turn(state, transform);
    }
}

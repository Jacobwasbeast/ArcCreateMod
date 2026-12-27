using System;
using ArcCreate.Logistics.Vaults;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Stock.Networks;

internal readonly record struct InventoryPlace(int X, int Y, int Z, int Sides)
{
    private const int EverySide = 0b111111;

    internal bool Overlaps(InventoryPlace other)
    {
        return X == other.X && Y == other.Y && Z == other.Z && (Sides & other.Sides) != 0;
    }

    internal static InventoryPlace? Find(Level level, BlockPos pos, Direction side)
    {
        BlockState state = level.GetBlockState(pos);
        BlockEntity entity = level.GetBlockEntity(pos);
        if (entity is VaultBlockEntity vault)
            return vault.Controller is { } controller ? At(controller.Pos, EverySide) : null;
        if (entity is ChestBlockEntity && state.GetBlock() is ChestBlock)
            return At(FindFirstHalf(level, pos, state), EverySide);
        IWorldlyContainer container = state.GetBlock() is IWorldlyContainerHolder holder
            ? holder.GetContainer(state, level, pos)
            : entity as IWorldlyContainer;
        if (container != null)
            return At(pos, FindSides(container, side));
        return entity is IContainer ? At(pos, EverySide) : null;
    }

    private static InventoryPlace At(BlockPos pos, int sides) => new(pos.X, pos.Y, pos.Z, sides);

    private static BlockPos FindFirstHalf(Level level, BlockPos pos, BlockState state)
    {
        if (ChestBlock.GetConnectedDirection(state) is not { } towards || towards.StepX + towards.StepZ > 0)
            return pos;
        BlockPos beside = pos.Relative(towards);
        BlockState other = level.GetBlockState(beside);
        return other.GetBlock() == state.GetBlock() &&
               ChestBlock.GetConnectedDirection(other) == towards.GetOpposite()
            ? beside
            : pos;
    }

    private static int FindSides(IWorldlyContainer container, Direction side)
    {
        int[] slots = container.GetSlotsForFace(side);
        int sides = 0;
        for (int i = 0; i < Direction.Values.Count; i++)
        {
            Direction other = Direction.Values[i];
            if (other == side || container.GetSlotsForFace(other).AsSpan().SequenceEqual(slots))
                sides |= 1 << i;
        }

        return sides;
    }
}

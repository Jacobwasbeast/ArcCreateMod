using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Machines;

internal static class ProcessorShape
{
    private const double Low = 4.0 / 16.0;
    private const double High = 12.0 / 16.0;
    private const double PlayerFloor = 2.0 / 16.0;

    private static readonly AABB s_forPlayers = AABB.NewPermanent(0.0, PlayerFloor, 0.0, 1.0, 1.0, 1.0);

    private static readonly AABB[] s_walls =
    {
        AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 1.0, Low),
        AABB.NewPermanent(0.0, 0.0, High, 1.0, 1.0, 1.0),
        AABB.NewPermanent(0.0, 0.0, Low, Low, 1.0, High),
        AABB.NewPermanent(High, 0.0, Low, 1.0, 1.0, High)
    };

    internal static bool CanStand(Level level, BlockPos pos)
    {
        return level.GetBlockState(pos.Below()).GetBlock() is not BasinBlock;
    }

    internal static void AddTo(Block block, BlockPos pos, AABB entityBox, List<AABB> boxes,
        Entity entity)
    {
        if (entity is Player)
        {
            block.AddCollisionAABB(pos, entityBox, boxes, s_forPlayers);
            return;
        }

        foreach (AABB wall in s_walls)
            block.AddCollisionAABB(pos, entityBox, boxes, wall);
    }
}

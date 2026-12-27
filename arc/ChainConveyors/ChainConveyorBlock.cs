using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.ChainConveyors;

public sealed class ChainConveyorBlock : KineticBlock, IWrenchRemoved
{
    private const double Pixel = 1.0 / 16.0;

    private static readonly AABB[] s_wheel =
    {
        FullBlockShape, Make(-10, 2, 0, 26, 14, 16), Make(0, 2, -10, 16, 14, 26), Make(-5, 2, -5, 21, 14, 21)
    };

    public ChainConveyorBlock() : base(Material.Stone)
    {
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override DirectionAxis GetRotationAxis(BlockState state) => DirectionAxis.Y;

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == DirectionAxis.Y;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateRotation.ChainConveyorType.Instantiate();

    public override bool CanStand(Level level, BlockPos pos, BlockState state)
    {
        for (int x = -1; x <= 1; x++)
        for (int z = -1; z <= 1; z++)
            if (level.GetBlockState(pos.Offset(x, 0, z)).GetBlock() == this)
                return false;
        return true;
    }

    public override void GetOutlineAABBs(BlockState state, Level level, BlockPos pos, List<AABB> boxes)
    {
        foreach (AABB box in s_wheel)
            boxes.Add(box.Move(pos));
    }

    public override bool PlayerWillDestroy(Level level, BlockPos pos, BlockState state, Player player)
    {
        if (!level.IsClientSide && player.Abilities.Instabuild &&
            level.GetBlockEntity(pos) is ChainConveyorBlockEntity conveyor)
            conveyor.KeepsChains = true;
        return base.PlayerWillDestroy(level, pos, state, player);
    }

    public void OnWrenchRemoval(Level level, BlockPos pos, Player player)
    {
        if (level.GetBlockEntity(pos) is not ChainConveyorBlockEntity conveyor)
            return;
        conveyor.KeepsChains = true;
        ChainSupply.Return(player, conveyor.CountChains());
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        var conveyor = level.GetBlockEntity(pos) as ChainConveyorBlockEntity;
        base.OnRemove(level, pos, state);
        if (!level.IsClientSide)
            conveyor?.BreakAll();
    }

    private static AABB Make(int x, int y, int z, int toX, int toY, int toZ)
    {
        return AABB.NewPermanent(x * Pixel, y * Pixel, z * Pixel, toX * Pixel, toY * Pixel, toZ * Pixel);
    }
}

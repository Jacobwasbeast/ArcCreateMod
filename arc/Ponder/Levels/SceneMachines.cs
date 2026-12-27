using ArcCreate.Belts;
using ArcCreate.ChainConveyors;
using ArcCreate.Crafters;
using ArcCreate.Decoration.Displays;
using ArcCreate.Fluids.Drains;
using ArcCreate.Fluids.Hoses;
using ArcCreate.Fluids.Pipes;
using ArcCreate.Fluids.Spouts;
using ArcCreate.Fluids.Tanks;
using ArcCreate.Logistics.Chutes;
using ArcCreate.Logistics.Depots;
using ArcCreate.Logistics.Ejectors;
using ArcCreate.Logistics.Tunnels;
using ArcCreate.Machines;
using ArcCreate.Multiblocks;
using ArcCreate.Packages.Ports;
using ArcCreate.Saws;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Ponder.Levels;

internal static class SceneMachines
{
    internal static bool Performs(BlockEntity entity)
    {
        return entity is BeltBlockEntity or BrassTunnelBlockEntity or DepotBlockEntity or ChuteBlockEntity
            or EjectorBlockEntity or PressBlockEntity or MixerBlockEntity or MillstoneBlockEntity or CrafterBlockEntity
            or SawBlockEntity { CarriesFunnels: true } or TankBlockEntity or IPipe or SpoutBlockEntity
            or ItemDrainBlockEntity or HosePulleyBlockEntity or ChainConveyorBlockEntity
            or FrogportBlockEntity;
    }

    internal static bool Assembles(BlockEntity entity) => entity is MultiblockEntity or BeltBlockEntity
        or DisplayBoardBlockEntity;
}

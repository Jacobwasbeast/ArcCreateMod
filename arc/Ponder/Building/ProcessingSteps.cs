using ArcCreate.Crafters;
using ArcCreate.Logistics.Depots;
using ArcCreate.Logistics.Ejectors;
using ArcCreate.Logistics.Tunnels;
using ArcCreate.Machines;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Building;

internal sealed class ProcessingSteps
{
    private readonly SceneBuilder _scene;

    internal ProcessingSteps(SceneBuilder scene)
    {
        _scene = scene;
    }

    internal void Press(BlockPos pos)
    {
        _scene.World.ModifyBlockEntity<PressBlockEntity>(pos, press => press.Start(PressMode.Belt));
    }

    internal void ThrowPressed(BlockPos pos, ItemInstance item)
    {
        _scene.World.ModifyShown<PressBlockEntity>(pos, press => press.ThrowCrumbs(item));
    }

    internal void WorkBasin(BlockPos machine)
    {
        _scene.World.ModifyBlockEntity<BasinMachineBlockEntity>(machine, worker => worker.Begin());
    }

    internal void EmptyBasin(BlockPos pos)
    {
        _scene.World.ModifyBlockEntity<BasinBlockEntity>(pos, basin => basin.Inventory.ClearContent());
    }

    internal void Mill(BlockPos pos, ItemInstance item)
    {
        _scene.World.ModifyBlockEntity<MillstoneBlockEntity>(pos, mill => mill.Inventory.SetItem(0, item.Copy()));
    }

    internal void ChangeDepotItem(BlockPos pos, ItemInstance item)
    {
        _scene.World.ModifyBlockEntity<BlockEntity>(pos, entity =>
        {
            if (entity is IDepot depot)
                depot.Items.SetStack(item.Copy());
        });
    }

    internal void Eject(BlockPos pos)
    {
        _scene.World.ModifyBlockEntity<EjectorBlockEntity>(pos, ejector => ejector.Trigger());
    }

    internal void SetTunnelFilter(BlockPos pos, Direction side, ItemInstance item)
    {
        _scene.World.ModifyBlockEntity<BrassTunnelBlockEntity>(pos, tunnel => tunnel.FindFilter(side).Set(item));
    }

    internal void SetTunnelMode(BlockPos pos, string mode)
    {
        _scene.World.ModifyBlockEntity<BrassTunnelBlockEntity>(pos,
            tunnel => tunnel.ChangeMode(TunnelMode.Find(mode)));
    }

    internal void FillCrafter(BlockPos pos, ItemInstance item)
    {
        _scene.World.ModifyBlockEntity<CrafterBlockEntity>(pos, crafter => crafter.Fill(item.Copy()));
    }

    internal void ConnectCrafters(BlockPos first, BlockPos second)
    {
        _scene.World.ModifyBlockEntity<CrafterBlockEntity>(first, crafter =>
        {
            if (crafter.Level.GetBlockEntity(second) is CrafterBlockEntity other)
                CrafterInputs.Toggle(crafter, other);
        });
        _scene.World.ModifyBlockEntity<CrafterBlockEntity>(_scene.Select.Everywhere(), _ => { });
    }
}

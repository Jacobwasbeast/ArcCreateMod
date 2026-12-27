using Arc.Api.ScreenHandler;
using ArcCreate.Decoration;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Packages.Ports;

public abstract class PortBlock : BoxedBlock, IEntityBlock, IWorldlyContainerHolder, IWrenchable
{
    private protected PortBlock(Material material, params Property[] properties) : base(material, properties)
    {
        BlockEntity = true;
    }

    public abstract BlockEntity NewBlockEntity(Level level, int data);

    public abstract bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player);

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos) as PortBlockEntity)?.Contents;
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (placer is ServerPlayer { Connection: not null } player)
            PortPackets.AskForTarget(player, pos);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => !player.IsSneaking();

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsOpen;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.IsSneaking() || level.GetBlockEntity(pos) is not PortBlockEntity port)
            return false;
        if (player is ServerPlayer { Connection: not null } server)
            server.OpenHandledScreen(new PortMenuOpening(port));
        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is PortBlockEntity port)
            port.Dismantle();
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is PortBlockEntity port
            ? AbstractContainerMenu.GetRedstoneSignalFromContainer(port.Contents)
            : 0;
    }
}

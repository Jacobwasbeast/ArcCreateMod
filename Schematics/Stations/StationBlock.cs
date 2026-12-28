using ArcCreate.Decoration;
using ArcCreate.Schematics.Blueprints;
using Arc.Api.ScreenHandler;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Schematics.Stations;

public abstract class StationBlock : BoxedBlock, IEntityBlock, ITakesBlueprints
{
    private protected StationBlock(Material material, params Property[] properties) : base(material, properties)
    {
        BlockEntity = true;
    }

    public abstract BlockEntity NewBlockEntity(Level level, int data);

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override bool TestUse() => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player is ServerPlayer server && level.GetBlockEntity(pos) is StationBlockEntity station)
            server.OpenHandledScreen(new StationOpening(station));
        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is StationBlockEntity station)
            Containers.DropContents(level, pos, station.Items);
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }
}

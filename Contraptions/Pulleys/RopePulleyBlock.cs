using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Pulleys;

public sealed class RopePulleyBlock : HorizontalAxisKineticBlock
{
    public RopePulleyBlock() : base(Material.Stone)
    {
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        return CreateContraptions.RopePulleyType.Instantiate();
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.MayBuild() && !player.IsSneaking() && player.GetMainHandItem().IsEmpty();
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!TestUse(level, pos, state, player))
            return false;
        if (!level.IsClientSide && level.GetBlockEntity(pos) is RopePulleyBlockEntity pulley)
            pulley.StartOrStop();
        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is RopePulleyBlockEntity pulley)
            pulley.Disassemble();
        base.OnRemove(level, pos, state);
    }
}

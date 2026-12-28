using ArcCreate.Kinetics;
using ArcCreate.Rails;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions.Mounted;

public sealed class CartAssemblerItem : BlockItem
{
    private const string InvalidKey = "create.block.cart_assembler.invalid";
    private const float SoundRange = 16.0f;

    private readonly CartAssemblerBlock _assembler;

    public CartAssemblerItem(CartAssemblerBlock assembler) : base(assembler)
    {
        _assembler = assembler;
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (!player.MayBuild())
            return InteractionResult.Fail;
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not BaseRailBlock block)
        {
            if (!simulate && level.IsClientSide)
                player.DisplayClientMessage(InvalidKey, true);
            return InteractionResult.Fail;
        }

        RailShape shape = state.GetValue(block.GetShapeProperty());
        if (AssemblerRail.Find(block) is not { } rail ||
            shape != RailShape.NorthSouth && shape != RailShape.EastWest)
            return InteractionResult.Fail;
        if (simulate || level.IsClientSide)
            return InteractionResult.Success;
        bool isBackwards = block is ControllerRailBlock
            ? state.GetValue(ControllerRailBlock.Backwards)
            : AxisMath.IsPositive(player.GetMotionDirection());
        level.SetBlockAndUpdate(pos, _assembler.GetState(rail, shape, isBackwards));
        level.PlaySound(null, pos, SoundEvents.StonePlace, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
        if (!player.Abilities.Instabuild)
            player.GetItemInHand(hand).Shrink(1);
        return InteractionResult.Success;
    }
}

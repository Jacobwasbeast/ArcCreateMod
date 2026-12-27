using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcCreate.Redstone.Controllers;

public sealed class LecternControllerBlock : LecternBlock
{
    private const float SoundRange = 16.0f;

    public LecternControllerBlock()
    {
        RegisterDefaultState(DefaultBlockState.SetValue(HasBook, true));
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateControllers.LecternType.Instantiate();

    public override Item GetResource(BlockState state, Random random, int fortune)
    {
        return Item.ByBlock(Blocks.Lectern);
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(Blocks.Lectern);
    }

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos) => SignalMax;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.IsSneaking())
        {
            if (!level.IsClientSide)
                TakeController(level, pos, state);
            return true;
        }

        if (!LecternControllerBlockEntity.IsInRange(player, pos))
            return false;
        if (!level.IsClientSide && level.GetBlockEntity(pos) is LecternControllerBlockEntity lectern)
            lectern.StartUsing(player);
        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is LecternControllerBlockEntity lectern)
            lectern.DropController(state);
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    internal static InteractionResult UseController(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() is not LinkedControllerItem || !player.Abilities.MayBuild || player.IsSpectator())
            return InteractionResult.Pass;
        BlockPos pos = hit.AsBlockPos;
        BlockState state = level.GetBlockState(pos);
        if (player.IsSneaking())
            return SwapController(level, pos, state, player, hand);
        if (state.GetBlock() != Blocks.Lectern || state.GetValue(HasBook))
            return InteractionResult.Pass;
        if (!level.IsClientSide)
            PutController(level, pos, state, player.Abilities.Instabuild ? held.Copy() : held.Split(1));
        return InteractionResult.Success;
    }

    private static InteractionResult SwapController(Level level, BlockPos pos, BlockState state, Player player,
        InteractionHand hand)
    {
        if (state.GetBlock() is not LecternControllerBlock)
            return InteractionResult.Pass;
        if (!level.IsClientSide && level.GetBlockEntity(pos) is LecternControllerBlockEntity lectern)
            lectern.Swap(player, hand);
        return InteractionResult.Success;
    }

    private static void PutController(Level level, BlockPos pos, BlockState lectern, ItemInstance controller)
    {
        level.SetBlockAndUpdate(pos, CreateControllers.Lectern.DefaultBlockState
            .SetValue(Facing(), lectern.GetValue(Facing())).SetValue(Powered, lectern.GetValue(Powered)));
        if (level.GetBlockEntity(pos) is LecternControllerBlockEntity placed)
            placed.Put(controller);
    }

    private static void TakeController(Level level, BlockPos pos, BlockState state)
    {
        level.PlaySound(null, pos, SoundEvents.ItemframeRemoveItem, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
        level.SetBlockAndUpdate(pos, Blocks.Lectern.DefaultBlockState.SetValue(Facing(), state.GetValue(Facing()))
            .SetValue(Powered, state.GetValue(Powered)));
    }
}

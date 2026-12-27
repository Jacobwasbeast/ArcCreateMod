using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Stats;

namespace ArcCreate.Decoration.Doors;

public sealed class SlidingDoorItem : BlockItem
{
    private const float PlacePitch = 0.8f;
    private const float SoundRange = 16.0f;

    public SlidingDoorItem(SlidingDoorBlock block) : base(block)
    {
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockPos at = level.GetBlockState(pos).GetBlock().MayReplaceWithPlace(level, pos)
            ? pos
            : pos.Relative(direction);
        ItemInstance stack = player.GetItemInHand(hand);
        if (stack.IsEmpty() || !player.MayUseItemAt(at, direction, stack) || !Block.MayPlace(level, at))
            return InteractionResult.Fail;
        if (simulate)
            return InteractionResult.Success;
        Direction facing = player.GetDirection();
        double turnedX = hitX - 0.5;
        double turnedZ = hitZ - 0.5;
        DoorItem.Place(level, at, facing, Block, turnedZ * facing.StepX - turnedX * facing.StepZ > 0.0);
        Close(level, at);
        Close(level, at.Above());
        player.AwardStat(GenericStats.BlocksPlaced(Block), GenericStats.ParamBlocksPlaced(Block.DefaultBlockState, 1));
        SoundType sounds = Block.GetSoundType();
        level.PlaySound(player, at, sounds.PlaceSound, SoundSource.Blocks, (sounds.Volume + 1.0f) * 0.5f,
            sounds.Pitch * PlacePitch, SoundRange);
        stack.Shrink(1);
        return InteractionResult.Success;
    }

    private static void Close(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is SlidingDoorBlock && state.GetValue(DoorBlock.Open))
            level.SetBlock(pos, state.SetValue(DoorBlock.Open, false).SetValue(DoorBlock.Powered, false),
                Block.UpdateClients, false);
    }
}

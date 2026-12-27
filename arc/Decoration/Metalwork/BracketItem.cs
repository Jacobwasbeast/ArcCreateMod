using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Decoration.Metalwork;

internal sealed class BracketItem : BlockItem
{
    private const float PlaceVolume = 0.75f;
    private const float SoundRange = 16.0f;

    private readonly BracketBlock _bracket;

    internal BracketItem(BracketBlock bracket) : base(bracket)
    {
        _bracket = bracket;
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (level.GetBlockEntity(pos) is not IBracketHolder { BracketAxis: not null } holder)
            return InteractionResult.Fail;
        if (simulate || level.IsClientSide)
            return InteractionResult.Success;
        BlockState wanted = _bracket.FindState(holder, direction) ??
                            _bracket.FindState(holder, Direction.FromVec3(player.GetViewVector(1.0f)).GetOpposite());
        BlockState current = holder.Bracket;
        if (wanted == null || wanted == current)
            return InteractionResult.Success;
        level.PlaySound(null, pos, _bracket.GetSoundType().PlaceSound, SoundSource.Blocks, PlaceVolume, 1.0f,
            SoundRange);
        holder.Bracket = wanted;
        if (player.Abilities.Instabuild)
            return InteractionResult.Success;
        player.GetItemInHand(hand).Shrink(1);
        if (current != null)
            player.Inventory.PlaceItemBackInInventory(level, new ItemInstance(current.GetBlock()));
        return InteractionResult.Success;
    }
}

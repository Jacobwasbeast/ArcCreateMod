using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Brackets;

public sealed class BracketItem : BlockItem
{
    private const float Volume = 0.75f;
    private const float SoundRange = 16.0f;
    private readonly BracketBlock _bracket;

    public BracketItem(BracketBlock bracket) : base(bracket)
    {
        _bracket = bracket;
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BracketSlot slot = BracketSlot.Find(level, pos);
        if (slot == null || !player.Abilities.MayBuild)
            return InteractionResult.Fail;
        BlockState carrier = level.GetBlockState(pos);
        BlockState fitting = _bracket.FindFitting(carrier, direction) ??
                             _bracket.FindFitting(carrier, LookOrder.Find(player)[0].GetOpposite());
        if (fitting == null || fitting == slot.State)
            return simulate ? InteractionResult.Fail : InteractionResult.Success;
        if (simulate || level.IsClientSide)
            return InteractionResult.Success;
        BlockState before = slot.State;
        level.PlaySound(null, pos, _bracket.GetSoundType().PlaceSound, SoundSource.Blocks, Volume, 1.0f, SoundRange);
        slot.Put(level, pos, fitting);
        if (player.Abilities.Instabuild)
            return InteractionResult.Success;
        player.GetItemInHand(hand).Shrink(1);
        if (before != null)
            player.Inventory.PlaceItemBackInInventory(level, new ItemInstance(before.GetBlock()));
        return InteractionResult.Success;
    }

    public override bool MayPlace(Level level, BlockPos pos, Direction direction, Player player, ItemInstance item)
    {
        return BracketSlot.Find(level, pos) != null;
    }
}

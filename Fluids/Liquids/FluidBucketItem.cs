using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Fluids.Liquids;

public sealed class FluidBucketItem : Item
{
    private const float SoundRange = 16.0f;

    private readonly ThickFluidBlock _fluid;

    public FluidBucketItem(ThickFluidBlock fluid)
    {
        _fluid = fluid;
        SetMaxStackSize(1);
        SetCraftingRemainingItem(Items.Bucket);
    }

    public override bool TestUse(Level level, Player player, InteractionHand hand)
    {
        return FindPlace(level, player, hand) != null;
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (FindPlace(level, player, hand) is not { } place)
            return new InteractionResultHolder(InteractionResult.Pass, held);
        if (!level.IsClientSide)
            Pour(level, place);
        return new InteractionResultHolder(InteractionResult.Success,
            player.Abilities.Instabuild ? held : new ItemInstance(Items.Bucket));
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData)
    {
        return TestUse(tooltipData.Level, tooltipData.Player, InteractionHand.MainHand)
            ? StringId.TooltipsEmpty
            : null;
    }

    internal bool TryPour(Level level, BlockPos pos)
    {
        if (!_fluid.CanPourInto(level, pos))
            return false;
        Pour(level, pos);
        return true;
    }

    private void Pour(Level level, BlockPos pos)
    {
        _fluid.Pour(level, pos);
        level.PlaySound(null, pos, SoundEvents.BucketEmpty, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
    }

    private BlockPos? FindPlace(Level level, Player player, InteractionHand hand)
    {
        HitResult hit = GetPlayerPOVHitResult(level, player, false);
        if (hit is not { Type: HitResultType.Block })
            return null;
        BlockPos pos = hit.AsBlockPos;
        BlockPos place = _fluid.CanPourInto(level, pos) ? pos : pos.Relative(hit.Direction);
        return place.Y >= 0 && place.Y < level.GetMaxBuildHeight() && _fluid.CanPourInto(level, place) &&
               level.MayInteract(player, place, _fluid) &&
               player.MayUseItemAt(place, hit.Direction, player.GetItemInHand(hand))
            ? place
            : null;
    }
}

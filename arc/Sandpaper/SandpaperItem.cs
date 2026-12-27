using System.Collections.Generic;
using ArcCreate.Processing;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Sandpaper;

public sealed class SandpaperItem : Item
{
    private const string PolishingTag = "Polishing";
    private const int Uses = 8;
    private const int PolishTime = 32;
    private const double GrabRange = 1.0;
    private const double Reach = 3.0;

    public SandpaperItem()
    {
        SetMaxStackSize(1);
        SetMaxDamage(Uses);
    }

    internal static bool IsPolishing(ItemInstance stack) => stack.GetTagElement(PolishingTag) != null;

    internal static ItemInstance GetPolished(ItemInstance stack)
    {
        return stack.GetTagElement(PolishingTag) is CompoundTag tag ? new ItemInstance(tag) : ItemInstance.Empty;
    }

    public override bool TestUse(Level level, Player player, InteractionHand hand)
    {
        return IsPolishing(player.GetItemInHand(hand)) || CanPolish(player.GetItemInHand(GetOther(hand))) ||
               FindDropped(level, player) != null;
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance paper = player.GetItemInHand(hand);
        if (!IsPolishing(paper) && !TakeUp(level, player, paper, GetOther(hand)))
            return new InteractionResultHolder(InteractionResult.Fail, paper);
        player.StartUsingItem(hand);
        return new InteractionResultHolder(InteractionResult.Success, paper);
    }

    public override ItemInstance FinishUsingItem(ItemInstance itemInstance, Level level, LivingEntity entity)
    {
        if (level.IsClientSide || entity is not Player player || !IsPolishing(itemInstance))
            return itemInstance;
        ItemInstance polished = GetPolished(itemInstance);
        itemInstance.RemoveTagElement(PolishingTag);
        var results = new List<ItemInstance>();
        if (ProcessingRecipes.Polishing.Find(polished) is { } recipe)
            recipe.Apply(1, level.Random, results);
        else
            results.Add(polished);
        foreach (ItemInstance result in results)
            player.Inventory.PlaceItemBackInInventory(level, result);
        itemInstance.HurtAndBreak(1, player);
        return itemInstance;
    }

    public override void ReleaseUsing(ItemInstance itemInstance, Level level, LivingEntity entity, int timeLeft)
    {
        if (entity is not Player player || !IsPolishing(itemInstance))
            return;
        ItemInstance polished = GetPolished(itemInstance);
        itemInstance.RemoveTagElement(PolishingTag);
        player.Inventory.PlaceItemBackInInventory(level, polished);
    }

    public override int GetUseDuration(ItemInstance itemInstance) => PolishTime;

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Eat;

    public override SoundEvent GetEatingSound() => CreateMod.SandingSound;

    public override int GetEnchantmentValue() => 1;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData)
    {
        return CanPolish(tooltipData.Player.GetOffhandItem()) ? StringId.TooltipsUse : null;
    }

    private static InteractionHand GetOther(InteractionHand hand)
    {
        return hand == InteractionHand.MainHand ? InteractionHand.OffHand : InteractionHand.MainHand;
    }

    private static bool CanPolish(ItemInstance stack) => ProcessingRecipes.Polishing.Find(stack) != null;

    private bool TakeUp(Level level, Player player, ItemInstance paper, InteractionHand other)
    {
        ItemInstance held = player.GetItemInHand(other);
        if (CanPolish(held))
        {
            paper.AddTagElement(PolishingTag, held.Split(1).Save(new CompoundTag()));
            player.SetItemInHand(other, held.IsEmpty() ? ItemInstance.Empty : held);
            return true;
        }

        if (FindDropped(level, player) is not { } dropped)
            return false;
        TakeUp(level, paper, dropped);
        return true;
    }

    internal bool PolishDropped(Level level, Player player, ItemInstance paper, Vec3 at)
    {
        if (FindDropped(level, player, at) is not { } dropped)
            return false;
        TakeUp(level, paper, dropped);
        return true;
    }

    private static void TakeUp(Level level, ItemInstance paper, ItemEntity dropped)
    {
        ItemInstance rest = dropped.GetItem().Copy();
        paper.AddTagElement(PolishingTag, rest.Split(1).Save(new CompoundTag()));
        if (level.IsClientSide)
            return;
        if (rest.IsEmpty())
            dropped.Remove();
        else
            dropped.SetItem(rest);
    }

    private ItemEntity FindDropped(Level level, Player player)
    {
        return GetPlayerPOVHitResult(level, player, false) is { } hit ? FindDropped(level, player, hit.Location) : null;
    }

    private static ItemEntity FindDropped(Level level, Player player, Vec3 at)
    {
        AABB area = AABB.NewTemp(at.X - GrabRange, at.Y - GrabRange, at.Z - GrabRange, at.X + GrabRange,
            at.Y + GrabRange, at.Z + GrabRange);
        foreach (Entity entity in level.GetEntitiesOfClass(typeof(ItemEntity), area))
            if (entity is ItemEntity { Removed: false } dropped && dropped.DistanceToSqr(player) <= Reach * Reach &&
                CanPolish(dropped.GetItem()))
                return dropped;
        return null;
    }
}

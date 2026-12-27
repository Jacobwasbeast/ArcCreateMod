using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Processing;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcCreate.Fluids;

internal static class HeldFluid
{
    private const float SoundRange = 16.0f;

    internal static bool IsContainer(Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        return !held.IsEmpty() && (new ItemContainer(held).HasRoom() ||
                                   EmptiedItem.Of(held) != null);
    }

    internal static FluidVariant Pour(Player player, InteractionHand hand, IStorage<FluidVariant> target,
        bool keepsItem)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (EmptiedItem.Of(held) is not { } emptied)
            return FluidVariant.Blank;
        using Transaction transaction = Transaction.OpenOuter();
        if (target.Insert(emptied.Fluid, emptied.Amount, transaction) != emptied.Amount)
            return FluidVariant.Blank;
        transaction.Commit();
        PlaySound(player, emptied.Fluid, SoundEvents.BucketEmpty, SoundEvents.BucketEmptyLava);
        if (!keepsItem)
            Swap(player, hand, held, emptied.Rest);
        return emptied.Fluid;
    }

    internal static FluidVariant Draw(Player player, InteractionHand hand, IStorage<FluidVariant> source,
        bool keepsItem)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.IsEmpty())
            return FluidVariant.Blank;
        foreach (FluidVariant fluid in FindFluids(source))
        {
            var container = new ItemContainer(held);
            long amount = container.Fill(fluid);
            using Transaction transaction = Transaction.OpenOuter();
            if (amount == 0 || source.Extract(fluid, amount, transaction) != amount)
                continue;
            transaction.Commit();
            PlaySound(player, fluid, SoundEvents.BucketFill, SoundEvents.BucketFillLava);
            if (!keepsItem)
                Swap(player, hand, held, container.Item);
            return fluid;
        }

        return FluidVariant.Blank;
    }

    internal static void Fill(Player player, InteractionHand hand, FluidVariant fluid, bool keepsItem)
    {
        ItemInstance held = player.GetItemInHand(hand);
        var container = new ItemContainer(held);
        if (container.Fill(fluid) == 0)
            return;
        PlaySound(player, fluid, SoundEvents.BucketFill, SoundEvents.BucketFillLava);
        if (!keepsItem)
            Swap(player, hand, held, container.Item);
    }

    private static List<FluidVariant> FindFluids(IStorage<FluidVariant> source)
    {
        using Transaction transaction = Transaction.OpenOuter();
        var views = new List<IStorageView<FluidVariant>>();
        source.GetViews(transaction, views);
        var fluids = new List<FluidVariant>(views.Count);
        foreach (IStorageView<FluidVariant> view in views)
            fluids.Add(view.Resource);
        return fluids;
    }

    private static void Swap(Player player, InteractionHand hand, ItemInstance held, ItemInstance made)
    {
        held.Shrink(1);
        if (held.IsEmpty())
            player.SetItemInHand(hand, made);
        else if (!made.IsEmpty())
            player.Inventory.PlaceItemBackInInventory(player.Level, made);
    }

    private static void PlaySound(Player player, FluidVariant fluid, SoundEvent sound, SoundEvent hotSound)
    {
        player.Level.PlaySound(null, new BlockPos(player), fluid.Fluid.Material == Material.Lava ? hotSound : sound,
            SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
    }
}

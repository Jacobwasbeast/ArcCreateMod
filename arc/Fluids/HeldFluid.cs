using Arc.Api.Transfer;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Fluids;

internal static class HeldFluid
{
    private const float SoundRange = 16.0f;

    internal static bool IsContainer(Player player, InteractionHand hand)
    {
        if (player.GetItemInHand(hand).IsEmpty())
            return false;
        using Transaction transaction = Transaction.OpenOuter();
        return Find(player, hand, transaction) != null;
    }

    internal static FluidVariant Pour(Player player, InteractionHand hand, IStorage<FluidVariant> target,
        bool keepsItem)
    {
        using Transaction transaction = Transaction.OpenOuter();
        if (Find(player, hand, transaction) is not { } held)
            return FluidVariant.Blank;
        (FluidVariant fluid, long amount) = Move(held, target, transaction);
        if (amount == 0)
            return FluidVariant.Blank;
        PlaySound(player, fluid, SoundEvents.BucketEmpty, SoundEvents.BucketEmptyLava);
        if (keepsItem)
        {
            transaction.Abort();
            using Transaction added = Transaction.OpenOuter();
            target.Insert(fluid, amount, added);
            added.Commit();
        }
        else
            transaction.Commit();

        return fluid;
    }

    internal static FluidVariant Draw(Player player, InteractionHand hand, IStorage<FluidVariant> source,
        bool keepsItem)
    {
        using Transaction transaction = Transaction.OpenOuter();
        if (Find(player, hand, transaction) is not { } held)
            return FluidVariant.Blank;
        (FluidVariant fluid, long amount) = Move(source, held, transaction);
        if (amount == 0)
            return FluidVariant.Blank;
        PlaySound(player, fluid, SoundEvents.BucketFill, SoundEvents.BucketFillLava);
        if (keepsItem)
        {
            transaction.Abort();
            using Transaction taken = Transaction.OpenOuter();
            source.Extract(fluid, amount, taken);
            taken.Commit();
        }
        else
            transaction.Commit();

        return fluid;
    }

    private static IStorage<FluidVariant> Find(Player player, InteractionHand hand, Transaction transaction)
    {
        return ContainerItemContext.OfPlayerHand(player, hand).Find(FluidStorage.Item, transaction);
    }

    private static (FluidVariant Fluid, long Amount) Move(IStorage<FluidVariant> source, IStorage<FluidVariant> target,
        Transaction transaction)
    {
        FluidVariant moved = FluidVariant.Blank;
        long amount = Storage.Move(source, target, FluidConstants.Bucket, transaction, fluid =>
        {
            if (moved.IsBlank)
                moved = fluid;
            return moved.Equals(fluid);
        });
        return (moved, amount);
    }

    private static void PlaySound(Player player, FluidVariant fluid, SoundEvent sound, SoundEvent hotSound)
    {
        player.Level.PlaySound(null, new BlockPos(player), fluid.Fluid.Material == Material.Lava ? hotSound : sound,
            SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
    }
}

using System.Collections.Generic;
using Arc.Api.Transfer;
using ConsolesForever.Items;

namespace ArcCreate.Fluids.Potions;

internal sealed class PotionBottleStorage : IStorage<FluidVariant>
{
    private readonly ContainerItemContext _context;

    internal PotionBottleStorage(ContainerItemContext context)
    {
        _context = context;
    }

    public long Insert(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        ItemInstance held = _context.GetStack(transaction);
        if (held.GetItem() != Items.GlassBottle || maxAmount < PotionFluid.BottleAmount ||
            !PotionFluid.CanBottle(resource))
            return 0;
        return Swap(held, PotionFluid.Bottle(resource), transaction);
    }

    public long Extract(FluidVariant resource, long maxAmount, Transaction transaction)
    {
        ItemInstance held = _context.GetStack(transaction);
        if (held.IsEmpty() || held.GetItem() == Items.GlassBottle || maxAmount < PotionFluid.BottleAmount ||
            !PotionFluid.Of(held).Equals(resource))
            return 0;
        return Swap(held, new ItemInstance(Items.GlassBottle), transaction);
    }

    public void GetViews(Transaction transaction, List<IStorageView<FluidVariant>> views)
    {
        ItemInstance held = _context.GetStack(transaction);
        if (!held.IsEmpty() && held.GetItem() != Items.GlassBottle)
            views.Add(new PotionBottleView(this, PotionFluid.Of(held)));
    }

    private long Swap(ItemInstance held, ItemInstance made, Transaction transaction)
    {
        return _context.Exchange(ItemVariant.Of(held), ItemVariant.Of(made), 1, transaction) * PotionFluid.BottleAmount;
    }
}

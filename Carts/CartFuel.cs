using ArcCreate.Contraptions.Geometry;
using ArcCreate.Logistics;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Items;

namespace ArcCreate.Carts;

internal static class CartFuel
{
    private const int LowFuel = 5;
    private const int FuelPerItem = 3600;

    internal static void Drive(Minecart moved, ICombinedStorage storage)
    {
        if (moved is not MinecartFurnace cart)
            return;
        if (cart.Fuel > 1 && CartHeading.FindRail(cart) != null)
        {
            Vector3d motion = new Vector3d(cart.Xd, cart.Yd, cart.Zd).Normalize();
            cart.Xd = motion.X;
            cart.Yd = motion.Y;
            cart.Zd = motion.Z;
        }

        if (cart.Fuel < LowFuel && !ItemStorages.Take(storage, 1, true, IsFuel).IsEmpty())
            cart.Fuel += FuelPerItem;
    }

    private static bool IsFuel(ItemInstance stack)
    {
        return stack.GetItem() == Items.Coal || stack.GetItem() == Items.Charcoal;
    }
}

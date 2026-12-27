using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;

namespace ArcCreate.Burners;

internal static class BurnerFuels
{
    private const int SpecialTicks = 3200;
    private const int RegularTicks = 1600;

    private static readonly Tag<Item> s_special = Fuel("special");
    private static readonly Tag<Item> s_regular = Fuel("regular");

    internal static BurnerFuel Find(ItemInstance stack, out int ticks)
    {
        if (s_special.Contains(stack.GetItem()))
        {
            ticks = SpecialTicks;
            return BurnerFuel.Special;
        }

        ticks = FurnaceBlockEntity.GetBurnDuration(stack);
        if (ticks > 0)
            return BurnerFuel.Normal;
        ticks = RegularTicks;
        return s_regular.Contains(stack.GetItem()) ? BurnerFuel.Normal : BurnerFuel.None;
    }

    private static Tag<Item> Fuel(string name)
    {
        return TagRegistry.Item(new Identifier(CreateMod.Id, "blaze_burner_fuel/" + name));
    }
}

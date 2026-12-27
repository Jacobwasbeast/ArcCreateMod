using System.Collections.Generic;
using Arc.Api.Transfer;
using ConsolesForever.Blocks;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Items;
using ConsolesForever.Items.Brewing;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Potions;

internal static class PotionFluid
{
    internal const long BottleAmount = FluidConstants.Bucket / 4;

    private const string BottleTag = "Bottle";
    private const string Splash = "splash";
    private const string Lingering = "lingering";

    private static readonly string[] s_contents =
        { PotionUtils.TagPotion, PotionUtils.TagCustomPotionEffects, PotionUtils.TagCustomPotionColor };

    internal static PotionFluidBlock Block { get; private set; }

    internal static void Register(PotionFluidBlock block)
    {
        Block = block;
        FluidStorage.Item.RegisterForItems((stack, context) => new PotionBottleStorage(context), Items.GlassBottle,
            Items.Potion, Items.SplashPotion, Items.LingeringPotion);
    }

    internal static FluidVariant Of(Potion potion, Item bottle)
    {
        return Of(PotionUtils.SetPotion(new ItemInstance(bottle), potion));
    }

    internal static FluidVariant Of(ItemInstance bottle)
    {
        string kind = KindOf(bottle.GetItem());
        CompoundTag tag = bottle.Tag;
        var data = new CompoundTag();
        if (tag != null)
            foreach (string name in s_contents)
                if (tag.Get(name) is { } value)
                    data.Put(name, value.Copy());
        if (kind == null && PotionUtils.GetPotion(bottle) == ConsolesForever.Items.Brewing.Potions.Water &&
            !data.Contains(PotionUtils.TagCustomPotionEffects))
            return FluidVariant.Of(Blocks.Water);
        if (kind != null)
            data.PutString(BottleTag, kind);
        return FluidVariant.Of(Block, data);
    }

    internal static bool CanBottle(FluidVariant fluid) => fluid.Fluid == Block || IsPlainWater(fluid);

    internal static ItemInstance Bottle(FluidVariant fluid)
    {
        if (IsPlainWater(fluid))
            return PotionUtils.SetPotion(new ItemInstance(Items.Potion), ConsolesForever.Items.Brewing.Potions.Water);
        CompoundTag data = fluid.Tag ?? new CompoundTag();
        Item bottle = data.GetString(BottleTag) switch
        {
            Splash => Items.SplashPotion,
            Lingering => Items.LingeringPotion,
            _ => Items.Potion
        };
        data.Remove(BottleTag);
        var made = new ItemInstance(bottle);
        made.SetTag(data);
        return made;
    }

    internal static List<MobEffectInstance> GetEffects(FluidVariant fluid) => PotionUtils.GetAllEffects(fluid.Tag);

    private static bool IsPlainWater(FluidVariant fluid) => fluid.Fluid == Blocks.Water && fluid.Tag == null;

    private static string KindOf(Item bottle)
    {
        return bottle == Items.SplashPotion ? Splash : bottle == Items.LingeringPotion ? Lingering : null;
    }
}

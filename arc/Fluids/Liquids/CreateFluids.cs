using System;
using Arc.Api.Event.Player;
using Arc.Api.ObjectBuilder;
using Arc.Api.Transfer;
using ArcCreate.Decoration.Palettes;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Items;

namespace ArcCreate.Fluids.Liquids;

internal static class CreateFluids
{
    private const float Strength = 100.0f;

    internal static LiquidBlock[] All { get; private set; }

    internal static void Register()
    {
        LiquidBlock milk = AddFluid("milk", new StoredFluidBlock(MaterialColor.Snow));
        All = new[]
        {
            AddPourable("honey", MaterialColor.TerracottaYellow, () => CreatePalettes.Limestone),
            AddPourable("chocolate", MaterialColor.TerracottaBrown, () => CreatePalettes.Scoria),
            AddFluid("tea", new StoredFluidBlock(MaterialColor.TerracottaOrange)), milk
        };
        AddBucket(Items.MilkBucket, milk);
        UseItemCallback.Event.Register(FluidScooping.Use);
    }

    private static ThickFluidBlock AddPourable(string name, MaterialColor color, Func<Block> lavaStone)
    {
        ThickFluidBlock fluid = AddFluid(name, new ThickFluidBlock(color, lavaStone));
        Item bucket = CreateRegistry.AddItem(name + "_bucket", new FluidBucketItem(fluid));
        AddBucket(bucket, fluid);
        DispenserBlock.DispenserRegistry.Add(bucket, new FluidBucketDispenseBehavior());
        return fluid;
    }

    private static T AddFluid<T>(string name, T fluid) where T : LiquidBlock
    {
        return CreateRegistry.AddBlock(name, fluid, ArcBlockSettings.Of(fluid.Material).Strength(Strength).NonOpaque());
    }

    private static void AddBucket(Item bucket, LiquidBlock fluid)
    {
        FluidStorage.RegisterContainer(ItemVariant.Of(Items.Bucket), ItemVariant.Of(bucket), FluidVariant.Of(fluid),
            FluidConstants.Bucket);
    }
}

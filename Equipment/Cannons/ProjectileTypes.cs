using System.Collections.Generic;
using ArcCreate.Equipment.Cannons.Hits;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Items;
using GameItems = ConsolesForever.Items.Items;

namespace ArcCreate.Equipment.Cannons;

internal static class ProjectileTypes
{
    private const float TipAngle = 140.0f;

    private static readonly Dictionary<Item, ProjectileType> s_types = new();

    internal static ProjectileType Fallback { get; } = new() { Damage = 0 };

    internal static void Add(ProjectileType type, params Item[] items)
    {
        foreach (Item item in items)
            s_types[item] = type;
    }

    internal static ProjectileType Find(ItemInstance stack)
    {
        return !stack.IsEmpty() && s_types.TryGetValue(stack.GetItem(), out ProjectileType type) ? type : null;
    }

    internal static void Register()
    {
        AddVegetables();
        AddFruit();
        AddBlocks();
        AddSticky();
        Add(new ProjectileType
        {
            Damage = 3, ReloadTicks = 40, Knockback = 0.2f, Velocity = 0.8f,
            Flight = new ProjectileFlight(TipAngle, 1.0f), Dropped = GameItems.Bowl, OnHit = new StewHit()
        }, GameItems.SuspiciousStew);
    }

    private static void AddVegetables()
    {
        Add(new ProjectileType
        {
            Damage = 5, ReloadTicks = 15, Velocity = 1.25f, Knockback = 1.5f,
            OnBlock = new PlantHit(() => Blocks.Potatoes)
        }, GameItems.Potato);
        Add(new ProjectileType
        {
            Damage = 5, ReloadTicks = 15, Velocity = 1.25f, Knockback = 0.5f, BeforeHit = new FireHit(3)
        }, GameItems.BakedPotato);
        Add(new ProjectileType
        {
            Damage = 5, ReloadTicks = 15, Velocity = 1.25f, Knockback = 0.05f,
            OnHit = new EffectHit(() => MobEffects.Poison, 1, 160, true)
        }, GameItems.PoisonousPotato);
        Add(new ProjectileType
        {
            Damage = 4, ReloadTicks = 12, Velocity = 1.45f, Knockback = 0.3f, SoundPitch = 1.5f,
            Flight = new ProjectileFlight(TipAngle, 1.0f), OnBlock = new PlantHit(() => Blocks.Carrots)
        }, GameItems.Carrot);
        Add(new ProjectileType
        {
            Damage = 12, ReloadTicks = 15, Velocity = 1.45f, Knockback = 0.5f, SoundPitch = 1.5f,
            Flight = new ProjectileFlight(TipAngle, 2.0f)
        }, GameItems.GoldenCarrot);
        Add(new ProjectileType
        {
            Damage = 2, ReloadTicks = 5, Velocity = 1.6f, Knockback = 0.1f, SoundPitch = 1.6f,
            Flight = new ProjectileFlight(TipAngle, 2.0f)
        }, GameItems.Beetroot);
    }

    private static void AddFruit()
    {
        Add(new ProjectileType
        {
            Damage = 3, Knockback = 0.1f, Velocity = 1.05f, Split = 3, SoundPitch = 1.25f
        }, GameItems.SweetBerries);
        Add(new ProjectileType
        {
            Damage = 4, Knockback = 0.2f, Velocity = 1.05f, Split = 3, SoundPitch = 1.25f
        }, Named("chocolate_glazed_berries"));
        Add(new ProjectileType
        {
            Damage = 3, ReloadTicks = 15, Velocity = 1.2f, Knockback = 0.05f, OnHit = new TeleportHit(20)
        }, GameItems.ChorusFruit);
        Add(new ProjectileType { Damage = 5, Velocity = 1.45f, Knockback = 0.5f, SoundPitch = 1.1f },
            GameItems.Apple);
        Add(new ProjectileType
        {
            Damage = 6, ReloadTicks = 15, Velocity = 1.35f, Knockback = 0.1f, SoundPitch = 1.1f,
            OnHit = new EffectHit(() => MobEffects.MovementSlowdown, 2, 160, true)
        }, Named("honeyed_apple"));
        Add(new ProjectileType
        {
            Damage = 1, ReloadTicks = 100, Velocity = 1.45f, Knockback = 0.05f, SoundPitch = 1.1f,
            OnHit = new CureHit()
        }, GameItems.GoldenApple);
        Add(new ProjectileType
        {
            Damage = 1, ReloadTicks = 100, Velocity = 1.45f, Knockback = 0.05f, SoundPitch = 1.1f,
            OnHit = new FoodHit()
        }, GameItems.EnchantedGoldenApple);
        Add(new ProjectileType
        {
            Damage = 3, ReloadTicks = 8, Knockback = 0.1f, Velocity = 1.45f, SoundPitch = 1.5f
        }, GameItems.Melon);
        Add(new ProjectileType
        {
            Damage = 5, ReloadTicks = 8, Knockback = 0.1f, Velocity = 1.45f, SoundPitch = 1.5f,
            OnHit = new EffectHit(() => MobEffects.Glowing, 1, 100, true)
        }, GameItems.SpeckledMelon);
    }

    private static void AddBlocks()
    {
        Add(new ProjectileType
        {
            Damage = 8, ReloadTicks = 20, Knockback = 2.0f, Velocity = 0.95f, SoundPitch = 0.9f,
            OnBlock = new PlaceHit(() => Blocks.Melon)
        }, Item.ByBlock(Blocks.Melon));
        Add(new ProjectileType
        {
            Damage = 6, ReloadTicks = 15, Knockback = 2.0f, Velocity = 0.95f, SoundPitch = 0.9f,
            OnBlock = new PlaceHit(() => Blocks.Pumpkin)
        }, Item.ByBlock(Blocks.Pumpkin));
    }

    private static void AddSticky()
    {
        Add(new ProjectileType
        {
            Damage = 7, ReloadTicks = 15, Knockback = 0.05f, Velocity = 1.1f, SoundPitch = 1.1f, IsSticky = true
        }, GameItems.PumpkinPie);
        Add(new ProjectileType { Damage = 8, ReloadTicks = 15, Knockback = 0.1f, Velocity = 1.1f, IsSticky = true },
            GameItems.Cake);
        Add(new ProjectileType
        {
            Damage = 15, ReloadTicks = 20, Knockback = 0.3f, Velocity = 1.1f, IsSticky = true,
            BeforeHit = new FireHit(12)
        }, Named("blaze_cake"));
        Add(new ProjectileType
        {
            Damage = 4, Knockback = 0.6f, Velocity = 1.3f, SoundPitch = 1.3f, IsSticky = true,
            Flight = new ProjectileFlight(TipAngle, 1.0f)
        }, GameItems.Cod, GameItems.CookedCod, GameItems.Salmon, GameItems.CookedSalmon, GameItems.TropicalFish);
        Add(new ProjectileType
        {
            Damage = 4, Knockback = 0.4f, Velocity = 1.1f, SoundPitch = 1.1f, IsSticky = true,
            Flight = new ProjectileFlight(TipAngle, 1.0f), OnHit = new FoodHit()
        }, GameItems.Pufferfish);
    }

    private static Item Named(string name) => Item.ItemRegistry.Get(new ResourceLocation(CreateMod.Id, name));
}

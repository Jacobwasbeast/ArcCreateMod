using Arc.Api.Enchanting;
using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Sounds;

namespace ArcCreate.Equipment.Cannons;

internal static class CreateCannons
{
    internal const float ProjectileSize = 0.25f;
    private const int TrackChunks = 4;
    private const int UpdateRate = 20;

    internal static Item Cannon { get; private set; }
    internal static Enchantment Recovery { get; private set; }
    internal static SoundEvent ShotSound { get; private set; }
    internal static EntityType<PotatoProjectileEntity> ProjectileEntity { get; private set; }

    internal static void Register()
    {
        ShotSound = CreateRegistry.AddSound("fwoomp");
        Recovery = Registry.Register(Registry.Enchantments, CreateMod.Id + ":potato_recovery",
            new RecoveryEnchantment());
        Cannon = CreateRegistry.AddItem("potato_cannon", new PotatoCannonItem());
        ProjectileEntity = Registry.Register(Registry.EntityTypes, CreateMod.Id + ":potato_projectile",
            ArcEntityTypeBuilder.Create<PotatoProjectileEntity>(SpawnGroup.Misc,
                    (type, level) => new PotatoProjectileEntity(level))
                .Dimensions(EntityDimensions.Fixed(ProjectileSize, ProjectileSize)).TrackRangeChunks(TrackChunks)
                .TrackedUpdateRate(UpdateRate).ForceTrackedVelocityUpdates(true).Build());
        PotatoProjectileEntity.DefineData();
        ProjectileTypes.Register();
        EnchantmentEvents.AllowEnchanting.Register((enchantment, stack, context) =>
            stack.GetItem() == Cannon && IsFitting(enchantment) ? TriState.True : TriState.Default);
    }

    private static bool IsFitting(Enchantment enchantment)
    {
        return enchantment == Enchantments.PowerArrows || enchantment == Enchantments.PunchArrows ||
               enchantment == Enchantments.FlamingArrows || enchantment == Enchantments.MobLooting;
    }
}

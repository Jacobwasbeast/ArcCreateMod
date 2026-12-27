using Arc.Api.BlockEntities;
using Arc.Api.Entity;
using Arc.Api.Event.Lifecycle;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using Arc.Api.Tool;
using ArcCreate.Packages.Packagers;
using ConsolesForever.Blocks;
using ConsolesForever.Entities;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcCreate.Packages;

internal static class CreatePackages
{
    private const int TrackRange = 160;
    private const int UpdateRate = 3;
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;

    internal static EntityType<PackageEntity> EntityType { get; private set; }
    internal static BlockEntityType<PackagerBlockEntity> PackagerType { get; private set; }
    internal static BlockEntityType<RepackagerBlockEntity> RepackagerType { get; private set; }

    internal static void Register()
    {
        PackageStyles.Register();
        EntityType = Registry.Register(Registry.EntityTypes, CreateMod.Id + ":package",
            ArcEntityTypeBuilder.Create<PackageEntity>(SpawnGroup.Misc, (type, level) => new PackageEntity(level))
                .Dimensions(EntityDimensions.Changing(1.0f, 1.0f)).TrackRangeBlocks(TrackRange)
                .TrackedUpdateRate(UpdateRate).ForceTrackedVelocityUpdates(true)
                .ParentType(GameEntityType.LivingEntity).DisableSummon().Build());
        PackageEntity.DefineData();
        ServerEntityEvents.EntityLoad.Register((entity, level) =>
        {
            if (entity is ItemEntity { Removed: false } dropped && PackageItem.IsPackage(dropped.GetItem()))
                PackageEntity.Replace(dropped);
        });
        PackagerBlock packager = AddPackager("packager", new PackagerBlock());
        PackagerType = CreateRegistry.AddType("packager", () => new PackagerBlockEntity(), packager);
        PackagerBlock repackager = AddPackager("repackager", new RepackagerBlock());
        RepackagerType = CreateRegistry.AddType("repackager", () => new RepackagerBlockEntity(), repackager);
    }

    private static PackagerBlock AddPackager(string name, PackagerBlock block)
    {
        CreateRegistry.AddBlock(name, block, ArcBlockSettings.Of(Material.Metal, MaterialColor.TerracottaBlue)
            .Strength(Hardness, Resistance).Sounds(SoundType.NetheriteBlock).BreakByTool(ArcToolTags.Pickaxes)
            .BreakByHand(false).NonOpaque());
        CreateRegistry.AddItem(name, new PackagerItem(block));
        return block;
    }
}

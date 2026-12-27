using Arc.Api.Entity;
using Arc.Api.Event.Player;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Contraptions.Glue;

internal static class CreateGlue
{
    private const int TrackRange = 160;

    internal static EntityType<SuperGlueEntity> EntityType { get; private set; }
    internal static Item Glue { get; private set; }

    internal static void Register()
    {
        EntityType = Registry.Register(Registry.EntityTypes, CreateMod.Id + ":super_glue",
            ArcEntityTypeBuilder.Create<SuperGlueEntity>(SpawnGroup.Misc, (type, level) => new SuperGlueEntity(level))
                .Dimensions(EntityDimensions.Fixed(1.0f, 1.0f)).TrackRangeBlocks(TrackRange)
                .TrackedUpdateRate(int.MaxValue).ForceTrackedVelocityUpdates(false).FireImmune().Build());
        SuperGlueEntity.DefineData();
        Glue = CreateRegistry.AddItem("super_glue", new SuperGlueItem());
        GluePackets.Register();
        UseBlockCallback.Event.Register((player, level, hand, hit) =>
            level.IsClientSide ? InteractionResult.Pass : SuperGlueItem.KeepBlock(player, level, hand, hit));
        PlayerBlockPlaceEvents.After.Register(PlacementGlue.OnPlaced);
    }
}

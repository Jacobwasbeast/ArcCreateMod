using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using Arc.Api.ScreenHandler;
using Arc.Api.Util;
using ConsolesForever.Items;

namespace ArcCreate.Equipment.Blueprints;

internal static class CreateBlueprints
{
    private const int TrackRange = 160;
    private const float SeedSize = 0.5f;

    internal static EntityType<BlueprintEntity> EntityType { get; private set; }
    internal static ScreenHandlerType<BlueprintMenu> MenuType { get; private set; }
    internal static Item Item { get; private set; }

    internal static void Register()
    {
        EntityType = Registry.Register(Registry.EntityTypes, CreateMod.Id + ":crafting_blueprint",
            ArcEntityTypeBuilder.Create<BlueprintEntity>(SpawnGroup.Misc, (type, level) => new BlueprintEntity(level))
                .Dimensions(EntityDimensions.Fixed(SeedSize, SeedSize)).TrackRangeBlocks(TrackRange)
                .TrackedUpdateRate(int.MaxValue).ForceTrackedVelocityUpdates(false).Build());
        BlueprintEntity.DefineData();
        Item = CreateRegistry.AddItem("crafting_blueprint", new BlueprintItem());
        MenuType = ScreenHandlerRegistry.RegisterExtended(new Identifier(CreateMod.Id, "crafting_blueprint"),
            (syncId, inventory, buffer) =>
                new BlueprintMenu(inventory, BlueprintSection.Load(buffer.ReadNbt()), null, 0));
    }
}

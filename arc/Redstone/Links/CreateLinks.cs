using Arc.Api.BlockEntities;
using Arc.Api.Event.Lifecycle;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks;

namespace ArcCreate.Redstone.Links;

internal static class CreateLinks
{
    private const float Hardness = 2.0f;
    private const float Resistance = 3.0f;

    internal static BlockEntityType<RedstoneLinkBlockEntity> LinkType { get; private set; }

    internal static void Register()
    {
        RedstoneLinkBlock link = CreateRedstone.Add("redstone_link", new RedstoneLinkBlock(),
            ArcBlockSettings.Of(Material.Wood, MaterialColor.TerracottaBrown).Strength(Hardness, Resistance)
                .Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Pickaxes).BreakByTool(ArcToolTags.Axes).NonOpaque());
        LinkType = CreateRegistry.AddType("redstone_link", () => new RedstoneLinkBlockEntity(), link);
        BlockMovement.Register(link, new SupportedMovement(state => RedstoneLinkBlock.FacingOf(state).GetOpposite()));
        ServerBlockEntityEvents.BlockEntityUnload.Register((entity, world) =>
        {
            if (entity is RedstoneLinkBlockEntity loaded)
                loaded.Unload();
        });
        ServerWorldEvents.Unload.Register((server, world) => LinkNetworks.Forget(world));
        ServerLifecycleEvents.ServerStopped.Register(server => LinkNetworks.Clear());
    }
}

using Arc.Api.BlockEntities;
using Arc.Api.Event.Player;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tags;
using Arc.Api.Tool;
using Arc.Api.Util;
using ArcCreate.Trains.Placement;
using ArcCreate.Trains.Portals;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Trains.Tracks;

internal static class CreateTracks
{
    private const float Hardness = 0.8f;

    internal static string TrackName { get; } = CreateMod.Id + ":track";
    internal static Tag<Item> UnfitForPaving { get; } =
        TagRegistry.Item(new Identifier(CreateMod.Id, "invalid_for_track_paving"));

    internal static TrackBlock Track { get; private set; }
    internal static JointTrackBlock Joint { get; private set; }
    internal static FakeTrackBlock FakeTrack { get; private set; }
    internal static Item TrackItem { get; private set; }
    internal static BlockEntityType<JointTrackBlockEntity> JointType { get; private set; }

    internal static void Register()
    {
        Track = CreateRegistry.AddBlock("track", new TrackBlock(), MakeSettings());
        Joint = CreateRegistry.AddBlock("track_joint", new JointTrackBlock(), MakeSettings());
        FakeTrack = CreateRegistry.AddBlock("fake_track", new FakeTrackBlock(),
            ArcBlockSettings.Of(Material.StructuralAir, MaterialColor.Metal).TicksRandomly().NonOpaque());
        TrackItem = CreateRegistry.AddItem("track", new TrackItem(Track));
        JointType = CreateRegistry.AddType("track", () => new JointTrackBlockEntity(), Joint);
        UseBlockCallback.Event.Register(Placement.TrackItem.Use);
        PortalTracks.Register(Blocks.NetherPortal, NetherPortalExits.Find);
        TrackPackets.Register();
    }

    private static ArcBlockSettings MakeSettings()
    {
        return ArcBlockSettings.Of(Material.Metal, MaterialColor.Metal).Strength(Hardness, Hardness)
            .Sounds(SoundType.Metal).BreakByTool(ArcToolTags.Pickaxes).NonOpaque();
    }
}

using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using Arc.Api.Tool;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Interactions;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Decoration.Seats;

internal static class CreateSeats
{
    private const string Suffix = "_seat";
    private const float Hardness = 2.0f;
    private const float Resistance = 3.0f;
    private const int TrackRange = 80;

    internal static SeatBlock[] Seats { get; } = new SeatBlock[DyeColor.ByBlockData.Length];
    internal static EntityType<SeatEntity> SeatType { get; private set; }

    internal static void Register()
    {
        SeatType = Registry.Register(Registry.EntityTypes, CreateMod.Id + ":seat",
            ArcEntityTypeBuilder.Create<SeatEntity>(SpawnGroup.Misc, (type, level) => new SeatEntity(level))
                .Dimensions(EntityDimensions.Fixed(SeatEntity.Width, SeatEntity.Height)).TrackRangeBlocks(TrackRange)
                .TrackedUpdateRate(int.MaxValue).ForceTrackedVelocityUpdates(false).Build());
        var interaction = new SeatInteraction();
        var actor = new SeatActor();
        foreach (DyeColor color in DyeColor.ByBlockData)
        {
            string name = color.GetJavaName() + Suffix;
            var seat = new SeatBlock(color);
            CreateRegistry.AddBlock(name, seat,
                ArcBlockSettings.Of(Material.Wood, MaterialColor.GetDyeMaterial(color))
                    .Strength(Hardness, Resistance).Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes).NonOpaque());
            Seats[color.BlockData] = seat;
            MovedInteraction.Register(seat, interaction);
            ActorBehaviour.Register(seat, actor);
            if (color == DyeColor.Red)
                CreateRegistry.AddBuildingItem(name, new BlockItem(seat));
            else
                CreateRegistry.AddUnlistedItem(name, new BlockItem(seat));
        }
    }
}

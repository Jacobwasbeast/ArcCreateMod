using System.Collections.Generic;
using Arc.Api.BlockEntities;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Decoration.Metalwork;
using ConsolesForever.Blocks;
using ConsolesForever.Sounds;

namespace ArcCreate.Decoration.Doors;

internal static class CreateDoors
{
    internal static List<SlidingDoorBlock> Sliding { get; } = new();
    internal static TrainTrapdoorBlock TrainTrapdoor { get; private set; }
    internal static TrainTrapdoorBlock GlassTrapdoor { get; private set; }
    internal static BlockEntityType<SlidingDoorBlockEntity> SlidingDoorType { get; private set; }

    internal static void Register()
    {
        AddDoor("andesite", true, MaterialColor.Stone, SoundType.Stone);
        AddDoor("brass", false, MaterialColor.TerracottaYellow, SoundType.Stone);
        AddDoor("copper", true, MaterialColor.ColorOrange, SoundType.Stone);
        AddDoor("train", false, MaterialColor.TerracottaCyan, SoundType.NetheriteBlock);
        TrainTrapdoor = AddTrapdoor("train_trapdoor", MaterialColor.TerracottaCyan, SoundType.NetheriteBlock);
        AddDoor("framed_glass", false, MaterialColor.None, SoundType.Glass);
        GlassTrapdoor = AddTrapdoor("framed_glass_trapdoor", MaterialColor.None, SoundType.Glass);
        SlidingDoorType = CreateRegistry.AddType("sliding_door", () => new SlidingDoorBlockEntity(),
            Sliding.ToArray());
        RegisterMoved();
    }

    private static void RegisterMoved()
    {
        var interaction = new SlidingDoorInteraction { OnSound = SoundEvents.IronDoorOpen };
        var movement = new SlidingDoorMovement();
        var actor = new SlidingDoorActor();
        foreach (SlidingDoorBlock door in Sliding)
        {
            MovedInteraction.Register(door, interaction);
            BlockMovement.Register(door, movement);
            ActorBehaviour.Register(door, actor);
        }

        MovedInteraction.Register(TrainTrapdoor, GameInteractions.Trapdoors);
        MovedInteraction.Register(GlassTrapdoor, GameInteractions.Trapdoors);
    }

    private static void AddDoor(string style, bool folds, MaterialColor color, SoundType sounds)
    {
        string name = style + "_door";
        SlidingDoorBlock door = CreateRegistry.AddBlock(name, new SlidingDoorBlock(folds),
            CreateMetalwork.MakeSettings(color, sounds).NonOpaque());
        CreateRegistry.AddBuildingItem(name, new SlidingDoorItem(door));
        Sliding.Add(door);
    }

    private static TrainTrapdoorBlock AddTrapdoor(string name, MaterialColor color, SoundType sounds)
    {
        return BuildingBlocks.Add(name, new TrainTrapdoorBlock(),
            CreateMetalwork.MakeSettings(color, sounds).NonOpaque());
    }
}

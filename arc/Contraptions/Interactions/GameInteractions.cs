using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions.Interactions;

internal static class GameInteractions
{
    private const float LeverOnPitch = 0.6f;
    private const float LeverOffPitch = 0.5f;

    private static readonly List<(string Tag, MovedInteraction Interaction)> s_kinds = new();

    internal static MovedInteraction Trapdoors { get; } = new SwitchInteraction(TrapDoorBlock.Open)
    {
        OnSound = SoundEvents.WoodenTrapdoorOpen, OffSound = SoundEvents.WoodenTrapdoorClose
    };

    internal static void Register()
    {
        MovedInteraction.Register(Blocks.Lever, new SwitchInteraction(LeverBlock.Powered)
        {
            OnSound = SoundEvents.LeverClick, OffSound = SoundEvents.LeverClick, OnPitch = LeverOnPitch,
            OffPitch = LeverOffPitch
        });
        s_kinds.Add(("wooden_doors", new DoorInteraction
        {
            OnSound = SoundEvents.WoodenDoorOpen, OffSound = SoundEvents.WoodenDoorClose
        }));
        s_kinds.Add(("wooden_trapdoors", Trapdoors));
        s_kinds.Add(("fence_gates", new SwitchInteraction(FenceGateBlock.Open)
        {
            OnSound = SoundEvents.FenceGateOpen, OffSound = SoundEvents.FenceGateClose
        }));
    }

    internal static MovedInteraction Find(Block block)
    {
        foreach ((string tag, MovedInteraction interaction) in s_kinds)
            if (DataTags.IsIn(tag, block))
                return interaction;
        return null;
    }
}

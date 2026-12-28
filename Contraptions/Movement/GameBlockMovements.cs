using System;
using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Movement;

internal static class GameBlockMovements
{
    private static readonly BlockMovement s_ordinary = new();

    private static readonly SupportedMovement s_standing = new(state => Direction.Down);

    private static readonly List<(Predicate<Block> Applies, BlockMovement Movement)> s_kinds = new()
    {
        (block => block is LadderBlock, new SupportedMovement(state => Behind(state.GetValue(LadderBlock.Facing)))),
        (block => block is TorchBlock, new SupportedMovement(state => Behind(TorchBlock.GetFacing(state)))),
        (block => block is WallSignBlock,
            new SupportedMovement(state => Behind(state.GetValue(WallSignBlock.Facing)))),
        (block => block is SignBlock or BaseRailBlock or DiodeBlock or RedStoneWireBlock or FlowerPotBlock,
            s_standing),
        (block => block is PressurePlateBlock, new SwitchMovement(state => Direction.Down,
            state => state.SetValue(PressurePlateBlock.Powered, false))),
        (block => block is BasePressurePlateBlock, s_standing),
        (block => block is ButtonBlock, new SwitchMovement(state => Behind(state.GetValue(ButtonBlock.Facing)),
            state => state.SetValue(ButtonBlock.Powered, false))),
        (block => block is LeverBlock,
            new SupportedMovement(state => Behind(state.GetValue(LeverBlock.Facing).Direction))),
        (block => block is LanternBlock,
            new SupportedMovement(state => state.GetValue(LanternBlock.Hanging) ? Direction.UP : Direction.Down)),
        (block => block is BellBlock, new SupportedMovement(FindBellSupport)),
        (block => block is WoolCarpetBlock, new CarpetMovement()),
        (block => block is DoorBlock, new DoorMovement()),
        (block => block is BedBlock, new BedMovement()),
        (block => block is SlimeBlock or HoneyBlock, new StickyMovement()),
        (block => block is ChestBlock, new ChestMovement())
    };

    internal static BlockMovement Find(Block block)
    {
        foreach ((Predicate<Block> applies, BlockMovement movement) in s_kinds)
            if (applies(block))
                return movement;
        return s_ordinary;
    }

    private static Direction Behind(Direction facing) => facing.GetOpposite();

    private static Direction FindBellSupport(BlockState state)
    {
        BellBlockAttachment attachment = state.GetValue(BellBlock.Attachment);
        if (attachment == BellBlock.Floor)
            return Direction.Down;
        return attachment == BellBlock.Ceiling ? Direction.UP : state.GetValue(BellBlock.Facing());
    }
}

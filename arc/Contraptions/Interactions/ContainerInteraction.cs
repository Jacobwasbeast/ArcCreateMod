using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Storage;
using ArcCreate.Logistics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Network.Packets.Clientbound.Containers;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Contraptions.Interactions;

internal sealed class ContainerInteraction : MovedInteraction
{
    internal int MenuType { get; init; } = ClientboundContainerOpenPacket.Container;
    internal SoundEvent OpenSound { get; init; }
    internal SoundEvent CloseSound { get; init; }
    internal Func<BlockState, Direction> FindOtherHalf { get; init; }

    public override string GetPrompt(ContraptionEntity entity, MovedBlock block, Player player)
    {
        return StringId.TooltipsOpen;
    }

    public override bool Use(ContraptionEntity entity, MovedBlock block, Player player, InteractionHand hand)
    {
        if (entity.Level.IsClientSide)
            return true;
        if (entity.Contraption.Storage.Find(block.Pos) is not { } items)
            return false;
        player.OpenContainer(new MovedContainer(entity, block, FindParts(entity.Contraption, block, items), this));
        return true;
    }

    private List<CountedInventory> FindParts(Contraption contraption, MovedBlock block, MovedItems items)
    {
        var parts = new List<CountedInventory> { items };
        if (FindOtherHalf?.Invoke(block.State) is not { } side ||
            contraption.Storage.Find(block.Pos.Relative(side)) is not { } other ||
            other.Block.State.GetBlock() != block.State.GetBlock() ||
            FindOtherHalf(other.Block.State) != side.GetOpposite())
            return parts;
        bool isFirst = side == Direction.East || side == Direction.South;
        parts.Insert(isFirst ? 1 : 0, other);
        return parts;
    }
}

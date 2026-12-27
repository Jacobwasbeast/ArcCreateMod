using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Contraptions.Interactions;

internal class DoorInteraction : SwitchInteraction
{
    internal DoorInteraction() : base(DoorBlock.Open)
    {
    }

    protected override void Switch(ContraptionEntity entity, MovedBlock block, Player player)
    {
        MovedBlock other = FindOther(entity.Contraption, block);
        MovedBlock lower = other != null && block.State.GetValue(DoorBlock.Half) == DoorBlock.Upper ? other : block;
        bool open = !lower.State.GetValue(DoorBlock.Open);
        SetOpen(entity, block, open);
        Play(player, open);
    }

    internal static void SetOpen(ContraptionEntity entity, MovedBlock block, bool open)
    {
        entity.ChangeBlock(block.Pos, block.State.SetValue(DoorBlock.Open, open));
        if (FindOther(entity.Contraption, block) is { } other)
            entity.ChangeBlock(other.Pos, other.State.SetValue(DoorBlock.Open, open));
    }

    private static MovedBlock FindOther(Contraption contraption, MovedBlock block)
    {
        BlockState state = block.State;
        BlockPos pos = state.GetValue(DoorBlock.Half) == DoorBlock.Lower ? block.Pos.Above() : block.Pos.Below();
        return contraption.Blocks.TryGetValue(pos, out MovedBlock other) && other.State.GetBlock() == state.GetBlock()
            ? other
            : null;
    }
}

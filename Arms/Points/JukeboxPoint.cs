using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;

namespace ArcCreate.Arms.Points;

internal sealed class JukeboxPoint : ArmPoint
{
    internal JukeboxPoint(ArmPointType type, Level level, BlockPos pos) : base(type, level, pos)
    {
    }

    internal override bool HasMusic => Refresh() && HasRecord;

    private bool HasRecord => State.GetValue(JukeboxBlock.HasRecord);

    internal override int CountRoom(ItemInstance stack) => stack.GetItem() is RecordItem && !HasRecord ? 1 : 0;

    internal override ItemInstance Deposit(ItemInstance stack)
    {
        if (CountRoom(stack) == 0)
            return stack;
        ItemInstance played = stack.Split(1);
        ((JukeboxBlock)State.GetBlock()).SetRecord(Level, Pos, State, played);
        Level.LevelEvent(ConsolesForever.Levels.LevelEvent.SoundPlayRecording, Pos, Item.GetId(played.GetItem()));
        return stack;
    }

    internal override ItemInstance Take(Func<ItemInstance, int> countWanted, bool simulate)
    {
        if (!HasRecord || Level.GetBlockEntity(Pos) is not JukeboxBlockEntity jukebox)
            return ItemInstance.Empty;
        ItemInstance played = jukebox.GetRecord();
        if (played.IsEmpty() || countWanted(played) <= 0)
            return ItemInstance.Empty;
        if (simulate)
            return played;
        jukebox.SetRecord(ItemInstance.Empty);
        Level.LevelEvent(ConsolesForever.Levels.LevelEvent.SoundPlayRecording, Pos, 0);
        Level.SetBlock(Pos, State.SetValue(JukeboxBlock.HasRecord, false), Block.UpdateAll, false);
        return played;
    }
}

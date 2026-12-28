using ConsolesForever.Core;

namespace ArcCreate.Decoration.Doors;

internal static class DoorControls
{
    internal const int Count = (int)DoorControl.None + 1;

    internal static bool Opens(DoorControl control, Direction side)
    {
        return control switch
        {
            DoorControl.All => true,
            DoorControl.North => side == Direction.North,
            DoorControl.East => side == Direction.East,
            DoorControl.South => side == Direction.South,
            DoorControl.West => side == Direction.West,
            _ => false
        };
    }

    internal static DoorControl FromIndex(int index)
    {
        return index is >= 0 and < Count ? (DoorControl)index : DoorControl.All;
    }
}

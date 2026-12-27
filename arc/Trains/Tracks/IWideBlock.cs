using System.Collections.Generic;
using ConsolesForever.Blocks.States;

namespace ArcCreate.Trains.Tracks;

internal interface IWideBlock
{
    IReadOnlyList<TiltedBox> GetWideBoxes(BlockState state);
}

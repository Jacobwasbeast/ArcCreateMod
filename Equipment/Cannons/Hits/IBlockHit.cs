using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Cannons.Hits;

internal interface IBlockHit
{
    bool Strike(Level level, BlockPos pos, Direction side, double height);
}

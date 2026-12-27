using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Schematics.Printing;

internal interface IPrintRule
{
    bool Allows(BlockPos pos, BlockState state, BlockState replaced, BlockState replacedPartner);
}

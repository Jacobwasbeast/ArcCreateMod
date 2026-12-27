using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Decoration.Quartz;

public sealed class QuartzPillarBlock : RotatedPillarBlock
{
    public QuartzPillarBlock() : base(Material.Stone)
    {
        DerivedInit();
    }

    public override DirectionAxis GetAxis(BlockState state) => state.GetValue(RotatedPillarBlockAxisProperty);
}

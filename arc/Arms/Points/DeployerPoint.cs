using ArcCreate.Kinetics;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Arms.Points;

internal sealed class DeployerPoint : ArmPoint
{
    private const double Depth = 0.65;

    internal DeployerPoint(ArmPointType type, Level level, BlockPos pos) : base(type, level, pos)
    {
    }

    protected override Direction Claw => FacingKineticBlock.FacingOf(State).GetOpposite();
    protected override Vec3 Target => GetMiddle(Depth);
}

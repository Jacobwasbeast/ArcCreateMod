using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Crushing;

public sealed class CrushingWheelBlockEntity : KineticBlockEntity
{
    private const int CheckInterval = 20;
    private int _untilCheck;

    public override ulong GetType() => CreateMod.CrushingWheelType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new CrushingWheelBlockEntity();
        Clone(copy);
        return copy;
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved() || _untilCheck-- > 0)
            return;
        _untilCheck = CheckInterval;
        CrushingWheelBlock.UpdateCrushers(Level, Pos, this);
    }

    protected override void OnSpeedChanged(float before)
    {
        base.OnSpeedChanged(before);
        _untilCheck = 0;
    }
}

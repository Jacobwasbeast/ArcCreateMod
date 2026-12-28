using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Flywheels;

public sealed class FlywheelBlockEntity : KineticBlockEntity
{
    private const float Inertia = 1.0f / 64.0f;
    private const float DegreesPerTick = 0.3f;
    private const float FullTurn = 360.0f;

    private float _shownSpeed;
    private float _angle;

    public override ulong GetType() => CreateRotation.FlywheelType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new FlywheelBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetAngle(float partialTicks) => _angle + _shownSpeed * DegreesPerTick * partialTicks;

    protected override void TickClient()
    {
        base.TickClient();
        _shownSpeed += (Speed - _shownSpeed) * Inertia;
        _angle = (_angle + _shownSpeed * DegreesPerTick) % FullTurn;
    }
}

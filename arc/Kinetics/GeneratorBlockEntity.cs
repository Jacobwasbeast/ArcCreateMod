using ConsolesForever.Blocks.States;

namespace ArcCreate.Kinetics;

public abstract class GeneratorBlockEntity : KineticBlockEntity
{
    private bool _restartNeeded = true;

    protected override void TickServer()
    {
        base.TickServer();
        if (!_restartNeeded || IsRemoved())
            return;
        _restartNeeded = false;
        UpdateGeneratedSpeed();
    }

    internal override void RemoveSource()
    {
        if (Source.HasValue && IsGenerating)
            _restartNeeded = true;
        base.RemoveSource();
    }

    internal override void Reorient(BlockState turned)
    {
        base.Reorient(turned);
        _restartNeeded = true;
    }

    protected override void OnDriven(KineticBlockEntity source)
    {
        if (System.Math.Abs(source.Speed) >= System.Math.Abs(GeneratedSpeed))
            _restartNeeded = false;
    }

    protected void UpdateGeneratedSpeed()
    {
        float before = Speed;
        if (TheoreticalSpeed != GeneratedSpeed)
            ApplySpeed(GeneratedSpeed);
        if (IsRemoved())
            return;
        RefreshCapacity();
        Network?.Update();
        OnSpeedChanged(before);
    }

    private void ApplySpeed(float speed)
    {
        if (speed == 0.0f)
        {
            if (Source.HasValue)
                return;
            DetachNeighbours();
            TheoreticalSpeed = 0.0f;
            Join(null);
            return;
        }

        if (Source.HasValue && System.Math.Abs(TheoreticalSpeed) >= System.Math.Abs(speed))
        {
            if (TheoreticalSpeed * speed < 0.0f)
                Level.DestroyBlock(Pos, true);
            return;
        }

        if (TheoreticalSpeed != 0.0f)
            DetachNeighbours();
        TheoreticalSpeed = speed;
        LeadNewNetwork();
        Connect();
    }
}

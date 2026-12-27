using System;
using ArcCreate.Fluids;
using ArcCreate.Inputs;

namespace ArcCreate.Trains.Driving;

internal sealed class ControlLevers
{
    private const float Ease = 0.2f;
    private const double FastestShown = 0.5;

    private readonly EasedLevel _raise = new(Ease);
    private readonly EasedLevel _speed = new(Ease);
    private readonly EasedLevel _turn = new(Ease);

    internal ControlLevers()
    {
        _raise.Aim(0.0f);
        _speed.Aim(0.0f);
        _turn.Aim(0.0f);
    }

    internal float GetRaise(float partialTicks) => _raise.Get(partialTicks);

    internal float GetSpeed(float partialTicks) => _speed.Get(partialTicks);

    internal float GetTurn(float partialTicks) => _turn.Get(partialTicks);

    internal void Tick(DriveSession session, double motion)
    {
        _raise.Aim(session == null ? 0.0f : 1.0f);
        _speed.Aim(session == null ? 0.0f : (float)Math.Min(motion, FastestShown) * Lean(session));
        _turn.Aim(session == null ? 0.0f
            : Bit(session, MoveButtons.Right) - Bit(session, MoveButtons.Left));
        _raise.Tick();
        _speed.Tick();
        _turn.Tick();
    }

    private static float Lean(DriveSession session)
    {
        return MoveButtons.IsDown(session.Buttons, MoveButtons.Back) ? -1.0f : 1.0f;
    }

    private static float Bit(DriveSession session, int button)
    {
        return MoveButtons.IsDown(session.Buttons, button) ? 1.0f : 0.0f;
    }
}

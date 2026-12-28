using System;
using ArcCreate.Fluids;
using ArcCreate.Fluids.Tanks;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Steam;

internal sealed class BoilerGauges
{
    private const float Ease = 1.0f / 8.0f;
    private const int CheckInterval = 20;
    private const double Away = 0.25;
    private const double Low = 0.125;
    private const double High = 0.875;
    private const double Thin = 0.125;
    private const double Wide = 0.625;

    private readonly TankBlockEntity _tank;
    private readonly EasedLevel _needle = new(Ease);
    private readonly bool[] _isHidden = { true, true, true, true };
    private int _untilCheck;

    internal BoilerGauges(TankBlockEntity tank)
    {
        _tank = tank;
    }

    internal float GetNeedle(float partialTicks) => _needle.Get(partialTicks);

    internal bool IsHidden(Direction side) => _isHidden[side.Data2D];

    internal void Aim(float target) => _needle.Aim(target);

    internal void Tick()
    {
        _needle.Tick();
        if (_untilCheck-- > 0)
            return;
        _untilCheck = CheckInterval;
        foreach (Direction side in Direction.Values)
            if (side.Axis != DirectionAxis.Y)
                _isHidden[side.Data2D] = IsBlocked(side);
    }

    private bool IsBlocked(Direction side)
    {
        double half = _tank.Width / 2.0;
        double x = _tank.Pos.X + half + side.StepX * (half + Away);
        double z = _tank.Pos.Z + half + side.StepZ * (half + Away);
        double reachX = side.StepX == 0 ? Wide : Thin;
        double reachZ = side.StepZ == 0 ? Wide : Thin;
        return IsBlocked(_tank.Level, AABB.NewTemp(x - reachX, _tank.Pos.Y + Low, z - reachZ, x + reachX,
            _tank.Pos.Y + High, z + reachZ));
    }

    private bool IsBlocked(Level level, AABB room)
    {
        for (int x = (int)Math.Floor(room.MinX); x <= (int)Math.Floor(room.MaxX); x++)
            for (int z = (int)Math.Floor(room.MinZ); z <= (int)Math.Floor(room.MaxZ); z++)
                if (level.GetBlockState(new BlockPos(x, _tank.Pos.Y, z)).GetClipAABB(level,
                        new BlockPos(x, _tank.Pos.Y, z)) is { } box &&
                    box.Move(new BlockPos(x, _tank.Pos.Y, z)).Intersects(room))
                    return true;
        return false;
    }
}

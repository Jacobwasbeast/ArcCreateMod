using System;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Arms;

internal sealed class ArmPointType
{
    private readonly Func<Level, BlockPos, BlockState, bool> _fits;
    private readonly Func<ArmPointType, Level, BlockPos, ArmPoint> _make;

    internal ArmPointType(string name, Func<Level, BlockPos, BlockState, bool> fits, float height,
        bool givesItems = true, Func<ArmPointType, Level, BlockPos, ArmPoint> make = null)
    {
        Name = CreateMod.Id + ":" + name;
        Height = height;
        GivesItems = givesItems;
        _fits = fits;
        _make = make ?? ((type, level, pos) => new ArmPoint(type, level, pos));
    }

    internal string Name { get; }
    internal float Height { get; }
    internal bool GivesItems { get; }

    internal bool Fits(Level level, BlockPos pos, BlockState state) => _fits(level, pos, state);

    internal ArmPoint Make(Level level, BlockPos pos) => _make(this, level, pos);
}

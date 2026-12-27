using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Dispensing;

internal sealed class MovedDispenserSource : BlockSource
{
    private readonly Level _level;
    private readonly BlockPos _pos;
    private readonly BlockState _state;

    internal MovedDispenserSource(Level level, BlockPos pos, BlockState state)
    {
        _level = level;
        _pos = pos;
        _state = state;
    }

    public override double GetX() => _pos.X + 0.5;

    public override double GetY() => _pos.Y + 0.5;

    public override double GetZ() => _pos.Z + 0.5;

    public override BlockPos GetPos() => _pos;

    public override BlockState GetBlockState() => _state;

    public override Material GetMaterial() => _state.GetMaterial();

    public override BlockEntity GetEntity() => null;

    public override Level GetWorld() => _level;
}

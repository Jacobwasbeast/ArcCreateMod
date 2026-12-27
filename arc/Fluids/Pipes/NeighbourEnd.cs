using Arc.Api.Transfer;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Pipes;

internal sealed class NeighbourEnd : PipeEnd
{
    private readonly Level _level;
    private readonly BlockPos _pos;
    private readonly Direction _side;
    private PipeFlow _pipe;

    internal NeighbourEnd(Level level, BlockPos pos, Direction side)
    {
        _level = level;
        _pos = pos;
        _side = side;
    }

    internal override PipeConnection Beyond
    {
        get
        {
            if (_pipe == null || _pipe.IsGone)
                _pipe = PipeSearch.Find(_level, _pos);
            return _pipe?.At(_side);
        }
    }

    internal override FluidVariant Offer(PipeFlow taker)
    {
        return Beyond?.Stream is { IsInbound: false, IsComplete: true } stream ? stream.Fluid : FluidVariant.Blank;
    }
}
